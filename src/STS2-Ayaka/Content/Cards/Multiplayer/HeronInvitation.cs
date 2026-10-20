using System.Collections.Generic;
using System.Threading.Tasks;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Cards;

[RegisterCard(typeof(AyakaCardPool))]
public sealed class HeronInvitation : AyakaMultiplayerCardBase
{
    public HeronInvitation() : base(1, CardType.Skill, CardRarity.Uncommon, OtherPlayer) { }
    public override bool GainsBlock => true;
    public override ParityEffects NativeParityEffects => ParityEffects.Light | ParityEffects.Heavy;
    public override IEnumerable<CardKeyword> CanonicalKeywords => AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<VigorPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        { new CardsVar(2), new BlockVar(5m, ValueProp.Move), new PowerVar<VigorPower>(3m) };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var ally = cardPlay.Target!;
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, ally.Player!);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light,
            () => CreatureCmd.GainBlock(ally, DynamicVars.Block, cardPlay));
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy,
            () => PowerCmd.Apply<VigorPower>(choiceContext, ally, DynamicVars["VigorPower"].BaseValue, Owner.Creature, this));
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["VigorPower"].UpgradeValueBy(1m);
    }
}
