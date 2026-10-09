using MegaCrit.Sts2.Core.HoverTips;
using AyakaMod.Content.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 神里剑谱(稀有遗物,世界线三章解锁):每当你打出初始卡牌时,抽 1 张牌
/// (裁定 E2:「初始卡牌」=初始四件套,只有打击/防御/冰华烂漫/霜风呼啸这四张)。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
public sealed class KamisatoSwordManual : AyakaRelicBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.StartingCards,
    };

    private const int CardsDrawn = 1;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.GetPlayer() != base.Owner || !IsInitialCard(cardPlay.Card))
        {
            return;
        }
        Flash();
        await CardPileCmd.Draw(choiceContext, CardsDrawn, base.Owner);
    }

    private static bool IsInitialCard(CardModel card) =>
        card is Cards.AyakaStrike || card is Cards.AyakaDefend
            || card is Cards.BinghuaBloom || card is Cards.FrostwindHowl;
}
