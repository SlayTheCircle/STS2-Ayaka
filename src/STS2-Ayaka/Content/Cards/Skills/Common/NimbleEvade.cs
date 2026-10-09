using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 灵巧回避(普通技能):获得 6 点格挡。轻击:你打出下一张牌后,恢复 3 点生命。
/// 如果这张牌触发了重击效果,再恢复 3 点。升级格挡 9、回复 4(主表/升级表口径)。
/// 延迟回复走一次性标记 Power(打出下一张牌即触发并自移除)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class NimbleEvade : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => AyakaKeywords.HoverTips(AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(6m, ValueProp.Move),
        new HealVar(3m),
    };

    public NimbleEvade()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            await PowerCmd.Apply<NimbleRecoveryPower>(choiceContext, base.Owner.Creature, base.DynamicVars.Heal.BaseValue, base.Owner.Creature, this);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(3m);
        base.DynamicVars.Heal.UpgradeValueBy(1m);
    }
}
