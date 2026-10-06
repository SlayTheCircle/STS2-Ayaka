using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 风雪蔽目(罕见攻击,X 费):造成 5 点伤害 X 次。轻击:X 的值 +2,但造成伤害 -2。
/// 重击:造成的伤害 +5,但 X 的值 -1。升级基础伤害 6。次数下限 0。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BlizzardBlind : AyakaCardBase
{
    private const int LightBonusHits = 2;
    private const decimal LightDamagePenalty = 2m;
    private const decimal HeavyDamageBonus = 5m;
    private const int HeavyHitPenalty = 1;

    protected override bool HasEnergyCostX => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(5m, ValueProp.Move) };

    public BlizzardBlind()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        int hits = ResolveEnergyXValue() + LightBonusHits * lightFires - HeavyHitPenalty * heavyFires;
        decimal damage = base.DynamicVars.Damage.BaseValue - LightDamagePenalty * lightFires + HeavyDamageBonus * heavyFires;
        if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
        if (hits > 0 && damage > 0m)
        {
            await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitCount(hits)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
    }
}
