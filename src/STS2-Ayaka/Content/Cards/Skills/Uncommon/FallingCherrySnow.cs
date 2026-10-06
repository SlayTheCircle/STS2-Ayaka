using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 落樱飞雪(罕见技能):消耗你手牌中所有的状态牌。每消耗 2 张,恢复 1 点能量,抽 1 张牌。消耗。
/// 升级费用 1→0。先算后耗:能量/抽牌按消耗前状态牌数整除 2(向下取整)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FallingCherrySnow : AyakaCardBase
{
    private const decimal EnergyPerTwo = 1m;
    private const int CardsDrawnPerTwo = 1;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new HashSet<CardKeyword> { CardKeyword.Exhaust };

    public FallingCherrySnow()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> statuses = new List<CardModel>(
            PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c.Type == CardType.Status));
        foreach (CardModel status in statuses)
        {
            await CardCmd.Exhaust(choiceContext, status);
        }
        int pairs = statuses.Count / 2;
        if (pairs > 0)
        {
            await PlayerCmd.GainEnergy(EnergyPerTwo * pairs, base.Owner);
            await CardPileCmd.Draw(choiceContext, CardsDrawnPerTwo * pairs, base.Owner);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
