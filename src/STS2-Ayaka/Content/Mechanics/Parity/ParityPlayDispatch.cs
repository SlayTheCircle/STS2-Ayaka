using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Mechanics.Parity;

/// <summary>单次CardPlay的固定结论及生命周期；嵌套与额外打出各有独立实例。</summary>
internal static class ParityPlayDispatch
{
    private sealed class PlayState(CardPlay play, ParityDecision decision)
    {
        public CardPlay Play { get; } = play;
        public ParityDecision Decision { get; } = decision;
        public HashSet<PowerModel> AppliedGrants { get; } = new();
    }

    private static readonly ConditionalWeakTable<Player, List<PlayState>> Active = new();
    private static readonly ConditionalWeakTable<CardPlay, Player> PlayingOwners = new();

    public static Player PlayerOf(CardPlay play)
        => PlayingOwners.TryGetValue(play, out Player? player) ? player : ParityHistory.PlayerOf(play);

    // Runs after vanilla BeforeCardPlayed and before its history entry/OnPlay.
    public static async Task Begin(CardPlay play)
    {
        Player player = play.GetPlayer();
        ParityEffects effects = ParityEligibility.For(play.Card);
        MutualBenefitPower? dual = player.Creature.GetPower<MutualBenefitPower>();
        bool suppressed = AyakaParity.IsSuppressed(player);
        if (effects == ParityEffects.None && dual is null)
        {
            return;
        }
        ParityDecision decision = ParityPreview.For(play.Card);
        PlayingOwners.Add(play, player);
        Active.GetOrCreateValue(player).Add(new PlayState(play, decision));
        if (dual is not null && (suppressed || effects != ParityEffects.None))
        {
            await PowerCmd.Remove(dual);
        }
        // Reserve the oil for this play's first executable side before nested plays can steal it.
        if ((decision.Light > 0 || decision.Heavy > 0)
            && player.Creature.GetPower<MaintenanceOilPower>() is { } oil)
        {
            await PowerCmd.Remove(oil);
        }
    }

    public static Task<int> Fires(CardPlay play, AyakaParity.HitKind kind)
        => Task.FromResult(Find(play)?.Decision.Fires(kind) ?? 0);

    public static int GrantedFires(PowerModel grant, CardModel card, CardPlay? play, bool preview)
    {
        if (preview)
        {
            return ParityPreview.For(card).Heavy;
        }
        PlayState? state = play is not null ? Find(play) : Current(card);
        if (state is null || !ReferenceEquals(state.Play.Card, card))
        {
            return 0;
        }
        int fires = state.Decision.Heavy;
        if (fires > 0)
        {
            state.AppliedGrants.Add(grant);
        }
        return fires;
    }

    public static async Task Finish(CardPlay play, PlayerChoiceContext context)
    {
        PlayState? state = Find(play);
        if (state is null)
        {
            return;
        }
        try
        {
            // One grant per play, even when damage/block hooks queried it many times.
            foreach (PowerModel grant in state.AppliedGrants.ToArray())
            {
                await ParityCounters.Register(play, context, AyakaParity.HitKind.Heavy, state.Decision.Heavy);
            }
        }
        finally
        {
            Remove(play);
        }
    }

    public static CardPlay[] Capture(Player player)
        => Active.TryGetValue(player, out var states) ? states.Select(s => s.Play).ToArray() : Array.Empty<CardPlay>();

    // OnPlayWrapper's finally also handles combat end, death and exceptions that skip AfterCardPlayed.
    public static void Cleanup(CardModel card, Player originalOwner, CardPlay[] before)
    {
        if (Active.TryGetValue(originalOwner, out var states))
        {
            foreach (PlayState state in states.Where(s => ReferenceEquals(s.Play.Card, card) && !before.Contains(s.Play)).ToArray())
            {
                PlayingOwners.Remove(state.Play);
                states.Remove(state);
            }
        }
    }

    private static PlayState? Find(CardPlay play)
        => Active.TryGetValue(PlayerOf(play), out var states)
            ? states.LastOrDefault(s => ReferenceEquals(s.Play, play)) : null;

    private static PlayState? Current(CardModel card)
    {
        if (!Active.TryGetValue(card.Owner, out var states) || states.Count == 0)
        {
            return null;
        }
        PlayState state = states[^1];
        return ReferenceEquals(state.Play.Card, card) ? state : null;
    }

    private static void Remove(CardPlay play)
    {
        if (Active.TryGetValue(PlayerOf(play), out var states))
        {
            states.RemoveAll(s => ReferenceEquals(s.Play, play));
            PlayingOwners.Remove(play);
        }
    }
}
