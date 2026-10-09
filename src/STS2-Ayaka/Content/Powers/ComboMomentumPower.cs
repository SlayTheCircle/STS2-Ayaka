using MegaCrit.Sts2.Core.Models.Powers;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 连击之势(技能卡[连击之势]施加,本回合内):你每触发一次轻击效果,便在本回合内获得 1 点力量。
/// 回合结束自移除(Dehya ThisTurnNoBlockPower 先例);力量走临时族子类,引擎回合末移除。
/// </summary>
[RegisterPower]
public sealed class ComboMomentumPower : AyakaPowerBase, AyakaParity.IParityListener
{
    private const int TemporaryStrengthPerLight = 1;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(Keywords.AyakaKeywords.LightHit).Concat(new[] { HoverTipFactory.FromPower<StrengthPower>() });

    public async Task OnParityTriggered(PlayerChoiceContext choiceContext, AyakaParity.HitKind kind, CardModel card)
    {
        if (kind != AyakaParity.HitKind.Light)
        {
            return;
        }
        await PowerCmd.Apply<ComboMomentumStrengthPower>(choiceContext, base.Owner, TemporaryStrengthPerLight, base.Owner, card);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(base.Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
