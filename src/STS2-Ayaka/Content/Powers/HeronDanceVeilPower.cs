using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Keywords;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 白鹭之舞抑制标记(技能卡[白鹭之舞]施加,本回合内):轻击与重击效果都不会被触发
/// (裁定 K8:打出后本回合全部轻/重效果)。AyakaParity.EffectFires 读取本标记归零结算次数。
/// 回合结束自移除。
/// </summary>
[RegisterPower]
public sealed class HeronDanceVeilPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(Keywords.AyakaKeywords.LightHit, Keywords.AyakaKeywords.HeavyHit);

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Player && participants.Contains(base.Owner))
        {
            await PowerCmd.Remove(this);
        }
    }
}
