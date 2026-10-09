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
/// 神里剑道(稀有能力):你每合计打出 2 张[打击]或[防御],抽 1 张牌。
/// 每合计打出 2 张[冰华]或[霜风],恢复 1 点能量。升级费用 2→1。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class KamisatoSwordArt : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Binghua,
        AyakaFamilyHoverTips.Frostwind,
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<KamisatoSwordArtPower>(1m),
        new IntVar("Threshold", KamisatoSwordArtPower.Threshold),
    };

    public KamisatoSwordArt()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<KamisatoSwordArtPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
