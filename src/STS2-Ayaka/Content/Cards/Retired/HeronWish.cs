using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 白鹭之愿(稀有能力):失去 5 点力量,获得 1 层无实体。升级失去 3 点/获得[保留]。
/// 力量流失量用正数 IntVar 表达(占位符不支持负号选择器,2026-10-07 验收事故:{-StrengthPower}
/// 曾致奖励屏格式化异常),施加时取负。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class HeronWish : AyakaRetiredCardBase
{
    private const int IntangibleStacks = 1;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<IntangiblePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new IntVar("StrengthLost", 5m),
        new PowerVar<IntangiblePower>(IntangibleStacks),
    };

    public HeronWish()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, -base.DynamicVars["StrengthLost"].BaseValue, base.Owner.Creature, this);
        await PowerCmd.Apply<IntangiblePower>(choiceContext, base.Owner.Creature, base.DynamicVars["IntangiblePower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["StrengthLost"].UpgradeValueBy(-2m);
        AddKeyword(CardKeyword.Retain);
    }
}
