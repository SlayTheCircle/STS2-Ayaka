using System.Text.Json;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace AyakaRuntimeReview;

// Observe actual event ownership, lethal metadata and native option-button glow.
internal static class EventFixtures
{
    public static async Task<Dictionary<string, object?>> Handle(string op, JsonElement args)
    {
        if (CombatManager.Instance.IsInProgress) { throw new InvalidOperationException("Leave combat before event fixtures"); }
        var run = RunManager.Instance.DebugOnlyGetState() ?? throw new InvalidOperationException("No run fixture");
        var player = run.Players.Single();
        if (op == "event_setup")
        {
            player.Creature.SetCurrentHpInternal(args.GetProperty("hp").GetInt32());
            if (args.TryGetProperty("no_attacks", out var noAttacks) && noAttacks.GetBoolean())
            {
                foreach (var card in player.Deck.Cards.Where(c => c.Type == CardType.Attack).ToArray())
                {
                    await CardPileCmd.RemoveFromDeck(card, showPreview: false);
                }
            }
        }
        var ev = RunManager.Instance.EventSynchronizer.GetLocalEvent();
        var buttons = NEventRoom.Instance?.Layout?.OptionButtons.ToArray();
        return new Dictionary<string, object?>
        {
            ["type"] = "event_probe", ["player"] = player.NetId,
            ["hp"] = player.Creature.CurrentHp,
            ["deck"] = player.Deck.Cards.Select(c => new { id = c.Id.Entry, type = c.Type.ToString() }).ToArray(),
            ["event"] = ev?.Id.Entry, ["owner"] = ev?.Owner?.NetId, ["finished"] = ev?.IsFinished,
            ["options"] = ev?.CurrentOptions.Select((o, i) => new
            {
                key = o.TextKey, lethal = o.WillKillPlayer?.Invoke(ev.Owner!) ?? false,
                button_matches = buttons != null && i < buttons.Length && ReferenceEquals(buttons[i].Option, o),
                kill_glow_alpha = buttons != null && i < buttons.Length
                    ? (float?)buttons[i].GetNode<Godot.Control>("RedFlash").Modulate.A : null
            }).ToArray()
        };
    }
}
