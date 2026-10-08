using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Powers;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 白鹭发簪(初始遗物,裁定 E3):每回合你第一次获得格挡时,在本回合内获得 1 点力量;
/// 每回合你的攻击牌第一次命中敌人时,在本回合内获得 1 点敏捷。
/// 共用逻辑与已知边界见 HeronTrinketBase;进阶版白鹭折扇为 +3/+3,经先古事件
/// 「欧洛巴斯之触」原位精炼获得([RegisterTouchOfOrobasRefinement],Dehya 炽热臂铠同款通道)。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
[RegisterTouchOfOrobasRefinement(typeof(HeronFan))]
public sealed class HeronHairpin : HeronTrinketBase
{
    protected override int TempStrengthPerFirstBlock => 1;

    protected override int TempDexterityPerFirstAttackHit => 1;

    protected override Task ApplyStrengthPower(Creature creature)
        => PowerCmd.Apply<HeronHairpinStrengthPower>(new ThrowingPlayerChoiceContext(), new[] { creature }, TempStrengthPerFirstBlock, creature, null);

    protected override Task ApplyDexterityPower(PlayerChoiceContext choiceContext, Creature creature)
        => PowerCmd.Apply<HeronHairpinDexterityPower>(choiceContext, new[] { creature }, TempDexterityPerFirstAttackHit, creature, null);

    public override RelicRarity Rarity => RelicRarity.Starter;
}
