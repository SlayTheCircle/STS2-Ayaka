# 运行时与素材管线案例

本页记录事故案例：现象、根因、修复与防再生约束。案例用于保护通用工程契约；衍生仓按自己的实现持续补充证据。历史案例不表示模板已经逐项进行游戏内复验。当前验收见 [STATUS](../../STATUS.md)。

## RitsuLib 被 workshop 自动更新造成编译/运行时版本偏斜

现象（2026-10-07 验收）：首场战斗回合循环即死（`Combat #1 turn loop died`，卡牌悬停左上角、战斗卡死），日志 `MissingMethodException: Hook.ModifyDamage(…不带 CardPlay 的 0.107.1 旧签名…)`，堆栈落在自研 `ParityDamageVar.UpdateCardPreview`——但反编译部署 DLL 证实其调用的是 0.111.0 新签名、游戏本体与编译引用哈希一致。真因：workshop 的 RitsuLib 已自动升到 0.6.6（日志 `[RitsuLib.Loader]` 行可见 `Version: 0.6.6 [compat branch: 0.111.0]`），本仓编译基线仍为 third-party 的 0.6.2；运行时补丁/引流层与旧编译期望错位在首次直调预览重载时炸裂。

修复：用 workshop 条目（含完整开发包结构 compat/props）同步本地 third-party/RitsuLib 至 0.6.6（旧版留 `RitsuLib-0.6.2.bak`），双目标重建零告警后重部署。

防再生：验收前核对 godot.log 的 RitsuLib 版本行与 `third-party/RitsuLib/mod_manifest.json` 一致；RitsuLib 大版本变更后必须先双目标重建再部署。build.sh 两个目标共用平铺产物目录——**部署前必须以默认目标再跑一次 build.sh**，防止上一次验证构建（如 0.107.1）的产物被部署。

## 游戏运行中覆盖 PCK

现象：覆盖运行中的 PCK 后卡图消失并闪退。DLL 的文件占用不能保护 PCK；游戏懒加载时可能读到被截断的包。

修复：部署前检测游戏进程，检测失败也拒绝部署。不得通过改名被占用文件让路。另：**游戏递归扫描 `mods/` 下一切含清单的目录**——备份目录留在 `mods/` 内或改名 `.disabled` 都拦不住加载，同 id 双目录会撞车；备份必须移出 `mods/`。

## 动态变量改名必须覆盖所有消费方

现象：变量类型更换后，升级仍读取旧键、本地化仍引用旧占位符，卡牌初始化管线抛 KeyNotFoundException。

修复：同时修改变量声明、OnPlay、OnUpgrade 与双语文本。动态伤害用 CalculationBaseVar／ExtraDamageVar／CalculatedDamageVar 三件套，动态格挡用对应组合；规则见[卡牌手册](../dev/cards.md)。

## 管道截断会静默终止脚本

现象：把脚本管道接到 `head` 时触发 SIGPIPE，脚本中段被终止，后续产物未生成；后台跑脚本接 `| tail` 会吞掉真实退出码，失败也显示 exit 0。

修复：完整接收管线输出或重定向到日志文件再读取；后台执行不接管道，退出码以原始进程为准。

## 声明层编译错误掩盖调用点漂移

现象：适配新游戏版本时，首轮编译只报声明错误（CS0115/CS0246），修完仍有调用点缺方法（CS1061）未暴露——`dotnet build` 在方法体绑定前中止。

修复：迭代编译到零错误，并以**警告剖面回归**（数量与类别一致）确认绑定完整跑完；单轮编译不能作为适配完成的证据。

## 资源槽必须分别验收

历史现象包括转场材质缺失导致开局异常、拖尾缺失导致牌堆动画冻结，以及遗物／药水描边、Power 大图缺失。角色由 CharacterAssets 明确借用原版基线再逐槽替换；Power 大小图、遗物三槽、药水双槽、能量大图与 24² 文字图分别核对。包内资源检查只证明加载与尺寸，不证明游戏动效。

## 升级与持续关键词采用不同入口

CanonicalKeywords 首次读取后物化为集合，按 IsUpgraded 返回不同值不能代替升级动作。一次性升级用 OnUpgrade 的 AddKeyword／RemoveKeyword；战斗持续授予用 TryModifyKeywordsInCombat，覆盖抽牌、弃牌、消耗堆和新生成牌，状态移除后自然失效。验收包含升级、读档回放与战斗克隆。

## 场外 Power 不是下一场战斗的状态宿主

PowerCmd.Apply 对没有 CombatState 的目标不会挂接战斗 Power。AnyTime 药水如需跨战斗状态，必须明确持久宿主、序列化、消费和清理；否则采用 CombatOnly。不能用场外调用返回成功或隐藏标记存在推断下一场行为。

## 初始化器与原版追加选项

程序集有 ModInitializer 时，游戏不会自动 PatchAll。入口已显式应用补丁；新事件注册与原版事件追加选项分别验收。异步 Harmony 补丁的返回类型必须符合目标方法契约，不能因 C# 可编译就认为补丁可安装。

## 初始遗物与卡牌转换按获取时映射

不要根据历史先古相遇次数替换开局遗物。初始内容保持设计声明，先古获取时的遗物升级和初始卡转换使用 RitsuLib 对应注册映射。分别验新档、已有档和真实选项获取时刻；参考[世界线](../dev/worldline.md)。

## 素材转换保持确定性

ImageMagick 可在 PNG 中写入生成元数据，mtime 也会受 Git 恢复文件影响。共用 convert 包装剥离元数据、先写临时文件、比较字节再替换。先校验全部母版再写输出；重复运行核对字节与 mtime。换工具版本时重新验证，不推广为任意环境均字节相同。

## 打击联动按标签与真实卡源

原版打击木偶读取 CardTag.Strike，不读取标题或类名。设计属于打击的牌显式声明标签，伤害保留 FromCard 的真实来源；标记类、编译与包内文件不能替代游戏中 +3 伤害结算验收。

## 时间线基类与两个肖像槽

直接继承原版 StoryModel／EpochModel 曾导致解锁提示正常但时间线整列不显示。使用 ModStoryTemplate／ModEpochTemplate 与解锁模板家族，处理注册期 ERROR，并进入真实时间线页面验收。纪元大图位于全局 epoch_portraits，缩略图是独立 272×174 槽，须用 AssetProfile.PackedPortraitPath 接入；大图正常不代表缩略图正常。

## 夹击朝向和视觉换装

SurroundedPower 通过角色 %Visuals 节点 Scale.X 的符号翻转朝向。换装调整缩放幅值时保留符号，不能将其重置为正值。逐项验回合开始、攻击、技能、受击与倒下；先查原版在同一节点上的其他写入。

## 编译物与部署物来源一致

--dll-only 写 src/bin，不更新 mods-dist。部署前完成完整构建／打包，核对被测 DLL 的摘要或探针；工坊布局还须重建 Loader 与 lib/game-*。将备份移出 mods，先证明实际加载了修复包，再判断修复是否有效。

## 稀有度与设计输入一致

稳定术语为普通＝Common（白）、罕见＝Uncommon（蓝）、稀有＝Rare（金）。设计调整同时检查枚举与目录位置，不凭字面直觉改档。原案、升级参考、机制裁定与完整内容清单分别对照，避免只做卡牌而漏掉事件、世界线或对话收尾。
