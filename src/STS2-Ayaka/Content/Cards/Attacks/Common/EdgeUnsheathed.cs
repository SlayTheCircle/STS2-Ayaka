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

namespace AyakaMod.Content.Cards;

/// <summary>
/// 锋芒毕露(普通攻击):造成 11 点伤害。目标每有 1 层易伤,就再追加 2 点伤害 1 次。
/// 升级 13 / 每层 3。追加伤害为独立小段(每层一段),走 DamageCmd 全修正;
/// 面板显示用计算三件套(基准 0 + 每份 ExtraDamage × 易伤层数)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class EdgeUnsheathed : AyakaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(11m, ValueProp.Move),
        new CalculationBaseVar(0m),
        new ExtraDamageVar(2m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            static (card, target) => card.CombatState is null || target is null
                ? 0m
                : target.GetPower<VulnerablePower>()?.Amount ?? 0),
    };

    public EdgeUnsheathed()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int vulnerableStacks = cardPlay.Target.GetPower<VulnerablePower>()?.Amount ?? 0;
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (vulnerableStacks > 0)
        {
            await DamageCmd.Attack(base.DynamicVars.ExtraDamage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitCount(vulnerableStacks)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}
