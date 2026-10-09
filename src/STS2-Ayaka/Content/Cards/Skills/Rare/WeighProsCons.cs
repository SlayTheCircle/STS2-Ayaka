using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 权衡利弊(稀有技能,1 费):轻击恢复 2 点能量;重击抽 2 张牌。
/// 升级费用 1→0(主表 1 费、升级表 0 费,降费是唯一升级收益)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class WeighProsCons : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const decimal LightEnergy = 2m;
    private const int HeavyCardsDrawn = 2;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    public WeighProsCons()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light,
            () => PlayerCmd.GainEnergy(LightEnergy, base.Owner));
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy,
            () => CardPileCmd.Draw(choiceContext, HeavyCardsDrawn, base.Owner));
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
