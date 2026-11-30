# Godot对象观察工具

## F02提示回归

`host/HoverTips/`的`hover_tips`读取全部模组卡牌（含基础／升级）、遗物、药水与Power的实际提示集合，使用与原版UI相同的ID去重；无需进入战斗，不执行出牌。克隆升级仅作用于观察实例。`scenarios.hover_tips`检查金字语义对应的原版／家族提示ID、生成牌完整预览及升级身份、以静制动的Retain差异、重复读取稳定性；可选`--baseline`对照先前导出的`rows`，保护玩法关键词不被展示修复改变。

每种语言用一个新隔离宿主，启动设置预先设为该语言，避免原版关键词缓存跨语言影响观察；只调用`set_lang`不证明缓存刷新。支持 `zhs`、`eng`、`kor`；韩语场景额外检查全部可见模型标题与描述包含韩文及代表模型的精确标题。`NoBlockThisTurnPower` 在代码中明确 `IsVisibleInternal => false`，保持隐藏内部标记，不要求本地化。当前检查包含 0.3.0 新增的三个 Power；以静制动两档都通过 `RetainHandPower` 保留整手，升级增加抽牌而不新增 `Retain` 关键词。配对编译观察工具后运行：

```bash
python3 -m tests.RuntimeReview.scenarios.hover_tips \
  --port '<隔离端口>' --lang zhs \
  --evidence '<请求响应.jsonl>' --summary '<模型提示.json>'
```

此场景完成后退出隔离宿主。两目标中英模型证据及布局限制见[F02实施验证](../../docs/history/2026-10-09-hover-tips/implementation.md)。提示集合通过不代表实际鼠标悬浮／画面排版通过；四个白鹭临时Power的来源属性原始重复按原版规则合并，其他重复仍拒绝。

保护门扉反馈的实际调查边界：同时观察实例集合、牌堆、生成／消耗史和真实牌堆UI计数，避免把“弃牌堆UI没刷新”与“只数手牌的效果未增加”混为一个缺陷。该工具也可建立卡牌／Power夹具，使用原版命令和Harness真实选择协议检查零选择、费用和伤害。

仅用于隔离验收宿主，不入候选包。依赖同版本游戏、已加载的Ayaka候选和Sts2Harness；构建沿用本机配对变量。Mod初始化只补Harness命令`ayaka_probe`。`snapshot`仅读取，`reset`／`spawn`／`power`／`exhaust`／`energy`修改测试战斗，`deck`添加原版RunState卡牌实例，不能用于正式存档。`event_setup`在战斗外设置生命／移除攻击夹具，`event_snapshot`读取实际Owner、致死元数据和原版按钮红光。`attack`以现有手牌为卡源执行原版AttackCommand并返回实际DamageResult分组，不执行CardPlay／支付。原版游戏DLL、候选DLL／PCK与工具版本必须记入证据；重建宿主的证据不等于发行游戏验收。

## 构建与运行

观察工具支持两目标配对编译；主线Sts2Harness协议基线仍是0.111.0，旧目标需配对的兼容宿主工具。没有声称多人支持。

当前Harness用`SetUpNewSingleplayer`启动局，`play_card`通过`EnqueueWithoutSynchronizing`入队，并以全局`CardSelectCmd.UseSelector`接管选择；这三个入口都不提供多人网络同步证据。多人验证需要真实Host／Client会话、原版动作同步器和`PlayerChoiceSynchronizer`的本地发送／远端等待路径。原版调试场景有ENet入口，但当前工具没有操控该会话及原版选择界面的协议；不得把两个独立单人宿主的相同结果记为多人通过。

先在Bash配对配置：

```bash
source scripts/dev-env.sh
mod_dotnet build tests/RuntimeReview/RuntimeReview.csproj -c Release
```

在**已停止的私有隔离宿主**中准备RuntimeReview.dll与同名清单，依赖Sts2Harness及实际Ayaka候选；不能把观察工具加入发行候选或正式存档环境。最小清单示例：

```json
{
  "id": "RuntimeReview", "pck_name": "RuntimeReview",
  "name": "Ayaka isolated review probe", "version": "0.1.0",
  "has_pck": false, "has_dll": true, "affects_gameplay": false,
  "min_game_version": "0.111.0",
  "dependencies": [
    {"id": "Sts2Harness", "min_version": "0.2.0"},
    {"id": "STS2-Ayaka", "min_version": "0.1.0"}
  ]
}
```

通过Harness启动测试局并进入战斗，等待Play阶段。以下脚本使用实际选择／动作命令，各自将请求与完整响应写入指定证据文件：

