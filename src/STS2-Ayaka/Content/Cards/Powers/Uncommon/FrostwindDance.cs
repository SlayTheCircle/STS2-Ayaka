using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜风雪舞(罕有能力):将 2 张[霜风轻舞]置入你的手牌。当你打出[霜风]牌时,抽 1 张牌。
/// 升级置入 3 张。系族:[霜风](K5)。生成的霜风轻舞为战斗克隆(经 AddGeneratedCardToCombat)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostwindDance : AyakaCardBase
{
    private const int GracesBase = 2;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostwindGrace>(),
        AyakaFamilyHoverTips.Frostwind,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(GracesBase),
        new PowerVar<FrostwindDancePower>(1m),
    };

    public FrostwindDance()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.AddToCombatAndPreview<FrostwindGrace>(base.Owner.Creature, PileType.Hand, base.DynamicVars.Cards.IntValue, base.Owner);
        await PowerCmd.Apply<FrostwindDancePower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
