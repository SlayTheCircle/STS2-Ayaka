using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 白鹭系列遗物共用逻辑(初始遗物白鹭发簪 +N/+N 与其进阶版白鹭折扇 +3/+3):
/// 每回合(整轮口径,E3)你第一次获得格挡时获得临时力量;你的攻击牌第一次命中敌人时获得临时敏捷。
/// 多段攻击整张只触发一次;「每回合」用字段闩锁记录已触发轮次(RippleBasin 字段状态先例,
/// RoundNumber 私有无法跨 side 查询);「首次」按战斗史计数==1 判定(引擎先入史后触发钩子)。
/// </summary>
public abstract class HeronTrinketBase : AyakaRelicBase
{
    protected abstract int TempStrengthPerFirstBlock { get; }

    protected abstract int TempDexterityPerFirstAttackHit { get; }

    protected abstract Task ApplyStrengthPower(Creature creature);

    protected abstract Task ApplyDexterityPower(PlayerChoiceContext choiceContext, Creature creature);

    private int _blockTriggerRound = -1;
    private int _hitTriggerRound = -1;

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature != base.Owner.Creature || amount <= 0m)
        {
            return;
        }
        int round = creature.CombatState!.RoundNumber;
        if (_blockTriggerRound == round)
        {
            return;
        }
        if (BlockGainsThisSideTurn(creature) == 1)
        {
            _blockTriggerRound = round;
            Flash();
            await ApplyStrengthPower(creature);
        }
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != base.Owner.Creature || target.IsPlayer)
        {
            return;
        }
        if (!props.IsPoweredAttack() || cardSource is not { Type: CardType.Attack })
        {
            return;
        }
        int round = dealer.CombatState!.RoundNumber;
        if (_hitTriggerRound == round)
        {
            return;
        }
        if (AttackHitsThisSideTurn(dealer) == 1)
        {
            _hitTriggerRound = round;
            Flash();
            await ApplyDexterityPower(choiceContext, base.Owner.Creature);
        }
    }

    private static int BlockGainsThisSideTurn(Creature creature) =>
        CombatManager.Instance.History.Entries.OfType<BlockGainedEntry>()
            .Count((BlockGainedEntry e) => e.Receiver == creature && e.HappenedThisTurn(creature.CombatState));

    private static int AttackHitsThisSideTurn(Creature dealer) =>
        CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
            .Count((DamageReceivedEntry e) => e.Dealer == dealer && e.Result.Props.IsPoweredAttack() && e.HappenedThisTurn(dealer.CombatState));
}
