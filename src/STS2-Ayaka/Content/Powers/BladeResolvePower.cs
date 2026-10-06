using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 剑意凛然(能力卡[剑意凛然]施加):你的[打击]获得效果:重击:伤害 +N。
/// 伤害加成按卡源系族+本次打出重击判定(ModifyDamageAdditive 走基线双目标垫片;
/// 0.107.1 无 cardPlay,重击判据退化为 null → 不加成,记为已知降级)。
/// </summary>
[RegisterPower]
public sealed class BladeResolvePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
        => dealer == base.Owner && card is not null && card.Owner.Creature == base.Owner
            && AyakaFamilies.IsStrike(card)
            && cardPlay is not null && AyakaParity.KindOf(cardPlay) == AyakaParity.HitKind.Heavy
            ? base.Amount
            : 0m;
}
