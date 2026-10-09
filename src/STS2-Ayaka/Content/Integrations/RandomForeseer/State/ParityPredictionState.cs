using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.State;

internal sealed class PredictedPlay(CardPlay play, ParityDecision decision)
{
    public CardPlay Play { get; } = play;
    public ParityDecision Decision { get; } = decision;
    public bool Finished { get; set; }
    public bool DamageGrantUsed { get; set; }
    public bool BlockGrantUsed { get; set; }
}

/// <summary>Owner-local turn counters and immutable decisions for each simulated CardPlay.</summary>
internal sealed class ParityPredictionState(Player owner)
{
    public int Light { get; private set; } = ParityCounters.Read(owner, AyakaParity.HitKind.Light);
    public int Heavy { get; private set; } = ParityCounters.Read(owner, AyakaParity.HitKind.Heavy);
    public int Triggers => Light + Heavy;
    public List<CardPlay> Started { get; } = new();
    private readonly Dictionary<CardPlay, PredictedPlay> _plays = new();

    public PredictedPlay Begin(CardPlay play, ShadowPowers powers)
    {
        if (_plays.TryGetValue(play, out var existing)) { return existing; }
        var effects = (play.Card as AyakaCardBase)?.NativeParityEffects ?? ParityEffects.None;
        if (AyakaFamilies.IsStrike(play.Card) && play.Card.Type == CardType.Attack && powers.Amount<BladeResolvePower>(owner.Creature) > 0)
        { effects |= ParityEffects.Heavy; }
        if (AyakaFamilies.IsDefend(play.Card) && play.Card.GainsBlock && powers.Amount<WeakPointDefensePower>(owner.Creature) > 0)
        { effects |= ParityEffects.Heavy; }
        var kind = (Started.Count & 1) == 0 ? AyakaParity.NextHitKind(owner)
            : AyakaParity.NextHitKind(owner) == AyakaParity.HitKind.Light ? AyakaParity.HitKind.Heavy : AyakaParity.HitKind.Light;
        bool suppressed = powers.Amount<HeronDanceVeilPower>(owner.Creature) > 0;
        bool dual = powers.Amount<MutualBenefitPower>(owner.Creature) > 0;
        var decision = ParityDecision.Calculate(effects, kind, suppressed, dual,
            powers.Amount<MaintenanceOilPower>(owner.Creature) > 0,
            powers.Amount<BladeEchoPower>(owner.Creature) > 0 && Heavy == 0);
        if (dual && (suppressed || effects != ParityEffects.None)) { powers.Set<MutualBenefitPower>(owner.Creature, 0); }
        if (decision.Light > 0 || decision.Heavy > 0) { powers.Set<MaintenanceOilPower>(owner.Creature, 0); }
        Started.Add(play);
        var result = new PredictedPlay(play, decision);
        _plays.Add(play, result);
        return result;
    }

    public PredictedPlay? Find(CardPlay? play) => play is not null && _plays.TryGetValue(play, out var value) ? value : null;
    public int Increment(AyakaParity.HitKind kind) => kind == AyakaParity.HitKind.Light ? ++Light : ++Heavy;
}
