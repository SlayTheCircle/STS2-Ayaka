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
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 以静制动(稀有技能,0 费,消耗):在本回合结束时,保留你的手牌。
/// 下个回合开始时,获得 1 点能量,抽 1 张牌。升级抽 2 张。
/// 整手保留走原版 RetainHandPower;延迟能量/抽牌走 StillnessEnergyPower/StillnessDrawPower 标记。
/// 2026-10-27 平衡:罕见升稀有、费用 1→0、加消耗,新增下回合抽牌;
/// 升级由「获得保留」改为抽 2 张(原升级保留差异待裁事项就此关闭)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class StillnessStance : AyakaCardBase
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => new HashSet<CardKeyword> { CardKeyword.Exhaust };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Retain),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<RetainHandPower>(1m),
        new PowerVar<StillnessEnergyPower>(1m),
        new PowerVar<StillnessDrawPower>(1m),
    };

    public StillnessStance()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner.Creature.GetPower<RetainHandPower>() is null)
        {
            await PowerCmd.Apply<RetainHandPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
        }
        await PowerCmd.Apply<StillnessEnergyPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
        await PowerCmd.Apply<StillnessDrawPower>(choiceContext, base.Owner.Creature, base.DynamicVars["StillnessDrawPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["StillnessDrawPower"].UpgradeValueBy(1m);
    }
}
