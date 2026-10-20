# 现行卡表

<!-- 生成文件:scripts/export-card-table.py 从源码 ctor 与 zhs 本地化生成,勿手改。 -->
<!-- 过时校验:check.sh 调用 --check;再生成:python3 scripts/export-card-table.py -->

共 92 张（含衍生 token）。效果文本为当前运行文本;升级数值以源码与游戏内为准。
稀有度颜色对照：普通=白卡，罕见=蓝卡，稀有=金卡。
原案数值与设计过程见[技术历史](../history/design/README.md)。

## 初始卡（4）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 防御 | 初始 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
轻击时：无额外效果。
[gold]重击[/gold]时：在本回合内获得1点[gold]力量[/gold]。 |
| 打击 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：伤害降低3点，给予1层[gold]易伤[/gold]。
重击时：无额外效果。 |
| 冰华烂漫 | 初始 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
轻击时：无额外效果。
[gold]重击[/gold]时：获得1点[gold]力量[/gold]。 |
| 霜风呼啸 | 初始 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。抽2张牌。 |

## 攻击（31）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 冰华打击 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害，给予1层[gold]易伤[/gold]。如果目标已有[gold]易伤[/gold]，则再造成{ExtraDamage:diff()}点伤害，给予1层[gold]易伤[/gold]。 |
| 冰华素振 | 普通 | 0 | 攻击 | 造成{Damage:diff()}点伤害。
轻击时：无额外效果。
[gold]重击[/gold]时：本回合打出[gold]霜风[/gold]牌时，获得{FrostwindWardPower:diff()}点[gold]格挡[/gold]。 |
| 剑脊钝击 | 普通 | 2 | 攻击 | 造成{Damage:diff()}点伤害，给予{WeakPower:diff()}层[gold]虚弱[/gold]。 |
| 剑势如虹 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。可丢弃至多1张牌。 |
| 锋芒毕露 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。目标每有1层[gold]易伤[/gold]，就再追加{ExtraDamage:diff()}点伤害1次。 |
| 寒冰剑护 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：伤害降低4点，将1张[gold]霜见雪关扉[/gold]加入你的手牌。
重击时：无额外效果。 |
| 寒霜漫卷 | 普通 | 2 | 攻击 | 对所有敌人造成{Damage:diff()}点伤害，给予{VulnerablePower:diff()}层[gold]易伤[/gold]。 |
| 霜风凌冽 | 普通 | 1 | 攻击 | 获得{Block:diff()}点[gold]格挡[/gold]，造成{Damage:diff()}点伤害。本回合内，你打出[gold]霜风[/gold]时，可[gold]消耗[/gold]至多1张手牌。 |
| 有得有失 | 普通 | 1 | 攻击 | [gold]轻击[/gold]时：造成{Damage:diff()}点伤害，给予1层[gold]易伤[/gold]。
[gold]重击[/gold]时：获得{Block:diff()}点[gold]格挡[/gold]，获得1层[gold]虚弱[/gold]。 |
| 居合拔刀 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。从抽牌堆与弃牌堆合计回收至多3张[gold]打击[/gold]到手牌。
轻击时：无额外效果。
[gold]重击[/gold]时：可从两堆额外回收至多1张[gold]防御[/gold]。
成功回收的牌费用为0，直到下次打出。 |
| 挺身而出 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：改为对随机敌人造成伤害，然后你可以[gold]消耗[/gold]至多{Cards:diff()}张手牌。
重击时：无额外效果。 |
| 刀剑乱舞 | 普通 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
轻击时：无额外效果。
[gold]重击[/gold]时：本场战斗中，你的[gold]打击[/gold]额外造成{SwordFlurryPower:diff()}点伤害，然后[gold]消耗[/gold]此卡。 |
| 双旋飞刺 | 普通 | 2 | 攻击 | 造成{Damage:diff()}点伤害2次。 |
| 冰华怒放 | 罕见 | 1 | 攻击 | [gold]轻击[/gold]时：给予目标{WeakPower:diff()}层[gold]虚弱[/gold]与{VulnerablePower:diff()}层[gold]易伤[/gold]。
[gold]重击[/gold]时：造成{Damage:diff()}点伤害{HeavyHits:diff()}次。 |
| 风雪蔽目 | 罕见 | X | 攻击 | 造成{Damage:diff()}点伤害X次。
[gold]轻击[/gold]时：X的值+{LightBonusHits:diff()}，但造成伤害-2。
[gold]重击[/gold]时：造成的伤害+{HeavyDamageBonus:diff()}，但X的值-1。 |
| 谨慎决策 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：接下来抽到的{LightCards:diff()}张牌获得[gold]消耗[/gold]与[gold]虚无[/gold]。
[gold]重击[/gold]时：恢复{Heal:diff()}点生命。 |
| 临危不乱 | 罕见 | 0 | 攻击 | 造成{Damage:diff()}点伤害，抽{Cards:diff()}张牌。
[gold]轻击[/gold]时：将此卡[gold]消耗[/gold]。
[gold]重击[/gold]时：将抽到的牌全部丢弃。 |
| 霜刃相迎 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害。本回合，每位其他玩家首次用攻击牌对该敌人造成未被格挡的伤害后，该玩家获得{FrostbladeWelcomePower:diff()}点[gold]格挡[/gold]。 |
| 斩破枷锁 | 罕见 | 2 | 攻击 | 造成{CalculatedDamage:diff()}点伤害。目标每有1层[gold]易伤[/gold]，此卡的伤害+{ExtraDamage:diff()}。 |
| 剑影缭乱 | 罕见 | 1 | 攻击 | 造成{Damage:diff()}点伤害，抽{Cards:diff()}张牌。
[gold]轻击[/gold]时：额外抽3张牌，本回合内你不能再抽牌。
[gold]重击[/gold]时：额外造成一段{ExtraDamage:diff()}点伤害。 |
| 绞剑迅击 | 罕见 | 3 | 攻击 | 造成{Damage:diff()}点伤害3次。在本回合内失去2点[gold]力量[/gold]。 |
| 技巧打击 | 罕见 | 2 | 攻击 | 造成{Damage:diff()}点伤害。你的[gold]打击[/gold]牌费用减少1。
轻击时：无额外效果。
[gold]重击[/gold]时：本次打出费用减少1（按[gold]重击[/gold]触发次数叠加，最低0），额外造成一段{HeavyBonusDamage:diff()}点伤害，然后[gold]消耗[/gold]此卡。 |
| 全面进攻 | 罕见 | 1 | 攻击 | [gold]轻击[/gold]时：你本回合每打出1张[gold]防御[/gold]，就造成{LightDamagePerDefend:diff()}点伤害1次。
[gold]重击[/gold]时：你本回合每打出1张[gold]打击[/gold]，就造成{HeavyDamagePerStrike:diff()}点伤害1次。 |
| 落雪如灰 | 稀有 | 1 | 攻击 | 你的消耗牌堆中每有1张牌，就对敌人造成{ExtraDamage:diff()}点伤害1次。 |
| 强攻代守 | 稀有 | 2 | 攻击 | 造成{Damage:diff()}点伤害，抽1张牌。
[gold]轻击[/gold]时：造成的伤害下降8点。如果你没有[gold]格挡[/gold]，获得15点[gold]格挡[/gold]，可丢弃至多1张牌。
重击时：无额外效果。 |
| 霜风重临 | 稀有 | 2 | 攻击 | 你的消耗牌堆中每有1张[gold]霜见雪关扉[/gold]，就对所有敌人造成{ExtraDamage:diff()}点伤害1次。 |
| 寒天雪地 | 稀有 | X | 攻击 | 对所有敌人造成{Damage:diff()}点伤害X次。
轻击时：无额外效果。
[gold]重击[/gold]时：攻击次数+2。 |
| 背水一战 | 稀有 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：失去9点生命，然后[gold]消耗[/gold]此卡。
[gold]重击[/gold]时：此牌造成的伤害减半。 |
| 斩破长空 | 稀有 | 2 | 攻击 | 造成{Damage:diff()}点伤害，获得{Block:diff()}点[gold]格挡[/gold]。回合结束时，如果此牌在你的消耗牌堆，则将1张[gold]霜见雪关扉[/gold]置入你的弃牌堆，然后将此牌返回你的手牌。 |
| 雪影乱岚 | 稀有 | 2 | 攻击 | 造成{CalculatedDamage:diff()}点伤害。你手牌中每有1张[gold]霜见雪关扉[/gold]，此伤害就上升{ExtraDamage:diff()}点。 |
| 出其不意 | 稀有 | 1 | 攻击 | 造成{Damage:diff()}点伤害。
[gold]轻击[/gold]时：你本回合每触发过一次[gold]轻击[/gold]与[gold]重击[/gold]效果，此伤害就下降6点（不低于0）。
[gold]重击[/gold]时：额外消耗1点能量。 |

