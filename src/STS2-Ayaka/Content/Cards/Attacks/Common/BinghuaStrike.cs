using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰华打击(普通攻击):造成 7 点伤害,给予 1 层易伤。若目标此前已有易伤,再造成 3 点伤害并再给予 1 层易伤。
/// 升级 9 / 追加 5。「此前已有」按本卡结算前判定(否则刚施加的易伤会让条件恒真,条件即失去意义)。
/// 系族(裁定 K5):[打击]+[冰华]双字段——CanonicalTags 挂 Strike,AyakaFamilies.BinghuaMembers 同步登记。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaStrike : AyakaCardBase
{
    private const int VulnerableStacks = 1;

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(7m, ValueProp.Move),
        new CalculationBaseVar(0m),
        new ExtraDamageVar(3m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            static (card, target) => card.CombatState is null || target is null || target.GetPower<VulnerablePower>() is null
                ? 0m
                : 1m),
    };

    public BinghuaStrike()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        bool hadVulnerable = cardPlay.Target.GetPower<VulnerablePower>() is not null;
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, VulnerableStacks, base.Owner.Creature, this);
        if (hadVulnerable)
        {
            await DamageCmd.Attack(base.DynamicVars.ExtraDamage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, VulnerableStacks, base.Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars.ExtraDamage.UpgradeValueBy(2m);
    }
}
