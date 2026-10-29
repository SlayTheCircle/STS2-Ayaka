using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 以静制动的延迟抽牌标记:下个回合开始时,抽累计Amount张牌,然后自移除。
/// 2026-10-27 平衡随以静制动新增,结构与 StillnessEnergyPower 对称。
/// </summary>
[RegisterPower]
public sealed class StillnessDrawPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        await CardPileCmd.Draw(choiceContext, (int)base.Amount, base.Owner.Player);
        await PowerCmd.Remove(this);
    }
}
