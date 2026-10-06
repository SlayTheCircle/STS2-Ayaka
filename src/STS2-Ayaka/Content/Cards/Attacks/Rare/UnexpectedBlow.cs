using System;
using System.Collections.Generic;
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
/// 出其不意(稀有攻击):造成 22 点伤害。轻击:你本回合每触发过一次轻击与重击效果,此伤害就
/// 下降 6 点(裁定 K6:计数随回合重置,卡面勘误加「本回合」;下限 0)。重击:额外消耗 1 点能量。
/// 升级 28。计数在登记自身前读取(「此前」不含本卡)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class UnexpectedBlow : AyakaCardBase
{
    private const decimal LightPenaltyPerTrigger = 6m;
    private const decimal HeavyExtraEnergy = 1m;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(22m, ValueProp.Move) };

    public UnexpectedBlow()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        int priorTriggers = AyakaParity.TriggersThisTurn(base.Owner);
        decimal damage = base.DynamicVars.Damage.BaseValue - LightPenaltyPerTrigger * priorTriggers * lightFires;
        if (damage < 0m)
        {
            damage = 0m;
        }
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
        base.DynamicVars.Damage.UpgradeValueBy(6m);
    }
}
