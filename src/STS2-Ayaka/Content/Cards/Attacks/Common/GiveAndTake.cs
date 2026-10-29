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
/// 有得有失(普通攻击):轻击造成 10 点伤害并获得 1 层易伤;重击获得 10 点格挡并获得 1 层虚弱。
/// 无条件基础效果——效果完全由轻/重击决定(设计如此)。升级 13/13。
/// 2026-10-27 勘误(维护者裁定):轻击段易伤由给目标改为自身获得,与重击段自获虚弱对仗,
/// 回归原案「有得有失」自益自损口径;推翻早期 K3 给目标的实现口径。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class GiveAndTake : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const int LightVulnerableStacks = 1;
    private const int HeavyWeakStacks = 1;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        // 伤害/格挡分属轻/重面:非该面预览归 0,避免「看是攻击牌却只挡不打的数字」误导。
        new GatedDamageVar(10m, ValueProp.Move, AyakaParity.HitKind.Light),
        new GatedBlockVar(10m, ValueProp.Move, AyakaParity.HitKind.Heavy),
    };

    public GiveAndTake()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (lightFires > 0)
        {
            for (int i = 0; i < lightFires; i++)
            {
                await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(choiceContext);
                await PowerCmd.Apply<VulnerablePower>(choiceContext, base.Owner.Creature, LightVulnerableStacks, base.Owner.Creature, this);
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            for (int i = 0; i < heavyFires; i++)
            {
                await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
                await PowerCmd.Apply<WeakPower>(choiceContext, base.Owner.Creature, HeavyWeakStacks, base.Owner.Creature, this);
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(3m);
        base.DynamicVars.Block.UpgradeValueBy(3m);
    }
}
