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
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 霜雪誓约(能力卡[霜雪誓约]施加):每当你生成或消耗状态牌,对随机一个敌人造成Amount伤害。
/// 生成含一切来源(雪关扉复制品入弃牌堆也算);随机敌人走原版 BeatDown 的 CombatTargets 抽取。
/// </summary>
[RegisterPower]
public sealed class FrostvowPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.Type == CardType.Status && card.Owner == base.Owner.Player)
        {
            await DealDamage(card);
        }
    }

    public override async Task AfterCardExhausted(PlayerChoiceContext choiceContext, CardModel card, bool causedByEthereal)
    {
        if (card.Type == CardType.Status && card.Owner == base.Owner.Player)
        {
            await DealDamage(card);
        }
    }

    private async Task DealDamage(CardModel source)
    {
        Player? player = base.Owner.Player;
        if (player is null)
        {
            return;
        }
        List<Creature> enemies = new List<Creature>(base.Owner.CombatState!.HittableEnemies);
        if (enemies.Count == 0)
        {
            return;
        }
        Creature? target = player.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target is not null)
        {
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), target,
                new DamageVar(Amount, ValueProp.Unpowered | ValueProp.Move), Owner);
        }
    }
}
