using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.PotionPools;

namespace AyakaMod.Content.Potions;

/// <summary>
/// 来自枫丹的香薰(罕见药水):使用时,清除你的[脆弱][易伤][虚弱],并恢复 3 点生命。
/// </summary>
[RegisterPotion(typeof(AyakaPotionPool))]
public sealed class FontaineIncense : AyakaPotionBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<FrailPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    };

    private const decimal HealAfterCleanse = 3m;

    public override PotionRarity Rarity => PotionRarity.Uncommon;

    public override PotionUsage Usage => PotionUsage.CombatOnly;

    public override TargetType TargetType => TargetType.Self;

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (base.Owner.Creature.GetPower<FrailPower>() is { } frail)
        {
            await PowerCmd.Remove(frail);
        }
        if (base.Owner.Creature.GetPower<VulnerablePower>() is { } vulnerable)
        {
            await PowerCmd.Remove(vulnerable);
        }
        if (base.Owner.Creature.GetPower<WeakPower>() is { } weak)
        {
            await PowerCmd.Remove(weak);
        }
        await CreatureCmd.Heal(base.Owner.Creature, HealAfterCleanse);
    }
}