```bash
python3 tests/RuntimeReview/scenarios/v01.py --port '<测试端口>' --evidence '<V01记录.jsonl>'
python3 tests/RuntimeReview/scenarios/selection.py --port '<测试端口>' --evidence '<空选择记录.jsonl>'
python3 tests/RuntimeReview/scenarios/selection.py --port '<测试端口>' --evidence '<取消记录.jsonl>' --cancel
python3 tests/RuntimeReview/scenarios/empty_choices.py --port '<测试端口>' --evidence '<空候选记录.jsonl>'
python3 tests/RuntimeReview/scenarios/mechanics.py --port '<测试端口>' --evidence '<机制记录.jsonl>'
python3 tests/RuntimeReview/scenarios/generation.py --port '<测试端口>' --evidence '<生成升级记录.jsonl>'
python3 tests/RuntimeReview/scenarios/selected_actions.py --port '<测试端口>' --evidence '<数量回收记录.jsonl>'
python3 tests/RuntimeReview/scenarios/selection_matrix.py --port '<测试端口>' --evidence '<选择边界记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 tests/RuntimeReview/scenarios/stacking.py --port '<测试端口>' --evidence '<累计叠层记录.jsonl>'
python3 tests/RuntimeReview/scenarios/play_context.py --port '<测试端口>' --evidence '<嵌套重打记录.jsonl>'
python3 tests/RuntimeReview/scenarios/payment_matrix.py --port '<测试端口>' --evidence '<费用组合记录.jsonl>'
python3 tests/RuntimeReview/scenarios/save_replay.py --port '<测试端口>' --evidence '<保存记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 tests/RuntimeReview/scenarios/event_boundaries.py --port '<测试端口>' --evidence '<事件记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 tests/RuntimeReview/scenarios/damage_links.py --port '<测试端口>' --evidence '<伤害联动记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 tests/RuntimeReview/scenarios/family_history.py --port '<测试端口>' --evidence '<跨回合系族记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 -m tests.RuntimeReview.scenarios.interactions.draw_hooks --port '<测试端口>' --evidence '<抽牌联动记录.jsonl>' --checkpoint '<隔离存档.json>'
python3 -m tests.RuntimeReview.scenarios.interactions.attack_targets --port '<测试端口>' --evidence '<攻击钩子记录.jsonl>' --checkpoint '<隔离存档.json>'
```

V01回归在旧候选上应失败于真实弃牌堆UI计数，修复候选必须同时满足实例、历史、成长与UI标签。其他场景分别保护支付前可打出／无退款、纯预览、不吞教学卡、授予效果去重、定向Draw契约、只重复伤害、神里历史阈值、跨战遗物锁及叠层收益。失败后先查询当前决策与动作状态；不得在未处理的选择中清夹具或因观察超时重启宿主。

取消场景走原版selector的取消路径，并核对与确认零张相同的后续动作。打出上下文场景走DuplicationPower的额外打出、Havoc的嵌套自动打出与TwinStrike多段伤害，保护每个CardPlay独立判定／授予登记去重。保存场景使用真实房间边界序列化／恢复，核对升级身份、去虚无、28伤害和费用；不代表战斗中持久状态已通过。事件场景需要已有安全房间边界测试存档，每次恢复后通过原版控制台进入事件，核对8／9HP提示与扣血、只移除攻击、空池免费跋涉；最后故意触发HP8死亡，不证明自然地图抽取或多人防误杀。

正数量选择矩阵检查候选少于／等于／超过上限，选1／中间／上限后的真实UID位置及数量收益；基础与升级上限、两堆回收、Power叠层、油膏连续三次选择和Havoc自动打出的手动选择分别观察。`--group cards/upgrades/recovery/recovery-boundaries/powers/repeated`可单独运行一组；失败后处理实际待选状态，再继续未完成组，不能把局部通过记为整份脚本通过。回收边界含居合第一段选0、第二段选1；白鹭垂怜耗尽两堆后没有牌可抽，按原版实际抽到的数量观察，不要求生成新牌。

空候选场景用不生成状态牌的原版Cultists战；史莱姆在敌方回合生成的黏液会使回合开始候选不再为空，不能误判为本Mod错误。雪漫山门前置生成5门扉，正常管线没有空候选案例。费用组合场景以原版Slimes战固定环境，观察首重／油膏／双重／抑制、自动打出及三种实际轻重监听器。伤害联动观察力量／活力／易伤、荆棘与Rage、独立追加段和抽牌；跨回合系族场景观察双字段冰华打击对两组各计一次和跨回合阈值。

伤害联动的`--targets-only`单独检查非打击群攻／随机多段不被体恤民生复制，以及打击首段击杀后不转移追加伤害、抽牌／Rage／支付仍各一次。这些自然卡牌场景不覆盖带打击标签的群攻或随机攻击；当前所查两目标原版打击和Ayaka打击均为单目标，不能用非打击的排除案例代替正向群攻证据。

