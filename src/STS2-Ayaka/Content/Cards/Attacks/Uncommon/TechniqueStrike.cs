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
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 技巧打击(罕见攻击):造成 4 点伤害。你的[打击]牌费用减少 1。
/// 重击:此卡费用降低 1,造成的伤害提升 3 点,然后消耗此卡(升级 6 伤害/重击 +4)。
/// 系族:[打击](K5 名含子串)。重击段的伤害提升按本次结算追加 3 点一段;费用降低按
/// 本场战斗修饰(ExhaustOnNextPlay 自消耗走引擎路由);重击三件事的顺序为伤害→费用→消耗。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class TechniqueStrike : AyakaCardBase
{
    private const int HeavyCostReduction = 1;

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(4m, ValueProp.Move),
        new PowerVar<TechniqueStrikePower>(1m),
        new IntVar("HeavyBonusDamage", 3m),
    };

    public TechniqueStrike()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await PowerCmd.Apply<TechniqueStrikePower>(choiceContext, base.Owner.Creature, base.DynamicVars["TechniqueStrikePower"].BaseValue, base.Owner.Creature, this);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (heavyFires > 0)
        {
            for (int i = 0; i < heavyFires; i++)
            {
                await DamageCmd.Attack(base.DynamicVars["HeavyBonusDamage"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(choiceContext);
            }
            base.EnergyCost.AddThisCombat(-HeavyCostReduction);
            ExhaustOnNextPlay = true;
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars["HeavyBonusDamage"].UpgradeValueBy(1m);
    }
}
