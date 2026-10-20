using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 凛冬刺骨(能力卡[凛冬刺骨]施加):敌人的回合开始时,所有敌人受到等同于其易伤数值 3/4 倍的伤害
/// (裁定 R8:敌方阶段开始一次性结算,非逐个)。
/// </summary>
[RegisterPower]
public sealed class WinterBitePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public static async Task ApplyBest(PlayerChoiceContext context, Creature owner, int multiplier, CardModel source)
    {
        var existing = owner.GetPower<WinterBitePower>();
        if (existing is null)
        {
            await PowerCmd.Apply<WinterBitePower>(context, owner, multiplier, owner, source);
        }
        else if (multiplier > existing.Amount)
        {
            await PowerCmd.ModifyAmount(context, existing, multiplier - existing.Amount, owner, source);
        }
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != CombatSide.Enemy)
        {
            return;
        }
        foreach (Creature enemy in new List<Creature>(base.Owner.CombatState!.HittableEnemies))
        {
            int vulnerable = enemy.GetPower<VulnerablePower>()?.Amount ?? 0;
            if (vulnerable > 0)
            {
                await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), enemy,
                    new DamageVar(vulnerable * Amount, ValueProp.Unpowered | ValueProp.Move), base.Owner);
            }
            else
            {
                await PowerCmd.Apply<VulnerablePower>(new ThrowingPlayerChoiceContext(), enemy, 1, Owner, null);
            }
        }
    }
}
