using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AyakaMod.Content.Events;

/// <summary>
/// 勤勉舞步(一层事件,Overgrowth;1 层双变体沿用姊妹仓「只挂 Overgrowth」约定,Underdocks
/// 变体局遇不到,实现口径记裁定档):遇到练习舞蹈的少女。
/// 教她仪典的舞步——从 3 张能力牌中选择 1 张加入你的卡组(裁定 E1:「加入手牌」按加入卡组实现,
/// 奖励屏走原版 ColorfulPhilosophers 同款 CardReward)。
/// 教她欢快的舞步——选择你的 1 张卡牌复制(RunState.CloneCard 场外克隆,入主卡组)。
/// </summary>
[RegisterActEvent(typeof(Overgrowth))]
public sealed class DiligentSteps : AyakaEventBase
{
    private const int PowerChoices = 3;

    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Ayaka/images/events/DiligentSteps.png");

    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => new[]
    {
        new EventOption(this, TeachRitual, InitialOptionKey("TEACH_RITUAL")),
        new EventOption(this, TeachMerry, InitialOptionKey("TEACH_MERRY")),
    };

    private async Task TeachRitual()
    {
        CardCreationOptions options = new CardCreationOptions(
            new[] { base.Owner!.Character.CardPool },
            CardCreationSource.Other,
            CardRarityOddsType.Uniform,
            (CardModel c) => c.Type == CardType.Power)
            .WithFlags(CardCreationFlags.NoRarityModification | CardCreationFlags.NoCardPoolModifications);
        await RewardsCmd.OfferCustom(base.Owner, new List<Reward> { new CardReward(options, PowerChoices, base.Owner) });
        SetEventFinished(PageDescription("TAUGHT_RITUAL"));
    }

    private async Task TeachMerry()
    {
        List<CardModel> deck = base.Owner!.Deck.Cards.ToList();
        if (deck.Count > 0)
        {
            // 场外选卡用 BlockingPlayerChoiceContext(原版事件先例):Throwing 上下文的
            // SignalPlayerChoiceBegun 直接抛 NotImplementedException,场外 Selector==null 必炸。
            IEnumerable<CardModel> chosen = await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(),
                deck, base.Owner, new CardSelectorPrefs(new LocString("events", "STS2_AYAKA_EVENT_DILIGENT_STEPS.COPY_PROMPT"), 1));
            CardModel? original = chosen.FirstOrDefault();
            if (original is not null)
            {
                // 场外克隆必须走 RunState.CloneCard(原版 Hoarder/FresnelLens/SilverCrucible 先例):
                // CardModel.CreateClone 明文限战斗内(主卡组 Deck 桩非战斗桩会抛 InvalidOperationException)。
                CardModel copy = base.Owner.RunState.CloneCard(original);
                await CardPileCmd.Add(copy, PileType.Deck);
            }
        }
        SetEventFinished(PageDescription("TAUGHT_MERRY"));
    }
}
