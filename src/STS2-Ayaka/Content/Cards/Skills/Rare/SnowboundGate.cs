using System.Collections.Generic;
using AyakaMod.Content.Compat;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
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
/// 雪漫山门(稀有技能,裁定 A3 属二章解锁三张之一):将 5 张[霜见雪关扉]加入你的抽牌堆。
/// 那之后,消耗最多 3 张牌,抽等量的牌。升级费用 3→2。
/// 选牌可取消(「最多」),选 0 张则不抽。
/// 2026-10-27 平衡:费用 4→3,消耗上限 5→3。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class SnowboundGate : AyakaCardBase
{
    private const int GatesToDraw = 5;
    private const int MaxCardsToExhaust = 3;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    public SnowboundGate()
        : base(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Draw, GatesToDraw, base.Owner);
        IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, base.Owner,
            new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, MaxCardsToExhaust) { Cancelable = true }, null, this);
        List<CardModel> exhausted = new List<CardModel>(chosen);
        int totalExhausted = 0;
        foreach (CardModel card in exhausted)
        {
            if (await CardActionResults.Exhaust(choiceContext, card))
            {
                totalExhausted++;
            }
        }
        if (totalExhausted > 0)
        {
            await CardPileCmd.Draw(choiceContext, totalExhausted, base.Owner);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
