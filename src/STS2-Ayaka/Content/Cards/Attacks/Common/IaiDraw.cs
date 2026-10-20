using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 居合拔刀(普通攻击,1 费):造成 3 点伤害。将你抽牌堆与弃牌堆合计的至多 3 张[打击]返回手牌。
/// 重击:可以额外从两堆回收至多 1 张[防御]。回收的牌费用为0,直到下次打出。升级费用1→0。
/// 非系族卡:卡名不含「打击」子串,按 K5 不挂 [打击] 字段(2026-10-07 审查移除无依据标签;
/// 回收语义只需读他人标签,自身不挂标)。两段回收均为可选(至多);重击段在[打击]回收后结算。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class IaiDraw : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Heavy;

    private const int StrikesToRecover = 3;
    private const int HeavyDefendsToRecover = 1;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= BuildKeywords();

    private static HashSet<CardKeyword> BuildKeywords()
    {
        var keywords = AyakaKeywords.Build(AyakaKeywords.HeavyHit);
        keywords.Add(CardKeyword.Retain);
        return keywords;
    }

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        AyakaFamilyHoverTips.Strike,
        AyakaFamilyHoverTips.Defend,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new DamageVar(3m, ValueProp.Move) };

    public IaiDraw()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        await Recover(choiceContext, AyakaFamilies.IsStrike, StrikesToRecover);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy,
            () => Recover(choiceContext, AyakaFamilies.IsDefend, HeavyDefendsToRecover));
    }

    private async Task Recover(PlayerChoiceContext context, Func<CardModel, bool> matches, int limit)
    {
        if (MegaCrit.Sts2.Core.Combat.CombatManager.Instance.IsOverOrEnding) { return; }
        var candidates = PileType.Draw.GetPile(Owner).Cards.Concat(PileType.Discard.GetPile(Owner).Cards)
            .Where(matches).ToList();
        if (candidates.Count == 0) { return; }
        foreach (CardModel card in await OptionalSelection.FromSimpleGrid(context, candidates, Owner,
            new CardSelectorPrefs(OptionalSelection.RecoverPrompt, 0, limit) { Cancelable = true }))
        {
            if (card.Pile?.Type is not (PileType.Draw or PileType.Discard)) { continue; }
            CardPileAddResult result = await CardPileCmd.Add(card, PileType.Hand);
            if (result.success && card.Pile?.Type == PileType.Hand) { card.EnergyCost.SetUntilPlayed(0); }
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
