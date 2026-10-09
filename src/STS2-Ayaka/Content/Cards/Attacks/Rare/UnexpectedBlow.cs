using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 出其不意(稀有攻击):造成 16 点伤害(Mirror 第二轮回执 #8:基础 22→16,升级增量 +6 保留→22)。轻击:你本回合每触发过一次轻击与重击效果,此伤害就
/// 下降 6 点(裁定 K6:计数随回合重置,卡面勘误加「本回合」;下限 0)。重击:额外消耗 1 点能量。
/// 升级 28。计数在登记自身前读取(「此前」不含本卡)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class UnexpectedBlow : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const decimal LightPenaltyPerTrigger = 6m;
    private const decimal HeavyExtraEnergy = 1m;

    /// <summary>轻击计价公式(此前已触发次数×6,下限 0):实算与预览共用(计数读法两侧同为「打出前」)。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
    {
        return CalculateDamage(value, lightFires, AyakaParity.TriggersThisTurn(card.Owner));
    }

    internal static decimal CalculateDamage(decimal value, int lightFires, int earlierTriggers)
        => Math.Max(0m, value - LightPenaltyPerTrigger * earlierTriggers * lightFires);

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityDamageVar(16m, ValueProp.Move, AdjustDamage) };

    public UnexpectedBlow()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        decimal damage = AdjustDamage(this, lightFires, heavyFires, base.DynamicVars.Damage.BaseValue);
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            await PlayerCmd.LoseEnergy(HeavyExtraEnergy * heavyFires, base.Owner);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(12m);
    }
}
