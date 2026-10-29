using System.Linq;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 旧版弱点防御 Power(重击条件加挡)。2026-10-27 平衡后改用无条件 WeakPointDefenseAuraPower,
/// 本类不再被施加,仅为 0.2.0 战斗中存档恢复保留;其 loc 三键同样保留。
/// </summary>
[RegisterPower]
public sealed class WeakPointDefensePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.HeavyHit).Concat(new IHoverTip[]
        {
            AyakaFamilyHoverTips.Defend,
            HoverTipFactory.Static(StaticHoverTip.Block),
        });

    public override decimal ModifyBlockAdditive(Creature target, decimal block, ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target == base.Owner && cardSource is not null && cardSource.Owner.Creature == base.Owner
            && AyakaFamilies.IsDefend(cardSource))
        {
            return base.Amount * ParityPlayDispatch.GrantedFires(this, cardSource, cardPlay,
                cardPlay is null);
        }
        return 0m;
    }
}
