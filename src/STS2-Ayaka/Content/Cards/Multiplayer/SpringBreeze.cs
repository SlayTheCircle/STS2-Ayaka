using System.Collections.Generic;
using System.Threading.Tasks;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;
using AyakaMod.Content.Keywords;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Cards;

[RegisterCard(typeof(AyakaCardPool))]
public sealed class SpringBreeze : AyakaMultiplayerCardBase
{
    public SpringBreeze() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    public override IEnumerable<CardKeyword> CanonicalKeywords => AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[]
        { HoverTipFactory.FromPower<SpringBreezePower>(), HoverTipFactory.Static(StaticHoverTip.Block) };
    protected override IEnumerable<DynamicVar> CanonicalVars => new[] { new PowerVar<SpringBreezePower>(1m) };
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        => await PowerCmd.Apply<SpringBreezePower>(choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
