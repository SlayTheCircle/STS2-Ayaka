using System.Collections.Generic;
using System;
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
/// 风雪蔽目(罕见攻击,X 费):造成 5 点伤害 X 次。轻击:X 的值 +2,但造成伤害 -2。
/// 重击:造成的伤害 +5,但 X 的值 -1。升级:伤害保持 5,轻击 +2→+3、重击 +5→+8
/// (升级表口径,面加成走可升级变量)。每段伤害下限 0(K6 口径,与引擎钳制一致);次数下限 0。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BlizzardBlind : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const decimal LightDamagePenalty = 2m;
    private const int HeavyHitPenalty = 1;

    /// <summary>每段伤害公式(轻-2/重+面加成,下限 0):实算与预览共用。命中段数无预览管线,不做对齐。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
        => Math.Max(0m, value - LightDamagePenalty * lightFires + card.DynamicVars["HeavyDamageBonus"].BaseValue * heavyFires);

    protected override bool HasEnergyCostX => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new ParityDamageVar(5m, ValueProp.Move, AdjustDamage),
        new IntVar("LightBonusHits", 2m),
        new IntVar("HeavyDamageBonus", 5m),
    };

    public BlizzardBlind()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        int hits = ResolveEnergyXValue() + base.DynamicVars["LightBonusHits"].IntValue * lightFires - HeavyHitPenalty * heavyFires;
        decimal damage = AdjustDamage(this, lightFires, heavyFires, base.DynamicVars.Damage.BaseValue);
        if (hits > 0 && damage > 0m)
        {
            await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitCount(hits)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
        // 登记在攻击结算之后(内核「先结算后登记」既定模式,K3 方向;先登记会让本卡
        // 吃到自己触发经剑走偏锋施加的易伤加成)。计数结果不受时点影响。
        if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级表:伤害保持 5 不变;轻击 X 加成 +2→+3、重击伤害加成 +5→+8。
        base.DynamicVars["LightBonusHits"].UpgradeValueBy(1m);
        base.DynamicVars["HeavyDamageBonus"].UpgradeValueBy(3m);
    }
}
