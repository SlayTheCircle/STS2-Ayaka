using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;

namespace AyakaMod.Content.Mechanics.Parity;

internal static class ParityHistory
{
    public static AyakaParity.HitKind Next(Player player)
        => Kind(Count(player, null) + 1);

    public static AyakaParity.HitKind Of(CardPlay play)
        => Kind(Count(PlayerOf(play), play));

    public static Player PlayerOf(CardPlay play)
        => CombatManager.Instance.History.CardPlaysStarted
            .FirstOrDefault(entry => ReferenceEquals(entry.CardPlay, play))?.Actor.Player ?? play.GetPlayer();

    private static AyakaParity.HitKind Kind(int ordinal)
        => (ordinal & 1) == 1 ? AyakaParity.HitKind.Light : AyakaParity.HitKind.Heavy;

    private static int Count(Player player, CardPlay? through)
    {
        int count = 0;
        foreach (CardPlayStartedEntry entry in CombatManager.Instance.History.CardPlaysStarted)
        {
            if (entry.Actor.Player == player && entry.HappenedThisTurn(player.Creature.CombatState))
            {
                count++;
            }
            // Nested plays must not change an outer play's ordinal.
            if (ReferenceEquals(entry.CardPlay, through))
            {
                break;
            }
        }
        return count;
    }
}
