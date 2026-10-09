using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Logging;
using AyakaMod.Content.Integrations.RandomForeseer.State;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

internal static class PredictionFailure
{
    private static readonly HashSet<string> Reported = new();
    public static bool Expected(Exception? error)
    {
        for (; error is not null; error = error.InnerException)
        {
            if (error is PredictionUnavailable)
            {
                ForeseerIntegration.UnavailableReason = error.Message;
                if (Reported.Add(error.Message)) { Log.Info("[STS2-Ayaka] Forecast unavailable: " + error.Message); }
                return true;
            }
        }
        return false;
    }
    public static void Reset() => ForeseerIntegration.UnavailableReason = null;
    public static Exception? Unified(Exception? __exception, ref object? __result)
    {
        if (!Expected(__exception)) { return __exception; }
        __result = null; return null;
    }
}
