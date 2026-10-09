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
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰华霰步(罕见技能):抽 4 张牌,丢弃其中所有费用不为 1 的卡牌。
/// 轻击:此卡少抽 2 张牌,但打出后,恢复 1 点能量。升级抽 6。
/// 系族:[冰华](K5)。弃牌作用于本次抽到的牌(自动丢弃,非选择)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaFlurry : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    private const int LightDrawReduction = 2;
    private const decimal LightEnergyRestored = 1m;
    private const decimal CostThreshold = 1m;

    /// <summary>轻击少抽公式:实算与预览共用。</summary>
    private static decimal AdjustCards(CardModel card, int lightFires, int heavyFires, decimal value)
        => value - LightDrawReduction * lightFires;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new ParityCardsVar(4, AdjustCards) };

    public BinghuaFlurry()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int toDraw = (int)AdjustCards(this, lightFires, 0, base.DynamicVars.Cards.BaseValue);
        if (toDraw > 0)
        {
            IEnumerable<CardModel> drawn = await CardPileCmd.Draw(choiceContext, toDraw, base.Owner);
            List<CardModel> toDiscard = new List<CardModel>(drawn.Where((CardModel c) => c.EnergyCost.Canonical != 1));
            if (toDiscard.Count > 0)
            {
                await CardCmd.Discard(choiceContext, toDiscard);
            }
        }
        if (lightFires > 0)
        {
            await PlayerCmd.GainEnergy(LightEnergyRestored * lightFires, base.Owner);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(2m);
    }
}
