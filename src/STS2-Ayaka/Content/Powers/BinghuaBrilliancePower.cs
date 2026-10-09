using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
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
/// 冰华绚烂(能力卡[冰华绚烂]施加):你打出[打击]时,抽 1 张[防御];你打出[防御]时,抽 1 张[打击]。
/// 真实定向抽牌；抽牌堆无目标而弃牌堆有时洗回一次，无目标不生成。
/// </summary>
[RegisterPower]
public sealed class BinghuaBrilliancePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
    };

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player)
        {
            return;
        }
        if (AyakaFamilies.IsStrike(cardPlay.Card))
        {
            await Mechanics.Draw.DirectedDraw.DrawFirst(choiceContext, player, AyakaFamilies.IsDefend);
        }
        else if (AyakaFamilies.IsDefend(cardPlay.Card))
        {
            await Mechanics.Draw.DirectedDraw.DrawFirst(choiceContext, player, AyakaFamilies.IsStrike);
        }
    }
}
