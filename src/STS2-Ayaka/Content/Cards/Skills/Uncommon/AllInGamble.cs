using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 孤注一掷(罕见技能,0 费):抽 5 张牌,恢复 3 点能量。轻击:本回合内,你所有卡的费用上升 1 点。
/// 重击:丢弃 5 张牌,然后将此卡消耗。升级抽 6。
/// 费用上升沿用原版 BorrowedTimePower 口径(裁定 R5,手牌也加,回合末自移除),专属 Power 仅更换图标。
/// 2026-10-27 勘误:重击丢弃由「可丢弃至多」改为必发(单数量构造不可取消,原版必弃牌同款;
/// 手牌不足时丢弃全部)。推翻早期「丢弃是自选」回执口径。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class AllInGamble : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const decimal EnergyRestored = 3m;
    private const int HeavyCardsDiscarded = 5;
    private const decimal LightCostIncrease = 1m;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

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
            await PowerCmd.Apply<AllInGamblePower>(choiceContext, base.Owner.Creature, LightCostIncrease * lightFires, base.Owner.Creature, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            // 丢弃为必发(2026-10-27 勘误):固定丢弃 5×fires 张,手牌不足则全部;不可取消、不可少选。
            List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(base.Owner).Cards);
            int toDiscard = Math.Min(HeavyCardsDiscarded * heavyFires, hand.Count);
            if (toDiscard > 0)
            {
                var selected = await CardSelectCmd.FromHandForDiscard(
                    choiceContext, base.Owner,
                    new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, toDiscard), null, this);
                await CardCmd.Discard(choiceContext, selected);
            }
            // 消耗须在 OnPlay 内直接执行:引擎 OnPlayWrapper 在调 OnPlay 之前就缓存了结果牌堆
            // (CardModel.GetResultLocationForCardPlay 已读取并复位 ExhaustOnNextPlay),此处置
            // 标志对本次打出无效且会残留误伤本回合再次打出的实例(Dehya LionGlare 同款修正)。
            await CardCmd.Exhaust(choiceContext, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
