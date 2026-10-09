using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 冰封千里(能力卡[冰封千里]施加):回合开始时,可消耗至多1张手牌,然后将 1 张[霜见雪关扉]
/// 加入你的手牌。手牌为空则跳过消耗段,仍生成雪关扉。
/// 回合开始走 AfterPlayerTurnStart(需要玩家选择;AfterSideTurnStart 不带选择语境)。
/// </summary>
[RegisterPower]
public sealed class FrozenMilesPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        HoverTipFactory.FromCard<Cards.FrostveilGate>(),
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(base.Owner.Player!).Cards);
        if (hand.Count > 0)
        {
            IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, base.Owner.Player!,
                new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, 1) { Cancelable = true }, null, this);
            foreach (CardModel card in chosen)
            {
                await CardCmd.Exhaust(choiceContext, card);
            }
        }
        await CardPileCmd.AddToCombatAndPreview<Cards.FrostveilGate>(base.Owner, PileType.Hand, 1, base.Owner.Player);
    }
}
