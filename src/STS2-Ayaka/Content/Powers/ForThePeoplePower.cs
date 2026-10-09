using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>持续授予Owner打击虚无；只复制本卡的每个伤害段，不重新打出卡牌。</summary>
[RegisterPower]
public sealed class ForThePeoplePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        HoverTipFactory.FromKeyword(CardKeyword.Ethereal),
    };

    public override bool TryModifyKeywordsInCombat(CardModel card, ISet<CardKeyword> keywords)
        => card.Owner.Creature == base.Owner && AyakaFamilies.IsStrike(card)
            && keywords.Add(CardKeyword.Ethereal);

    public override int ModifyAttackHitCount(AttackCommand attack, int hitCount)
        => attack.ModelSource is CardModel card && card.Owner.Creature == base.Owner
            && AyakaFamilies.IsStrike(card) ? hitCount * 2 : hitCount;
}
