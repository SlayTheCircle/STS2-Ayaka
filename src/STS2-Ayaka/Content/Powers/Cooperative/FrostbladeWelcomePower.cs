using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>每次施加独立记录玩家额度；未穿透格挡的攻击不占额度。</summary>
[RegisterPower]
public sealed class FrostbladeWelcomePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;
    protected override object InitInternalData() => new HashSet<Player>();
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.Static(StaticHoverTip.Block) };

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer,
        DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (target != Owner || result.UnblockedDamage <= 0 || cardSource?.Type != CardType.Attack
            || cardSource.Owner.Creature == Applier || !cardSource.Owner.Creature.IsAlive
            || (dealer != cardSource.Owner.Creature && dealer?.PetOwner != cardSource.Owner)
            || !props.IsPoweredAttack()) { return; }
        if (GetInternalData<HashSet<Player>>().Add(cardSource.Owner))
        {
            await CreatureCmd.GainBlock(cardSource.Owner.Creature, Amount, ValueProp.Unpowered, null);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player) { await PowerCmd.Remove(this); }
    }
}
