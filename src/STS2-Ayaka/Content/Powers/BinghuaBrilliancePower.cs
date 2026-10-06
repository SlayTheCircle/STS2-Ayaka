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
/// 「抽1张[防御]」按系族检索抽牌堆置入手牌实现(抽牌堆无该系族则跳过;实现口径记裁定档)。
/// </summary>
[RegisterPower]
public sealed class BinghuaBrilliancePower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Player? player = base.Owner.Player;
        if (player is null || cardPlay.GetPlayer() != player)
        {
            return;
        }
        CardModel? match = null;
        if (AyakaFamilies.IsStrike(cardPlay.Card))
        {
            match = PileType.Draw.GetPile(player).Cards.FirstOrDefault((CardModel c) => AyakaFamilies.IsDefend(c));
        }
        else if (AyakaFamilies.IsDefend(cardPlay.Card))
        {
            match = PileType.Draw.GetPile(player).Cards.FirstOrDefault((CardModel c) => AyakaFamilies.IsStrike(c));
        }
        if (match is not null)
        {
            await CardPileCmd.Add(match, PileType.Hand);
        }
    }
}
