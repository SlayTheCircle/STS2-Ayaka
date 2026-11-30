using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.Mechanics;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using Sts2Mod.Foreseer;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Unified simulator adapter: keep native play, attack, RNG and result projection intact.</summary>
internal static class UnifiedProtocol
{
    private const string OnPlay = "InCombat.Mirrors.Cards.OnPlay.CardOnPlayMirrors";
    private static readonly string[] Hooks = { "Block.AfterBlockGained", "Damage.AfterDamageGiven", "Card.BeforeCardPlayed", "Card.AfterCardPlayed", "Card.AfterCardExhausted", "Card.AfterCardGeneratedForCombat", "Card.AfterCardDrawn", "Card.AfterCardDiscarded" };
    public static void Validate(ForeseerBindings b)
    {
        ForeseerRuntime.RequireMethod(b.Type(OnPlay), "Invoke", b.Type("Common.Mirrors.MirrorDispatchResult"),
            b.Simulator, b.PredictedCard, typeof(CardPlay));
        ForeseerRuntime.RequireMethod(b.Type(OnPlay), "CanMirror", typeof(bool), typeof(CardModel));
        var hookMirrors = b.Type("InCombat.Mirrors.HookMirrors");
        ForeseerRuntime.RequireMethod(hookMirrors, "AfterCardPlayed", typeof(void), b.Simulator, b.PredictedCard, typeof(CardPlay));
        foreach (string hook in Hooks)
        {
            string name = "InCombat.Mirrors.Hooks." + hook;
            ForeseerRuntime.RequireMethod(b.Type(name + "Mirrors"), "Invoke", typeof(void),
                typeof(AbstractModel), b.Type(name + "MirrorContext"));
        }
        const string hitCount = "InCombat.Mirrors.Hooks.Attack.ModifyAttackHitCount";
        ForeseerRuntime.RequireMethod(b.Type(hitCount + "Mirrors"), "Invoke", typeof(int),
            typeof(AbstractModel), b.Type(hitCount + "MirrorContext"));
        ForeseerRuntime.RequireMethod(hookMirrors, "IterateRunHookListeners", typeof(IEnumerable<AbstractModel>),
            b.Simulator, typeof(bool));
        ForeseerRuntime.RequireMethod(hookMirrors, "IterateCombatHookListeners", typeof(IEnumerable<AbstractModel>),
            b.Simulator, typeof(bool), typeof(bool));
    }
    public static void Install(Harmony h, ForeseerBindings b)
    {
        h.Patch(b.Type(OnPlay).GetMethod("Invoke", ReflectedMembers.All),
            prefix: new(typeof(UnifiedProtocol), nameof(PlayPrefix)));
        h.Patch(b.Type(OnPlay).GetMethod("CanMirror", ReflectedMembers.All), prefix: new(typeof(UnifiedProtocol), nameof(CanMirror)));
        h.Patch(b.Type("InCombat.Mirrors.HookMirrors").GetMethod("AfterCardPlayed", ReflectedMembers.All),
            postfix: new(typeof(UnifiedProtocol), nameof(PlayPostfix)));
        h.Patch(b.Predict, prefix: new(typeof(PredictionFailure), nameof(PredictionFailure.Reset)), finalizer: new(typeof(PredictionFailure), nameof(PredictionFailure.Unified)));
        foreach (string hook in Hooks)
        {
            h.Patch(b.Type("InCombat.Mirrors.Hooks." + hook + "Mirrors").GetMethod("Invoke", ReflectedMembers.All),
                prefix: new(typeof(MechanicMirrors), nameof(MechanicMirrors.Invoke)));
        }
        foreach (string name in new[] { "IterateRunHookListeners", "IterateCombatHookListeners" })
        {
            h.Patch(b.Type("InCombat.Mirrors.HookMirrors").GetMethod(name, ReflectedMembers.All),
                postfix: new(typeof(UnifiedProtocol), nameof(Overlay)));
        }
        h.Patch(b.Type("InCombat.Mirrors.Hooks.Attack.ModifyAttackHitCountMirrors").GetMethod("Invoke", ReflectedMembers.All),
            prefix: new(typeof(UnifiedProtocol), nameof(HitCount)));
        SharedProtocol.Install(h, b);
    }
    private static bool HitCount(AbstractModel listener, object context, ref int __result)
    {
        if (listener is not Content.Powers.ForThePeoplePower people) { return true; }
        __result = people.ModifyAttackHitCount(ReflectedMembers.Get<MegaCrit.Sts2.Core.Commands.Builders.AttackCommand>(context, "Command"),
            ReflectedMembers.Get<int>(context, "HitCount"));
        return false;
    }
    private static bool CanMirror(CardModel card, ref bool __result)
    {
        if (!CardMirrors.Supports(card)) { return true; }
        __result = true; return false;
    }
    private static bool PlayPrefix(object simulator, object card, CardPlay cardPlay)
    {
        var session = PredictionSession.For(simulator);
        session.Begin(cardPlay);
        if (cardPlay.Card is not AyakaCardBase) { return true; }
        if (!CardMirrors.Supports(cardPlay.Card)) { throw new PredictionUnavailable("unmodeled Ayaka card flow"); }
        CardMirrors.Play(new(session, card, cardPlay));
        return false;
    }
    private static void PlayPostfix(object simulator, CardPlay cardPlay) => PredictionSession.For(simulator).Finish(cardPlay);
    private static void Overlay(object simulator, bool applyCompatibilityFilter, ref IEnumerable<AbstractModel> __result)
    {
        // Respect the upstream guard/filter by preserving an empty enumeration.
        var original = __result.ToArray();
        if (original.Length > 0)
        {
            var settings = ForeseerIntegration.Bindings!.Type("Data.ModData").GetProperty("Settings", ReflectedMembers.All)!.GetValue(null)!;
            bool includeModPowers = !applyCompatibilityFilter || !ReflectedMembers.Get<bool>(settings, "InvokeBaseGameHookListenersOnly");
            __result = PredictionSession.For(simulator).Powers.Overlay(original, includeModPowers);
        }
    }
}
