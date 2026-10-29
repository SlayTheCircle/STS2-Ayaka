using System.Collections.Generic;
using System;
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
/// 背水一战(罕见攻击):造成 22 点伤害。轻击:失去 9 点生命,然后消耗此卡。
/// 重击:此牌造成的伤害减半。升级 26。自伤走 HpLossCmd.LoseHpFromCard(Dehya 先例);
/// 减半按重击次数逐次折半(油膏三连=连折三次,字面口径)。
/// 2026-10-27 平衡:稀有降回罕见。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class LastStand : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    internal const decimal LightHpLoss = 9m;

    /// <summary>重击减半公式(逐次 ÷2):实算与预览共用(先折半后吃力量,与 DamageCmd 管线顺序一致)。</summary>
    private static decimal AdjustDamage(CardModel card, int lightFires, int heavyFires, decimal value)
    {
        for (int i = 0; i < heavyFires; i++)
        {
            value /= 2m;
        }
        return value;
    }

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromKeyword(CardKeyword.Exhaust) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityDamageVar(22m, ValueProp.Move, AdjustDamage) };

    public LastStand()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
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
            await Compat.HpLossCmd.LoseHpFromCard(choiceContext, base.Owner.Creature, LightHpLoss * lightFires, this, cardPlay);
            // 消耗须在 OnPlay 内直接执行:引擎 OnPlayWrapper 在调 OnPlay 之前就缓存了结果牌堆
            // (CardModel.GetResultLocationForCardPlay 已读取并复位 ExhaustOnNextPlay),此处置
            // 标志对本次打出无效且会残留误伤本回合再次打出的实例(Dehya LionGlare 同款修正);
            // 轻击是否触发要结算时才知道,无法用覆写 GetResultLocationForCardPlay 前置表达。
            await CardCmd.Exhaust(choiceContext, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(4m);
    }
}
