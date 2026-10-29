using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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

namespace AyakaMod.Content.Cards;

/// <summary>
/// 落雪如灰(稀有攻击,2026-10-20展示名；模型身份保持):你的消耗牌堆中每有 1 张牌,就对敌人造成 1 点伤害 1 次。
/// 升级改为 0 费。计算三件套(原版 AshenStrike 同构,乘数=消耗堆总数)。
/// 2026-10-27 平衡:每张伤害 2→1,升级由 +1 伤改为费用 1→0。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class AshfallSweep : AyakaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CalculationBaseVar(0m),
        new ExtraDamageVar(1m),
        new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            static (card, _) => card.CombatState is null
                ? 0m
                : PileType.Exhaust.GetPile(card.Owner).Cards.Count),
    };

    public AshfallSweep()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int hits = PileType.Exhaust.GetPile(base.Owner).Cards.Count;
        if (hits > 0)
        {
            await DamageCmd.Attack(base.DynamicVars.ExtraDamage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitCount(hits)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
