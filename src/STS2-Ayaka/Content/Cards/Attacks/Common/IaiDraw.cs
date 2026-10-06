using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 居合拔刀(普通攻击,0 费):造成 3 点伤害。将你弃牌堆的至多 3 张[打击]返回手牌。
/// 重击:可以额外回收弃牌堆中 1 张[防御]。升级获得[保留]。
/// 系族:[打击](K5)。两段回收均为可选(至多);重击段在[打击]回收后结算。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class IaiDraw : AyakaCardBase
{
    private const int StrikesToRecover = 3;
    private const int HeavyDefendsToRecover = 1;

    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Strike };

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.HeavyHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(3m, ValueProp.Move) };

    public IaiDraw()
        : base(0, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        CardPile discard = PileType.Discard.GetPile(base.Owner);
        List<CardModel> strikes = new List<CardModel>(discard.Cards.Where((CardModel c) => AyakaFamilies.IsStrike(c)));
        if (strikes.Count > 0)
        {
            foreach (CardModel strike in await CardSelectCmd.FromSimpleGrid(choiceContext, strikes, base.Owner,
                new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, StrikesToRecover) { Cancelable = true }))
            {
                await CardPileCmd.Add(strike, PileType.Hand);
            }
        }
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            List<CardModel> defends = new List<CardModel>(discard.Cards.Where((CardModel c) => AyakaFamilies.IsDefend(c)));
            if (defends.Count > 0)
            {
                foreach (CardModel defend in await CardSelectCmd.FromSimpleGrid(choiceContext, defends, base.Owner,
                    new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, HeavyDefendsToRecover) { Cancelable = true }))
                {
                    await CardPileCmd.Add(defend, PileType.Hand);
                }
            }
        });
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}
