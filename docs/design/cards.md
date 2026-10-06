# 现行卡表

<!-- 生成文件:scripts/export-card-table.py 从源码 ctor 与 zhs 本地化生成,勿手改。 -->
<!-- 过时校验:check.sh 调用 --check;再生成:python3 scripts/export-card-table.py -->

共 16 张（含衍生 token）。效果文本为当前运行文本;升级数值以源码与游戏内为准。
稀有度颜色对照：普通=白卡，罕见=蓝卡，稀有=金卡。
原案数值与设计过程见[技术历史](../history/design/README.md)。

## 初始卡（4）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 防御 | 初始 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
重击：在本回合内获得1点[gold]力量[/gold]。 |
| 打击 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
轻击：伤害降低3点，给予1层[gold]易伤[/gold]。 |
| 冰华烂漫 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
重击：获得1点[gold]力量[/gold]。 |
| 霜风呼啸 | 初始 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。抽2张牌。 |

## 攻击（7）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 冰华打击 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害，给予1层[gold]易伤[/gold]。如果目标已有[gold]易伤[/gold]，则再造成{ExtraDamage:diff()}点伤害，给予1层[gold]易伤[/gold]。 |
| 剑脊钝击 | 普通 | 2 | 攻击 | 造成{Damage:diff()}点伤害，给予{WeakPower:diff()}层[gold]虚弱[/gold]。 |
| 剑势如虹 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。丢弃1张牌。 |
| 锋芒毕露 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。目标每有1层[gold]易伤[/gold]，就再追加{ExtraDamage:diff()}点伤害1次。 |
| 寒霜漫卷 | 普通 | 2 | 攻击 | 对所有敌人造成{Damage:diff()}点伤害，给予{VulnerablePower:diff()}层[gold]易伤[/gold]。 |
| 有得有失 | 普通 | 1 | 攻击 | 轻击：造成{Damage:diff()}点伤害，给予1层[gold]易伤[/gold]。
重击：获得{Block:diff()}点[gold]格挡[/gold]，获得1层[gold]虚弱[/gold]。 |
| 双旋飞刺 | 普通 | 2 | 攻击 | 造成{Damage:diff()}点伤害2次。 |

## 技能（5）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 寒意蚀骨 | 普通 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
轻击：失去{LightBlockLoss:diff()}点格挡，对所有敌人造成{Damage:diff()}点伤害。 |
| 奉行手段 | 普通 | 1 | 技能 | 给予{VulnerablePower:diff()}层[gold]易伤[/gold]。
轻击：给予的易伤减少1层，额外给予{WeakPower:diff()}层[gold]虚弱[/gold]。 |
| 淬炼刀锋 | 罕见 | 1 | 技能 | 获得{StrengthPower:diff()}点[gold]力量[/gold]。
轻击：失去1点[gold]敏捷[/gold]。重击：失去1点[gold]力量[/gold]。 |
| 权衡利弊 | 罕见 | 0 | 技能 | 轻击：恢复2点能量。
重击：抽2张牌。 |
| 心沉如水 | 稀有 | 1 | 技能 | 抽{Cards:diff()}张牌。消耗。 |
