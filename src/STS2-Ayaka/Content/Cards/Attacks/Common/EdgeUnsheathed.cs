using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
/// 升级仅每层 2→3(升级表口径:基础伤害保持 11)。追加伤害为独立小段(每层一段),
/// 走 DamageCmd 全修正。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class EdgeUnsheathed : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<VulnerablePower>() };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(11m, ValueProp.Move),
        new ExtraDamageVar(2m),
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
        // 升级表:伤害保持 11,仅每层追加 2→3。
        base.DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}
