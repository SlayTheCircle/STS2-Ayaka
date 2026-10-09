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
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 责任所在(能力卡[责任所在]施加):回合开始时,额外抽 N 张牌,然后消耗至多 2 张手牌。
/// </summary>
[RegisterPower]
public sealed class DutyBoundPower : AyakaPowerBase
{
    private const int CardsToExhaust = 2;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        await CardPileCmd.Draw(choiceContext, base.Amount, player);
        List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(player).Cards);
        if (hand.Count > 0)
        {
            IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, player,
                new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, CardsToExhaust) { Cancelable = true }, null, this);
            foreach (CardModel card in chosen)
            {
                await CardCmd.Exhaust(choiceContext, card);
            }
        }
    }
}
