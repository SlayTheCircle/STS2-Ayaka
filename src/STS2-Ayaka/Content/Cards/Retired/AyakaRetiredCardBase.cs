using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>保留旧存档身份与玩法；退出牌库、奖励、变牌与战斗生成。</summary>
public abstract class AyakaRetiredCardBase : AyakaCardBase
{
    protected AyakaRetiredCardBase(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target, showInCardLibrary: false) { }

    // 退役模型不在池的 AllCards 内，显式保留旧牌的配色与能量归属。
    public sealed override CardPoolModel Pool => ModelDb.CardPool<AyakaCardPool>();
    public sealed override bool CanBeGeneratedInCombat => false;
}
