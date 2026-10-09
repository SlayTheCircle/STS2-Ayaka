using System;
using System.Linq;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;

namespace AyakaMod.Content.Integrations.RandomForeseer.State;

/// <summary>Do not claim exact power changes when other listeners add unmodeled feedback.</summary>
internal static class PowerChangeCoverage
{
    private static readonly string[] Feedback = { "AfterPowerAmountChanged", "AfterPowerReceived", "AfterModifyingPowerAmountGiven", "AfterModifyingPowerAmountReceived" };
    public static void Check(PredictionSession session)
    {
        foreach (var listener in session.Combat.IterateHookListeners())
        {
            if (listener.GetType().Assembly == typeof(CardModel).Assembly && listener is BadgeModel or AchievementModel) { continue; }
            if (listener is ArtifactPower) { continue; } // Received debuffs consume the shadow Artifact amount below.
            foreach (string name in Feedback)
            {
                var method = listener.GetType().GetMethod(name, ReflectedMembers.All);
                if (method is not null && method.DeclaringType != typeof(AbstractModel))
                { throw new PredictionUnavailable("unmodeled power-change feedback: " + listener.GetType().Name + "." + name); }
            }
        }
    }
}
