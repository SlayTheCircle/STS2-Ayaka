using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>生效后每真实消耗3张牌回能；余数属于本Power，跨回合保留，重施加不清空。</summary>
[RegisterPower]
public sealed class ThawingSnowPower : AyakaPowerBase
{
    public const int CardsPerEnergy = 3;
    public int ExhaustedRemainder { get; private set; }
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips
        => new[] { HoverTipFactory.FromKeyword(MegaCrit.Sts2.Core.Entities.Cards.CardKeyword.Exhaust) };

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Owner != Owner.Player) { return; }
        ExhaustedRemainder = (ExhaustedRemainder + 1) % CardsPerEnergy;
        if (ExhaustedRemainder == 0)
        {
            await PlayerCmd.GainEnergy(Amount, card.Owner);
        }
    }
}
