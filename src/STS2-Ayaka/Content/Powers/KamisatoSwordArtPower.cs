using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Linq;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>本场累计每3/2张对应系族牌分别抽牌/回能；升级取较低阈值，施加时不补发历史奖励。</summary>
[RegisterPower]
public sealed class KamisatoSwordArtPower : AyakaPowerBase
{
    public const int BaseThreshold = 3;
    public const int UpgradedThreshold = 2;
    public int TriggerThreshold => Amount == UpgradedThreshold ? UpgradedThreshold : BaseThreshold;
    private const int CardsDrawn = 1;
    private const decimal EnergyRecovered = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => new[] { new IntVar("Threshold", BaseThreshold) };

    public override LocString Description
    {
        get
        {
            LocString description = base.Description;
            description.Add("Threshold", TriggerThreshold);
            return description;
        }
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    /// <summary>不叠加奖励；升级的较低阈值覆盖基础，后续基础不会降级已有能力。</summary>
    public static async Task ApplyBest(PlayerChoiceContext context, Creature owner, int threshold, CardModel source)
    {
        var existing = owner.GetPower<KamisatoSwordArtPower>();
        if (existing is null)
        {
            await PowerCmd.Apply<KamisatoSwordArtPower>(context, owner, threshold, owner, source);
        }
        else if (threshold < existing.TriggerThreshold)
        {
            await PowerCmd.ModifyAmount(context, existing, threshold - existing.Amount, owner, source);
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
        AyakaFamilyHoverTips.Binghua,
        AyakaFamilyHoverTips.Frostwind,
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || AyakaParity.PlayerOf(cardPlay) != player)
        {
            return;
        }
        if (EarnsReward(cardPlay, player, IsStrikeOrDefend, TriggerThreshold))
        {
            await CardPileCmd.Draw(choiceContext, CardsDrawn, player);
        }
        if (EarnsReward(cardPlay, player, IsBinghuaOrFrostwind, TriggerThreshold))
        {
            await PlayerCmd.GainEnergy(EnergyRecovered, player);
        }
    }

    private static bool IsStrikeOrDefend(CardModel card)
        => AyakaFamilies.IsStrike(card) || AyakaFamilies.IsDefend(card);

    private static bool IsBinghuaOrFrostwind(CardModel card)
        => AyakaFamilies.IsBinghua(card) || AyakaFamilies.IsFrostwind(card);

    private static bool EarnsReward(CardPlay play, Player player, System.Func<CardModel, bool> family, int threshold)
    {
        if (!family(play.Card))
        {
            return false;
        }
        // Stop at this exact play: nested auto-plays may already have appended newer entries.
        int count = 0;
        foreach (CardPlayStartedEntry entry in CombatManager.Instance.History.CardPlaysStarted)
        {
            if (entry.Actor.Player == player && family(entry.CardPlay.Card))
            {
                count++;
            }
            if (ReferenceEquals(entry.CardPlay, play))
            {
                return count > 0 && count % threshold == 0;
            }
        }
        return false;
    }

}
