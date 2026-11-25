using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Enchantments;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Rewards;
using AyakaMod.Content.Characters;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Patches;

/// <summary>
/// 给 2 个原版事件追加绫华专属选项(docs/dev/events.md 补丁通道;Dehya VanillaEventDehyaOptions 同构):
/// 沉没雕像(石中剑)·将湖面冻结——从 3 张稀有牌中选择 1 张加入你的卡组(裁定 E1:加入手牌按加入卡组),
/// 然后失去 9 点最大生命;螺旋涡旋(泉水)·安静思索——选择 2 张[打击]或[防御],为其附魔:涡旋(裁定 E4)。
/// 注入点:EventModel.GenerateInitialOptionsWrapper 基方法后缀(两目标事件未覆写,游戏升级需复核)。
/// 仅当事件归属者是绫华时追加;SetEventFinished 经启动时缓存的反射委托调用。
/// </summary>
[HarmonyPatch(typeof(EventModel), "GenerateInitialOptionsWrapper")]
internal static class VanillaEventAyakaOptions
{
    private static readonly Action<EventModel, LocString>? FinishDelegate = CreateFinishDelegate();

    private static Action<EventModel, LocString>? CreateFinishDelegate()
    {
        MethodInfo? method = typeof(EventModel).GetMethod("SetEventFinished",
            BindingFlags.Instance | BindingFlags.NonPublic, new[] { typeof(LocString) });
        if (method == null)
        {
            Log.Error("[STS2-Ayaka] 找不到 EventModel.SetEventFinished——游戏版本不兼容,原版事件扩充将不可用");
            return null;
        }
        return (Action<EventModel, LocString>)Delegate.CreateDelegate(typeof(Action<EventModel, LocString>), method);
    }

    [HarmonyPostfix]
    private static void AppendAyakaOptions(EventModel __instance, ref IReadOnlyList<EventOption> __result)
    {
        try
        {
            if (FinishDelegate == null || __instance.Owner == null || __instance.Owner.Character is not Ayaka)
            {
                return;
            }
            EventOption? extra = __instance switch
            {
                SunkenStatue => new EventOption(__instance, () => FreezeTheLakeAsync(__instance),
                    "SUNKEN_STATUE.pages.INITIAL.options.AYAKA_FREEZE")
                    .ThatDecreasesMaxHp(9m),
                SpiralingWhirlpool => BuildQuietOption(__instance),
                _ => null,
            };
            if (extra == null)
            {
                return;
            }
            if (__result is List<EventOption> list)
            {
                list.Add(extra);
            }
            else
            {
                __result = __result.Append(extra).ToList();
            }
        }
        catch (Exception e)
        {
            Log.Error($"[STS2-Ayaka] 原版事件选项追加失败({__instance.GetType().Name}): {e}");
        }
    }

    /// <summary>泉水·安静思索选项:卡组没有可附魔的[打击]/[防御]时发锁定选项(null handler,
    /// WelcomeToWongos 先例)——原版事件本体 IsAllowed 只保证「有可附魔卡」,不保证有打击/防御,
    /// 空集走完选牌只翻页无效果。</summary>
    private static EventOption BuildQuietOption(EventModel evt)
    {
        Spiral spiral = ModelDb.Enchantment<Spiral>();
        bool hasEnchantable = evt.Owner!.Deck.Cards.Any((CardModel c) =>
            spiral.CanEnchant(c) && (AyakaFamilies.IsStrike(c) || AyakaFamilies.IsDefend(c)));
        return hasEnchantable
            ? new EventOption(evt, () => ContemplateAsync(evt), "SPIRALING_WHIRLPOOL.pages.INITIAL.options.AYAKA_QUIET")
            : new EventOption(evt, null, "SPIRALING_WHIRLPOOL.pages.INITIAL.options.AYAKA_QUIET_LOCKED");
    }

    /// <summary>石中剑·将湖面冻结:3 张稀有牌选 1 加入卡组(CardReward 默认入组),失去 9 点最大生命
    /// (选项挂 ThatDecreasesMaxHp 红闪警示,原版 TabletOfTruth/SunkenStatue 同款惯例)。</summary>
    private static async Task FreezeTheLakeAsync(EventModel evt)
    {
        CardCreationOptions rareOptions = new CardCreationOptions(
            new[] { evt.Owner!.Character.CardPool },
            CardCreationSource.Other,
            CardRarityOddsType.Uniform,
            (CardModel c) => c.Rarity == CardRarity.Rare)
            .WithFlags(CardCreationFlags.NoRarityModification | CardCreationFlags.NoCardPoolModifications);
        await RewardsCmd.OfferCustom(evt.Owner, new List<Reward> { new CardReward(rareOptions, 3, evt.Owner) });
#if MOD_GAME_0114_0
        await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), evt.Owner.Creature, 9m, cardSource: null);
#else
        await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), evt.Owner.Creature, 9m, isFromCard: false);
#endif
        FinishDelegate!.Invoke(evt, new LocString("events", "SUNKEN_STATUE.pages.AYAKA_FREEZE.description"));
    }

    /// <summary>泉水·安静思索:选择 2 张[打击]或[防御],为其附魔涡旋(原版涡旋事件同款 Enchant 管线)。</summary>
    private static async Task ContemplateAsync(EventModel evt)
    {
        Spiral spiral = ModelDb.Enchantment<Spiral>();
        IEnumerable<CardModel> chosen = await CardSelectCmd.FromDeckForEnchantment(evt.Owner!, spiral, 2,
            (CardModel? c) => c is not null && (AyakaFamilies.IsStrike(c) || AyakaFamilies.IsDefend(c)),
            new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, 2));
        foreach (CardModel card in chosen)
        {
            CardCmd.Enchant<Spiral>(card, 1m);
        }
        FinishDelegate!.Invoke(evt, new LocString("events", "SPIRALING_WHIRLPOOL.pages.AYAKA_QUIET.description"));
    }
}
