#if MOD_GAME_0107_1
using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Old controller has no target updates. Use the game's actual creature-hover lifecycle.</summary>
internal static class LegacySurface
{
    public static void Validate(ForeseerBindings b)
    {
        ReflectedMembers.Require(typeof(NCardPlay), "OnCreatureHover", typeof(NCreature));
        ReflectedMembers.Require(typeof(NCardPlay), "ClearTarget");
        ReflectedMembers.Require(b.Type("InCombat.DamagePredictionHealthBarForecast"), "Set", b.Predict.ReturnType);
        ReflectedMembers.Require(b.Type("InCombat.DamagePredictionHealthBarForecast"), "Clear");
        ReflectedMembers.Require(b.Type("InCombat.EndTurnPredictionController"), "SetCardDamageOverride", typeof(bool));
        if (b.Type("InCombat.CombatCardHoverPredictionController").GetField("_hasDamagePrediction", ReflectedMembers.All) is null)
        { throw new MissingFieldException("legacy card damage override"); }
    }
    public static void Install(Harmony h, ForeseerBindings b)
    {
        h.Patch(ReflectedMembers.Require(typeof(NCardPlay), "OnCreatureHover", typeof(NCreature)), postfix: new(typeof(LegacySurface), nameof(Hover)));
        h.Patch(ReflectedMembers.Require(typeof(NCardPlay), "ClearTarget"), postfix: new(typeof(LegacySurface), nameof(Clear)));
        h.Patch(ReflectedMembers.Require(typeof(NCardPlay), "HideTargetingVisuals"), postfix: new(typeof(LegacySurface), nameof(Clear)));
    }
    private static void Hover(NCardPlay __instance, NCreature creature)
    {
        var card = ReflectedMembers.Get<CardModel>(__instance, "Card");
        if (card is not Content.Cards.AyakaCardBase) { return; }
        LegacySurfaceTarget.Card = card; LegacySurfaceTarget.Target = creature.Entity;
        var bindings = ForeseerIntegration.Bindings!;
        var result = bindings.Predict.Invoke(null, new object[] { card })!;
        bindings.Type("InCombat.DamagePredictionHealthBarForecast").GetMethod("Set", ReflectedMembers.All)!.Invoke(null, new[] { result });
        SetOverride(ReflectedMembers.Get<bool>(result, "HasTargets"));
    }
    private static void SetOverride(bool active)
    {
        var b = ForeseerIntegration.Bindings!;
        b.Type("InCombat.CombatCardHoverPredictionController").GetField("_hasDamagePrediction", ReflectedMembers.All)!.SetValue(null, active);
        b.Type("InCombat.EndTurnPredictionController").GetMethod("SetCardDamageOverride", ReflectedMembers.All)!.Invoke(null, new object[] { active });
    }
    private static void Clear(NCardPlay __instance)
    {
        if (ReflectedMembers.Get<CardModel>(__instance, "Card") != LegacySurfaceTarget.Card) { return; }
        LegacySurfaceTarget.Card = null; LegacySurfaceTarget.Target = null;
        ForeseerIntegration.Bindings!.Type("InCombat.DamagePredictionHealthBarForecast").GetMethod("Clear", ReflectedMembers.All)!.Invoke(null, null);
        SetOverride(false);
    }
}
#endif
