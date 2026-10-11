using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

internal static class DirectAttackMirrors
{
    public static void Register(Dictionary<Type, Action<MirrorPlay>> handlers)
    {
        handlers.Add(typeof(AyakaDefend), p => { p.Block(); p.Session.AddPower<StrengthPower>(p.Self, p.Heavy); p.RegisterHeavy(); });
        handlers.Add(typeof(FrostwindHowl), p => { p.Block(); p.Draw(2); });
        handlers.Add(typeof(AyakaStrike), p => { p.Attack(); p.Session.AddPower<VulnerablePower>(p.Target, p.Light); p.RegisterLight(); });
        handlers.Add(typeof(BinghuaBloom), p => { p.Attack(); p.Session.AddPower<StrengthPower>(p.Self, p.Heavy); p.RegisterHeavy(); });
        handlers.Add(typeof(BinghuaSuburi), p => { p.Attack(); p.Effect(AyakaParity.HitKind.Heavy,
            () => p.Session.AddPower<FrostwindWardPower>(p.Self, (int)p.Value("FrostwindWardPower"))); });
        handlers.Add(typeof(BladeSpineBlow), p => { p.Attack(); p.Session.AddPower<WeakPower>(p.Target, (int)p.Value("WeakPower")); });
        handlers.Add(typeof(FrostwindGrit), p => { p.Block(); p.Attack(); p.Session.AddPower<FrostwindGritPower>(p.Self, 1); });
        handlers.Add(typeof(SkyCleaver), p => { p.Attack(); p.Block(); });
        handlers.Add(typeof(SwordFlurry), p =>
        {
            p.Attack();
            if (p.Heavy > 0)
            {
                for (int i = 0; i < p.Heavy; i++)
                { p.Session.AddPower<SwordFlurryPower>(p.Self, (int)p.Value("SwordFlurryPower")); }
                if (!p.Session.Pile(p.Card.Owner, PileType.Exhaust).Contains(p.PredictedCard)) { p.Exhaust(); }
                p.RegisterHeavy();
            }
        });
        handlers.Add(typeof(FrostguardSlash), p => { p.Attack(); p.Gates(p.Light); p.RegisterLight(); });
        handlers.Add(typeof(CautiousDecision), p =>
        {
            p.Attack(); p.Session.AddPower<CautiousDecisionPower>(p.Self, (int)p.Value("LightCards") * p.Light); p.RegisterLight();
            p.Heal((int)p.Value("Heal") * p.Heavy); p.RegisterHeavy();
        });
        handlers.Add(typeof(UnexpectedBlow), p =>
        {
            p.Attack(); p.RegisterLight();
            if (!p.Session.Bindings.Legacy) { Protocol.ReflectedMembers.Call(p.Session.Simulator, "LoseEnergy", p.Card.Owner, (decimal)p.Heavy); }
            p.RegisterHeavy();
        });
    }
}
