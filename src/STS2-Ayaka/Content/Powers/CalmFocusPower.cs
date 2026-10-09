using AyakaMod.Content.HoverTips;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 平心静气(能力卡[平心静气]施加):每当你的[打击]卡造成未被格挡的伤害,
/// 恢复N点生命值、抽N张牌，可丢弃0到N张；N为叠加Amount。
/// 按伤害实例触发(多段每段独立);AfterDamageGiven 在入史后触发,卡源家族可查。
/// </summary>
[RegisterPower]
public sealed class CalmFocusPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
    };

    public override async Task AfterDamageGiven(PlayerChoiceContext choiceContext, Creature? dealer, DamageResult result, ValueProp props, Creature target, CardModel? cardSource)
    {
        Player? player = base.Owner.Player;
        if (dealer != base.Owner || target.IsPlayer || player is null
            || cardSource is null || !cardSource.Owner.Creature.Equals(base.Owner)
            || !AyakaFamilies.IsStrike(cardSource) || result.UnblockedDamage <= 0)
        {
            return;
        }
        await CreatureCmd.Heal(base.Owner, base.Amount);
        await CardPileCmd.Draw(choiceContext, base.Amount, player);
        await CardCmd.Discard(choiceContext, await OptionalSelection.FromHandForDiscard(
            choiceContext, player, new CardSelectorPrefs(OptionalSelection.DiscardPrompt, 0, base.Amount) { Cancelable = true }, null, this));
    }
}
