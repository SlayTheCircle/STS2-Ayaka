using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 全面进攻(罕见攻击,裁定 B2):轻击:你本回合每打出 1 张[防御],就造成 5 点伤害 1 次。
/// 重击:你本回合每打出 1 张[打击],就造成 3 点伤害 1 次。升级 7/5。
/// 系族计数走战斗史本回合(含打出本卡之前,裁定 R7 同口径);对指定目标逐段结算。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class TotalOffensive : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Defend,
        AyakaFamilyHoverTips.Strike,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new IntVar("LightDamagePerDefend", 5m),
        new IntVar("HeavyDamagePerStrike", 3m),
    };

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    public TotalOffensive()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (lightFires > 0)
        {
            int defends = CountFamilyThisTurn(cardPlay, (CardModel c) => AyakaFamilies.IsDefend(c));
            for (int i = 0; i < lightFires; i++)
            {
                if (defends > 0)
                {
                    await DamageCmd.Attack(base.DynamicVars["LightDamagePerDefend"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                        .WithHitCount(defends)
                        .WithHitFx("vfx/vfx_attack_slash")
                        .Execute(choiceContext);
                }
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            int strikes = CountFamilyThisTurn(cardPlay, (CardModel c) => AyakaFamilies.IsStrike(c));
            for (int i = 0; i < heavyFires; i++)
            {
                if (strikes > 0)
                {
                    await DamageCmd.Attack(base.DynamicVars["HeavyDamagePerStrike"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                        .WithHitCount(strikes)
                        .WithHitFx("vfx/vfx_attack_slash")
                        .Execute(choiceContext);
                }
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    private static int CountFamilyThisTurn(CardPlay cardPlay, System.Func<CardModel, bool> family)
    {
        return CombatManager.Instance.History.CardPlaysStarted
            .Count((CardPlayStartedEntry e) => e.CardPlay.GetPlayer() == cardPlay.GetPlayer()
                && e.HappenedThisTurn(cardPlay.Card.CombatState)
                && family(e.CardPlay.Card));
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["LightDamagePerDefend"].UpgradeValueBy(2m);
        base.DynamicVars["HeavyDamagePerStrike"].UpgradeValueBy(2m);
    }
}
