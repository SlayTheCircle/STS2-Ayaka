using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Models;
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
/// 技巧打击(罕见攻击):造成 4 点伤害。你的[打击]牌费用减少 1。
/// 重击:此卡费用降低 1,造成的伤害提升 3 点,然后消耗此卡(升级 6 伤害/重击 +4)。
/// 系族:[打击](K5 名含子串)。重击段的伤害提升为独立追加一段 3 点伤害(Mirror 第二轮回执 #1:「这个是2段」,维持分段实现、卡面文案已改述);本次费用在支付前按纯预览次数降低，不退款；伤害后消耗在OnPlay内直接CardCmd.Exhaust
/// (引擎在 OnPlay 前已定好去向,事后置标志无效且会残留误伤,Dehya LionGlare 同款修正)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class TechniqueStrike : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private const int HeavyCostReduction = 1;

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(4m, ValueProp.Move),
        new PowerVar<TechniqueStrikePower>(1m),
        new IntVar("HeavyBonusDamage", 3m),
    };

    public TechniqueStrike()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!ReferenceEquals(card, this))
        {
            return false;
        }
        int heavyFires = AyakaParity.PreviewFires(this, AyakaParity.HitKind.Heavy);
        modifiedCost = Math.Max(0m, originalCost - HeavyCostReduction * heavyFires);
        return heavyFires > 0;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await PowerCmd.Apply<TechniqueStrikePower>(choiceContext, base.Owner.Creature, base.DynamicVars["TechniqueStrikePower"].BaseValue, base.Owner.Creature, this);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (heavyFires > 0)
        {
            for (int i = 0; i < heavyFires; i++)
            {
                await DamageCmd.Attack(base.DynamicVars["HeavyBonusDamage"].BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
                    .WithHitFx("vfx/vfx_attack_slash")
                    .Execute(choiceContext);
            }
            // 消耗须在 OnPlay 内直接执行:引擎 OnPlayWrapper 在调 OnPlay 之前就缓存了结果牌堆
            // (CardModel.GetResultLocationForCardPlay 已读取并复位 ExhaustOnNextPlay),此处置
            // 标志对本次打出无效且会残留误伤本回合再次打出的实例(Dehya LionGlare 同款修正)。
            await CardCmd.Exhaust(choiceContext, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars["HeavyBonusDamage"].UpgradeValueBy(1m);
    }
}
