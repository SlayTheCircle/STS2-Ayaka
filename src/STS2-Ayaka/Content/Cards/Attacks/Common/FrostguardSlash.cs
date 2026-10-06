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
/// 寒冰剑护(普通攻击):造成 8 点伤害。轻击:伤害降低 4 点。将 1 张[霜见雪关扉]加入你的手牌。
/// 升级 10 伤害。雪关扉生成句以句号与轻击段分隔,按无条件效果实现(实现口径,记裁定档)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostguardSlash : AyakaCardBase
{
    private const decimal LightDamagePenalty = 4m;
    private const int GatesGenerated = 1;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(8m, ValueProp.Move) };

    public FrostguardSlash()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        decimal damage = base.DynamicVars.Damage.BaseValue - LightDamagePenalty * lightFires;
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Hand, GatesGenerated, base.Owner);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
    }
}
