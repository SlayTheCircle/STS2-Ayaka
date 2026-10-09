using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 挺身而出(普通攻击):造成 11 点伤害。轻击:改为对随机敌人造成伤害,然后你可以消耗至多 1 张手牌。
/// 升级 13 伤害 / 消耗至多 2 张。轻击时主伤害改指随机敌人(BeatDown 抽取先例)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ShieldForward : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromKeyword(CardKeyword.Exhaust) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(11m, ValueProp.Move),
        new CardsVar(1),
    };

    public ShieldForward()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        Creature target = cardPlay.Target;
        if (lightFires > 0)
        {
            List<Creature> enemies = new List<Creature>(base.CombatState!.HittableEnemies);
            if (enemies.Count == 0)
            {
                return;
            }
            target = base.Owner.RunState.Rng.CombatTargets.NextItem(enemies) ?? target;
        }
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (lightFires > 0)
        {
            for (int i = 0; i < lightFires; i++)
            {
                IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, base.Owner,
                    new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, base.DynamicVars.Cards.IntValue) { Cancelable = true }, null, this);
                foreach (CardModel card in chosen)
                {
                    await CardCmd.Exhaust(choiceContext, card);
                }
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
