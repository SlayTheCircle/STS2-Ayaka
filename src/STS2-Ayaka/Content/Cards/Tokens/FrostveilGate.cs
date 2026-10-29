using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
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
/// 霜见雪关扉(生成状态牌):不能被打出。保留。当你宣布回合结束时,此牌若在手牌中,
/// 对所有敌人造成 5 点伤害。此卡被消耗时,将 1 张伤害提升 1 点的复制品加入你的弃牌堆
/// (裁定 R2:复制品可叠加成长——复制品继承当前伤害再 +1,经 CreateClone 战斗克隆,
/// BaseValue 直写随克隆持久,Dehya AscendingMastery 先例)。
/// 保留与触发的管线依据(2026-10-07 审查):原版回合末对 HasTurnEndInHandEffect 卡为
/// 「移入 Play 堆 → OnTurnEndInHand → 无条件入弃牌堆」(CombatManager.ResolveTurnEndCardEffects
/// 仅 Ethereal 分支例外,无任何 Retain 拦截),保留判定只在 PhaseTwo 的 FlushPlayerHand 读取
/// ShouldRetainThisTurn,先走 OnTurnEndInHand 管线的卡永不可达——故不挂 HasTurnEndInHandEffect,
/// 改由卡侧 BeforeSideTurnEnd 钩子结算伤害(卡在战斗堆即收钩,SkyCleaver/HowlFromBeyond 同款;
/// 同钩子内 Power 先于卡牌派发,满足 R1「能力先于门扉」),卡留在手牌由 Retain 关键词经
/// FlushPlayerHand 处理保留。
/// 2026-10-27 平衡(维护者裁定):去掉 0.2.0 新增的虚无——回合末不再自耗,门扉跨回合保留在手,
/// 成长复制品仅由外部消耗效果触发(冰封千里/雪漫山门/落樱飞雪变化经济内)。
/// K10:任何结束回合时点(含闲暇时光主动结束)都触发——PlayerCmd.EndTurn 走同一
/// EndPlayerTurnPhaseOne 管线,BeforeSideTurnEnd 照常派发。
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

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5m, ValueProp.Unpowered | ValueProp.Move),
    };

    public FrostveilGate()
        : base(-1, CardType.Status, CardRarity.Status, TargetType.None)
    {
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player || !participants.Contains(base.Owner.Creature) || base.Pile?.Type != PileType.Hand)
        {
            return;
        }
        // The Bomb 同款 AoE 重载:伤害值带 Unpowered 口径,不吃力量/虚弱。
        // 卡牌身份必须随伤害传入(Burn 先例,0.111.0 六参/0.107.1 五参重载):霜风锐势按
        // cardSource 识别门扉伤害,走 4 参重载时 cardSource 恒 null 其守卫永不命中——
        // 2026-10-07 验收「锐势不生效」根因;预览管线同一入口问询,卡面数字随之吃到 +N。
#if MOD_GAME_0107_1
        await CreatureCmd.Damage(choiceContext, base.CombatState!.HittableEnemies, base.DynamicVars.Damage, base.Owner.Creature, this);
#else
        await CreatureCmd.Damage(choiceContext, base.CombatState!.HittableEnemies, base.DynamicVars.Damage, base.Owner.Creature, this, null);
#endif
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card != this)
        {
            return;
        }
        CardModel copy = CreateClone();
        copy.DynamicVars.Damage.BaseValue = base.DynamicVars.Damage.BaseValue + GrowthPerExhaust;
        CardPileAddResult result = await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Discard, base.Owner);
        // Both targets omit the animated add-finished callback for a new card going directly
        // into discard (no old pile and no NCard). The instance/history are correct, but the
        // combat pile counter listens to this completion event rather than ContentsChanged.
        if (result.success && copy.Pile?.Type == PileType.Discard)
        {
            copy.Pile.InvokeCardAddFinished();
        }
    }
}
