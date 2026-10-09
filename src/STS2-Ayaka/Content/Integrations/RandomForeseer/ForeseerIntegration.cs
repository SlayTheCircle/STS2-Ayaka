using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;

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
        Assembly? assembly = AppDomain.CurrentDomain.GetAssemblies().SingleOrDefault(a => a.GetName().Name == "RandomForeseer");
        if (assembly is null) { Status = "absent"; return; }
        string? version = ModManager.Mods.FirstOrDefault(m => m.manifest?.id == "RandomForeseer")?.manifest?.version;
#if MOD_GAME_0107_1
        const string expected = "0.8.4";
        const bool legacy = true;
#else
        const string expected = "0.13.18";
        const bool legacy = false;
#endif
        if (version != expected)
        {
            Status = "unsupported-version";
            Log.Warn($"[STS2-Ayaka] Random Foreseer {version ?? "unknown"}: no verified prediction adapter; character remains available.");
            return;
        }
        var harmony = new Harmony(ModEntry.ModId + ".foreseer");
        try
        {
            // Validate every protocol member before installing any patch.
            var bindings = new ForeseerBindings(assembly, legacy);
            Bindings = bindings;
            if (bindings.Legacy) { LegacyProtocol.Install(harmony, bindings); }
            else { UnifiedProtocol.Install(harmony, bindings); }
            Status = "active-" + version;
            Log.Info($"[STS2-Ayaka] Optional Random Foreseer adapter active: {version}.");
        }
        catch (Exception error)
        {
            harmony.UnpatchAll(harmony.Id);
            LegacyBlockMirrors.Restore();
            Bindings = null;
            Status = "binding-failed";
            Log.Warn($"[STS2-Ayaka] Random Foreseer adapter disabled after protocol binding failure: {error}");
        }
    }
}
