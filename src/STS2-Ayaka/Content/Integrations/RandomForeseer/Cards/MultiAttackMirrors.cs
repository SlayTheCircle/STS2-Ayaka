using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

internal static class MultiAttackMirrors
{
    public static void Register(Dictionary<Type, Action<MirrorPlay>> handlers)
    {
        handlers.Add(typeof(TwinSpiralStab), p => p.Attack(hits: TwinSpiralStab.HitCount));
        handlers.Add(typeof(TangleSlash), p => { p.Attack(hits: TangleSlash.HitCount); p.Session.AddPower<StrengthPower>(p.Self, -(int)TangleSlash.TemporaryStrengthLoss); });
        handlers.Add(typeof(FrostwindExtinction), p => p.Attack(hits: (int)p.Value("Hits"), all: true));
        handlers.Add(typeof(FroststormSweep), p =>
        {
            var enemies = p.Session.Enemies(p.Card.Owner); p.Attack(all: true);
            foreach (var enemy in enemies) { p.Session.AddPower<VulnerablePower>(enemy, (int)p.Value("VulnerablePower")); }
        });
        handlers.Add(typeof(AshfallSweep), p => p.Attack(p.Value("ExtraDamage"), p.Session.Pile(p.Card.Owner, PileType.Exhaust).Count));
        handlers.Add(typeof(FrostwindReturn), p => p.Attack(p.Value("ExtraDamage"),
            p.Session.Pile(p.Card.Owner, PileType.Exhaust).Count(c => State.PredictionSession.Preview(c) is FrostveilGate), all: true));
        handlers.Add(typeof(SnowshadeStorm), p => p.Attack(p.Value("CalculationBase") + p.Value("ExtraDamage")
            * p.Session.Pile(p.Card.Owner, PileType.Hand).Count(c => State.PredictionSession.Preview(c) is FrostveilGate)));
        // CalculatedDamage.Calculate returns raw calculated damage; the native damage pipeline adds modifiers once.
        handlers.Add(typeof(ShatterShackles), p => p.Attack(p.Value("CalculationBase") + p.Value("ExtraDamage") * p.Session.Powers.Amount<VulnerablePower>(p.Target)));
        handlers.Add(typeof(EdgeUnsheathed), p =>
        {
            int hits = p.Session.Powers.Amount<VulnerablePower>(p.Target); p.Attack(); p.Attack(p.Value("ExtraDamage"), hits);
        });
        handlers.Add(typeof(BinghuaStrike), p =>
        {
            bool had = p.Session.Powers.Amount<VulnerablePower>(p.Target) > 0;
            p.Attack(); p.Session.AddPower<VulnerablePower>(p.Target, 1);
            if (had) { p.Attack(p.Value("ExtraDamage")); p.Session.AddPower<VulnerablePower>(p.Target, 1); }
        });
        handlers.Add(typeof(FrozenExpanse), p => { p.Attack(hits: X(p) + FrozenExpanse.HeavyBonusHits * p.Heavy, all: true); p.RegisterHeavy(); });
        handlers.Add(typeof(BlizzardBlind), p =>
        { if (p.Damage > 0) { p.Attack(hits: X(p) + (int)p.Value("LightBonusHits") * p.Light - p.Heavy); } p.RegisterLight(); p.RegisterHeavy(); });
        handlers.Add(typeof(TotalOffensive), p =>
        {
            int defends = p.Session.CountFamily(p.Card.Owner, AyakaFamilies.IsDefend);
            for (int i = 0; i < p.Light; i++) { p.Attack(p.Value("LightDamagePerDefend"), defends); }
            p.RegisterLight();
            int strikes = p.Session.CountFamily(p.Card.Owner, AyakaFamilies.IsStrike);
            for (int i = 0; i < p.Heavy; i++) { p.Attack(p.Value("HeavyDamagePerStrike"), strikes); }
            p.RegisterHeavy();
        });
    }
    private static int X(MirrorPlay p)
    {
        if (p.Session.Bindings.Legacy) { return MegaCrit.Sts2.Core.Hooks.Hook.ModifyXValue(p.Session.Combat, p.Card, p.Card.EnergyCost.CapturedXValue); }
        return (int)p.Session.Bindings.Type("InCombat.Mirrors.HookMirrors")
            .GetMethod("ModifyXValue", Protocol.ReflectedMembers.All)!.Invoke(null,
                new object[] { p.Session.Simulator, p.Card, p.Card.EnergyCost.CapturedXValue })!;
    }
}
