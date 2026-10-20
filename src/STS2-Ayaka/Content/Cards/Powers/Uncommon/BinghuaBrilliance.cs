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
/// 冰华绚烂(罕见,系族[冰华] K5):你打出[打击]时,抽 1 张[防御]。你打出[防御]时,抽 1 张[打击]。
/// 形状(Mirror 第二轮回执 #6:主表「攻击/虚无」系笔误,定为能力牌):基础带虚无,
/// 升级后移除虚无(「敲后去虚无」)——未打出时升级移除虚无。
/// 费用2→1，升级去虚无；关键词变更走实例缓存与升级回放。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaBrilliance : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<BinghuaBrilliancePower>(1m),
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords
        => new[] { CardKeyword.Ethereal };

    public BinghuaBrilliance()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BinghuaBrilliancePower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Ethereal);
        base.EnergyCost.UpgradeBy(-1);
    }

}
