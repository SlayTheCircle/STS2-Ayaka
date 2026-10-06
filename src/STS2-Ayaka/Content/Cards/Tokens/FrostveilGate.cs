using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜见雪关扉(生成状态牌):不能被打出。保留。当你宣布回合结束时,此牌若在手牌中,
/// 对所有敌人造成 5 点伤害。此卡被消耗时,将 1 张伤害提升 1 点的复制品加入你的弃牌堆
/// (裁定 R2:复制品可叠加成长——复制品继承当前伤害再 +1,经 CreateClone 战斗克隆,
/// BaseValue 直写随克隆持久,Dehya AscendingMastery 先例)。
/// K10:任何结束回合时点(含主动结束)都触发——走引擎 OnTurnEndInHand 管线。
/// 伤害走 Unpowered 口径(原版 Burn 先例,状态牌不吃力量/虚弱);敌人清单读伤害前快照。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostveilGate : AyakaCardBase
{
    private const decimal GrowthPerExhaust = 1m;

    public override int MaxUpgradeLevel => 0;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new HashSet<CardKeyword>
    {
        CardKeyword.Unplayable,
        CardKeyword.Retain,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5m, ValueProp.Unpowered | ValueProp.Move),
    };

    public override bool HasTurnEndInHandEffect => true;

    public FrostveilGate()
        : base(-1, CardType.Status, CardRarity.Status, TargetType.None)
    {
    }

    protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
    {
        // The Bomb 同款 AoE 重载:伤害值带 Unpowered 口径,不吃力量/虚弱。
        await CreatureCmd.Damage(choiceContext, base.CombatState!.HittableEnemies, base.DynamicVars.Damage, base.Owner.Creature);
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card != this)
        {
            return;
        }
        CardModel copy = CreateClone();
        copy.DynamicVars.Damage.BaseValue = base.DynamicVars.Damage.BaseValue + GrowthPerExhaust;
        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Discard, base.Owner);
    }
}
