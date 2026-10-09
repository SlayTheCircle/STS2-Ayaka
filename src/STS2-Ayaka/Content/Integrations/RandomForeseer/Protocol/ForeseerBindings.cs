using System;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Protocol shapes checked before activation; no hard dependency or AssemblyVersion guess.</summary>
internal sealed class ForeseerBindings
{
    private readonly Assembly _assembly;
    public bool Legacy { get; }
    public Type Simulator { get; }
    public Type PredictedCard { get; }
    public Type CardPrediction { get; }
    public MethodInfo ExecuteAttack { get; }
    public MethodInfo GainBlock { get; }
    public MethodInfo Predict { get; }
    public MethodInfo? DamageResult { get; }

    public Type Type(string name) => _assembly.GetType("RandomForeseer.RandomForeseerCode." + name, true)!;
    public ForeseerBindings(Assembly assembly, bool legacy)
    {
        _assembly = assembly;
        Legacy = legacy;
        Simulator = Type("InCombat.Simulation.CombatPredictionSimulator");
        PredictedCard = Type("Common.PredictedCard");
        CardPrediction = Type(legacy ? "InCombat.OrbPrediction" : "InCombat.CombatCardPrediction");
        Predict = legacy ? ReflectedMembers.Require(CardPrediction, "PredictDamage", typeof(CardModel))
            : ReflectedMembers.Require(CardPrediction, "Predict", typeof(CardModel), typeof(Creature));
        ExecuteAttack = ReflectedMembers.Require(Simulator, legacy ? "Execute" : "ExecuteAttack", typeof(AttackCommand));
        GainBlock = ReflectedMembers.Require(Simulator, "GainBlock", legacy
            ? new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), PredictedCard }
            : new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), PredictedCard, typeof(CardPlay) });
        if (Simulator.GetConstructor(new[] { typeof(ICombatState) }) is null
            || PredictedCard.GetConstructor(new[] { typeof(CardModel), typeof(CardModel) }) is null)
        { throw new MissingMethodException("Foreseer simulation constructors"); }
        if (legacy) { DamageResult = ReflectedMembers.Require(Type("InCombat.DamagePredictionResult"), "FromDamageHistory", Simulator); }
        foreach (var member in new[] { "State", "Rng", "StateStore" })
        { if (Simulator.GetProperty(member) is null) { throw new MissingMemberException(Simulator.FullName, member); } }
        if (!legacy) { UnifiedProtocol.Validate(this); }
        else { LegacyProtocol.Validate(this); }
    }

    public object CreateSimulator(ICombatState state) => Activator.CreateInstance(Simulator, state)!;
    public object CreateCard(CardModel card) => Activator.CreateInstance(PredictedCard, new object?[] { card, null })!;
}
