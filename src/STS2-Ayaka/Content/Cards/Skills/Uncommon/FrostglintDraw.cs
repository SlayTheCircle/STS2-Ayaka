using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 寒芒出鞘(罕见技能,0 费):固有。保留。轻击:恢复 1 点能量。重击:抽 1 张牌。消耗。
/// 升级能量 2 / 抽牌 2。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FrostglintDraw : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords => _keywords ??= Build();

    private HashSet<CardKeyword> Build()
    {
        HashSet<CardKeyword> set = new HashSet<CardKeyword> { CardKeyword.Innate, CardKeyword.Retain, CardKeyword.Exhaust };
        AyakaKeywords.AddTo(set, AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
        return set;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new EnergyVar(1),
        new CardsVar(1),
    };

    public FrostglintDraw()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light,
            () => PlayerCmd.GainEnergy(base.DynamicVars.Energy.BaseValue, base.Owner));
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy,
            () => CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner));
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Energy.UpgradeValueBy(1m);
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
