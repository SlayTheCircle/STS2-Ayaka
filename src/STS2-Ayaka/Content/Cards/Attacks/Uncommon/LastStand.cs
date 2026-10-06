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
/// 背水一战(罕见攻击):造成 22 点伤害。轻击:失去 9 点生命,然后消耗此卡。
/// 重击:此牌造成的伤害减半。升级 26。自伤走 HpLossCmd.LoseHpFromCard(Dehya 先例);
/// 减半按重击次数逐次折半(油膏三连=连折三次,字面口径)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class LastStand : AyakaCardBase
{
    private const decimal LightHpLoss = 9m;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(22m, ValueProp.Move) };

    public LastStand()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        decimal damage = base.DynamicVars.Damage.BaseValue;
        for (int i = 0; i < heavyFires; i++)
        {
            damage /= 2m;
        }
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (lightFires > 0)
        {
            await Compat.HpLossCmd.LoseHpFromCard(choiceContext, base.Owner.Creature, LightHpLoss * lightFires, this, cardPlay);
            ExhaustOnNextPlay = true;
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
