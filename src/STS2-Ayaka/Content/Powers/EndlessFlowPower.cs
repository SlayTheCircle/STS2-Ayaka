using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 流转不息(能力卡[流转不息]施加):每个回合你打出的第一张[打击]与第一张[防御]费用均为 0。
/// 「第一张」按战斗史本回合该系族打出数为 0 判定(费用查询发生在打出前,恰为尚未打出时)。
/// </summary>
[RegisterPower]
public sealed class EndlessFlowPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
    };

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        Player? player = base.Owner.Player;
        if (player is null || card.Owner.Creature != base.Owner || originalCost <= 0m)
        {
            return false;
        }
        bool isStrike = AyakaFamilies.IsStrike(card);
        if (!isStrike && !AyakaFamilies.IsDefend(card))
        {
            return false;
        }
        int playedThisTurn = CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.GetPlayer() == player
                && e.HappenedThisTurn(card.CombatState)
                && (isStrike ? AyakaFamilies.IsStrike(e.CardPlay.Card) : AyakaFamilies.IsDefend(e.CardPlay.Card)));
        if (playedThisTurn > 0)
        {
            return false;
        }
        modifiedCost = 0m;
        return true;
    }
}
