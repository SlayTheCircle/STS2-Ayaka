# 对象迭代托管回归

此探针保护实际风险：重击独占牌在相得益彰与油膏组合下把不存在的轻击当首段；抑制失效；教学关键词冒充效果；关键词缓存导致冰华绚烂升级仍虚无；居合回收减费在未打出时跨回合丢失、或首次打出后没有恢复；Harmony目标或参数变化使生命周期接线失效；异步辅助方法误名为Harmony保留的Cleanup回调，在安装时用默认参数执行并留下孤立失败Task。

加载实际内容程序集和配对游戏DLL，调用共享调度公式、真实CardModel的关键词缓存／升级／克隆、CardEnergyCost的清理入口，并实际安装Harmony补丁、通过同步GC／终结器检查安装阶段没有执行玩法辅助方法。边界限于托管行为和补丁应用；没有执行选择、支付、战斗伤害或游戏存档，也不替代Godot与多人验收。

在Bash加载配置后运行（对两个目标分别设置配对引用与RITSULIB_TARGET）：

```bash
source scripts/dev-env.sh
mod_dotnet build tests/ObjectReview/ObjectReview.csproj -c Release
mod_dotnet tests/ObjectReview/bin/Release/net9.0/AyakaObjectReview.dll \
  "$GAME_REFS_DIR" "$RITSULIB_DIR/compat/$RITSULIB_TARGET" "$RITSULIB_DIR/shared" \
  '<对应游戏运行依赖目录>'
```

两目标顺序构建／运行，避免共用输出被下一次构建覆盖。完整游戏场景与未验收项见[执行记录](../../docs/history/2026-10-08-object-review/execution.md)。
