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
/// 湍急河流(二层事件,Hive;2026-10-07 审查修正——原误挂 Underdocks(第 1 幕变体),
/// 第 2 幕是 Hive(Index 1),姊妹仓二层事件同挂 Hive):冻结湖面——失去 8 点生命;跋涉——随机
/// 1 张攻击牌从卡组中移除。事件场外失去生命走 CreatureCmd.Damage(Unblockable|Unpowered,
/// 无卡源、不带 Move——原版事件扣血先例,SunkenStatue/WhisperingHollow 同口径)。
/// </summary>
[RegisterActEvent(typeof(Hive))]
public sealed class RushingRiver : AyakaEventBase
{
    protected override IReadOnlyList<EventOption> GenerateInitialOptions() => new[]
    {
        new EventOption(this, FreezeCrossing, InitialOptionKey("FREEZE")).ThatDoesDamage(8m),
        new EventOption(this, WadeAcross, InitialOptionKey(base.Owner!.Deck.Cards.Any(c => c.Type == CardType.Attack) ? "WADE" : "WADE_FREE")),
    };

    public override EventAssetProfile AssetProfile => new(
        InitialPortraitPath: "res://STS2-Ayaka/images/events/RushingRiver.png");

    private async Task FreezeCrossing()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), base.Owner!.Creature,
            8m, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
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
