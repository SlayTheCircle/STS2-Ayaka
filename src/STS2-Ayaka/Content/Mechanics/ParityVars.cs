using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Mechanics;

/// <summary>
/// 轻重击感知的卡牌变量(2026-10-07 预览对齐轮):让「打出时会按轻/重击修正数值」的卡,
/// 其卡面/瞄准预览数字与实算一致。预览侧用 <see cref="AyakaParity.PreviewFires"/> 无副作用取数,
/// 并把修正后的数值代入与 vanilla <see cref="DamageVar"/>/<see cref="BlockVar"/> 相同的
/// hook 管线重算(与实算路径 DamageCmd/GainBlock 收到「已修正数值」完全同构,
/// 易伤等乘法钩子下与「base 结果事后加减」不等价,故整体复刻而非包装)。
/// 实算侧:卡类持同一份 Adjust 公式(static 方法),OnPlay 与本类的预览共用,消灭双份公式。
/// </summary>
public static class ParityVars
{
    /// <summary>预览取数仅在战斗内生效(与 vanilla CalculatedVar 的守卫一致)。</summary>
    public static bool PreviewActive(CardModel card)
        => CombatManager.Instance.IsInProgress && card.CombatState is not null;
}

/// <summary>
/// 伤害变量:构造时给出「(卡, 轻击结算次数, 重击结算次数, 数值) → 修正后数值」公式。
/// 实算由卡类 OnPlay 调同一公式后交 DamageCmd;预览由本类把修正值代入 hook 管线。
/// </summary>
public sealed class ParityDamageVar : DamageVar
{
    private readonly Func<CardModel, int, int, decimal, decimal> _adjust;

    public ParityDamageVar(decimal damage, ValueProp props, Func<CardModel, int, int, decimal, decimal> adjust)
        : base(damage, props)
    {
        _adjust = adjust;
    }

    public ParityDamageVar(string name, decimal damage, ValueProp props, Func<CardModel, int, int, decimal, decimal> adjust)
        : base(name, damage, props)
    {
        _adjust = adjust;
    }

    // Unmodified damage for a fixed play decision; also used by optional prediction sessions.
    internal decimal Adjust(CardModel card, int light, int heavy) => _adjust(card, light, heavy, BaseValue);

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (!ParityVars.PreviewActive(card))
        {
            base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
            return;
        }
        int lightFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Light);
        int heavyFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Heavy);
        decimal adjusted = _adjust(card, lightFires, heavyFires, base.BaseValue);
        // 与 DamageVar.UpdateCardPreview 逐行同构,仅把代入值从 BaseValue 换成修正后的 adjusted
        // (hook 从原始值整体重算并覆写附魔结果,是 vanilla 预览的既定语义)。
        decimal num = adjusted;
        EnchantmentModel? enchantment = card.Enchantment;
        if (enchantment != null)
        {
            num += enchantment.EnchantDamageAdditive(num, Props);
            num *= enchantment.EnchantDamageMultiplicative(num, Props);
            if (!card.IsEnchantmentPreview)
            {
                base.EnchantedValue = num;
            }
        }
        if (runGlobalHooks)
        {
#if MOD_GAME_0107_1
            // 0.107.1 的 ModifyDamage 少 CardPlay 参(预览恒传 null,语义等价);见 AyakaPowerBase 同款垫片说明。
            num = Hook.ModifyDamage(card.Owner.RunState, card.CombatState, target, card.Owner.Creature, adjusted, Props, card, ModifyDamageHookType.All, previewMode, out IEnumerable<AbstractModel> _);
#else
            num = Hook.ModifyDamage(card.Owner.RunState, card.CombatState, target, card.Owner.Creature, adjusted, Props, card, null, ModifyDamageHookType.All, previewMode, out IEnumerable<AbstractModel> _);
#endif
        }
        base.PreviewValue = num;
    }
}

/// <summary>格挡变量的轻重击感知版(管线复刻同 ParityDamageVar,ModifyBlock 两版签名一致)。</summary>
public sealed class ParityBlockVar : BlockVar
{
    private readonly Func<CardModel, int, int, decimal, decimal> _adjust;

