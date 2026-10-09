using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using AyakaMod.Content.Mechanics;

namespace AyakaRuntimeReview;

internal static class RuntimeSnapshot
{
    public static Dictionary<string, object?> Capture()
    {
        var combat = CombatManager.Instance.DebugOnlyGetState() ?? throw new InvalidOperationException("No combat fixture");
        var player = combat.Players.First();
        return new()
        {
            ["type"] = "ayaka_probe",
            ["energy"] = player.PlayerCombatState!.Energy,
            ["light"] = AyakaParity.LightTriggersThisTurn(player),
            ["heavy"] = AyakaParity.HeavyTriggersThisTurn(player),
            ["next"] = AyakaParity.NextHitKind(player).ToString(),
            ["registered_cards"] = ((IEnumerable<MegaCrit.Sts2.Core.Models.CardModel>)typeof(CombatState)
                .GetField("_allCards", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(combat)!).Count(c => c.Owner == player),
            ["all_cards"] = player.PlayerCombatState.AllCards.Count(),
            ["piles"] = new[] { PileType.Hand, PileType.Draw, PileType.Discard, PileType.Exhaust }.ToDictionary(
                type => type.ToString(), type => type.GetPile(player).Cards.Select(c => new { id = c.Id.Entry,
                    damage = c.DynamicVars.ContainsKey("Damage") ? (decimal?)c.DynamicVars.Damage.BaseValue : null }).ToArray()),
            ["generated_gates"] = CombatManager.Instance.History.Entries.OfType<CardGeneratedEntry>()
                .Count(e => e.Card is AyakaMod.Content.Cards.FrostveilGate && e.Card.Owner == player),
            ["exhausted_gates"] = CombatManager.Instance.History.Entries.OfType<CardExhaustedEntry>()
                .Count(e => e.Card is AyakaMod.Content.Cards.FrostveilGate && e.Card.Owner == player),
            ["drawn"] = CombatManager.Instance.History.Entries.OfType<CardDrawnEntry>().Count(e => e.Card.Owner == player),
            ["ui_piles"] = Nodes(NCombatRoom.Instance!).OfType<NCombatCardPile>().Select(node => new {
                name = node.Name.ToString(), count = typeof(NCombatCardPile).GetField("_currentCount", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(node),
                label = ((MegaCrit.Sts2.addons.mega_text.MegaLabel)typeof(NCombatCardPile).GetField("_countLabel", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(node)!).Text }).ToArray(),
        };
    }

    private static IEnumerable<Node> Nodes(Node root)
    {
        yield return root;
        foreach (Node child in root.GetChildren()) { foreach (Node node in Nodes(child)) { yield return node; } }
    }
}
