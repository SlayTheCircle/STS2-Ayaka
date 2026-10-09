using System.Collections;
using System.Reflection;
using System.Text.Json;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Combat.HealthBars;

namespace AyakaRuntimeReview.Prediction;

// Test-only calls into the installed predictor; no production dependency or replacement algorithm.
internal static class PredictionFixtures
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

    public static Dictionary<string, object?> Handle(string op, JsonElement args)
    {
        if (op == "prediction_snapshot") { return PredictionSnapshot.Capture(); }
        if (op == "prediction_capabilities") { return PredictorRuntime.Capabilities(); }
        Type Find(string name) => PredictorRuntime.Find(name);
        if (op == "foreseer_options")
        {
            if (!PredictorRuntime.Capabilities()["unified_api"]!.Equals(true))
            { return new() { ["type"] = "ayaka_probe", ["settings"] = "legacy settings unchanged" }; }
            object settings = Find("Data.ModData").GetProperty("Settings", Static)!.GetValue(null)!;
            foreach (var argument in args.EnumerateObject().Where(a => a.Name != "op"))
            {
                var property = settings.GetType().GetProperty(argument.Name);
                if (property is null && !PredictorRuntime.Capabilities()["unified_api"]!.Equals(true)) { continue; }
                if (property is null) { throw new ArgumentException(argument.Name); }
                if (property.PropertyType != typeof(bool)) { throw new ArgumentException("Only boolean options supported"); }
                property.SetValue(settings, argument.Value.GetBoolean());
            }
            if (PredictorRuntime.Capabilities()["unified_api"]!.Equals(true))
            {
            Find("InCombat.CombatCardPredictionSettingsController").GetMethod("SyncInferenceSetting", Static)!.Invoke(null, null);
            Find("InCombat.Mirrors.Cards.OnPlay.CardOnPlayMirrors").GetMethod("InvalidateLookupCache", Static)!.Invoke(null, null);
            }
            return new() { ["type"] = "ayaka_probe", ["settings"] = settings };
        }
        var combat = CombatManager.Instance.DebugOnlyGetState()!;
        var player = combat.Players.First();
        var card = PileType.Hand.GetPile(player).Cards.Single(c => c.Id.Entry == args.GetProperty("entry").GetString());
        int targetIndex = args.TryGetProperty("target_index", out var index) ? index.GetInt32() : 0;
        var target = targetIndex < 0 || card.TargetType != TargetType.AnyEnemy
            ? null : combat.HittableEnemies.ElementAt(targetIndex);
        var previewMode = card.TargetType is TargetType.AllEnemies or TargetType.RandomEnemy
            ? CardPreviewMode.MultiCreatureTargeting : CardPreviewMode.Normal;
        card.UpdateDynamicVarPreview(previewMode, target, card.DynamicVars);
        string description = card.GetDescriptionForPile(PileType.Hand, target);
        var before = PredictionSnapshot.Capture();
        int repeat = args.TryGetProperty("repeat", out var count) ? count.GetInt32() : 1;
        object? projection = null, damage = null, risk = null;
        string profile = "";
        var repeatedResults = new List<string>();
        for (int i = 0; i < repeat; i++)
        {
            (projection, damage, risk, profile) = PredictorRuntime.Predict(card, target);
            repeatedResults.Add(DamageSignature(damage));
        }
        var targets = damage is null ? Array.Empty<object>() : ((IEnumerable)Get(damage, "Targets")).Cast<object>().ToArray();
        var predicted = targets.Select(t => new {
            target = ((MegaCrit.Sts2.Core.Entities.Creatures.Creature)Get(t, "Target")).ModelId.Entry,
            target_index = combat.HittableEnemies.ToList().IndexOf((MegaCrit.Sts2.Core.Entities.Creatures.Creature)Get(t, "Target")),
            unblocked = Get(t, "TotalUnblockedDamage"),
            lines = ((IEnumerable)Get(t, "DamageLines")).Cast<object>().Select(line => new {
                total = Get(line, "Damage"), unblocked = Get(line, "UnblockedDamage") }).ToArray(),
        }).ToArray();
        // Read the actual forecast provider; the separate floating damage indicator is not required.
        var display = Find("InCombat.DamagePredictionHealthBarForecast");
        object[] segments = Array.Empty<object>();
        if (args.TryGetProperty("segments", out var showSegments) && showSegments.GetBoolean())
        {
            try
            {
                if (damage is not null) { display.GetMethod("Set", Static)!.Invoke(null, new[] { damage }); }
                segments = combat.HittableEnemies.Prepend(player.Creature).Select(enemy => (object)new {
                    target = enemy.ModelId.Entry,
                    segments = ((IEnumerable)typeof(HealthBarForecastRegistry)
                        .GetMethod("GetSegments", Static)!.Invoke(null, new object[] { enemy })!)
                        .Cast<object>().Select(registered => (HealthBarForecastSegment)Get(registered, "Segment")).Select(s => new {
                        amount = s.Amount, color = s.Color.ToHtml(), direction = s.Direction.ToString() }).ToArray(),
                }).ToArray();
            }
            finally { display.GetMethod("Clear", Static)!.Invoke(null, null); }
        }
        var after = PredictionSnapshot.Capture();
        return new() {
            ["type"] = "ayaka_probe", ["description"] = description,
            ["profile"] = profile,
            ["deterministic"] = repeatedResults.Distinct().Count() == 1,
            ["preview_vars"] = card.DynamicVars.Values.ToDictionary(v => v.Name, v => v.PreviewValue),
            ["projection_present"] = projection is not null,
            ["unavailable_reason"] = typeof(AyakaMod.ModEntry).Assembly.GetType("AyakaMod.Content.Integrations.RandomForeseer.ForeseerIntegration")
                ?.GetField("UnavailableReason", Static)?.GetValue(null),
            ["risk"] = risk is null ? null : Get(risk, "HasRisk"),
            ["risk_reasons"] = risk?.GetType().GetProperty("Entries")?.GetValue(risk) is IEnumerable entries
                ? entries.Cast<object>().Select(e => Get(e, "Reason").ToString()).Distinct().ToArray() : Array.Empty<string>(),
            ["predicted"] = predicted, ["segments"] = segments,
            ["unchanged"] = JsonSerializer.Serialize(before) == JsonSerializer.Serialize(after),
            ["before"] = before, ["after"] = after,
        };
    }

    private static object Get(object instance, string name)
    {
        var property = instance.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            ?? throw new MissingMemberException(instance.GetType().FullName, name);
        return property.GetValue(instance)!;
    }

    private static string DamageSignature(object? damage)
        => JsonSerializer.Serialize(damage is null ? Array.Empty<object>()
            : ((IEnumerable)Get(damage, "Targets")).Cast<object>().Select(t => (object)new {
                target = ((MegaCrit.Sts2.Core.Entities.Creatures.Creature)Get(t, "Target")).ModelId.Entry,
                lines = ((IEnumerable)Get(t, "DamageLines")).Cast<object>().Select(line => new {
                    total = Get(line, "Damage"), unblocked = Get(line, "UnblockedDamage") }).ToArray(),
            }).ToArray());
}
