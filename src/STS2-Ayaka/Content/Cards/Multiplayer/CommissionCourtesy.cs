using System.Collections.Generic;
using System.Threading.Tasks;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Compat;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.CardSelection;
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
public sealed class CommissionCourtesy : AyakaMultiplayerCardBase
{
    public CommissionCourtesy() : base(1, CardType.Skill, CardRarity.Uncommon, OtherPlayer) { }
    public override bool GainsBlock => true;
    public override ParityEffects NativeParityEffects => ParityEffects.Light | ParityEffects.Heavy;
    public override IEnumerable<CardKeyword> CanonicalKeywords
    {
        get
        {
            var keywords = AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
            keywords.Add(CardKeyword.Exhaust);
            return keywords;
        }
    }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips
    {
        get
        {
            yield return EnergyHoverTip;
            yield return HoverTipFactory.FromPower<DrawCardsNextTurnPower>();
            // 升级只移除自身消耗，轻击的可选消耗仍需解释。
            if (IsUpgraded) { yield return HoverTipFactory.FromKeyword(CardKeyword.Exhaust); }
        }
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        { new BlockVar(8m, ValueProp.Move), new EnergyVar(1), new CardsVar(2) };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var ally = cardPlay.Target!;
        await CreatureCmd.GainBlock(ally, DynamicVars.Block, cardPlay);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            var chosen = await OptionalSelection.FromHand(choiceContext, Owner,
                new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, 1) { Cancelable = true },
                card => card.Type == CardType.Status, this);
            foreach (var card in chosen)
            {
                if (await CardActionResults.Exhaust(choiceContext, card))
                { await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, ally.Player!); }
            }
        });
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy,
            () => PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, ally, DynamicVars.Cards.IntValue, Owner.Creature, this));
    }

    protected override void OnUpgrade() => RemoveKeyword(CardKeyword.Exhaust);
}
