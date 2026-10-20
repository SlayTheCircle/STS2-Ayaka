using AyakaMod.Content.CardPools;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Powers;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace AyakaRuntimeReview.Balance;

internal static class BalanceFixtures
{
    public static Dictionary<string, object?> Capture(CombatState combat)
    {
        var player = combat.Players.First();
        var pool = ModelDb.CardPool<AyakaCardPool>();
        return new()
        {
            ["type"] = "ayaka_balance",
            ["remainder"] = player.Creature.GetPower<ThawingSnowPower>()?.ExhaustedRemainder,
            ["threshold"] = player.Creature.GetPower<KamisatoSwordArtPower>()?.TriggerThreshold,
            ["active"] = pool.AllCards.Select(c => c.Id.Entry).ToArray(),
            ["singleplayer"] = pool.GetUnlockedCards(player.UnlockState, CardMultiplayerConstraint.SingleplayerOnly).Select(c => c.Id.Entry).ToArray(),
            ["retired"] = new CardModel[] { ModelDb.Card<TestTheEdge>(), ModelDb.Card<HeronWish>() }
                .Select(c => new { id = ModelDb.GetById<CardModel>(c.Id).Id.Entry,
                    generated = c.CanBeGeneratedInCombat, pool = c.Pool.Id.Entry }).ToArray(),
        };
    }
}
