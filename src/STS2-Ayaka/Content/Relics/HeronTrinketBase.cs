using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Combat.Ui.ExtraCornerAmountLabels;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 白鹭系列遗物共用逻辑(初始遗物白鹭发簪 +N/+N 与其进阶版白鹭折扇 +3/+3):
/// 每回合(整轮口径,E3)你第一次获得格挡时获得临时力量;你的攻击牌第一次命中敌人时获得临时敏捷。
/// 多段攻击整张只触发一次;「每回合」用字段闩锁记录已触发轮次(RippleBasin 字段状态先例,
/// RoundNumber 私有无法跨 side 查询);「首次」按战斗史计数==1 判定(引擎先入史后触发钩子)。
/// 2026-10-07 机制载体轮:轻重击机制的教学与显示挂本系列——描述文本携带规则句、悬停展开
/// 轻击/重击关键词(RegisteredKeywordIds)、角标实时显示「下一张牌的轻/重判定」(文本角标,
/// RitsuLib ExtraCornerAmountLabels;值=纯查询战斗史与 AyakaParity 同源,钩子只负责通知刷新,
/// 精炼替换换实例零损失)。
/// 2026-10-07 审查修正:角标走接口发现——RitsuLib ExtraCornerAmountLabelsRuntime.SyncRelic
/// 只对实现了 IRelicExtraIconAmountLabelsProvider/…SpecsProvider 的模型拉取角标数据,
/// 此前方法已写但接口未挂=死代码永不渲染;角标文本同步改读 loc(relics 表增键,zhs 轻/重、
/// eng L/H,此前硬编码中文在英文环境渲染为不可读字形)。
/// </summary>
public abstract class HeronTrinketBase : AyakaRelicBase, IRelicExtraIconAmountLabelsProvider
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromPower<StrengthPower>(),
        HoverTipFactory.FromPower<DexterityPower>(),
    };

    protected abstract int TempStrengthPerFirstBlock { get; }

    protected abstract int TempDexterityPerFirstAttackHit { get; }

    protected abstract Task ApplyStrengthPower(Creature creature);

    protected abstract Task ApplyDexterityPower(PlayerChoiceContext choiceContext, Creature creature);

    // ---- 轻重击角标(D2):文本「轻/重」= 下一张牌的判定 ----

    /// <summary>悬停展开 轻击/重击 关键词(词条文本在 card_keywords.json,遗物是玩家遇到机制的第一处)。</summary>
    protected override IEnumerable<string> RegisteredKeywordIds
        => new[] { AyakaKeywords.LightHit, AyakaKeywords.HeavyHit };

    /// <summary>战斗中角标显示下一张牌的轻/重判定;战斗外不显示。刷新由 vanilla
    /// DisplayAmountChanged 事件驱动(RitsuLib 对 NRelicInventoryHolder.RefreshAmount 的
    /// postfix 会顺带同步文本角标),故各钩子只管调 InvokeDisplayAmountChanged。
    /// 文本读 loc(relics 表 STS2_AYAKA_RELIC_HERON_BADGE.LIGHT/.HEAVY,zhs 轻/重、eng L/H),
    /// 键缺失时回退中文字形(仅防御 loc 加载异常,正常必命中)。</summary>
    public IReadOnlyList<ExtraIconAmountLabelSlot> GetRelicExtraIconAmountLabelSlots()
    {
        if (!CombatManager.Instance.IsInProgress)
        {
            return Array.Empty<ExtraIconAmountLabelSlot>();
        }
        string label = AyakaParity.NextHitKind(base.Owner) == AyakaParity.HitKind.Light
            ? BadgeText(LightBadgeKey, "轻")
            : BadgeText(HeavyBadgeKey, "重");
        return new[]
        {
            new ExtraIconAmountLabelSlot(label, ExtraIconAmountLabelCorner.BottomRight),
        };
    }

    private const string LightBadgeKey = "STS2_AYAKA_RELIC_HERON_BADGE.LIGHT";
    private const string HeavyBadgeKey = "STS2_AYAKA_RELIC_HERON_BADGE.HEAVY";

    private static string BadgeText(string key, string fallback) =>
        LocString.GetIfExists("relics", key)?.GetFormattedText() ?? fallback;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // 出牌瞬间即翻转(入史先于结算则此刻值已正确,否则由下方 After 再校一次;多通知无害)。
        if (cardPlay.Card.Owner == base.Owner)
        {
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner == base.Owner)
        {
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        // 己方回合开始:计数归零,角标回到「轻」(Kunai 同款节律)。
        if (participants.Contains(base.Owner.Creature))
        {
            InvokeDisplayAmountChanged();
        }
        return Task.CompletedTask;
    }

    public override Task BeforeCombatStart()
    {
        _blockTriggerRound = -1;
        _hitTriggerRound = -1;
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        InvokeDisplayAmountChanged();
        return Task.CompletedTask;
    }

    internal bool BlockTriggeredThisRound => _blockTriggerRound == Owner.Creature.CombatState?.RoundNumber;
    internal bool HitTriggeredThisRound => _hitTriggerRound == Owner.Creature.CombatState?.RoundNumber;

    private int _blockTriggerRound = -1;
    private int _hitTriggerRound = -1;

    public override async Task AfterBlockGained(Creature creature, decimal amount, ValueProp props, CardModel? cardSource)
    {
        if (creature != base.Owner.Creature || amount <= 0m)
        {
            return;
        }
        int round = creature.CombatState!.RoundNumber;
        if (_blockTriggerRound == round)
        {
            return;
        }
        if (BlockGainsThisSideTurn(creature) == 1)
        {
            _blockTriggerRound = round;
            Flash();
            await ApplyStrengthPower(creature);
        }
    }

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        if (dealer != base.Owner.Creature || target.IsPlayer)
        {
            return;
        }
        if (!props.IsPoweredAttack() || cardSource is not { Type: CardType.Attack })
        {
            return;
        }
        int round = dealer.CombatState!.RoundNumber;
        if (_hitTriggerRound == round)
        {
            return;
        }
        if (AttackHitsThisSideTurn(dealer) == 1)
        {
            _hitTriggerRound = round;
            Flash();
            await ApplyDexterityPower(choiceContext, base.Owner.Creature);
        }
    }

    private static int BlockGainsThisSideTurn(Creature creature) =>
        CombatManager.Instance.History.Entries.OfType<BlockGainedEntry>()
            .Count((BlockGainedEntry e) => e.Receiver == creature && e.HappenedThisTurn(creature.CombatState));

    private static int AttackHitsThisSideTurn(Creature dealer) =>
        CombatManager.Instance.History.Entries.OfType<DamageReceivedEntry>()
            .Count((DamageReceivedEntry e) => e.Dealer == dealer && e.Result.Props.IsPoweredAttack() && e.HappenedThisTurn(dealer.CombatState));
}
