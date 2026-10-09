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
/// 冰封千里(罕有能力):回合开始时,选择 1 张手牌消耗,然后将 1 张[霜见雪关扉]加入你的手牌。
/// 升级获得[固有](升级表新增固有,基础卡无)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrozenMiles : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<FrozenMilesPower>(1m),
    };

    public FrozenMiles()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<FrozenMilesPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}
