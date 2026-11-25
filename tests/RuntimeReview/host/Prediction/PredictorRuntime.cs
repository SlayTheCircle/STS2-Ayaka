using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace AyakaRuntimeReview.Prediction;

internal static class PredictorRuntime
{
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
    public static Assembly? Assembly => AppDomain.CurrentDomain.GetAssemblies()
        .SingleOrDefault(a => a.GetName().Name == "RandomForeseer");

    public static Type Find(string name) => (Assembly ?? throw new InvalidOperationException("RandomForeseer is not loaded in this isolated host"))
        .GetType("RandomForeseer." + name, throwOnError: true)!;

    public static Dictionary<string, object?> Capabilities()
    {
        var assembly = Assembly;
        return new() {
            ["ayaka_adapter_status"] = typeof(AyakaMod.ModEntry).Assembly.GetType("AyakaMod.Content.Integrations.RandomForeseer.ForeseerIntegration")?.GetProperty("Status", Static)?.GetValue(null),
            ["type"] = "ayaka_probe", ["available"] = assembly is not null,
            ["unified_api"] = assembly?.GetType("RandomForeseer.InCombat.CombatCardPrediction")
                ?.GetMethod("Predict", Static) is not null,
            ["public_card_mirror_registry"] = assembly?.GetType("RandomForeseer.InCombat.Mirrors.Cards.OnPlay.CardOnPlayMirrors")
                ?.IsPublic ?? false,
        };
    }

    public static (object? Projection, object? Damage, object? Risk, string Profile) Predict(CardModel card, Creature? target)
    {
        var predict = Find("InCombat.CombatCardPrediction").GetMethod("Predict", Static)
            ?? throw new MissingMethodException("CombatCardPrediction.Predict");
        object? projection = predict.Invoke(null, new object?[] { card, target });
        return (projection, projection?.GetType().GetProperty("DamagePrediction")!.GetValue(projection),
            projection?.GetType().GetProperty("Risk")!.GetValue(projection), "unified");
    }
}
