using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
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
/// 殚精竭虑(罕见技能,0 费):获得 13 点格挡。轻击:给予你 1 层易伤,结束你的回合。
/// 重击:你下个回合不能获得格挡(裁定 R6,Dehya ThisTurnNoBlock 跨回合版底稿)。
/// 升级格挡 15。主动结束回合走 PlayerCmd.EndTurn(裁定 K10:同样触发霜见雪关扉)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ExhaustionGuard : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const int LightVulnerableStacks = 1;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(13m, ValueProp.Move) };

    public ExhaustionGuard()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, base.Owner.Creature, LightVulnerableStacks, base.Owner.Creature, this);
            PlayerCmd.EndTurn(base.Owner, canBackOut: false);
        });
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            await PowerCmd.Apply<NextTurnNoBlockPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(2m);
    }
}
