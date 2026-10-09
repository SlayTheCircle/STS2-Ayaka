using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
/// 寒冰剑护(普通攻击):造成 8 点伤害。轻击:伤害降低 4 点。将 1 张[霜见雪关扉]加入你的手牌。
/// 升级10伤害；每次轻击完整生成1张门扉，抑制/重击不生成。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostguardSlash : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private const decimal LightDamagePenalty = 4m;
    private const int GatesGenerated = 1;

    /// <summary>轻击伤害公式(下限 0,K6 口径,与引擎 Hook.ModifyDamage 返回钳制一致;
    /// 消除检视堆路径负数预览):实算与预览共用。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
        => Math.Max(0m, value - LightDamagePenalty * lightFires);

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromCard<FrostveilGate>() };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityDamageVar(8m, ValueProp.Move, AdjustDamage) };

    public FrostguardSlash()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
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
            await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Hand, GatesGenerated * lightFires, base.Owner);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
