using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace AyakaRuntimeReview.Prediction;

internal static class PredictorRuntime
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    public static Assembly? Assembly => AppDomain.CurrentDomain.GetAssemblies()
        .SingleOrDefault(a => a.GetName().Name == "RandomForeseer");

    public static Type Find(string name) => Assembly?.GetType("RandomForeseer.RandomForeseerCode." + name, true)
        ?? throw new InvalidOperationException("RandomForeseer is not loaded in this isolated host");

    public static Dictionary<string, object?> Capabilities()
    {
        var assembly = Assembly;
        return new() {
            ["ayaka_adapter_status"] = typeof(AyakaMod.ModEntry).Assembly.GetType("AyakaMod.Content.Integrations.RandomForeseer.ForeseerIntegration")?.GetProperty("Status", Static)?.GetValue(null),
            ["type"] = "ayaka_probe", ["available"] = assembly is not null,
            ["unified_api"] = assembly?.GetType("RandomForeseer.RandomForeseerCode.InCombat.CombatCardPrediction")
                ?.GetMethod("Predict", Static) is not null,
            ["legacy_orb_api"] = assembly?.GetType("RandomForeseer.RandomForeseerCode.InCombat.OrbPrediction")
                ?.GetMethod("PredictDamage", Static) is not null,
            ["public_card_mirror_registry"] = assembly?.GetType("RandomForeseer.RandomForeseerCode.InCombat.Mirrors.Cards.OnPlay.CardOnPlayMirrors")
                ?.IsPublic ?? false,
        };
    }

    public static (object? Projection, object? Damage, object? Risk, string Profile) Predict(CardModel card, Creature? target)
    {
        var modern = Find("InCombat.CombatCardPrediction").GetMethod("Predict", Static);
        if (modern is not null)
        {
            object? projection = modern.Invoke(null, new object?[] { card, target });
            return (projection, projection?.GetType().GetProperty("DamagePrediction")!.GetValue(projection),
                projection?.GetType().GetProperty("Risk")!.GetValue(projection), "unified");
        }
        var legacy = typeof(AyakaMod.ModEntry).Assembly.GetType("AyakaMod.Content.Integrations.RandomForeseer.Protocol.LegacySurfaceTarget")!;
        legacy.GetField("Card", Static)!.SetValue(null, card);
        legacy.GetField("Target", Static)!.SetValue(null, target);
        object? damage;
        try { damage = Find("InCombat.OrbPrediction").GetMethod("PredictDamage", Static)!.Invoke(null, new object[] { card }); }
        finally { legacy.GetField("Card", Static)!.SetValue(null, null); legacy.GetField("Target", Static)!.SetValue(null, null); }
        return (null, damage, null, "legacy_orbs");
    }
}
