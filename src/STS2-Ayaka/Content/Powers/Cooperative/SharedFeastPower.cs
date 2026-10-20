using System.Collections.Generic;
using System.Threading.Tasks;
using AyakaMod.Content.Mechanics.Parity;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>绑定整次CardPlay，覆盖独立多段；嵌套攻击不会提前消费外层奖励。</summary>
[RegisterPower]
public sealed class SharedFeastPower : AyakaPowerBase
{
    private sealed class Data
    {
        public readonly List<CardPlay> Plays = new();
        public CardPlay? BoostedPlay;
        public int GrantedAmount;
    }

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override object InitInternalData() => new Data();

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner.Creature != Owner || cardPlay.Card.Type != CardType.Attack) { return Task.CompletedTask; }
        var data = GetInternalData<Data>();
        data.Plays.Add(cardPlay);
        if (data.BoostedPlay is null)
        {
            data.BoostedPlay = cardPlay;
            data.GrantedAmount = Amount;
        }
        return Task.CompletedTask;
    }

    protected override decimal ModifyDamageAdditiveCore(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? card, CardPlay? cardPlay)
    {
        if (card?.Type != CardType.Attack || card.Owner.Creature != Owner
            || (dealer != Owner && dealer?.PetOwner?.Creature != Owner) || !props.IsPoweredAttack()) { return 0m; }
        var data = GetInternalData<Data>();
        if (ParityDamageQueryPatch.IsPreview) { return Amount; }
        if (data.Plays.Count == 0 || data.Plays[^1] != data.BoostedPlay
            || data.BoostedPlay?.Card != card || (cardPlay is not null && cardPlay != data.BoostedPlay)) { return 0m; }
        return data.GrantedAmount;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var data = GetInternalData<Data>();
        data.Plays.Remove(cardPlay);
        if (data.BoostedPlay != cardPlay) { return; }
        int spent = data.GrantedAmount;
        data.BoostedPlay = null;
        data.GrantedAmount = 0;
        await PowerCmd.ModifyAmount(choiceContext, this, -spent, null, null);
    }
}
