using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

[RegisterPower]
public sealed class SpringBreezePower : AyakaPowerBase, AyakaParity.IParityListener
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => AyakaKeywords.HoverTips(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit)
        .Append(HoverTipFactory.Static(StaticHoverTip.Block));

    public async Task OnParityTriggered(PlayerChoiceContext choiceContext, AyakaParity.HitKind kind, CardModel card)
    {
        var player = Owner.Player;
        if (player is null) { return; }
        int fires = kind == AyakaParity.HitKind.Light
            ? AyakaParity.LightTriggersThisTurn(player) : AyakaParity.HeavyTriggersThisTurn(player);
        if (fires != 1) { return; }
        foreach (var ally in Owner.CombatState!.Players.Where(p => p.Creature.IsAlive).ToArray())
        {
            if (kind == AyakaParity.HitKind.Light)
            { await CreatureCmd.GainBlock(ally.Creature, 4m * Amount, ValueProp.Unpowered, null); }
            else { await CardPileCmd.Draw(choiceContext, Amount, ally); }
        }
    }
}
