using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Mechanics.Draw;

/// <summary>把匹配牌置顶后交给原版抽牌管线；检索本身不生成牌或模拟抽牌事件。</summary>
internal static class DirectedDraw
{
    public static async Task DrawFirst(PlayerChoiceContext context, Player player, Func<CardModel, bool> matches)
    {
        if (CombatManager.Instance.IsOverOrEnding)
        {
            return;
        }
        if (!CanSearch(player))
        {
            // Keep the vanilla blocked-draw notification without modifying either pile.
            await CardPileCmd.Draw(context, 1, player);
            return;
        }
        CardPile draw = PileType.Draw.GetPile(player);
        CardModel? card = draw.Cards.FirstOrDefault(matches);
        if (card is null && PileType.Discard.GetPile(player).Cards.Any(matches))
        {
            await CardPileCmd.Shuffle(context, player);
            card = draw.Cards.FirstOrDefault(matches);
        }
        if (card is null || CombatManager.Instance.IsOverOrEnding)
        {
            return;
        }
        // AfterShuffle may have changed draw permission or filled the hand.
        if (CanSearch(player))
        {
            draw.MoveToTopInternal(card);
            draw.InvokeContentsChanged();
        }
        await CardPileCmd.Draw(context, 1, player);
    }

    private static bool CanSearch(Player player)
        => PileType.Hand.GetPile(player).Cards.Count < CardPile.MaxCardsInHand
            && Hook.ShouldDraw(player.Creature.CombatState!, player, false, out _);
}
