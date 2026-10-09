using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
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
/// 强攻代守(稀有攻击):造成 16 点伤害,抽 1 张牌。轻击:造成的伤害下降 8 点。
/// 如果你没有格挡,获得 15 点格挡,可丢弃至多1张牌。升级 18 伤害。
/// 「没有格挡」在伤害结算后判定(轻击段);弃牌可选0到1张。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class AssaultCover : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private const decimal LightDamagePenalty = 8m;
    private const decimal NoBlockCover = 15m;
    private const int CardsToDiscard = 1;

    /// <summary>轻击伤害公式(下限 0,K6 口径,与引擎 Hook.ModifyDamage 返回钳制一致;
    /// 消除检视堆路径负数预览):实算与预览共用。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
        => Math.Max(0m, value - LightDamagePenalty * lightFires);

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityDamageVar(16m, ValueProp.Move, AdjustDamage) };

    public AssaultCover()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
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
        await CardPileCmd.Draw(choiceContext, 1, base.Owner);
        if (lightFires > 0 && base.Owner.Creature.Block <= 0m)
        {
            await CreatureCmd.GainBlock(base.Owner.Creature, new BlockVar(NoBlockCover, ValueProp.Move), cardPlay);
            await CardCmd.Discard(choiceContext, await OptionalSelection.FromHandForDiscard(
                choiceContext, base.Owner, new CardSelectorPrefs(OptionalSelection.DiscardPrompt, 0, CardsToDiscard) { Cancelable = true }, null, this));
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        else if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
