using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 刀剑乱舞(普通攻击):造成 6 点伤害。重击:本场战斗中,你的[打击]额外造成 3 点伤害,
/// 然后消耗此卡。升级 0 费 / 9 伤害 / 额外 4 点。
/// 增益按真实重击触发次数叠加;额外结算只消耗自身一次。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class SwordFlurry : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6m, ValueProp.Move),
        new PowerVar<SwordFlurryPower>(3m),
    };

    public SwordFlurry()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (heavyFires > 0)
        {
            for (int i = 0; i < heavyFires; i++)
            {
                await PowerCmd.Apply<SwordFlurryPower>(choiceContext, base.Owner.Creature, base.DynamicVars["SwordFlurryPower"].BaseValue, base.Owner.Creature, this);
            }
            // 原版在 OnPlay 前缓存结果牌堆,须直接消耗;额外打出时避免重复消耗钩子。
            if (Pile?.Type != PileType.Exhaust)
            {
                await CardCmd.Exhaust(choiceContext, this);
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m);
        base.EnergyCost.UpgradeBy(-1);
        base.DynamicVars["SwordFlurryPower"].UpgradeValueBy(1m);
    }
}