`interactions`按联动归集新增场景，从仓库根以`python3 -m`运行。`draw_hooks`经实际CardPlay观察定向Draw／弃牌洗回后的Speedster与CorrosiveWave各触发一次，Power派生伤害不被体恤民生放大；另验体恤民生、Duplication、2层平心静气和发簪同时存在时四次伤害回调、四次选择、8回血／抽牌，支付及发簪仍各一次。`attack_targets`以现有原版打击实例为卡源走实际群攻／随机AttackCommand，核对额外伤害分组、敌方扣血与牌堆／能量／出牌历史不变。后者是伤害钩子正向证据，未新增群攻打击牌或修改标签，也不声称发生自然群攻CardPlay。

重建宿主的事件HP8死亡结算已发现与发行IL不同的原版空值短路。此宿主可加`--warning-only`只验收真实警示；该参数明确跳过死亡结算，不能记完整事件通过。原版SunkenStatue复现同样异常，详情见[执行记录](../../docs/history/2026-10-08-object-review/execution.md)。不要为通过测试而给Mod添加宿主修补或吞异常。

## F03预测对照

`host/Prediction/`仅用于隔离宿主，反射调用实际RandomForeseer预测入口，读取其黄色血条片段并与真实CardPlay的DamageReceivedEntry逐目标／逐段比较。保护轻重数值绕过、攻击去重丢段、目标缓存、预测写入真实计数／Power／RNG等风险，不用自写模拟器替代实际结果。

`forecast`接受卡牌entry、repeat、segments和target_index；`prediction_snapshot`读取状态及伤害历史；`prediction_capabilities`记录预测器是否加载、统一预测协议是否可见和绫华适配状态；`foreseer_options`只改隔离宿主内存中的布尔设置，并同步原版预测器的推断缓存策略，不写正式配置。矩阵使用实际发布的 Random Foreseer DLL，Stable 0.111.1 配对 0.13.21，Beta 0.114.0 配对 0.17.1，额外回归原试玩包使用的 0.17.0。

```bash
python3 -m tests.RuntimeReview.scenarios.interactions.prediction \
  --port '<隔离端口>' --evidence '<完整请求响应.jsonl>' \
  --summary '<逐例统计.json>' --group all
```

每例新建原版Cultists战，覆盖35张攻击牌的基础／升级×轻重及组合。脚本将预测偏差保存为调查发现，退出0仅表示测量过程和纯度／确定性／片段断言完成；不能记为F03修复通过。没有进行鼠标拖动或发行像素验收，详细结果及宿主限制见[F03验证记录](../../docs/history/2026-10-09-damage-prediction/validation.md)。

## 本轮旧目标宿主适配边界

0.107.1在私有隔离副本中配对编译Harness，保留实际游戏动作与选择管线：旧版无GameStartupComplete，等待原版NMainMenu节点ready并记录已观察到的启动完成；WinRun在旧版为私有，以原版同名方法调用；药水状态读旧版CanRemovePotions；FromCard／CardPlay读取走配对API垫片。观察工具在LoseBlock与FromCard签名处条件编译。未修改主线Harness仓库或正式安装。旧目标重建游戏程序集与原始引用不同，证据边界见[执行记录](../../docs/history/2026-10-08-object-review/execution.md)。

兼容实现回归在相同命令后加`--strict`，使已显示预测的逐目标／逐段偏差直接失败；`unavailable_reason`单独记录主动撤下，不能计作正确0伤害。旧协议通过实际Orb入口及兼容模块的目标通道测量；旧预测器设置保持原值。玩家自身扣血片段也纳入来源数量观察。额外组合使用`python3 -m tests.RuntimeReview.scenarios.interactions.prediction_edges`，参数同上；此工具验证真实出牌及撤下，没有进行鼠标操作。

## 0.2.0平衡与协作回归

`python3 -m tests.RuntimeReview.scenarios.balance_release --port '<隔离端口>' --evidence '<记录.jsonl>'`要求已准备的CultistsNormal战斗。它通过实际出牌／选牌保护：三卡消耗回能余数和叠层、普通力量保留、逐防御回能、门扉虚无成长与誓约伤害来源、神里3／2阈值、居合两堆回收及一次免费、垂怜实际消耗奖励、凛冬首次易伤与3／4倍率、流转直接入手与正常抽牌钩子区别。

最后调用`cooperative_suite`，向隔离局注入两名额外玩家对象，使用真实AutoPlay、伤害和Power命令检查其他玩家目标限制、邀舞轻重／升级、礼数升级与下回合标记、春风首次轻重、霜刃全挡不占额度及各人独立额度、华宴无上限／多段／整卡消费和奥斯提攻击归属。夹具只推进逻辑回合号，不代表完整多人回合推进；整个工具不提供主机／客户端网络同步证据。运行后退出隔离宿主，不继续正式局或保存此调试局。

这些场景保护实际动作、归属与清理缺陷，不以重新实现一份玩法公式作为期望值。历史场景的生成目的地、神里升级激活和霜雪誓约断言已按0.2.0规则更新；未执行的历史矩阵不据此记为通过。
