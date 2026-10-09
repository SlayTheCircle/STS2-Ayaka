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
/// 凛冬刺骨(能力卡[凛冬刺骨]施加):敌人的回合开始时,所有敌人受到等同于其易伤数值 2 倍的伤害
/// (裁定 R8:敌方阶段开始一次性结算,非逐个)。
/// </summary>
[RegisterPower]
public sealed class WinterBitePower : AyakaPowerBase
{
    private const int DamagePerVulnerable = 2;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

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
                    new DamageVar(vulnerable * DamagePerVulnerable, ValueProp.Unpowered | ValueProp.Move), base.Owner);
            }
        }
    }
}
