using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

internal static class UtilityAttackMirrors
{
    public static void Register(Dictionary<Type, Action<MirrorPlay>> handlers)
    {
        handlers.Add(typeof(BladeSurge), p => { p.Attack(); p.Choice(PileType.Hand); });
        handlers.Add(typeof(IaiDraw), p =>
        {
            p.Attack();
            p.Choice(PileType.Draw, AyakaFamilies.IsStrike); p.Choice(PileType.Discard, AyakaFamilies.IsStrike);
            p.Effect(AyakaParity.HitKind.Heavy, () => { p.Choice(PileType.Draw, AyakaFamilies.IsDefend); p.Choice(PileType.Discard, AyakaFamilies.IsDefend); });
        });
        handlers.Add(typeof(ShieldForward), p =>
        {
            p.Attack(random: p.Light > 0);
            if (p.Light > 0) { p.Choice(PileType.Hand); p.RegisterLight(); }
        });
        handlers.Add(typeof(TestTheEdge), p => p.Choice(PileType.Hand));
        handlers.Add(typeof(AssaultCover), p =>
        {
            p.Attack(); p.Draw(1);
            if (p.Light > 0 && Protocol.ReflectedMembers.Get<decimal>(Protocol.ReflectedMembers.Call(p.Session.State, "GetCreature", p.Self)!, "Block") <= 0)
            { p.Block(15); p.Choice(PileType.Hand); }
            p.RegisterLight();
        });
    }
}
