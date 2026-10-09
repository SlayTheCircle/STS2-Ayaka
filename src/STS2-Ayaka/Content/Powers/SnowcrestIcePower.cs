using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 覆雪成冰(能力卡[覆雪成冰]施加):回合结束时,若你的手牌中至少有 4 张[霜见雪关扉],
/// 对所有敌人造成 8 点伤害(升级 10;Amount 承载伤害值)。
/// 敌方受伤类回合末效果走 BeforeSideTurnEnd(原版 The Bomb 先例);
/// 裁定 R1:能力(增益)先于手牌状态牌(霜见雪关扉本体)结算——引擎先 Power 钩子后卡牌回合末管线。
/// </summary>
[RegisterPower]
public sealed class SnowcrestIcePower : AyakaPowerBase
{
    private const int HandGateThreshold = 4;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<Cards.FrostveilGate>(),
    };

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(base.Owner))
        {
            return;
        }
        int gatesInHand = PileType.Hand.GetPile(base.Owner.Player!).Cards.Count((CardModel c) => c is Cards.FrostveilGate);
        if (gatesInHand < HandGateThreshold)
        {
            return;
        }
        await CreatureCmd.Damage(choiceContext, base.Owner.CombatState!.HittableEnemies,
            new DamageVar(base.Amount, ValueProp.Unpowered | ValueProp.Move), base.Owner);
    }
}
