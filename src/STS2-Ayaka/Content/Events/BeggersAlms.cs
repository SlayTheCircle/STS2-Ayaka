using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AyakaMod.Content.Events;

/// <summary>
/// 给予乞者的施舍(三层事件,Hive):留下钱财——失去 100 金币,移除你卡组中的 1 张牌;
/// 留下信物——获得 1 张随机诅咒与 1 件稀有遗物。
/// 随机诅咒从原版诅咒池抽取(排除不可移除的 AscendersBane,实现口径记裁定档);
/// 稀有遗物走 RelicFactory 按稀有度抽取 + RelicCmd.Obtain(LuminousChoir 先例)。
/// </summary>
[RegisterActEvent(typeof(Hive))]
public sealed class BeggersAlms : AyakaEventBase
{
    private const int GoldCost = 100;

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => new[]
    {
        new EventOption(this, LeaveMoney, InitialOptionKey("LEAVE_MONEY")),
        new EventOption(this, LeaveKeepsake, InitialOptionKey("LEAVE_KEEPSAKE")),
    };

    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Ayaka/images/events/BeggersAlms.png");

    private async Task LeaveMoney()
    {
        Player player = base.Owner!;
        if (player.Gold >= GoldCost)
        {
            await PlayerCmd.LoseGold(GoldCost, player, GoldLossType.Spent);
        }
        List<CardModel> deck = player.Deck.Cards.ToList();
        if (deck.Count > 0)
        {
            IEnumerable<CardModel> chosen = await CardSelectCmd.FromDeckForRemoval(player,
                new CardSelectorPrefs(CardSelectorPrefs.RemoveSelectionPrompt, 1));
            await CardPileCmd.RemoveFromDeck(chosen.ToList());
        }
        SetEventFinished(PageDescription("GAVE_MONEY"));
    }

    private async Task LeaveKeepsake()
    {
        Player player = base.Owner!;
        List<CardModel> curses = ModelDb.CardPool<CurseCardPool>().AllCards
            .Where((CardModel c) => c is not global::MegaCrit.Sts2.Core.Models.Cards.AscendersBane)
            .ToList();
        if (curses.Count > 0)
        {
            CardModel? curse = Rng.NextItem(curses);
            if (curse is not null)
            {
                await CardPileCmd.AddCursesToDeck(new[] { curse }, player);
            }
        }
        RelicModel relic = RelicFactory.PullNextRelicFromFront(player, RelicRarity.Rare).ToMutable();
        await RelicCmd.Obtain(relic, player);
        SetEventFinished(PageDescription("GAVE_KEEPSAKE"));
    }
}
