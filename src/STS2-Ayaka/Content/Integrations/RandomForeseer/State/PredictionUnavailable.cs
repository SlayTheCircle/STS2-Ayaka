using System;

namespace AyakaMod.Content.Integrations.RandomForeseer.State;

// Expected incomplete path: clear this forecast, never execute live OnPlay or present an invented zero.
internal sealed class PredictionUnavailable(string reason) : Exception(reason);
