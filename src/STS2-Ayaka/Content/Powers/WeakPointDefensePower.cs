using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 弱点防御(能力卡[弱点防御]施加):你的[防御]获得效果:重击:额外获得 N 点格挡。
/// 格挡加成按卡源系族+本次打出重击判定;ModifyBlockAdditive 两版本签名一致,无需垫片。
/// </summary>
[RegisterPower]
public sealed class WeakPointDefensePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
        => target == base.Owner && cardSource is not null && AyakaFamilies.IsDefend(cardSource)
            && cardPlay is not null && AyakaParity.KindOf(cardPlay) == AyakaParity.HitKind.Heavy
            ? base.Amount
            : 0m;
}
