using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Mechanics.Selection;

/// <summary>卡牌及其Power的可选数量提示与空候选跳过；实际交互仍由原版选择命令负责。</summary>
internal static class OptionalSelection
{
    public static LocString DiscardPrompt => new("card_selection", "STS2_AYAKA_OPTIONAL_DISCARD");
    public static LocString ExhaustPrompt => new("card_selection", "STS2_AYAKA_OPTIONAL_EXHAUST");
    public static LocString RecoverPrompt => new("card_selection", "STS2_AYAKA_OPTIONAL_RECOVER");
    public static LocString TransformPrompt => new("card_selection", "STS2_AYAKA_OPTIONAL_TRANSFORM");

    public static Task<IEnumerable<CardModel>> FromHand(PlayerChoiceContext context, Player player,
        CardSelectorPrefs prefs, Func<CardModel, bool>? filter, AbstractModel source)
        => HasHandCandidates(player, prefs, filter)
            ? CardSelectCmd.FromHand(context, player, prefs, filter, source) : Empty();

    public static Task<IEnumerable<CardModel>> FromHandForDiscard(PlayerChoiceContext context, Player player,
        CardSelectorPrefs prefs, Func<CardModel, bool>? filter, AbstractModel source)
        => HasHandCandidates(player, prefs, filter)
            ? CardSelectCmd.FromHandForDiscard(context, player, prefs, filter, source) : Empty();

    public static Task<IEnumerable<CardModel>> FromSimpleGrid(PlayerChoiceContext context,
        IReadOnlyList<CardModel> cards, Player player, CardSelectorPrefs prefs)
        => prefs.MaxSelect > 0 && cards.Count > 0
            ? CardSelectCmd.FromSimpleGrid(context, cards, player, prefs) : Empty();

    private static bool HasHandCandidates(Player player, CardSelectorPrefs prefs, Func<CardModel, bool>? filter)
        => prefs.MaxSelect > 0 && PileType.Hand.GetPile(player).Cards.Any(c => filter is null || filter(c));

    private static Task<IEnumerable<CardModel>> Empty()
        => Task.FromResult<IEnumerable<CardModel>>(Array.Empty<CardModel>());
}
