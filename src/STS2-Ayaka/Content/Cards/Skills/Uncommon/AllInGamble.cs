using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 孤注一掷(罕见技能,0 费):抽 5 张牌,恢复 3 点能量。轻击:本回合内,你所有卡的费用上升 1 点。
/// 重击:丢弃 5 张牌,然后将此卡消耗。升级抽 6。
/// 费用上升走原版 BorrowedTimePower(裁定 R5 参考预借时间,手牌也加,回合末自移除)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class AllInGamble : AyakaCardBase
{
    private const decimal EnergyRestored = 3m;
    private const int HeavyCardsDiscarded = 5;
    private const decimal LightCostIncrease = 1m;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(5) };

    public AllInGamble()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CardPileCmd.Draw(choiceContext, base.DynamicVars.Cards.IntValue, base.Owner);
        await PlayerCmd.GainEnergy(EnergyRestored, base.Owner);
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (lightFires > 0)
        {
            await PowerCmd.Apply<MegaCrit.Sts2.Core.Models.Powers.BorrowedTimePower>(choiceContext, base.Owner.Creature, LightCostIncrease * lightFires, base.Owner.Creature, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(base.Owner).Cards);
            if (hand.Count > 0)
            {
                await CardCmd.Discard(choiceContext, hand.Take(HeavyCardsDiscarded * heavyFires));
            }
            ExhaustOnNextPlay = true;
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
