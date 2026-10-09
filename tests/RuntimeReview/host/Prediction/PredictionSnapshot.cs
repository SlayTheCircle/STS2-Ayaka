using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using AyakaMod.Content.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace AyakaRuntimeReview.Prediction;

internal static class PredictionSnapshot
{
    public static Dictionary<string, object?> Capture()
    {
        var combat = CombatManager.Instance.DebugOnlyGetState()!;
        var player = combat.Players.First();
        var options = new JsonSerializerOptions { IncludeFields = true };
        return new() {
            ["type"] = "ayaka_probe", ["energy"] = player.PlayerCombatState!.Energy,
            ["light"] = AyakaParity.LightTriggersThisTurn(player),
            ["heavy"] = AyakaParity.HeavyTriggersThisTurn(player),
            ["next"] = AyakaParity.NextHitKind(player).ToString(),
            ["history"] = CombatManager.Instance.History.Entries.Count(),
            ["active_plays"] = ((Array)typeof(AyakaParity).Assembly
                .GetType("AyakaMod.Content.Mechanics.Parity.ParityPlayDispatch")!
                .GetMethod("Capture", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!
                .Invoke(null, new object[] { player })!).Length,
            ["damage_history"] = CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
                .Where(e => !e.Receiver.IsPlayer).Select(e => new {
                    target_index = combat.Enemies.ToList().IndexOf(e.Receiver),
                    total = e.Result.TotalDamage, unblocked = e.Result.UnblockedDamage,
                }).ToArray(),
            ["run_rng"] = JsonSerializer.Serialize(player.RunState.Rng.ToSerializable(), options),
            ["player_rng"] = JsonSerializer.Serialize(player.PlayerRng.ToSerializable(), options),
            ["creatures"] = combat.Creatures.Select(c => new {
                id = c.ModelId.Entry, hp = c.CurrentHp, block = c.Block,
                powers = c.Powers.Select(p => new { id = p.Id.Entry, amount = p.Amount }).ToArray(),
                power_fields = c.Powers.ToDictionary(p => p.Id.Entry, p => ScalarFields(p)),
            }).ToArray(),
            ["piles"] = new[] { PileType.Hand, PileType.Draw, PileType.Discard, PileType.Exhaust }.ToDictionary(
                pile => pile.ToString(), pile => pile.GetPile(player).Cards.Select(c => new {
                    instance = RuntimeHelpers.GetHashCode(c), id = c.Id.Entry,
                    cost = c.EnergyCost.GetWithModifiers(CostModifiers.Local),
                    keywords = c.Keywords.Select(k => k.ToString()).Order().ToArray(),
                    values = c.DynamicVars.Values.ToDictionary(v => v.Name, v => v.BaseValue),
                }).ToArray()),
            ["relic_fields"] = player.Relics.ToDictionary(r => r.Id.Entry, r => ScalarFields(r)),
        };
    }

    private static Dictionary<string, object?> ScalarFields(object model)
    {
        var result = new Dictionary<string, object?>();
        for (Type? type = model.GetType(); type is not null && type.Namespace?.StartsWith("AyakaMod") == true; type = type.BaseType)
        {
            foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
            {
                if (field.FieldType == typeof(bool) || field.FieldType == typeof(int))
                { result[type.Name + "." + field.Name] = field.GetValue(model); }
            }
        }
        return result;
    }
}