    public ParityBlockVar(decimal block, ValueProp props, Func<CardModel, int, int, decimal, decimal> adjust)
        : base(block, props)
    {
        _adjust = adjust;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (!ParityVars.PreviewActive(card))
        {
            base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
            return;
        }
        int lightFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Light);
        int heavyFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Heavy);
        decimal adjusted = _adjust(card, lightFires, heavyFires, base.BaseValue);
        decimal num = adjusted;
        EnchantmentModel? enchantment = card.Enchantment;
        if (enchantment != null)
        {
            num += enchantment.EnchantBlockAdditive(num);
            num *= enchantment.EnchantBlockMultiplicative(num);
            if (!card.IsEnchantmentPreview)
            {
                base.EnchantedValue = num;
            }
        }
        if (runGlobalHooks)
        {
            num = Hook.ModifyBlock(card.CombatState!, card.Owner.Creature, adjusted, Props, card, null, out IEnumerable<AbstractModel> _);
        }
        base.PreviewValue = num;
    }
}

/// <summary>
/// 抽牌数变量的轻重击感知版(CardsVar 无 hook 管线,预览=公式直接求值;冰华霰步「轻击少抽2」用)。
/// </summary>
public sealed class ParityCardsVar : CardsVar
{
    private readonly Func<CardModel, int, int, decimal, decimal> _adjust;

    public ParityCardsVar(int cards, Func<CardModel, int, int, decimal, decimal> adjust)
        : base(cards)
    {
        _adjust = adjust;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (!ParityVars.PreviewActive(card))
        {
            return;
        }
        int lightFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Light);
        int heavyFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Heavy);
        base.PreviewValue = _adjust(card, lightFires, heavyFires, base.BaseValue);
    }
}

/// <summary>
/// 给予 Power 层数变量的轻重击感知版(奉行手段「轻击易伤-1层」用):把修正层数代入
/// ModifyPowerAmountGiven 管线,与 PowerCmd.Apply 侧「先算层数再走管线」同构。
/// </summary>
public sealed class ParityPowerVar<T> : PowerVar<T> where T : PowerModel
{
    private readonly Func<CardModel, int, int, decimal, decimal> _adjust;

    public ParityPowerVar(decimal powerAmount, Func<CardModel, int, int, decimal, decimal> adjust)
        : base(powerAmount)
    {
        _adjust = adjust;
    }

    public decimal Adjust(CardModel card, int lightFires, int heavyFires)
        => _adjust(card, lightFires, heavyFires, base.BaseValue);

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (!ParityVars.PreviewActive(card) || !runGlobalHooks)
        {
            base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
            return;
        }
        int lightFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Light);
        int heavyFires = AyakaParity.PreviewFires(card, AyakaParity.HitKind.Heavy);
        decimal adjusted = _adjust(card, lightFires, heavyFires, base.BaseValue);
        base.PreviewValue = Hook.ModifyPowerAmountGiven(card.CombatState!, ModelDb.Power<T>(), card.Owner.Creature, adjusted, target, card, out IEnumerable<AbstractModel> _);
    }
}

/// <summary>
/// 按面切换卡的门控伤害变量(有得有失/冰华怒放):仅当 <paramref name="activeKind"/> 面将结算时
/// 走常规预览,否则预览归 0(该面完全不发生伤害,保留 base 数值反而误导瞄准)。
/// 相得益彰待定→该面将结算→正常显示;白鹭之舞抑制→归 0。
/// </summary>
public sealed class GatedDamageVar : DamageVar
{
    private readonly AyakaParity.HitKind _activeKind;

    public GatedDamageVar(decimal damage, ValueProp props, AyakaParity.HitKind activeKind)
        : base(damage, props)
    {
        _activeKind = activeKind;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (ParityVars.PreviewActive(card) && AyakaParity.PreviewFires(card, _activeKind) == 0)
        {
            base.PreviewValue = 0m;
            return;
        }
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
    }
}

/// <summary>按面切换卡的门控格挡变量(有得有失重击面的格挡用)。</summary>
public sealed class GatedBlockVar : BlockVar
{
    private readonly AyakaParity.HitKind _activeKind;

    public GatedBlockVar(decimal block, ValueProp props, AyakaParity.HitKind activeKind)
        : base(block, props)
    {
        _activeKind = activeKind;
    }

    public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target, bool runGlobalHooks)
    {
        if (ParityVars.PreviewActive(card) && AyakaParity.PreviewFires(card, _activeKind) == 0)
        {
            base.PreviewValue = 0m;
            return;
        }
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
    }
}
