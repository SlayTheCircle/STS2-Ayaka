using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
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
/// 打击(初始卡):造成 6 点伤害。轻击:伤害降低 3 点,给予 1 层易伤。升级 9。
/// 轻击数值不随升级变化(原案),故用常量不入 DynamicVar。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class AyakaStrike : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private const decimal LightDamagePenalty = 3m;
    private const int LightVulnerableStacks = 1;

    /// <summary>轻击伤害公式(下限 0,K6 口径,与引擎 Hook.ModifyDamage 返回钳制一致;
    /// 消除检视堆路径负数预览):OnPlay 实算与 ParityDamageVar 预览共用的单一来源。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
        => Math.Max(0m, value - LightDamagePenalty * lightFires);

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<VulnerablePower>() };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityDamageVar(6m, ValueProp.Move, AdjustDamage) };

    public AyakaStrike()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        decimal damage = AdjustDamage(this, lightFires, 0, base.DynamicVars.Damage.BaseValue);
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (lightFires > 0)
        {
            // 裁定 K3:先结算伤害,后施加易伤(原版痛击先例,易伤不影响本次伤害)。
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, LightVulnerableStacks * lightFires, base.Owner.Creature, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m);
    }
}
