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
/// 冰封舞步(罕见技能,2026-10-20展示名；不再属于冰华系，模型身份保持):丢弃你手牌中所有的非状态牌,
/// 然后抽等量的牌。升级获得[保留]。先算后耗:抽牌数按丢弃前非状态牌数。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaDance : AyakaCardBase
{
    public BinghuaDance()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> toDiscard = new List<CardModel>(
            PileType.Hand.GetPile(base.Owner).Cards.Where((CardModel c) => c.Type != CardType.Status));
        int drawn = toDiscard.Count;
        if (toDiscard.Count > 0)
        {
            await CardCmd.Discard(choiceContext, toDiscard);
        }
        if (drawn > 0)
        {
            await CardPileCmd.Draw(choiceContext, drawn, base.Owner);
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
