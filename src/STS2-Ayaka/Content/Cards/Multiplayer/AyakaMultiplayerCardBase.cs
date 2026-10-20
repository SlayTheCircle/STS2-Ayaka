using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Combat.CardTargeting;

namespace AyakaMod.Content.Cards;

/// <summary>联机卡使用原生卡池约束；定向支援仅能选择另一名存活玩家。</summary>
public abstract class AyakaMultiplayerCardBase : AyakaCardBase
{
    public static readonly TargetType OtherPlayer = CustomTargetType.RegisterSingleTargetType(
        ModEntry.ModId, "other_player", (target, player) =>
            target.IsAlive && target.IsPlayer && target.Player != player && target.Side == player.Creature.Side);

    protected AyakaMultiplayerCardBase(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target) { }

    public sealed override CardMultiplayerConstraint MultiplayerConstraint => CardMultiplayerConstraint.MultiplayerOnly;
}
