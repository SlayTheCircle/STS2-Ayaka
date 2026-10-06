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
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Powers;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 白鹭发簪(初始遗物,裁定 E3):每回合你第一次获得格挡时,在本回合内获得1点力量;
/// 每回合你的攻击牌第一次命中敌人时,在本回合内获得1点敏捷。
/// 「每回合」=整轮口径(玩家+敌方合一,敌方回合获得的格挡同样占用首次):战斗史的
/// RoundNumber 是私有属性,无法跨 side 查询,故用字段闩锁记录已触发轮次(RippleBasin
/// 字段状态先例);「首次」按 HappenedThisTurn 计数==1 判定——引擎先入史后触发钩子
/// (GainBlock/Damage 管线已核实),含本次恰 1 条即首次;多段攻击每次命中各入一条,
/// 整张牌只触发一次(裁定 E3)。已知边缘:同一轮内跨 side 都获得格挡且中途读档,
/// 闩锁字段不持久可能多触发一次——记录于 STATUS 证据边界,待游戏内观察后再定是否加固。
/// 进阶版白鹭折扇(+3/+3)随世界线遗物升级接线复用本类逻辑。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
public sealed class HeronHairpin : AyakaRelicBase
{
    private const int TempStrengthPerFirstBlock = 1;
    private const int TempDexterityPerFirstAttackHit = 1;

    private int _blockTriggerRound = -1;
    private int _hitTriggerRound = -1;

    public override RelicRarity Rarity => RelicRarity.Starter;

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
            // 无选择语境的钩子用即抛上下文(Dehya DesperateBrawl 先例;本效果无交互,不会触发抛出)。
            // 编译引用无单目标重载,走 IEnumerable 重载;cardSource 传 null(RedMask 先例),
            // 来源归属由 HeronHairpinStrengthPower.OriginModel 表达。
            await PowerCmd.Apply<HeronHairpinStrengthPower>(new ThrowingPlayerChoiceContext(), new[] { creature }, TempStrengthPerFirstBlock, creature, null);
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
            await PowerCmd.Apply<HeronHairpinDexterityPower>(choiceContext, new[] { base.Owner.Creature }, TempDexterityPerFirstAttackHit, base.Owner.Creature, null);
        }
    }

    private static int BlockGainsThisSideTurn(Creature creature) =>
        CombatManager.Instance.History.Entries.OfType<BlockGainedEntry>()
            .Count((BlockGainedEntry e) => e.Receiver == creature && e.HappenedThisTurn(creature.CombatState));

    private static int AttackHitsThisSideTurn(Creature dealer) =>
        CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
            .Count((DamageReceivedEntry e) => e.Dealer == dealer && e.Result.Props.IsPoweredAttack() && e.HappenedThisTurn(dealer.CombatState));
}
