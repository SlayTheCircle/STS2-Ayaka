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

namespace AyakaMod.Content.Cards;

/// <summary>
/// 权衡利弊(罕见技能,0 费):轻击恢复 2 点能量;重击抽 2 张牌。
/// 升级表与基础完全相同——升级无效果(原案如此,不虚构收益)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class WeighProsCons : AyakaCardBase
{
    private const decimal LightEnergy = 2m;
    private const int HeavyCardsDrawn = 2;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    public WeighProsCons()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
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
        // 升级表(升级后数值一览)与基础数值完全一致:无升级收益,保持空实现。
    }
}
