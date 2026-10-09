using System;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.Integrations.RandomForeseer.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.Mechanics;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Integrations.RandomForeseer.Protocol;

/// <summary>The legacy Execute method is a stub. Emit actual native Damage calls per hit instead.</summary>
internal static class LegacyAttack
{
    public static void Execute(MirrorPlay play, AttackCommand command, decimal amount, int hits, Creature? target, bool all, bool random)
    {
        var session = play.Session;
        using var scope = new PredictionScope(session);
        using var source = (IDisposable)ReflectedMembers.Call(session.Simulator, "PushSource", play.Card)!;
        if (play.Card.Enchantment is not null || play.Card.Affliction is not null)
        { throw new PredictionUnavailable("legacy enchantment/affliction play hooks are not modeled"); }
        // Read-only hit modifiers (including ForThePeople) preserve native listener order.
        foreach (var listener in session.Powers.Overlay(session.Combat.IterateHookListeners()))
        { hits = listener.ModifyAttackHitCount(command, hits); }
        for (int i = 0; i < hits && session.Alive(play.Self); i++)
        {
            IReadOnlyList<Creature> targets;
            if (random) { var picked = session.RandomEnemy(play.Card.Owner); targets = picked is null ? Array.Empty<Creature>() : new[] { picked }; }
            else if (all) { targets = session.Enemies(play.Card.Owner); }
            else { targets = new[] { target ?? play.Target }.Where(session.Alive).ToArray(); }
            if (targets.Count == 0) { break; }
            var results = (IReadOnlyList<DamageResult>)ReflectedMembers.Call(session.Simulator, "Damage", targets, amount,
                command.DamageProps, play.Self, play.PredictedCard)!;
            foreach (var result in results) { MechanicLegacy.Hit(session, play.Self, result.Receiver, command.DamageProps, play.PredictedCard); }
        }
        // Vigor belongs to one AttackCommand, not one hit. Shadow consumption never removes the live power.
        if (session.Powers.Amount<VigorPower>(play.Self) > 0) { session.Powers.Set<VigorPower>(play.Self, 0); }
    }
}
