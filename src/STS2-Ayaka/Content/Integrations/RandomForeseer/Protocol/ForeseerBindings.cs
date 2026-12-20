using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Sts2Mod.Foreseer;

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
    private readonly MethodInfo? _damage;

    public Type Type(string name)
        => _assembly.GetType((Legacy ? "RandomForeseer.RandomForeseerCode." : "RandomForeseer.") + name, true)!;
    public ForeseerBindings(Assembly assembly, bool legacy)
    {
        _assembly = assembly;
        Legacy = legacy;
        Simulator = Type("InCombat.Simulation.CombatPredictionSimulator");
        PredictedCard = Type("Common.PredictedCard");
        CardPrediction = Type(legacy ? "InCombat.OrbPrediction" : "InCombat.CombatCardPrediction");
        Predict = legacy ? ReflectedMembers.Require(CardPrediction, "PredictDamage", typeof(CardModel))
#if MOD_GAME_0115_0
            : ForeseerRuntime.RequireMethod(CardPrediction, "Predict", Type("InCombat.CombatActionPredictionProjection"),
                typeof(CardModel), typeof(Creature), typeof(bool));
#else
            : ForeseerRuntime.RequireMethod(CardPrediction, "Predict", Type("InCombat.CombatPredictionProjection"),
                typeof(CardModel), typeof(Creature));
#endif
        ExecuteAttack = ForeseerRuntime.RequireMethod(Simulator, legacy ? "Execute" : "ExecuteAttack",
            legacy ? null : typeof(void), typeof(AttackCommand));
        GainBlock = ForeseerRuntime.RequireMethod(Simulator, "GainBlock", legacy ? null : typeof(decimal), legacy
            ? new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), PredictedCard }
            : new[] { typeof(Creature), typeof(decimal), typeof(ValueProp), PredictedCard, typeof(CardPlay) });
#if MOD_GAME_0115_0
        if (Simulator.GetConstructor(new[] { legacy ? typeof(ICombatState) : typeof(CombatState) }) is null
#else
        if (Simulator.GetConstructor(new[] { typeof(ICombatState) }) is null
#endif
            || PredictedCard.GetConstructor(new[] { typeof(CardModel), typeof(CardModel) }) is null)
        { throw new MissingMethodException("Foreseer simulation constructors"); }
        if (legacy) { DamageResult = ReflectedMembers.Require(Type("InCombat.DamagePredictionResult"), "FromDamageHistory", Simulator); }
        foreach (var member in new[] { "State", "Rng", "StateStore" })
        { ForeseerRuntime.RequireProperty(Simulator, member); }
        if (!legacy)
        {
            Type[] damageParameters = [typeof(IReadOnlyList<Creature>), typeof(decimal), typeof(ValueProp),
                typeof(Creature), PredictedCard, typeof(CardPlay)];
#if MOD_GAME_0114_0
            damageParameters = [.. damageParameters, typeof(MegaCrit.Sts2.Core.Hooks.ModifyDamageHookType)];
#endif
            _damage = ForeseerRuntime.RequireMethod(Simulator, "Damage", typeof(IReadOnlyList<DamageResult>), damageParameters);
            UnifiedProtocol.Validate(this);
        }
        else { LegacyProtocol.Validate(this); }
    }

    public void ApplyDamage(object simulator, IReadOnlyList<Creature> targets, decimal amount,
        ValueProp props, Creature? dealer, object? source, CardPlay? play)
    {
#if MOD_GAME_0114_0
        _damage!.Invoke(simulator, [targets, amount, props, dealer, source, play, MegaCrit.Sts2.Core.Hooks.ModifyDamageHookType.All]);
#else
        _damage!.Invoke(simulator, [targets, amount, props, dealer, source, play]);
#endif
    }

    public object CreateSimulator(ICombatState state) => Activator.CreateInstance(Simulator, state)!;
    public object CreateCard(CardModel card) => Activator.CreateInstance(PredictedCard, new object?[] { card, null })!;
}
