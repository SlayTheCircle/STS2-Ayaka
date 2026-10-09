using System;
using AyakaMod.Content.Integrations.RandomForeseer.State;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

// Native damage/block hooks in both versions read this only during synchronous shadow execution.
internal sealed class PredictionScope : IDisposable
{
    [ThreadStatic] private static PredictionSession? _current;
    public static PredictionSession? Current => _current;
    private readonly PredictionSession? _previous;
    public PredictionScope(PredictionSession session) { _previous = _current; _current = session; }
    public void Dispose() => _current = _previous;
    public static void Enter(object __instance, out PredictionScope __state)
        => __state = new(PredictionSession.For(__instance));
    public static Exception? Exit(Exception? __exception, PredictionScope __state)
    { __state.Dispose(); return __exception; }
}
