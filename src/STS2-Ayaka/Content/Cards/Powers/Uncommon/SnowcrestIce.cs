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
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 覆雪成冰(罕见能力):将 2 张[霜见雪关扉]置于你的抽牌堆。回合结束时,若你的手中至少有
/// 3 张[霜见雪关扉],对所有敌人造成 8 点伤害。升级伤害 10 / 生成 4 张。稀有度按2026-10-09实施计划改罕见。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class SnowcrestIce : AyakaCardBase
{
    private const int GatesToDraw = 2;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<SnowcrestIcePower>(8m),
        new CardsVar(GatesToDraw),
    };

    public SnowcrestIce()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Draw, base.DynamicVars.Cards.IntValue, base.Owner);
        await PowerCmd.Apply<SnowcrestIcePower>(choiceContext, base.Owner.Creature, base.DynamicVars["SnowcrestIcePower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["SnowcrestIcePower"].UpgradeValueBy(2m);
        base.DynamicVars.Cards.UpgradeValueBy(2m);
    }
}
