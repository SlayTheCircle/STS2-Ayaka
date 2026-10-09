using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 平心静气(罕有能力):每当你的[打击]卡造成未被格挡的伤害,恢复 1 点生命值,抽 1 张牌,丢弃 1 张牌。
/// 升级获得[固有]。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class CalmFocus : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<CalmFocusPower>(1m),
    };

    public CalmFocus()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<CalmFocusPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
