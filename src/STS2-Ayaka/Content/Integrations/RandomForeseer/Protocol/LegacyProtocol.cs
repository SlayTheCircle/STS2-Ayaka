using System;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Powers;
using AyakaMod.Content.Integrations.RandomForeseer.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.State;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>0.8.4 adapter; its Orb API and native damage simulator predate unified card play.</summary>
internal static class LegacyProtocol
{
    [ThreadStatic] internal static CardPlay? CurrentPlay;
    public static void Validate(ForeseerBindings b)
    {
        LegacyBlockMirrors.Validate(b);
        ReflectedMembers.Require(b.Simulator, "Damage", typeof(System.Collections.Generic.IReadOnlyList<Creature>), typeof(decimal),
            typeof(MegaCrit.Sts2.Core.ValueProps.ValueProp), typeof(Creature), b.PredictedCard);
#if MOD_GAME_0107_1
        LegacySurface.Validate(b);
#endif
    }
    public static void Install(Harmony h, ForeseerBindings b)
    {
        h.Patch(b.Predict, prefix: new(typeof(LegacyProtocol), nameof(PredictPrefix)));
        SharedProtocol.Install(h, b);
        LegacyBlockMirrors.Install(h, b);
#if MOD_GAME_0107_1
        LegacySurface.Install(h, b);
#endif
    }
    private static bool PredictPrefix(CardModel card, ref object __result)
    {
        if (card is not AyakaCardBase) { return true; }
        __result = Predict(card, LegacySurfaceTarget.Card == card ? LegacySurfaceTarget.Target : null);
        return false;
    }
    internal static object Predict(CardModel card, Creature? target)
    {
        PredictionFailure.Reset();
        var b = ForeseerIntegration.Bindings!;
        object Empty() => b.Type("InCombat.DamagePredictionResult").GetProperty("Empty", ReflectedMembers.All)!.GetValue(null)!;
        if (!CombatManager.Instance.IsInProgress || card.CombatState is null) { return Empty(); }
        if (!CardMirrors.Supports(card))
        {
            PredictionFailure.Expected(new PredictionUnavailable("unmodeled Ayaka card flow"));
            return Empty();
        }
        // A single-target prediction is withheld until an enemy is selected; never guess the first enemy.
        if (card.TargetType == TargetType.AnyEnemy && target is null) { return Empty(); }
        if (target is not null && !card.IsValidTarget(target)) { return Empty(); }
        var settings = b.Type("RandomForeseerSettings");
        bool enabled = (bool)settings.GetProperty("EnableOrbPrediction", ReflectedMembers.All)!.GetValue(null)!;
        if (!(bool)settings.GetMethod("IsPredictionFeatureEnabled", ReflectedMembers.All)!.Invoke(null, new object[] { enabled })!) { return Empty(); }
        bool fair = (bool)settings.GetProperty("EnableFairMode", ReflectedMembers.All)!.GetValue(null)!;
        if (fair && (card.Pile?.Type != PileType.Hand || !card.CanPlay())) { return Empty(); }
        var simulator = b.CreateSimulator(card.CombatState);
        var session = PredictionSession.For(simulator);
        var predicted = b.CreateCard(card);
        var preview = PredictionSession.Preview(predicted);
        using var scope = new PredictionScope(session);
        CardPlay? before = CurrentPlay;
        try
        {
            LegacyCoverage.Check(session);
            int x = preview.EnergyCost.CostsX ? preview.Owner.PlayerCombatState!.Energy : 0;
            if (preview.EnergyCost.CostsX) { preview.EnergyCost.CapturedXValue = x; }
            int plays = 1 + (session.Powers.Amount<DuplicationPower>(card.Owner.Creature) > 0 ? 1 : 0);
            ReflectedMembers.Call(simulator, "RemoveFromHand", card.Owner, card);
            for (int i = 0; i < plays && session.Alive(card.Owner.Creature) && session.Enemies(card.Owner).Count > 0; i++)
            {
                typeof(CardModel).GetProperty(nameof(CardModel.CurrentPlayIndex))!.SetValue(preview, i);
                typeof(CardModel).GetProperty(nameof(CardModel.CurrentTarget))!.SetValue(preview, target);
                var play = new CardPlay {
                    Card = preview, Target = target, ResultPile = PileType.Discard, IsAutoPlay = false,
                    Resources = new ResourceInfo { EnergySpent = 0, EnergyValue = x, StarsSpent = 0, StarValue = 0 },
                    PlayIndex = i, PlayCount = plays,
#if !MOD_GAME_0107_1
                    Player = preview.Owner,
#endif
                };
                CurrentPlay = play;
                session.Begin(play);
                CardMirrors.Play(new(session, predicted, play));
                session.Finish(play);
            }
            if (ReflectedMembers.Get<bool>(ReflectedMembers.Call(simulator, "Snapshot")!, "HasRisk"))
            { throw new PredictionUnavailable("legacy simulator reported incomplete hooks or limits"); }
            return b.DamageResult!.Invoke(null, new[] { simulator })!;
        }
        catch (Exception error) when (PredictionFailure.Expected(error)) { return Empty(); }
        finally { CurrentPlay = before; }
    }
}

internal static class LegacySurfaceTarget
{
    internal static CardModel? Card;
    internal static Creature? Target;
}
