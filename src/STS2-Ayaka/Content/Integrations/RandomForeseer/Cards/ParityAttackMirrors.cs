using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

internal static class ParityAttackMirrors
{
    public static void Register(Dictionary<Type, Action<MirrorPlay>> handlers)
    {
        handlers.Add(typeof(GiveAndTake), p =>
        {
            // 2026-10-27 勘误:轻击段易伤改为自身获得(原给目标),不再放大后续伤害段。
            for (int i = 0; i < p.Light; i++) { p.Attack(); p.Session.AddPower<VulnerablePower>(p.Self, 1); }
            p.RegisterLight();
            for (int i = 0; i < p.Heavy; i++) { p.Block(); p.Session.AddPower<WeakPower>(p.Self, 1); }
            p.RegisterHeavy();
        });
        handlers.Add(typeof(BinghuaBurst), p =>
        {
            p.Effect(AyakaParity.HitKind.Light, () =>
            { p.Session.AddPower<WeakPower>(p.Target, (int)p.Value("WeakPower")); p.Session.AddPower<VulnerablePower>(p.Target, (int)p.Value("VulnerablePower")); });
            p.Effect(AyakaParity.HitKind.Heavy, () => p.Attack(hits: (int)p.Value("HeavyHits")));
        });
        handlers.Add(typeof(BinghuaBlossom), p =>
        {
            p.Attack(hits: BinghuaBlossom.HitCount); p.Effect(AyakaParity.HitKind.Heavy, () =>
            { p.Session.AddPower<StrengthPower>(p.Self, (int)p.Value("StrengthPower")); p.Draw((int)p.Value("Cards")); });
        });
        handlers.Add(typeof(SwordShadowBlur), p =>
        {
            p.Attack(); p.Draw((int)p.Value("Cards"));
            p.Effect(AyakaParity.HitKind.Light, () => { p.Draw(SwordShadowBlur.LightBonusDraw); p.Session.AddPower<NoDrawPower>(p.Self, 1); });
            p.Effect(AyakaParity.HitKind.Heavy, () => p.Attack(p.Value("ExtraDamage")));
        });
        handlers.Add(typeof(TechniqueStrike), p =>
        {
            p.Attack(); p.Session.AddPower<TechniqueStrikePower>(p.Self, (int)p.Value("TechniqueStrikePower"));
            if (p.Heavy > 0)
            { for (int i = 0; i < p.Heavy; i++) { p.Attack(p.Value("HeavyBonusDamage")); } p.Exhaust(); p.RegisterHeavy(); }
        });
        handlers.Add(typeof(LastStand), p =>
        {
            p.Attack(); if (p.Light > 0) { p.LoseHp((int)LastStand.LightHpLoss * p.Light); p.Exhaust(); p.RegisterLight(); } p.RegisterHeavy();
        });
        handlers.Add(typeof(CrisisResolve), p =>
        {
            p.Attack(); var drawn = p.Draw((int)p.Value("Cards"));
            if (p.Light > 0) { p.Exhaust(); p.RegisterLight(); }
            p.Effect(AyakaParity.HitKind.Heavy, () => { foreach (var card in drawn) { p.Discard(card); } });
        });
    }
}
