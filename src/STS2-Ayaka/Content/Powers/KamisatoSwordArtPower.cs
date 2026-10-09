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

/// <summary>
/// 神里剑道(能力卡[神里剑道]施加):你每合计打出 2 张[打击]或[防御],抽 1 张牌;
/// 每合计打出 2 张[冰华]或[霜风],恢复 1 点能量。
/// 计数走战斗史全场累计(含本能力入场前),读档安全;阈值在打出第 2/4/6…张时结算。
/// </summary>
[RegisterPower]
public sealed class KamisatoSwordArtPower : AyakaPowerBase
{
    public const int Threshold = 2;
    private const int CardsDrawn = 1;
    private const decimal EnergyRecovered = 1m;

    protected override IEnumerable<DynamicVar> CanonicalVars => new[] { new IntVar("Threshold", Threshold) };

    public override LocString Description
    {
        get
        {
            LocString description = base.Description;
            description.Add("Threshold", Threshold);
            return description;
        }
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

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
        if (EarnsReward(cardPlay, player, IsStrikeOrDefend))
        {
            await CardPileCmd.Draw(choiceContext, CardsDrawn, player);
        }
        if (EarnsReward(cardPlay, player, IsBinghuaOrFrostwind))
        {
            await PlayerCmd.GainEnergy(EnergyRecovered, player);
        }
    }

    private static bool IsStrikeOrDefend(CardModel card)
        => AyakaFamilies.IsStrike(card) || AyakaFamilies.IsDefend(card);

    private static bool IsBinghuaOrFrostwind(CardModel card)
        => AyakaFamilies.IsBinghua(card) || AyakaFamilies.IsFrostwind(card);

    private static bool EarnsReward(CardPlay play, Player player, System.Func<CardModel, bool> family)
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
                return count > 0 && count % Threshold == 0;
            }
        }
        return false;
    }

}
