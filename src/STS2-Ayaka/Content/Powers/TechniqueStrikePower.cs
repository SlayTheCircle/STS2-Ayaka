using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 技巧打击(攻击卡[技巧打击]施加):你的[打击]牌费用减少 N(下限 0)。
/// 费用修改走原版 BorrowedTime 同款 TryModifyEnergyCostInCombat。
/// </summary>
[RegisterPower]
public sealed class TechniqueStrikePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
    };

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (card.Owner.Creature != base.Owner || !AyakaFamilies.IsStrike(card))
        {
            return false;
        }
        modifiedCost = originalCost - base.Amount;
        if (modifiedCost < 0m)
        {
            modifiedCost = 0m;
        }
        return true;
    }
}
