using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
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
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 刀剑乱舞(普通攻击):造成 13 点伤害。重击:本场战斗中,你的[打击]额外造成 3 点伤害
/// (该效果每场战斗最多触发 1 次)。升级 15 伤害 / 额外 4 点。
/// 查重按增益标记存在性;升级后的额度只在未触发过时生效。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class SwordFlurry : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { AyakaFamilyHoverTips.Strike };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(13m, ValueProp.Move),
        new PowerVar<SwordFlurryPower>(3m),
    };

    public SwordFlurry()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            if (base.Owner.Creature.GetPower<SwordFlurryPower>() is null)
            {
                await PowerCmd.Apply<SwordFlurryPower>(choiceContext, base.Owner.Creature, base.DynamicVars["SwordFlurryPower"].BaseValue, base.Owner.Creature, this);
            }
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars["SwordFlurryPower"].UpgradeValueBy(1m);
    }
}
