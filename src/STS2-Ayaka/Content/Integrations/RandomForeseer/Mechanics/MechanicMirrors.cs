using System;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;
using AyakaMod.Content.Relics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Mechanics;

/// <summary>Only prediction-relevant custom hooks; vanilla mirrors retain their own dispatch.</summary>
internal static class MechanicMirrors
{
    public static bool Invoke(AbstractModel listener, object context, MethodBase __originalMethod)
    {
        if (listener.GetType().Assembly != typeof(ModEntry).Assembly) { return true; }
        var hook = __originalMethod.DeclaringType!.Name;
        var methodName = hook[..^"Mirrors".Length];
        if (listener.GetType().GetMethod(methodName, ReflectedMembers.All)?.DeclaringType?.Assembly != typeof(ModEntry).Assembly) { return true; }
        var session = PredictionSession.For(ReflectedMembers.Get(context, "Simulator")!);
        if (listener is HeronTrinketBase relic)
        {
            if (hook == "AfterBlockGainedMirrors")
            { HeronBlock(session, relic, ReflectedMembers.Get<Creature>(context, "Creature"), ReflectedMembers.Get<decimal>(context, "Amount")); }
            else if (hook == "AfterDamageGivenMirrors")
            { HeronHit(session, relic, ReflectedMembers.Get<Creature?>(context, "Dealer"), ReflectedMembers.Get<Creature>(context, "Target"),
                ReflectedMembers.Get<MegaCrit.Sts2.Core.ValueProps.ValueProp>(context, "Props"), ReflectedMembers.Get(context, "Source")); }
            return false; // The before/after card hooks only refresh the relic badge.
        }
        if (listener is FrostvowPower frostvow && hook is "AfterCardGeneratedForCombatMirrors" or "AfterCardExhaustedMirrors")
        {
            var source = ReflectedMembers.Get(context, "Card")!;
            var card = PredictionSession.Preview(source);
            if (card.Type == CardType.Status && card.Owner.Creature == frostvow.Owner && session.RandomEnemy(card.Owner) is { } enemy)
            { session.AddPower<VulnerablePower>(enemy, frostvow.Amount); }
            return false;
        }
        if (listener is CautiousDecisionPower cautious && hook == "AfterCardDrawnMirrors")
        {
            var card = PredictionSession.Preview(ReflectedMembers.Get(context, "Card")!);
            int amount = session.Powers.Amount<CautiousDecisionPower>(cautious.Owner);
            if (card.Owner.Creature == cautious.Owner && amount > 0)
            {
                card.AddKeyword(CardKeyword.Exhaust); card.AddKeyword(CardKeyword.Ethereal);
                session.Powers.Set<CautiousDecisionPower>(cautious.Owner, amount - 1);
            }
            return false;
        }
        if (listener is KamisatoSwordArtPower && hook == "AfterCardPlayedMirrors")
        {
            var play = ReflectedMembers.Get<CardPlay>(context, "CardPlay");
            var power = (PowerModel)listener;
            if (play.GetPlayer().Creature != power.Owner) { return false; }
            var mirror = new Cards.MirrorPlay(session, ReflectedMembers.Get(context, "Card")!, play);
            if ((AyakaFamilies.IsStrike(play.Card) || AyakaFamilies.IsDefend(play.Card))
                && session.CountFamily(play.GetPlayer(), c => AyakaFamilies.IsStrike(c) || AyakaFamilies.IsDefend(c), false) % 2 == 0)
            { mirror.Draw(1); }
            if ((AyakaFamilies.IsBinghua(play.Card) || AyakaFamilies.IsFrostwind(play.Card))
                && session.CountFamily(play.GetPlayer(), c => AyakaFamilies.IsBinghua(c) || AyakaFamilies.IsFrostwind(c), false) % 2 == 0)
            { ReflectedMembers.Call(session.Simulator, "GainEnergy", play.GetPlayer(), 1m); }
            return false;
        }
        if (listener is FrostwindWardPower ward && hook == "AfterCardPlayedMirrors")
        {
            var play = ReflectedMembers.Get<CardPlay>(context, "CardPlay");
            if (play.GetPlayer().Creature == ward.Owner && AyakaFamilies.IsFrostwind(play.Card))
            { new Cards.MirrorPlay(session, ReflectedMembers.Get(context, "Card")!, play).Block(ward.Amount); }
            return false;
        }
        if (listener is FrostwindGritPower grit && hook == "AfterCardPlayedMirrors")
        {
            var play = ReflectedMembers.Get<CardPlay>(context, "CardPlay");
            if (play.GetPlayer().Creature == grit.Owner && AyakaFamilies.IsFrostwind(play.Card)
                && session.Pile(play.GetPlayer(), PileType.Hand).Count > 0)
            { throw new PredictionUnavailable("player selection is unresolved"); }
            return false;
        }
        // These hooks can select cards, cause damage, generate cards, or mutate persistent growth.
        // The root forecast is withheld instead of invoking live methods or guessing a choice.
        throw new PredictionUnavailable("unmodeled custom hook: " + listener.GetType().Name + "." + hook);
    }
    internal static void HeronBlock(PredictionSession session, HeronTrinketBase relic, Creature creature, decimal amount)
    {
        if (creature != relic.Owner.Creature || amount <= 0 || session.BlockTriggered.Contains(relic)
            || relic.BlockTriggeredThisRound
            || CombatManager.Instance.History.Entries.OfType<BlockGainedEntry>().Any(e => e.Receiver == creature && e.HappenedThisTurn(session.Combat)))
        { return; }
        session.BlockTriggered.Add(relic);
        session.AddPower<StrengthPower>(creature, relic is HeronFan ? 3 : 1);
    }
    internal static void HeronHit(PredictionSession session, HeronTrinketBase relic, Creature? dealer, Creature target,
        MegaCrit.Sts2.Core.ValueProps.ValueProp props, object? source)
    {
        if (dealer != relic.Owner.Creature || target.IsPlayer || !props.IsPoweredAttack()
            || source is null || ReflectedMembers.Get<CardModel>(source, "Preview").Type != CardType.Attack
            || session.HitTriggered.Contains(relic) || relic.HitTriggeredThisRound
            || CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>().Any(e => e.Dealer == dealer && e.Result.Props.IsPoweredAttack() && e.HappenedThisTurn(session.Combat)))
        { return; }
        session.HitTriggered.Add(relic);
        session.AddPower<DexterityPower>(dealer, relic is HeronFan ? 3 : 1);
    }
}
