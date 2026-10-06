using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 古朴棋盘(稀有遗物,世界线三章解锁):每当你在回合内抽 1 张牌,恢复 1 点生命值。
/// 抽牌钩子按牌主+当前回合侧判定(绵密舞步同口径)。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
public sealed class WeatheredGoban : AyakaRelicBase
{
    private const decimal HealPerDraw = 1m;

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Owner != base.Owner || base.Owner.Creature.CombatState?.CurrentSide != CombatSide.Player)
        {
            return;
        }
        await CreatureCmd.Heal(base.Owner.Creature, HealPerDraw);
    }
}
