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
/// 给予乞者的施舍(三层事件,Glory;2026-10-07 审查修正——原误挂 Hive(第 2 幕),第 3 幕是
/// Glory(Index 2),姊妹仓三层事件同挂 Glory):留下钱财——失去 100 金币,移除你卡组中的 1 张牌;
/// 留下信物——获得 1 张随机诅咒与 1 件稀有遗物。
/// 金币不足 100 时「留下钱财」发锁定选项(null handler,WelcomeToWongos 先例),不再白嫖移除;
/// 随机诅咒走 GetUnlockedCards+CanBeGeneratedByModifiers 过滤(原版 DistinguishedCape/CursedRun
/// 同款,天然排除 AscendersBane 等不可生成诅咒,实现口径记裁定档);
/// 稀有遗物走 RelicFactory 按稀有度抽取 + RelicCmd.Obtain(LuminousChoir 先例)。
/// </summary>
[RegisterActEvent(typeof(Glory))]
public sealed class BeggersAlms : AyakaEventBase
{
    private const int GoldCost = 100;

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => new[]
    {
        base.Owner!.Gold >= GoldCost
            ? new EventOption(this, LeaveMoney, InitialOptionKey("LEAVE_MONEY"))
            : new EventOption(this, null, InitialOptionKey("LEAVE_MONEY_LOCKED")),
        new EventOption(this, LeaveKeepsake, InitialOptionKey("LEAVE_KEEPSAKE")),
    };

    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Ayaka/images/events/BeggersAlms.png");

    private async Task LeaveMoney()
    {
        Player player = base.Owner!;
        await PlayerCmd.LoseGold(GoldCost, player, GoldLossType.Spent);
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
        List<CardModel> curses = ModelDb.CardPool<CurseCardPool>()
            .GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint)
            .Where((CardModel c) => c.CanBeGeneratedByModifiers)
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
