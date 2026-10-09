using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰消雪融(罕见技能):消耗你手中所有的[霜见雪关扉],每消耗 1 张就获得 2 点格挡。升级 3 点。
/// 先算后耗:格挡总量在消耗前按手牌雪关扉数计算;消耗触发雪关扉自身的成长复制(R2 联动)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ThawingSnow : AyakaCardBase
{
    public override bool GainsBlock => true;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(2m, ValueProp.Move),
    };

    public ThawingSnow()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> gates = new List<CardModel>(
            PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c is FrostveilGate));
        decimal blockPerGate = base.DynamicVars.Block.BaseValue;
        foreach (CardModel gate in gates)
        {
            await CardCmd.Exhaust(choiceContext, gate);
        }
        if (gates.Count > 0)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, new BlockVar(blockPerGate * gates.Count, ValueProp.Move), cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(1m);
    }
}
