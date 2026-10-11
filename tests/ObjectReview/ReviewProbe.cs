using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

internal static class ReviewProbe
{
    public static int Run()
    {
        Scheduling();
        CachedUpgrade();
        TemporaryCost();
        var startupFailures = new List<Exception>();
        EventHandler<UnobservedTaskExceptionEventArgs> observe = (_, e) =>
        {
            if (e.Exception.ToString().Contains("AyakaMod.Content.Mechanics.Parity"))
            {
                startupFailures.Add(e.Exception);
                e.SetObserved();
            }
        };
        TaskScheduler.UnobservedTaskException += observe;
        LifecyclePatches();
        // Harmony invokes convention-named installation callbacks immediately. An accidental
        // async helper named Cleanup returns a faulted orphan Task; surface it before accepting.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        TaskScheduler.UnobservedTaskException -= observe;
        Require(startupFailures.Count == 0, "patch installation executed a gameplay helper: "
            + string.Join("\n", startupFailures));
        Console.WriteLine("PASS: shared parity scheduling; cached keyword upgrade/clone/replay; native turn-long cost cleanup; actual Harmony lifecycle patch application. No Godot/gameplay/UI/multiplayer acceptance.");
        return 0;
    }

    private static void Scheduling()
    {
        // Oil belongs to the first executable side, never to a teaching-only keyword.
        var heavyOnly = ParityDecision.Calculate(ParityEffects.Heavy, AyakaParity.HitKind.Light,
            false, true, true, false);
        Require(heavyOnly == new ParityDecision(0, 3), "dual + oil must amplify a heavy-only card's cost/effect three times");
        var both = ParityDecision.Calculate(ParityEffects.Both, AyakaParity.HitKind.Light,
            false, true, true, true);
        Require(both == new ParityDecision(3, 2), "dual card assigns oil to Light and first-heavy echo to Heavy");
        Require(ParityDecision.Calculate(ParityEffects.Both, AyakaParity.HitKind.Heavy,
            true, true, true, true) == default, "suppression defeats dual, oil and echo");
        Require(ParityDecision.Calculate(ParityEffects.None, AyakaParity.HitKind.Heavy,
            false, true, true, true) == default, "no executable side must not receive oil/echo");
        Require(new MutualBenefit().NativeParityEffects == ParityEffects.None
            && new BladeEcho().NativeParityEffects == ParityEffects.None
            && new HeronDance().NativeParityEffects == ParityEffects.None,
            "meta cards' teaching keywords must not qualify as executable sides");
        Require(new TechniqueStrike().NativeParityEffects == ParityEffects.Heavy,
            "Technique Strike must not invent a Light side before its Heavy cost calculation");
    }

    private static void CachedUpgrade()
    {
        var canonical = new BinghuaBrilliance();
        SetCanonical(canonical);
        var card = (BinghuaBrilliance)canonical.ToMutable();
        Require(card.Keywords.Contains(CardKeyword.Ethereal), "base brilliance must cache Ethereal");
        card.UpgradeInternal();
        Require(!card.Keywords.Contains(CardKeyword.Ethereal), "upgrade must clear an already cached Ethereal");
        var clone = (BinghuaBrilliance)card.ClonePreservingMutability();
        Require(!clone.Keywords.Contains(CardKeyword.Ethereal), "upgraded combat clone must remain non-Ethereal");
        var replay = (BinghuaBrilliance)canonical.ToMutable();
        _ = replay.Keywords;
        for (int i = 0; i < card.CurrentUpgradeLevel; i++) { replay.UpgradeInternal(); }
        Require(!replay.Keywords.Contains(CardKeyword.Ethereal)
            && replay.EnergyCost.GetWithModifiers(CostModifiers.None) == 1,
            "native upgrade replay must restore the keyword removal and 2-to-1 cost together");
    }

    private static void TemporaryCost()
    {
        var canonical = new IaiDraw();
        SetCanonical(canonical);
        var recovered = (IaiDraw)canonical.ToMutable();
        recovered.EnergyCost.SetUntilPlayed(0);
        recovered.EnergyCost.EndOfTurnCleanup();
        Require(recovered.EnergyCost.GetWithModifiers(CostModifiers.Local) == 0,
            "unplayed recovered card's 0 cost must survive the turn boundary");
        recovered.EnergyCost.AfterCardPlayedCleanup();
        Require(recovered.EnergyCost.GetWithModifiers(CostModifiers.Local) == 1
            && canonical.EnergyCost.GetWithModifiers(CostModifiers.Local) == 1,
            "temporary 0 must expire after the first play without changing the permanent deck card");
    }

    private static void LifecyclePatches()
    {
        var harmony = new Harmony("ayaka.object-review.probe");
        foreach (Type patch in new[] { typeof(ParityBeginPatch), typeof(ParityFinishPatch), typeof(ParityCleanupPatch), typeof(ParityDamageQueryPatch) })
        {
            Require(harmony.CreateClassProcessor(patch).Patch().Count > 0, "Harmony must find " + patch.Name + " in the actual target game DLL");
        }
        foreach (MethodInfo method in new[] {
            AccessTools.Method(typeof(Hook), nameof(Hook.BeforeCardPlayed)),
            AccessTools.Method(typeof(Hook), nameof(Hook.AfterCardPlayed)),
            AccessTools.Method(typeof(CardModel), nameof(CardModel.OnPlayWrapper)),
            AccessTools.Method(typeof(Hook), nameof(Hook.ModifyDamage)) })
        {
            Require(Harmony.GetPatchInfo(method)?.Owners.Contains(harmony.Id) == true, "actual lifecycle method must retain the installed patch");
        }
        harmony.UnpatchAll(harmony.Id);
    }

    private static void SetCanonical(CardModel card) => typeof(CardModel)
        .GetField("_canonicalInstance", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(card, card);

    private static void Require(bool condition, string message)
    {
        if (!condition) { throw new InvalidOperationException(message); }
    }
}
