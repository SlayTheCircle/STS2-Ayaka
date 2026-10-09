using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Reflection;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>Cached reflection limited to the two validated internal protocols.</summary>
internal static class ReflectedMembers
{
    internal const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
    private static readonly ConcurrentDictionary<(Type, string), PropertyInfo> Properties = new();
    private static readonly ConcurrentDictionary<(Type, string, string), MethodInfo> Methods = new();

    public static object? Get(object value, string name)
        => Properties.GetOrAdd((value.GetType(), name), k => k.Item1.GetProperty(k.Item2, All)
            ?? throw new MissingMemberException(k.Item1.FullName, k.Item2)).GetValue(value);
    public static T Get<T>(object value, string name)
    {
        object? found = Get(value, name);
        return found is T typed ? typed : found is null ? default! : (T)Convert.ChangeType(found, typeof(T));
    }

    public static object? Call(object value, string name, params object?[] args)
    {
        var key = (value.GetType(), name, string.Join("|", args.Select(a => a?.GetType().FullName ?? "null")));
        var method = Methods.GetOrAdd(key, _ => value.GetType().GetMethods(All).SingleOrDefault(m =>
            m.Name == name && !m.ContainsGenericParameters && m.GetParameters().Length == args.Length
            && m.GetParameters().Zip(args).All(p => p.Second is null
                ? !p.First.ParameterType.IsValueType : p.First.ParameterType.IsInstanceOfType(p.Second)))
            ?? throw new MissingMethodException(value.GetType().FullName, name + "(" + key.Item3 + ")"));
        return method.Invoke(value, args);
    }

    public static MethodInfo Require(Type type, string name, params Type[] parameters)
        => type.GetMethod(name, All, null, parameters, null)
            ?? throw new MissingMethodException(type.FullName, name);
}
