using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Acts;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace AyakaMod.Content.Events;

/// <summary>
/// 湍急河流(二层事件,Underdocks):冻结湖面——失去 8 点生命;跋涉——随机 1 张攻击牌从卡组中移除。
/// 事件场外失去生命走 CreatureCmd.Damage(Unblockable|Unpowered,无卡源)。
/// </summary>
[RegisterActEvent(typeof(Underdocks))]
public sealed class RushingRiver : AyakaEventBase
{
    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => new[]
    {
        new EventOption(this, FreezeCrossing, InitialOptionKey("FREEZE")),
        new EventOption(this, WadeAcross, InitialOptionKey("WADE")),
    };

    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Ayaka/images/events/RushingRiver.png");

    private async Task FreezeCrossing()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), base.Owner!.Creature,
            8m, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, null, null);
        SetEventFinished(PageDescription("FROZEN"));
    }

    private async Task WadeAcross()
    {
        Player player = base.Owner!;
        List<CardModel> attacks = player.Deck.Cards.Where((CardModel c) => c.Type == CardType.Attack).ToList();
        if (attacks.Count > 0 && Rng.NextItem(attacks) is { } attack)
        {
            await CardPileCmd.RemoveFromDeck(attack, showPreview: true);
        }
        SetEventFinished(PageDescription("WADED"));
    }
}
