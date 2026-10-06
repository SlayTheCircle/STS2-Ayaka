using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜风锐势(罕有能力):[霜见雪关扉]造成的伤害 +2。升级 +4。系族:[霜风](K5)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostwindEdge : AyakaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<FrostwindEdgePower>(2m),
    };

    public FrostwindEdge()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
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
