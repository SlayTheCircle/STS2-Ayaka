using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 雪漫山门(稀有技能,裁定 A3 属二章解锁三张之一):将 5 张[霜见雪关扉]加入你的抽牌堆。
/// 那之后,消耗最多 5 张牌,抽等量的牌。升级费用 4→3。
/// 选牌可取消(「最多」),选 0 张则不抽。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class SnowboundGate : AyakaCardBase
{
    private const int GatesToDraw = 5;
    private const int MaxCardsToExhaust = 5;

    public SnowboundGate()
        : base(4, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Draw, GatesToDraw, base.Owner);
        IEnumerable<CardModel> chosen = await CardSelectCmd.FromHand(choiceContext, base.Owner,
            new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, MaxCardsToExhaust) { Cancelable = true }, null, this);
        List<CardModel> exhausted = new List<CardModel>(chosen);
        foreach (CardModel card in exhausted)
        {
            await CardCmd.Exhaust(choiceContext, card);
        }
        if (exhausted.Count > 0)
        {
            await CardPileCmd.Draw(choiceContext, exhausted.Count, base.Owner);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
