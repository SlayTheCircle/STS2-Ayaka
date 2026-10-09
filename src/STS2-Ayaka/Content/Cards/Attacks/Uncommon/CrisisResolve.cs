using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
/// 临危不乱(罕见攻击,0 费):造成 3 点伤害,抽 3 张牌。轻击:将此卡消耗。
/// 重击:将抽到的牌全部丢弃。升级 5 伤害 / 抽 4 张。
/// 「抽到的牌」=本次抽牌返回清单;两段效果按 K7 顺序(先轻后重)互斥结算。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class CrisisResolve : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromKeyword(CardKeyword.Exhaust) };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(3m, ValueProp.Move),
        new CardsVar(3),
    };

    public CrisisResolve()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        int cardsDrawn = base.DynamicVars.Cards.IntValue;
        List<CardModel> drawn = new List<CardModel>(await CardPileCmd.Draw(choiceContext, cardsDrawn, base.Owner));
        int lightFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Light);
        int heavyFires = await AyakaParity.EffectFires(cardPlay, AyakaParity.HitKind.Heavy);
        if (lightFires > 0)
        {
            // 消耗须在 OnPlay 内直接执行:引擎 OnPlayWrapper 在调 OnPlay 之前就缓存了结果牌堆
            // (CardModel.GetResultLocationForCardPlay 已读取并复位 ExhaustOnNextPlay),此处置
            // 标志对本次打出无效且会残留误伤本回合再次打出的实例(Dehya LionGlare 同款修正)。
            await CardCmd.Exhaust(choiceContext, this);
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, lightFires);
        }
        if (heavyFires > 0)
        {
            for (int i = 0; i < heavyFires; i++)
            {
                // 只弃仍在手牌的牌:多段重击(油膏/刀光剑影)重复结算时,首轮已入弃牌堆的牌
                // 不能再次「移动+触发弃牌钩子」,否则弃牌联动效果被重复多算。
                List<CardModel> stillInHand = drawn.Where((CardModel c) => c.Pile?.Type == PileType.Hand).ToList();
                if (stillInHand.Count > 0)
                {
                    await CardCmd.Discard(choiceContext, stillInHand);
                }
            }
            await AyakaParity.RegisterEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, heavyFires);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(2m);
        base.DynamicVars.Cards.UpgradeValueBy(1m);
    }
}
