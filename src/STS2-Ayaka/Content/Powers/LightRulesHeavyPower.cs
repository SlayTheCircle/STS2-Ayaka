using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 以轻驭重(能力卡[以轻驭重]施加):每回合你第一次触发轻击效果后,恢复 1 点能量。
/// 「第一次」按内核计数登记后==1 判定(油膏三连发也只在第一次回复)。
/// </summary>
[RegisterPower]
public sealed class LightRulesHeavyPower : AyakaPowerBase, AyakaParity.IParityListener
{
    private const decimal EnergyPerFirstLight = 1m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override System.Collections.Generic.IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.LightHit);

    public async Task OnParityTriggered(PlayerChoiceContext choiceContext, AyakaParity.HitKind kind, CardModel card)
    {
        Player? player = base.Owner.Player;
        if (kind != AyakaParity.HitKind.Light || player is null)
        {
            return;
        }
        if (AyakaParity.LightTriggersThisTurn(player) != 1)
        {
            return;
        }
        await PlayerCmd.GainEnergy(EnergyPerFirstLight, player);
    }
}
