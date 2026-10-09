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
/// 以静制动(罕见技能):在本回合结束时,保留你的手牌。下个回合开始时,获得 1 点能量。
/// 升级获得[保留]。整手保留走原版 RetainHandPower;延迟能量走 StillnessEnergyPower 标记。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class StillnessStance : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => base.IsUpgraded
        ? System.Array.Empty<IHoverTip>()
        : new IHoverTip[] { HoverTipFactory.FromKeyword(CardKeyword.Retain) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<RetainHandPower>(1m),
        new PowerVar<StillnessEnergyPower>(1m),
    };

    public StillnessStance()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (base.Owner.Creature.GetPower<RetainHandPower>() is null)
        {
            await PowerCmd.Apply<RetainHandPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
        }
        await PowerCmd.Apply<StillnessEnergyPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
