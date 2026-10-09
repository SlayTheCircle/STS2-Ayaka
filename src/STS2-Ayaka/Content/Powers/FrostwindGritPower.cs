using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 霜风凌冽的代价标记(本回合内):你打出[霜风]时,可消耗至多1张手牌。
/// 回合结束自移除。
/// </summary>
[RegisterPower]
public sealed class FrostwindGritPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Frostwind,
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player || !AyakaFamilies.IsFrostwind(cardPlay.Card))
        {
            return;
        }
        List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(player).Cards);
        if (hand.Count == 0)
        {
            return;
        }
        IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, player,
            new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, 1) { Cancelable = true }, null, this);
        foreach (CardModel card in chosen)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(base.Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
