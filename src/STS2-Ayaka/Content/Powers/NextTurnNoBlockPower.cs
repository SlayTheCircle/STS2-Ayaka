using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 殚精竭虑的重击代价标记:你下个回合不能获得格挡(裁定 R6,参考原版无色禁格挡牌)。
/// 在自己下个回合开始时装载真实禁格挡(NoBlockThisTurnPower)并自移除——
/// 推迟到回合开始,避免本回合余下时间即被禁。
/// </summary>
[RegisterPower]
public sealed class NextTurnNoBlockPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Block),
    };

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player != base.Owner.Player)
        {
            return;
        }
        await PowerCmd.Apply<NoBlockThisTurnPower>(choiceContext, base.Owner, 1, base.Owner, null);
        await PowerCmd.Remove(this);
    }
}