## 技能（32）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 寒意蚀骨 | 普通 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：失去{LightBlockLoss:diff()}点[gold]格挡[/gold]，对所有敌人造成{Damage:diff()}点伤害。
重击时：无额外效果。 |
| 日日精进 | 普通 | 1 | 技能 | 本回合内，你每打出1张[gold]打击[/gold]，就获得{DailyDiligencePower:diff()}点[gold]力量[/gold]。 |
| 霜风轻舞 | 普通 | 0 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：本回合内所有[gold]冰华[/gold]牌的伤害提升{BinghuaEmpowerPower:diff()}点。
重击时：无额外效果。 |
| 闲暇时光 | 普通 | 1 | 技能 | 恢复{Heal:diff()}点生命。结束你的回合。 |
| 灵巧回避 | 普通 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：你打出下一张牌后，恢复{Heal:diff()}点生命。如果那张牌触发了[gold]重击[/gold]效果，再恢复3点。
重击时：无额外效果。 |
| 奉行手段 | 普通 | 1 | 技能 | 给予{VulnerablePower:diff()}层[gold]易伤[/gold]。
[gold]轻击[/gold]时：给予的[gold]易伤[/gold]减少1层，额外给予{WeakPower:diff()}层[gold]虚弱[/gold]。
重击时：无额外效果。 |
| 孤注一掷 | 罕见 | 0 | 技能 | 抽{Cards:diff()}张牌，恢复3点能量。
[gold]轻击[/gold]时：本回合内，你所有卡的费用上升1点。
[gold]重击[/gold]时：可丢弃至多5张牌，然后将此卡[gold]消耗[/gold]。 |
| 冰封舞步 | 罕见 | 1 | 技能 | 丢弃你手牌中所有的非状态牌，然后抽等量的牌。 |
| 冰华霰步 | 罕见 | 1 | 技能 | 抽{Cards:diff()}张牌，丢弃其中所有费用不为1的卡牌。
[gold]轻击[/gold]时：此卡少抽2张牌，但打出后，恢复1点能量。
重击时：无额外效果。 |
| 冰华护体 | 罕见 | 1 | 技能 | 将1张[gold]冰华素振[/gold]置入你的抽牌堆。本回合你打出[gold]冰华[/gold]时，获得{BinghuaGuardPower:diff()}点[gold]力量[/gold]。 |
| 奉行礼数 | 罕见 | 1 | 技能 | 另一名玩家获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：可[gold]消耗[/gold]自己手中至多1张状态牌；成功后该玩家获得{Energy:diff()}点能量。
[gold]重击[/gold]时：该玩家下回合额外抽{Cards:diff()}张牌。 |
| 气定神闲 | 罕见 | 0 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]，抽{Cards:diff()}张牌。
轻击时：无额外效果。
[gold]重击[/gold]时：额外抽{HeavyBonusDraw:diff()}张牌，然后可丢弃至多1张牌。 |
| 殚精竭虑 | 罕见 | 0 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：给予你1层[gold]易伤[/gold]，结束你的回合。
[gold]重击[/gold]时：你下个回合不能获得[gold]格挡[/gold]。 |
| 落樱飞雪 | 罕见 | 1 | 技能 | [gold]消耗[/gold]你手牌中所有的状态牌。每[gold]消耗[/gold]2张，恢复1点能量，抽1张牌。 |
| 破绽分析 | 罕见 | 1 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]，给予{VulnerablePower:diff()}层[gold]易伤[/gold]。目标每有1层[gold]易伤[/gold]，你获得{StrengthPower:diff()}点[gold]力量[/gold]。 |
| 寒芒出鞘 | 罕见 | 0 | 技能 | [gold]轻击[/gold]时：恢复{Energy:diff()}点能量。
[gold]重击[/gold]时：抽{Cards:diff()}张牌。 |
| 霜风满川 | 罕见 | 1 | 技能 | 抽{Cards:diff()}张牌。
轻击时：无额外效果。
[gold]重击[/gold]时：额外抽1张，然后将1张[gold]霜见雪关扉[/gold]置入你的抽牌堆。 |
| 白鹭之舞 | 罕见 | 0 | 技能 | 抽{Cards:diff()}张牌。本回合内，[gold]轻击[/gold]与[gold]重击[/gold]效果都不会被触发。 |
| 白鹭邀舞 | 罕见 | 1 | 技能 | 另一名玩家抽{Cards:diff()}张牌。
[gold]轻击[/gold]时：该玩家获得{Block:diff()}点[gold]格挡[/gold]。
[gold]重击[/gold]时：该玩家获得{VigorPower:diff()}点[gold]活力[/gold]。 |
| 风雪归途 | 罕见 | 0 | 技能 | 将你抽牌堆与弃牌堆的各一张[gold]霜见雪关扉[/gold]加入你的手牌。 |
| 相得益彰 | 罕见 | 1 | 技能 | 下一张具有[gold]轻击[/gold]或[gold]重击[/gold]效果的牌（含授予效果），无论第几张，都会触发其[gold]轻击[/gold]效果与[gold]重击[/gold]效果（先轻后重，完整结算各自代价）。无对应效果的牌不消耗此效果；抑制期间下一张打出仍会消耗此效果。 |
| 淬炼刀锋 | 罕见 | 1 | 技能 | 获得{StrengthPower:diff()}点[gold]力量[/gold]。
[gold]轻击[/gold]时：失去1点[gold]敏捷[/gold]。
[gold]重击[/gold]时：失去1点[gold]力量[/gold]。 |
| 冒险决策 | 罕见 | 0 | 技能 | 获得{Block:diff()}点[gold]格挡[/gold]。
[gold]轻击[/gold]时：丢弃你所有的手牌。
[gold]重击[/gold]时：给予你3层[gold]易伤[/gold]。 |
| 神樱骤雪 | 罕见 | 2 | 技能 | 将{Cards:diff()}张[gold]霜见雪关扉[/gold]加入你的手牌。 |
| 以静制动 | 罕见 | 1 | 技能 | 在本回合结束时，[gold]保留[/gold]你的手牌。下个回合开始时，获得1点能量。 |
| 连击之势 | 稀有 | 1 | 技能 | 本回合内，你每触发一次[gold]轻击[/gold]效果，便在本回合内获得1点[gold]力量[/gold]。 |
| 白鹭垂怜 | 稀有 | 1 | 技能 | 从你的抽牌堆与弃牌堆各选择至多{Cards:diff()}张牌[gold]消耗[/gold]。每总计[gold]消耗[/gold]2张，就抽1张牌并获得{Block:diff()}点[gold]格挡[/gold]。 |
| 屏息凝神 | 稀有 | 1 | 技能 | 本回合内，你每打出1张[gold]防御[/gold]牌，就获得1点能量，获得1点[gold]敏捷[/gold]。 |
| 心沉如水 | 稀有 | 1 | 技能 | 抽{Cards:diff()}张牌。 |
| 华宴共赏 | 稀有 | 2 | 技能 | 另一名玩家获得{Block:diff()}点[gold]格挡[/gold]。自己手中每有1张[gold]霜见雪关扉[/gold]，该玩家下一张攻击牌的伤害就增加{SharedFeastPower:diff()}点。 |
| 雪漫山门 | 稀有 | 4 | 技能 | 将5张[gold]霜见雪关扉[/gold]加入你的抽牌堆。那之后，[gold]消耗[/gold]最多5张牌，抽等量的牌。 |
| 权衡利弊 | 稀有 | 1 | 技能 | [gold]轻击[/gold]时：恢复2点能量。
[gold]重击[/gold]时：抽2张牌。 |

