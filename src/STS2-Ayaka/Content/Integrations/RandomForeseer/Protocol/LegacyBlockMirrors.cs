using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Integrations.RandomForeseer.Mechanics;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Relics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Register the reviewed Heron mirror in old dispatch, with rollback on initialization failure.</summary>
internal static class LegacyBlockMirrors
{
    private static IDictionary? _handlers;
    private static readonly Dictionary<Type, object?> Previous = new();
    public static void Validate(ForeseerBindings b)
    {
        var context = b.Type("InCombat.Hooks.BlockHookContext");
        var registry = b.Type("Common.Hooks.HookRegistry`1").MakeGenericType(context);
        if (registry.GetMethod("Register", ReflectedMembers.All) is not { IsGenericMethodDefinition: true }
            || registry.GetField("_handlers", ReflectedMembers.All) is null
            || b.Type("InCombat.Hooks.BlockHooks").GetField("AfterBlockGainedRegistry", ReflectedMembers.All) is null)
        { throw new MissingMemberException("legacy block hook registry"); }
    }
    public static void Install(Harmony _, ForeseerBindings b)
    {
        var registry = b.Type("InCombat.Hooks.BlockHooks").GetField("AfterBlockGainedRegistry", ReflectedMembers.All)!.GetValue(null)!;
        var context = b.Type("InCombat.Hooks.BlockHookContext");
        _handlers = (IDictionary)registry.GetType().GetField("_handlers", ReflectedMembers.All)!.GetValue(registry)!;
        Register(typeof(HeronHairpin), context, registry);
        Register(typeof(HeronFan), context, registry);
    }
    private static void Register(Type modelType, Type contextType, object registry)
    {
        var model = Expression.Parameter(modelType, "model");
        var context = Expression.Parameter(contextType, "context");
        Action<AbstractModel, object> callback = Mirror;
        var body = Expression.Invoke(Expression.Constant(callback), Expression.Convert(model, typeof(AbstractModel)), Expression.Convert(context, typeof(object)));
        var handler = Expression.Lambda(typeof(Action<,>).MakeGenericType(modelType, contextType), body, model, context).Compile();
        Previous.Add(modelType, _handlers!.Contains(modelType) ? _handlers[modelType] : null);
        registry.GetType().GetMethod("Register", ReflectedMembers.All)!.MakeGenericMethod(modelType).Invoke(registry, new object[] { handler });
    }
    private static void Mirror(AbstractModel model, object context)
        => MechanicMirrors.HeronBlock(PredictionSession.For(ReflectedMembers.Get(context, "Simulator")!), (HeronTrinketBase)model,
            ReflectedMembers.Get<Creature>(context, "Creature"), ReflectedMembers.Get<decimal>(context, "Amount"));
    public static void Restore()
    {
        if (_handlers is null) { return; }
        foreach (var pair in Previous)
        { if (pair.Value is null) { _handlers.Remove(pair.Key); } else { _handlers[pair.Key] = pair.Value; } }
        Previous.Clear(); _handlers = null;
    }
}
