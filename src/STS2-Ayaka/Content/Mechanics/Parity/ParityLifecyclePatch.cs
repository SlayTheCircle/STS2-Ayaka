using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Mechanics.Parity;

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCardPlayed))]
internal static class ParityBeginPatch
{
    private static void Postfix(CardPlay cardPlay, ref Task __result) => __result = Begin(__result, cardPlay);

    private static async Task Begin(Task original, CardPlay play)
    {
        await original;
        await ParityPlayDispatch.Begin(play);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
internal static class ParityFinishPatch
{
    private static void Postfix(CardPlay cardPlay, PlayerChoiceContext choiceContext, ref Task __result)
        => __result = Finish(__result, cardPlay, choiceContext);

    private static async Task Finish(Task original, CardPlay play, PlayerChoiceContext context)
    {
        await original;
        await ParityPlayDispatch.Finish(play, context);
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
internal static class ParityCleanupPatch
{
    private readonly record struct Scope(Player? Owner, CardPlay[]? Before);
    private static void Prefix(CardModel __instance, out Scope __state)
    {
        __state = __instance.Owner is { } owner
            ? new Scope(owner, ParityPlayDispatch.Capture(owner)) : default;
    }

    private static void Postfix(CardModel __instance, Scope __state, ref Task __result)
    {
        // Other prefixes may skip the original, leaving
        // our prefix state at default. Only an owned, actually returned task has a scope.
        if (__state.Owner is not null && __state.Before is not null && __result is not null)
        {
            __result = AwaitAndClearScope(__result, __instance, __state);
        }
    }

    private static async Task AwaitAndClearScope(Task original, CardModel card, Scope scope)
    {
        try { await original; }
        finally { ParityPlayDispatch.Cleanup(card, scope.Owner!, scope.Before!); }
    }
}
