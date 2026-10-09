using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 气定神闲(罕见技能):获得 3 点格挡,抽 2 张牌。重击:额外抽 1 张牌,然后可丢弃至多1张牌。
/// 升级重击额外抽 2 张。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ComposedBreathing : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private const int CardsToDiscard = 1;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(3m, ValueProp.Move),
        new CardsVar(2),
        new IntVar("HeavyBonusDraw", 1m),
    };

    public ComposedBreathing()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            await CardPileCmd.Draw(choiceContext, base.DynamicVars["HeavyBonusDraw"].IntValue, base.Owner);
            await CardCmd.Discard(choiceContext, await OptionalSelection.FromHandForDiscard(
                choiceContext, base.Owner, new CardSelectorPrefs(OptionalSelection.DiscardPrompt, 0, CardsToDiscard) { Cancelable = true }, null, this));
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["HeavyBonusDraw"].UpgradeValueBy(1m);
    }
}
