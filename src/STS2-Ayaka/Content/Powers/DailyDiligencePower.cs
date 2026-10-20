using MegaCrit.Sts2.Core.Models.Powers;
using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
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
/// 日日精进(技能卡[日日精进]施加,本回合内):你每打出 1 张[打击],就获得 N 点力量。
/// 回合末仅移除监听器;已经获得的普通力量保持到战斗结束。
/// </summary>
[RegisterPower]
public sealed class DailyDiligencePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        HoverTipFactory.FromPower<StrengthPower>(),
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player || !AyakaFamilies.IsStrike(cardPlay.Card))
        {
            return;
        }
        await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner, base.Amount, base.Owner, cardPlay.Card);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(base.Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
