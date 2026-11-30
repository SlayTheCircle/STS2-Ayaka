using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using STS2RitsuLib;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;
using Sts2Mod.Foreseer;

namespace AyakaMod.Content.Integrations.RandomForeseer;

/// <summary>Optional, versioned wiring. No Foreseer type is referenced by this assembly.</summary>
internal static class ForeseerIntegration
{
    private static IDisposable? _subscription;
    private static bool _attempted;
    internal static ForeseerBindings? Bindings { get; private set; }
    [ThreadStatic] internal static string? UnavailableReason;
    internal static string Status { get; private set; } = "waiting";

    public static void Subscribe()
        => _subscription ??= RitsuLibFramework.SubscribeLifecycle<DeferredInitializationCompletedEvent>(_ => Initialize(), true);

    private static void Initialize()
    {
        if (_attempted) { return; }
        _attempted = true;
        var runtime = ForeseerRuntime.Resolve(ModEntry.ModId, out var status);
        if (runtime is null) { Status = status; return; }
        var harmony = new Harmony(ModEntry.ModId + ".foreseer");
        try
        {
            // Validate every protocol member before installing any patch.
            var bindings = new ForeseerBindings(runtime.Assembly, legacy: false);
            Bindings = bindings;
            UnifiedProtocol.Install(harmony, bindings);
            Status = status;
            Log.Info($"[STS2-Ayaka] Optional Random Foreseer adapter active: {runtime.Version} ({runtime.Assembly.Location}).");
        }
        catch (Exception error)
        {
            harmony.UnpatchAll(harmony.Id);
            Bindings = null;
            Status = "binding-failed";
            Log.Warn($"[STS2-Ayaka] Random Foreseer adapter disabled after protocol binding failure: {error}");
        }
    }
}
