using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 剑走偏锋(能力卡[剑走偏锋]施加):每当你触发重击效果,给予全体敌人 1 层易伤。
/// </summary>
[RegisterPower]
public sealed class BladeFinessePower : AyakaPowerBase, AyakaParity.IParityListener
{
    private const int VulnerableStacks = 1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(Keywords.AyakaKeywords.HeavyHit).Concat(new[] { HoverTipFactory.FromPower<VulnerablePower>() });

    public async Task OnParityTriggered(PlayerChoiceContext choiceContext, AyakaParity.HitKind kind, CardModel card)
    {
        if (kind != AyakaParity.HitKind.Heavy)
        {
            return;
        }
        foreach (Creature enemy in new List<Creature>(base.Owner.CombatState!.HittableEnemies))
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, VulnerableStacks, base.Owner, card);
        }
    }
}
