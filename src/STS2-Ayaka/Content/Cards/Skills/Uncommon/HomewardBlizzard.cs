using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 风雪归途(罕见技能,0 费):将你抽牌堆与弃牌堆的各一张[霜见雪关扉]加入你的手牌。
/// 升级获得[保留]。移堆走 CardPileCmd.Add(卡牌在战斗堆间移动,非生成复制;
/// 该堆无雪关扉则跳过该堆)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class HomewardBlizzard : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
    };

    public HomewardBlizzard()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (PileType pileType in new[] { PileType.Draw, PileType.Discard })
        {
            CardModel? gate = pileType.GetPile(base.Owner).Cards.FirstOrDefault((CardModel c) => c is FrostveilGate);
            if (gate is not null)
            {
                await CardPileCmd.Add(gate, PileType.Hand);
            }
        }
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
