using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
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
/// 冰华怒放(罕见攻击,1 费,无基础效果):轻击:给予目标 2 层虚弱与 2 层易伤。
/// 重击:造成 5 点伤害 2 次。升级 3/3 层与 3 次。系族:[冰华](K5)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaBurst : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const int HeavyHitCount = 2;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<WeakPower>(2m),
        new PowerVar<VulnerablePower>(2m),
        // 伤害只在重击面发生:非重击面预览归 0,避免瞄准数字撒谎(轻/弱化数字随其条件句展示,不门控)。
        new GatedDamageVar(5m, ValueProp.Move, AyakaParity.HitKind.Heavy),
        new IntVar("HeavyHits", HeavyHitCount),
    };

    public BinghuaBurst()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, base.DynamicVars.Weak.BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, base.DynamicVars.Vulnerable.BaseValue, base.Owner.Creature, this);
        });
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                .WithHitCount(base.DynamicVars["HeavyHits"].IntValue)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Weak.UpgradeValueBy(1m);
        base.DynamicVars.Vulnerable.UpgradeValueBy(1m);
        base.DynamicVars["HeavyHits"].UpgradeValueBy(1m);
    }
}
