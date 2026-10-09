using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 凌冬不凋(能力卡[凌冬不凋]施加):回合结束时,你的手牌中每有 1 张状态牌,就获得 N 点格挡。
/// 裁定 R1:能力增益先于手牌状态牌(霜见雪关扉)结算——挂 BeforeSideTurnEnd:引擎回合末顺序为
/// BeforeSideTurnEnd → DoTurnEnd(卡牌 OnTurnEndInHand 及强制入弃)→ FlushPlayerHand →
/// AfterSideTurnEnd(CombatManager.EndPlayerTurnPhaseOne/Two),After 侧时点门扉已离手,
/// 计数恒为 0;Before 侧同钩子内 Power 先于手牌卡牌派发(CombatState.IterateHookListeners
/// 先遍历 Powers 后遍历卡牌堆),同体系覆雪成冰(The Bomb 先例)同挂本钩子。
/// </summary>
[RegisterPower]
public sealed class EvergreenFrostPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Block),
    };

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(base.Owner))
        {
            return;
        }
        Player? player = base.Owner.Player;
        if (player is null)
        {
            return;
        }
        int statusesInHand = PileType.Hand.GetPile(player).Cards.Count((CardModel c) => c.Type == CardType.Status);
        if (statusesInHand > 0)
        {
            await CreatureCmd.GainBlock(base.Owner, new BlockVar(base.Amount * statusesInHand, ValueProp.Move), null);
        }
    }
}
