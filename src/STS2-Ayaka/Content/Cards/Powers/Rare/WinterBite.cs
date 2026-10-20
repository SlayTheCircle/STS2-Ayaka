using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 凛冬刺骨(稀有能力,裁定 R8):敌人的回合开始时,所有敌人受到等同于其易伤数值 3/4 倍的伤害。
/// 升级费用2→1 / 倍率3→4;没有易伤则给予1层。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class WinterBite : AyakaCardBase
{
    private const int DamagePerVulnerable = 3;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<WinterBitePower>(DamagePerVulnerable),
    };

    public WinterBite()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await WinterBitePower.ApplyBest(choiceContext, Owner.Creature, DynamicVars["WinterBitePower"].IntValue, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
        base.DynamicVars["WinterBitePower"].UpgradeValueBy(1m);
    }
}
