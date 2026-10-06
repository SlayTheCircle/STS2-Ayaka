using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 绵密舞步(能力卡[绵密舞步]施加):你每在你的回合内抽到 1 张牌,就对所有敌人造成 1 点伤害。
/// 抽牌钩子按牌主+当前回合侧判定;伤害走 The Bomb 同款 AoE 重载,Unpowered 口径。
/// </summary>
[RegisterPower]
public sealed class DenseFootworkPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        Player? player = base.Owner.Player;
        if (player is null || card.Owner != player || base.Owner.CombatState?.CurrentSide != CombatSide.Player)
        {
            return;
        }
        await CreatureCmd.Damage(choiceContext, base.Owner.CombatState!.HittableEnemies,
            new DamageVar(base.Amount, ValueProp.Unpowered | ValueProp.Move), base.Owner);
    }
}
