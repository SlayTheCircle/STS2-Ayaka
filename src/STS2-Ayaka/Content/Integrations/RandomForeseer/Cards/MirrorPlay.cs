using System;
using System.Collections;
using System.Linq;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

/// <summary>Card flows emit raw commands into a native simulator, never call live OnPlay.</summary>
internal sealed class MirrorPlay(PredictionSession session, object predictedCard, CardPlay play)
{
    public PredictionSession Session { get; } = session;
    public object PredictedCard { get; } = predictedCard;
    public CardPlay Play { get; } = play;
    public CardModel Card => Play.Card;
    public Creature Self => Card.Owner.Creature;
    public Creature Target => Play.Target ?? throw new PredictionUnavailable("missing attack target");
    public PredictedPlay Decision => Session.Begin(Play);
    public int Light => Decision.Decision.Light;
    public int Heavy => Decision.Decision.Heavy;
    public decimal Value(string name) => Card.DynamicVars[name].BaseValue;
    public decimal Damage => Card is UnexpectedBlow ? UnexpectedBlow.CalculateDamage(Value("Damage"), Light, Session.Parity(Card.Owner).Triggers)
        : Card.DynamicVars.Damage is ParityDamageVar parity ? parity.Adjust(Card, Light, Heavy) : Value("Damage");
    public void Attack(decimal? amount = null, int hits = 1, Creature? target = null, bool all = false, bool random = false)
    {
        if (hits <= 0) { return; }
        var command = DamageCmd.Attack(amount ?? Damage).FromCard(Card, Play).WithHitCount(hits);
        if (random) { command.TargetingRandomOpponents(Session.Combat); }
        else if (all) { command.TargetingAllOpponents(Session.Combat); }
        else { command.Targeting(target ?? Target); }
        if (Session.Bindings.Legacy) { LegacyAttack.Execute(this, command, amount ?? Damage, hits, target, all, random); }
        else { Session.Bindings.ExecuteAttack.Invoke(Session.Simulator, new object[] { command }); }
    }
    public void Block(decimal? amount = null)
    {
        using var scope = new PredictionScope(Session);
        var args = Session.Bindings.Legacy
            ? new object?[] { Self, amount ?? Value("Block"), ValueProp.Move, PredictedCard }
            : new object?[] { Self, amount ?? Value("Block"), ValueProp.Move, PredictedCard, Play };
        var granted = (decimal)Session.Bindings.GainBlock.Invoke(Session.Simulator, args)!;
        if (Session.Bindings.Legacy) { Mechanics.MechanicLegacy.Block(Session, Self, granted); }
    }
    public object[] Draw(int count)
    {
        if (Session.Powers.Amount<MegaCrit.Sts2.Core.Models.Powers.NoDrawPower>(Self) > 0) { return Array.Empty<object>(); }
        if (Session.Bindings.Legacy)
        {
            var before = Session.Pile(Card.Owner, PileType.Hand).ToHashSet();
            ReflectedMembers.Call(Session.Simulator, "Draw", Card.Owner, count);
            return Session.Pile(Card.Owner, PileType.Hand).Where(c => !before.Contains(c)).ToArray();
        }
        return ((IEnumerable)ReflectedMembers.Call(Session.Simulator, "Draw", Card.Owner, count, false)!).Cast<object>().ToArray();
    }
    public void RegisterLight() => Session.Register(Card, AyakaParity.HitKind.Light, Light);
    public void RegisterHeavy() => Session.Register(Card, AyakaParity.HitKind.Heavy, Heavy);
    public void Effect(AyakaParity.HitKind kind, Action effect)
    {
        int count = kind == AyakaParity.HitKind.Light ? Light : Heavy;
        for (int i = 0; i < count; i++) { effect(); Session.Register(Card, kind, 1); }
    }
    public void Choice(PileType pile, Func<CardModel, bool>? filter = null)
    {
        if (Session.Pile(Card.Owner, pile).Select(PredictionSession.Preview).Any(c => filter?.Invoke(c) ?? true))
        { throw new PredictionUnavailable("player selection is unresolved"); }
    }
    public void Exhaust(object? card = null)
    {
        if (Session.Bindings.Legacy)
        {
            var source = card ?? PredictedCard;
            if (Session.Pile(Card.Owner, PileType.Exhaust).Contains(source)) { return; }
            var player = ReflectedMembers.Call(Session.State, "GetPlayerCombatState", Card.Owner)!;
            ReflectedMembers.Call(ReflectedMembers.Get(player, "Hand")!, "Remove", source);
            ReflectedMembers.Call(ReflectedMembers.Get(player, "ExhaustPile")!, "Add", source);
            ReflectedMembers.Call(Session.Simulator, "RunAfterCardExhaustedHooks", Card.Owner, source, false);
            return;
        }
        ReflectedMembers.Call(Session.Simulator, "Exhaust", card ?? PredictedCard, false);
    }
    public void Discard(object card)
    {
        if (!Session.Bindings.Legacy) { ReflectedMembers.Call(Session.Simulator, "Discard", card); return; }
        var player = ReflectedMembers.Call(Session.State, "GetPlayerCombatState", Card.Owner)!;
        if ((bool)ReflectedMembers.Call(ReflectedMembers.Get(player, "Hand")!, "Remove", card)!)
        {
            ReflectedMembers.Call(ReflectedMembers.Get(player, "DiscardPile")!, "Add", card);
            ReflectedMembers.Call(Session.Simulator, "RunAfterCardDiscardedHooks", card);
        }
    }
    public void LoseHp(int amount)
    {
        if (amount <= 0) { return; }
        if (Session.Bindings.Legacy)
        {
            using var source = (IDisposable)ReflectedMembers.Call(Session.Simulator, "PushSource", Card)!;
            ReflectedMembers.Call(Session.Simulator, "Damage", new[] { Self }, (decimal)amount,
                ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, PredictedCard);
            return;
        }
        ReflectedMembers.Call(Session.Simulator, "Damage", new[] { Self }, (decimal)amount,
            ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, PredictedCard, Play);
    }
    public void Heal(int amount)
    {
        if (!Session.Bindings.Legacy) { ReflectedMembers.Call(Session.Simulator, "Heal", Self, (decimal)amount); }
    }
    public void Gates(int count, PileType pile = PileType.Hand)
    {
        if (count <= 0) { return; }
        if (Session.Bindings.Legacy)
        {
            if (Session.Powers.Amount<Content.Powers.FrostvowPower>(Self) > 0)
            { throw new PredictionUnavailable("legacy generated-status feedback is not modeled"); }
            var factory = Session.Bindings.Type("Common.PredictionUtils").GetMethod("CreateCard", ReflectedMembers.All)!;
            for (int i = 0; i < count; i++)
            {
                var detached = (CardModel)factory.Invoke(null, new object[] { ModelDb.Card<FrostveilGate>(), Card.Owner })!;
                var generated = Session.Bindings.CreateCard(detached);
                if (pile == PileType.Hand) { ReflectedMembers.Call(Session.Simulator, "AddToHand", Card.Owner, generated); }
                else { throw new PredictionUnavailable("legacy generated-card destination is not modeled"); }
            }
            return;
        }
        var method = Session.Bindings.Simulator.GetMethods(ReflectedMembers.All).Single(m => m.Name == "AddToCombat" && m.IsGenericMethodDefinition);
        method.MakeGenericMethod(typeof(FrostveilGate)).Invoke(Session.Simulator, new object?[] { Self, pile, count, Card.Owner, CardPilePosition.Bottom });
    }
}
