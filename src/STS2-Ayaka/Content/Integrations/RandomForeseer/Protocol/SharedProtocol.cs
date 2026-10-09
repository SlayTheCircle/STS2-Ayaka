using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

internal static class SharedProtocol
{
    public static void Install(Harmony h, ForeseerBindings b)
    {
        foreach (var method in new[] { b.ExecuteAttack, b.GainBlock })
        { h.Patch(method, prefix: new(typeof(PredictionScope), nameof(PredictionScope.Enter)), finalizer: new(typeof(PredictionScope), nameof(PredictionScope.Exit))); }
        h.Patch(AccessTools.Method(typeof(BladeResolvePower), "ModifyDamageAdditiveCore"), prefix: new(typeof(SharedProtocol), nameof(DamageGrant)));
        h.Patch(AccessTools.Method(typeof(WeakPointDefensePower), nameof(AbstractModel.ModifyBlockAdditive)), prefix: new(typeof(SharedProtocol), nameof(BlockGrant)));
        if (b.Legacy)
        {
            h.Patch(AccessTools.Method(typeof(RunState), nameof(RunState.IterateHookListeners)), postfix: new(typeof(SharedProtocol), nameof(LegacyOverlay)));
            h.Patch(AccessTools.Method(typeof(CombatState), nameof(CombatState.IterateHookListeners)), postfix: new(typeof(SharedProtocol), nameof(LegacyOverlay)));
        }
    }
    private static void LegacyOverlay(ref IEnumerable<AbstractModel> __result)
    {
        if (PredictionScope.Current is { } session) { __result = session.Powers.Overlay(__result); }
    }
    private static bool DamageGrant(BladeResolvePower __instance, Creature? dealer, CardModel? card, CardPlay? cardPlay, ValueProp props, ref decimal __result)
    {
        if (PredictionScope.Current is not { } session) { return true; }
        __result = 0;
        if (card is not null && dealer == __instance.Owner && card.Owner.Creature == dealer
            && AyakaFamilies.IsStrike(card) && props.IsPoweredAttack())
        {
            var play = session.Parity(card.Owner).Find(cardPlay ?? LegacyProtocol.CurrentPlay);
            if (play is not null)
            {
                __result = session.Powers.Amount<BladeResolvePower>(dealer) * play.Decision.Heavy;
                play.DamageGrantUsed |= play.Decision.Heavy > 0;
            }
        }
        return false;
    }
    private static bool BlockGrant(WeakPointDefensePower __instance, CardModel? cardSource, CardPlay? cardPlay, Creature target, ref decimal __result)
    {
        if (PredictionScope.Current is not { } session) { return true; }
        __result = 0;
        if (target == __instance.Owner && cardSource is not null && cardSource.Owner.Creature == target && AyakaFamilies.IsDefend(cardSource))
        {
            var play = session.Parity(cardSource.Owner).Find(cardPlay ?? LegacyProtocol.CurrentPlay);
            if (play is not null)
            {
                __result = session.Powers.Amount<WeakPointDefensePower>(target) * play.Decision.Heavy;
                play.BlockGrantUsed |= play.Decision.Heavy > 0;
            }
        }
        return false;
    }
}
