using System;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;
using AyakaMod.Content.Cards;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Mechanics.Parity;

[Flags]
public enum ParityEffects { None = 0, Light = 1, Heavy = 2, Both = Light | Heavy }

/// <summary>可执行效果资格与教学关键词独立；授予效果必须适用于本卡。</summary>
internal static class ParityEligibility
{
    public static ParityEffects For(CardModel card)
    {
        ParityEffects effects = (card as AyakaCardBase)?.NativeParityEffects ?? ParityEffects.None;
        if (card.Owner.Creature.GetPower<BladeResolvePower>() is not null && AyakaFamilies.IsStrike(card) && card.Type == CardType.Attack
            || card.Owner.Creature.GetPower<WeakPointDefensePower>() is not null && AyakaFamilies.IsDefend(card) && card.GainsBlock)
        {
            effects |= ParityEffects.Heavy;
        }
        return effects;
    }
}

/// <summary>预览、支付和单次打出共用的无副作用结算公式。</summary>
internal readonly record struct ParityDecision(int Light, int Heavy)
{
    public int Fires(AyakaParity.HitKind kind) => kind == AyakaParity.HitKind.Light ? Light : Heavy;

    public static ParityDecision Calculate(ParityEffects effects, AyakaParity.HitKind kind,
        bool suppressed, bool dual, bool oil, bool firstHeavyEcho)
    {
        if (suppressed)
        {
            return default;
        }
        bool light = (effects & ParityEffects.Light) != 0 && (dual || kind == AyakaParity.HitKind.Light);
        bool heavy = (effects & ParityEffects.Heavy) != 0 && (dual || kind == AyakaParity.HitKind.Heavy);
        return new ParityDecision(light ? (oil ? AyakaParity.OilTriggerTimes : 1) : 0,
            heavy ? (oil && !light ? AyakaParity.OilTriggerTimes : 1) + (firstHeavyEcho ? 1 : 0) : 0);
    }
}
