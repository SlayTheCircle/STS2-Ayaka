using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰华护体(罕见技能):获得 4 点格挡,将 1 张[冰华素振]置入你的抽牌堆。本回合你打出[冰华]时,获得 1 点力量。
/// 升级格挡 6 / 力量 2。系族:[冰华](K5)。
/// 2026-10-27 平衡:新增获得 4/6 点格挡。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaGuard : AyakaCardBase
{
    private const int SuburisGenerated = 1;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<BinghuaSuburi>(),
        HoverTipFactory.FromPower<StrengthPower>(),
        AyakaFamilyHoverTips.Binghua,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(4m, ValueProp.Move),
        new PowerVar<BinghuaGuardPower>(1m),
    };

    public BinghuaGuard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await CardPileCmd.AddToCombatAndPreview<BinghuaSuburi>(base.Owner.Creature, PileType.Draw, SuburisGenerated, base.Owner);
        await PowerCmd.Apply<BinghuaGuardPower>(choiceContext, base.Owner.Creature, base.DynamicVars["BinghuaGuardPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(2m);
        base.DynamicVars["BinghuaGuardPower"].UpgradeValueBy(1m);
    }
}