## 能力（22）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 招架防御 | 普通 | 2 | 能力 | 获得{Block:diff()}点[gold]格挡[/gold]。你的[gold]防御[/gold]牌额外获得{ParryDefensePower:diff()}点[gold]格挡[/gold]。 |
| 冰华绚烂 | 罕见 | 2 | 能力 | 你打出[gold]打击[/gold]时，从抽牌堆抽1张[gold]防御[/gold]。你打出[gold]防御[/gold]时，从抽牌堆抽1张[gold]打击[/gold]。抽牌堆无目标且弃牌堆有目标时，洗回弃牌堆继续检索。 |
| 刀光剑影 | 罕见 | 2 | 能力 | 你每回合第一次触发的[gold]重击[/gold]效果会额外触发一次。 |
| 平心静气 | 罕见 | 2 | 能力 | 每当你的[gold]打击[/gold]卡造成未被格挡的伤害，恢复1点生命值，抽1张牌，可丢弃至多1张牌。 |
| 凌冬不凋 | 罕见 | 2 | 能力 | 回合结束时，你的手牌中每有1张状态牌，就获得{EvergreenFrostPower:diff()}点[gold]格挡[/gold]。 |
| 霜风雪舞 | 罕见 | 1 | 能力 | 将{Cards:diff()}张[gold]霜风轻舞[/gold]置入你的手牌。当你打出[gold]霜风[/gold]牌时，抽1张牌。 |
| 冰封千里 | 罕见 | 1 | 能力 | 回合开始时，可[gold]消耗[/gold]至多1张手牌，然后将1张[gold]霜见雪关扉[/gold]加入你的手牌。 |
| 覆雪成冰 | 罕见 | 2 | 能力 | 将{Cards:diff()}张[gold]霜见雪关扉[/gold]置于你的抽牌堆。回合结束时，若你的手中至少有3张[gold]霜见雪关扉[/gold]，对所有敌人造成{SnowcrestIcePower:diff()}点伤害。 |
| 冰消雪融 | 罕见 | 1 | 能力 | 每[gold]消耗[/gold]3张牌，获得{ThawingSnowPower:diff()}点能量。 |
| 弱点防御 | 罕见 | 2 | 能力 | 你的[gold]防御[/gold]获得效果：
[gold]重击[/gold]时：额外获得{WeakPointDefensePower:diff()}点[gold]格挡[/gold]。 |
| 剑走偏锋 | 稀有 | 1 | 能力 | 每当你触发[gold]重击[/gold]效果，给予全体敌人1层[gold]易伤[/gold]。 |
| 剑意凛然 | 稀有 | 2 | 能力 | 你的[gold]打击[/gold]获得效果：
[gold]重击[/gold]时：伤害+{BladeResolvePower:diff()}。 |
| 绵密舞步 | 稀有 | 2 | 能力 | 你每在你的回合内抽到1张牌，就对所有敌人造成{DenseFootworkPower:diff()}点伤害。 |
| 责任所在 | 稀有 | 1 | 能力 | 回合开始时，额外抽{DutyBoundPower:diff()}张牌，然后[gold]消耗[/gold]至多2张手牌。 |
| 流转不息 | 稀有 | 2 | 能力 | 回合开始、正常抽牌前，将抽牌堆中的1张[gold]打击[/gold]与1张[gold]防御[/gold]加入手牌。每回合打出的第一张[gold]打击[/gold]与第一张[gold]防御[/gold]费用均为0。 |
| 体恤民生 | 稀有 | 2 | 能力 | 你的[gold]打击[/gold]获得[gold]虚无[/gold]，其每段伤害额外结算一次，其他效果按原次数结算。将{Cards:diff()}张[gold]打击[/gold]置入你的弃牌堆。 |
| 霜雪誓约 | 稀有 | 2 | 能力 | 每当你生成或[gold]消耗[/gold]状态牌，对随机敌人造成{FrostvowPower:diff()}点伤害。 |
| 霜风锐势 | 稀有 | 2 | 能力 | [gold]霜见雪关扉[/gold]造成的伤害+{FrostwindEdgePower:diff()}。 |
| 神里剑道 | 稀有 | 2 | 能力 | 本场战斗中，你每合计打出{Threshold}张[gold]打击[/gold]或[gold]防御[/gold]，抽1张牌。每合计打出{Threshold}张[gold]冰华[/gold]或[gold]霜风[/gold]，恢复1点能量。计入生效前的进度，不补发已过去的奖励。 |
| 以轻驭重 | 稀有 | 2 | 能力 | 每回合你第一次触发[gold]轻击[/gold]效果后，恢复1点能量。 |
| 扇底春风 | 稀有 | 2 | 能力 | 每回合首次触发[gold]轻击[/gold]效果后，全体玩家各获得4点[gold]格挡[/gold]；首次触发[gold]重击[/gold]效果后，全体玩家各抽1张牌。 |
| 凛冬刺骨 | 稀有 | 2 | 能力 | 敌方回合开始时，对每个已有[gold]易伤[/gold]的敌人造成其层数{WinterBitePower:diff()}倍的伤害；没有[gold]易伤[/gold]的敌人获得1层[gold]易伤[/gold]。 |

## 先古强化（2）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 冰华绽 | 先古 | 1 | 攻击 | 造成{Damage:diff()}点伤害2次。
轻击时：无额外效果。
[gold]重击[/gold]时：获得{StrengthPower:diff()}点[gold]力量[/gold]，抽{Cards:diff()}张牌。 |
| 霜风灭 | 先古 | 3 | 攻击 | 对所有敌人造成{Damage:diff()}点伤害{Hits:diff()}次。[gold]击晕[/gold]所有敌人。 |

## 衍生（1）

| 卡牌 | 稀有度 | 费用 | 类型 | 效果 |
|---|---|---|---|---|
| 霜见雪关扉 | 生成 | -1 | 状态 | 当你宣布回合结束时，此牌如果在手牌中，对所有敌人造成{Damage:diff()}点伤害。
此卡被[gold]消耗[/gold]时，将1张伤害提升1点的复制品加入你的弃牌堆。 |
