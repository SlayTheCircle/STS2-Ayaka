using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.State;

/// <summary>One simulator owns the entire overlay, including nested plays and target changes.</summary>
internal sealed class PredictionSession(object simulator)
{
    private static readonly ConditionalWeakTable<object, PredictionSession> Sessions = new();
    public static PredictionSession For(object simulator) => Sessions.GetValue(simulator, s => new(s));
    public object Simulator { get; } = simulator;
    public object State => ReflectedMembers.Get(Simulator, "State")!;
    public ICombatState Combat => ReflectedMembers.Get<ICombatState>(State, "CombatState");
    public ForeseerBindings Bindings => ForeseerIntegration.Bindings!;
    public ShadowPowers Powers { get; } = new();
    private readonly Dictionary<Player, ParityPredictionState> _owners = new();
    public HashSet<object> BlockTriggered { get; } = new();
    public HashSet<object> HitTriggered { get; } = new();
    public ParityPredictionState Parity(Player owner)
    {
        if (!_owners.TryGetValue(owner, out var state)) { _owners.Add(owner, state = new(owner)); }
        return state;
    }
    public PredictedPlay Begin(CardPlay play) => Parity(play.GetPlayer()).Begin(play, Powers);
    public bool Alive(Creature creature) => !ReflectedMembers.Get<bool>(ReflectedMembers.Call(State, "GetCreature", creature)!, "IsDead");
    public IReadOnlyList<Creature> Enemies(Player player)
        => Combat.GetOpponentsOf(player.Creature).Where(Alive).ToArray();
    public IReadOnlyList<object> Pile(Player owner, PileType pile)
    {
        object playerState = ReflectedMembers.Call(State, "GetPlayerCombatState", owner)!;
        object cards = ReflectedMembers.Get(playerState, pile == PileType.Hand ? "Hand" : pile + "Pile")!;
        return ((IEnumerable)ReflectedMembers.Get(cards, "Cards")!).Cast<object>().ToArray();
    }
    public static CardModel Preview(object card) => ReflectedMembers.Get<CardModel>(card, "MutablePreview");
    public int CountFamily(Player owner, Func<CardModel, bool> family, bool thisTurn = true)
        => CombatManager.Instance.History.CardPlaysStarted.Count(e => e.Actor.Player == owner
            && (!thisTurn || e.HappenedThisTurn(Combat)) && family(e.CardPlay.Card))
            + Parity(owner).Started.Count(p => family(p.Card));
    public Creature? RandomEnemy(Player owner)
    {
        var targets = Enemies(owner);
        if (targets.Count == 0) { return null; }
        object rng = ReflectedMembers.Get(ReflectedMembers.Get(Simulator, "Rng")!, "CombatTargets")!;
        int index = (int)ReflectedMembers.Call(rng, "NextInt", targets.Count)!;
        return targets[index];
    }
    public void Register(CardModel card, AyakaParity.HitKind kind, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int ordinal = Parity(card.Owner).Increment(kind);
            var creature = card.Owner.Creature;
            if (kind == AyakaParity.HitKind.Light)
            {
                if (Powers.Amount<ComboMomentumPower>(creature) > 0) { AddPower<StrengthPower>(creature, 1); }
                if (ordinal == 1 && Powers.Amount<LightRulesHeavyPower>(creature) > 0 && !Bindings.Legacy)
                { ReflectedMembers.Call(Simulator, "GainEnergy", card.Owner, 1m); }
            }
            else if (Powers.Amount<BladeFinessePower>(creature) > 0)
            {
                foreach (var enemy in Enemies(card.Owner)) { AddPower<VulnerablePower>(enemy, 1); }
            }
        }
    }
    public void AddPower<T>(Creature creature, int amount) where T : PowerModel
    {
        if (!Alive(creature) || amount == 0) { return; }
        PowerChangeCoverage.Check(this);
        // Received-power modifiers must be evaluated against the same overlay, not stale live powers.
        if (Combat.IterateHookListeners().Any(p =>
            p.GetType().GetMethod(nameof(AbstractModel.ModifyPowerAmountGivenAdditive))?.DeclaringType != typeof(AbstractModel)
            || p.GetType().GetMethod(nameof(AbstractModel.ModifyPowerAmountGivenMultiplicative))?.DeclaringType != typeof(AbstractModel)))
        { throw new PredictionUnavailable("unmodeled given-power modifier"); }
        var canonical = ModelDb.Power<T>();
        if (canonical.GetTypeForAmount(amount) == MegaCrit.Sts2.Core.Entities.Powers.PowerType.Debuff
            && canonical.IsVisible && Powers.Amount<ArtifactPower>(creature) > 0)
        { Powers.Set<ArtifactPower>(creature, Powers.Amount<ArtifactPower>(creature) - 1); return; }
        if (creature.Powers.Any(p => p is not ArtifactPower
            && p.GetType().GetMethod(nameof(AbstractModel.TryModifyPowerAmountReceived))?.DeclaringType != typeof(AbstractModel)))
        { throw new PredictionUnavailable("unmodeled received-power modifier"); }
        Powers.Set<T>(creature, Powers.Amount<T>(creature) + amount);
    }
    public void Finish(CardPlay play)
    {
        var state = Begin(play);
        if (state.Finished) { return; }
        state.Finished = true;
        int grants = (state.DamageGrantUsed ? 1 : 0) + (state.BlockGrantUsed ? 1 : 0);
        for (int i = 0; i < grants; i++) { Register(play.Card, AyakaParity.HitKind.Heavy, state.Decision.Heavy); }
    }
}
