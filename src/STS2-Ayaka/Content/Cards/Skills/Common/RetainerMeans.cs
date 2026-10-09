using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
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
/// 奉行手段(普通技能):给予 3 层易伤。轻击:给予的易伤减少 1 层,额外给予 1 层虚弱。
/// 升级 4 层易伤 / 轻击额外 2 层虚弱。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class RetainerMeans : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private const decimal LightVulnerablePenalty = 1m;

    /// <summary>轻击易伤减层公式:实算与预览共用。</summary>
    private static decimal AdjustVulnerable(CardModel card, int lightFires, int heavyFires, decimal value)
        => value - LightVulnerablePenalty * lightFires;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new ParityPowerVar<VulnerablePower>(3m, AdjustVulnerable),
        new PowerVar<WeakPower>(1m),
    };

    public RetainerMeans()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        decimal vulnerable = AdjustVulnerable(this, lightFires, 0, base.DynamicVars.Vulnerable.BaseValue);
        await PowerCmd.Apply<VulnerablePower>(choiceContext, cardPlay.Target, vulnerable, base.Owner.Creature, this);
        for (int i = 0; i < lightFires; i++)
        {
            await PowerCmd.Apply<WeakPower>(choiceContext, cardPlay.Target, base.DynamicVars.Weak.BaseValue, base.Owner.Creature, this);
        }
        if (lightFires > 0)
        {
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Vulnerable.UpgradeValueBy(1m);
        base.DynamicVars.Weak.UpgradeValueBy(1m);
    }
}
