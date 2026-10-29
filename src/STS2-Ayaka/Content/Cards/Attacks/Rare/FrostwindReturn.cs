using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜风重临(稀有攻击,1 费):你的弃牌堆中每有 1 张[霜见雪关扉],就对所有敌人造成 2 点伤害 1 次。
/// 升级每张 3 点。系族:[霜风](K5)。段数按弃牌堆雪关扉数,伤害走 ExtraDamage 每段值,
/// 面板用计算三件套显示总量(原版 AshenStrike 同构)。
/// 2026-10-27 平衡:费用 2→1,计数堆消耗牌堆→弃牌堆。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostwindReturn : AyakaCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromCard<FrostveilGate>() };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CalculationBaseVar(0m),
        new ExtraDamageVar(2m),
        new FrostwindReturnDamageVar().WithMultiplier(
            static (card, _) => card.CombatState is null ? 0m : CountGates(card)),
    };

    public FrostwindReturn()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int hits = CountGates(this);
        if (hits > 0)
        {
            await DamageCmd.Attack(base.DynamicVars.ExtraDamage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState!)
                .WithHitCount(hits)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }
    }

    private static int CountGates(CardModel card) =>
        PileType.Discard.GetPile(card.Owner).Cards.Count(static (CardModel c) => c is FrostveilGate);

    private sealed class FrostwindReturnDamageVar : CalculatedDamageVar
    {
        public FrostwindReturnDamageVar()
            : base(ValueProp.Move)
        {
        }

        public override void UpdateCardPreview(CardModel card, CardPreviewMode previewMode, Creature? target,
            bool runGlobalHooks)
        {
            // 0 段时不能继续走 ModifyDamage:原版 Hook 即使面对 0 基础伤害也会加力量并套用易伤。
            if (card.CombatState is null || CountGates(card) == 0)
            {
                base.PreviewValue = 0m;
                return;
            }
            base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}
