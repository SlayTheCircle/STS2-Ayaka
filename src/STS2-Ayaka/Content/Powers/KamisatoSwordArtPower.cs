using System.Linq;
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
/// 神里剑道(能力卡[神里剑道]施加):你每合计打出 3 张[打击]或[防御],抽 1 张牌;
/// 每合计打出 3 张[冰华]或[霜风],恢复 1 点能量。
/// 计数走战斗史全场累计(含本能力入场前),读档安全;阈值在打出第 3/6/9…张时结算。
/// </summary>
[RegisterPower]
public sealed class KamisatoSwordArtPower : AyakaPowerBase
{
    private const int Threshold = 3;
    private const int CardsDrawn = 1;
    private const decimal EnergyRecovered = 1m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player)
        {
            return;
        }
        int strikesOrDefends = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.GetPlayer() == player
                && (AyakaFamilies.IsStrike(e.CardPlay.Card) || AyakaFamilies.IsDefend(e.CardPlay.Card)));
        if (strikesOrDefends > 0 && strikesOrDefends % Threshold == 0)
        {
            await CardPileCmd.Draw(choiceContext, CardsDrawn, player);
        }
        int binghuaOrFrostwind = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.GetPlayer() == player
                && (AyakaFamilies.IsBinghua(e.CardPlay.Card) || AyakaFamilies.IsFrostwind(e.CardPlay.Card)));
        if (binghuaOrFrostwind > 0 && binghuaOrFrostwind % Threshold == 0)
        {
            await PlayerCmd.GainEnergy(EnergyRecovered, player);
        }
    }
}
