using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 霜风满川(罕见技能,裁定 B2 稀有度按罕见):抽 2 张牌。重击:额外抽 1 张,然后将 1 张
/// [霜见雪关扉]置入你的抽牌堆。升级抽 3。系族:[霜风](K5 名含子串)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostwindTorrent : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private const int HeavyBonusDraw = 1;
    private const int HeavyGatesToDraw = 1;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(2) };

    public FrostwindTorrent()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            await CardPileCmd.Draw(choiceContext, HeavyBonusDraw, base.Owner);
            await CardPileCmd.AddToCombatAndPreview<FrostveilGate>(base.Owner.Creature, PileType.Draw, HeavyGatesToDraw, base.Owner);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
