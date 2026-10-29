using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜风锐势(稀有能力,1 费):[霜见雪关扉]造成的伤害 +4。升级 +6。系族:[霜风](K5)。
/// 2026-10-27 平衡:费用 2→1,伤害 +6/+8→+4/+6;2026-10-29 维护者签核按此数值发布。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostwindEdge : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<FrostwindEdgePower>(4m),
    };

    public FrostwindEdge()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<FrostwindEdgePower>(choiceContext, base.Owner.Creature, base.DynamicVars["FrostwindEdgePower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["FrostwindEdgePower"].UpgradeValueBy(2m);
    }
}
