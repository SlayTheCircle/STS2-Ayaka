using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 霜风锐势(能力卡[霜风锐势]施加):[霜见雪关扉]造成的伤害 +N。
/// 伤害修正走 ModifyDamageAdditive(基线已吸收双目标签名),按卡源为 FrostveilGate 判定。
/// </summary>
[RegisterPower]
public sealed class FrostwindEdgePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
        => card is Cards.FrostveilGate ? base.Amount : 0m;
}
