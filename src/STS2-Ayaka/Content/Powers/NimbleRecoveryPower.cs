using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 灵巧回避的延迟回复(一次性标记):你打出下一张牌后,恢复 4 点生命;
/// 如果那张牌触发了重击效果,再恢复 3 点。Amount 承载基础回复量(升级不变)。
/// </summary>
[RegisterPower]
public sealed class NimbleRecoveryPower : AyakaPowerBase
{
    private const decimal HeavyBonusHeal = 3m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player)
        {
            return;
        }
        await CreatureCmd.Heal(base.Owner, base.Amount);
        if (AyakaParity.KindOf(cardPlay) == AyakaParity.HitKind.Heavy)
        {
            await CreatureCmd.Heal(base.Owner, HeavyBonusHeal);
        }
        await PowerCmd.Remove(this);
    }
}
