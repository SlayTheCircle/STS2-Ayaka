using System.Reflection;
using System.Text.Json;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;

namespace AyakaRuntimeReview;

[ModInitializer("Init")]
public static class ProbeEntry
{
    public static void Init()
    {
        Type driver = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("Sts2Harness.GameDriver"))
            .First(t => t is not null)!;
        new Harmony("ayaka.runtime-review").Patch(driver.GetMethod("Handle")!,
            prefix: new HarmonyMethod(typeof(ProbeEntry), nameof(Handle)));
    }

    private static bool Handle(string cmd, JsonElement args, ref Task<Dictionary<string, object?>> __result)
    {
        if (cmd != "ayaka_probe") { return true; }
        __result = RuntimeFixtures.Handle(args);
        return false;
    }
}
