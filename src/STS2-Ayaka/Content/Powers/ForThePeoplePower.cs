using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 体恤民生(能力卡[体恤民生]施加):你的[打击]获得[虚无],但会额外造成 1 次伤害
/// (打出次数 +1,DuplicationPower 同款 ModifyCardPlayCount)。
/// 虚无注入:施加时给已在战斗堆的[打击]挂 Ethereal,之后抽到的[打击]经 AfterCardDrawn 补挂
/// (战斗克隆内生效,战斗结束随克隆消亡;实现口径记裁定档)。
/// </summary>
[RegisterPower]
public sealed class ForThePeoplePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Owner == base.Owner.Player && AyakaFamilies.IsStrike(card))
        {
            card.AddKeyword(CardKeyword.Ethereal);
        }
        return Task.CompletedTask;
    }

    public override int ModifyCardPlayCount(CardModel card, Creature? target, int playCount)
    {
        if (card.Owner.Creature != base.Owner || !AyakaFamilies.IsStrike(card))
        {
            return playCount;
        }
        return playCount + 1;
    }
}
