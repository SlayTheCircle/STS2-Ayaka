using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰华绚烂(稀有,系族[冰华] K5):你打出[打击]时,抽 1 张[防御]。你打出[防御]时,抽 1 张[打击]。
/// 形状(Mirror 第二轮回执 #6:主表「攻击/虚无」系笔误,定为能力牌):基础带虚无,
/// 升级后移除虚无(「敲后去虚无」)——升级收益=从打完即弃变常驻引擎。
/// 费用两档均 2(2026-10-07 审查:原实现凭空减 1 费已删)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaBrilliance : AyakaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<BinghuaBrilliancePower>(1m),
    };

    public override IEnumerable<CardKeyword> CanonicalKeywords
        => base.IsUpgraded
            ? base.CanonicalKeywords
            : new HashSet<CardKeyword> { CardKeyword.Ethereal };

    public BinghuaBrilliance()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BinghuaBrilliancePower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }
}
