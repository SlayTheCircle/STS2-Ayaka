using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Relics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Old damage prediction must not skip live attack/play hooks with numeric feedback.</summary>
internal static class LegacyCoverage
{
    private static readonly string[] UnsupportedActions = { "BeforeCardPlayed", "AfterCardPlayed", "BeforeAttack", "AfterAttack", "AfterDamageGiven", "ModifyCardPlayCount" };
    public static void Check(PredictionSession session)
    {
        foreach (var listener in session.Combat.IterateHookListeners())
        {
            if (listener is HeronTrinketBase or DuplicationPower or VigorPower
                || listener.GetType().Assembly == typeof(CardModel).Assembly && listener is BadgeModel or AchievementModel) { continue; }
            foreach (string action in UnsupportedActions)
            {
                var method = listener.GetType().GetMethod(action, ReflectedMembers.All);
                if (method?.DeclaringType != typeof(AbstractModel))
                { throw new PredictionUnavailable("legacy action hook is not modeled: " + listener.GetType().Name + "." + action); }
            }
        }
    }
}
