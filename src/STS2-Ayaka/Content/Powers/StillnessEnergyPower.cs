using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 以静制动的延迟能量标记:下个回合开始时,获得 1 点能量,然后自移除。
/// </summary>
[RegisterPower]
public sealed class StillnessEnergyPower : AyakaPowerBase
{
    private const decimal EnergyNextTurn = 1m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        await PlayerCmd.GainEnergy(EnergyNextTurn, player);
        await PowerCmd.Remove(this);
    }
}
