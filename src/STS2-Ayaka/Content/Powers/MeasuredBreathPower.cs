using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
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
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 屏息凝神(技能卡[屏息凝神]施加,本回合内):你每打出 2 张[防御]牌,就获得 1 点能量和 1 点敏捷。
/// 裁定 R7:统计本回合累计(含打出本技能之前已打出的防御)——计数走战斗史,本 Power 在
/// AfterCardPlayed(入史后)按本回合防御累计数 == 偶数阈值时发放。回合结束自移除。
/// </summary>
[RegisterPower]
public sealed class MeasuredBreathPower : AyakaPowerBase
{
    private const decimal EnergyPerPair = 1m;
    private const int DexterityPerPair = 1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Defend,
        HoverTipFactory.FromPower<DexterityPower>(),
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player || !AyakaFamilies.IsDefend(cardPlay.Card))
        {
            return;
        }
        int defendsThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.GetPlayer() == player
                && e.HappenedThisTurn(cardPlay.Card.CombatState)
                && AyakaFamilies.IsDefend(e.CardPlay.Card));
        if (defendsThisTurn > 0 && defendsThisTurn % 2 == 0)
        {
            await PlayerCmd.GainEnergy(EnergyPerPair, player);
            await PowerCmd.Apply<DexterityPower>(choiceContext, base.Owner, DexterityPerPair, base.Owner, cardPlay.Card);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(base.Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
