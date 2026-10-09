using System.Linq;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Powers;

/// <summary>剑意凛然授予效果共用单次打出结论；纯预览不登记，实算按CardPlay去重登记。</summary>
[RegisterPower]
public sealed class BladeResolvePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.HeavyHit).Concat(new[] { AyakaFamilyHoverTips.Strike });

    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? card, CardPlay? cardPlay)
    {
        if (dealer == base.Owner && card is not null && card.Owner.Creature == base.Owner
            && AyakaFamilies.IsStrike(card) && props.IsPoweredAttack())
        {
            return base.Amount * ParityPlayDispatch.GrantedFires(this, card, cardPlay,
                ParityDamageQueryPatch.IsPreview);
        }
        return 0m;
    }
}
