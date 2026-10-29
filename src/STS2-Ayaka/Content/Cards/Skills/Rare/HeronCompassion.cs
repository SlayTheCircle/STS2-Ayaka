using System.Collections.Generic;
using AyakaMod.Content.Compat;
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
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 白鹭垂怜(稀有技能):从你的抽牌堆与弃牌堆各选择至多 1 张牌消耗。
/// 每总计消耗 2 张,就恢复 1 点能量并获得6点格挡。升级各至多 2 张 / 8格挡。
/// 2026-10-27 平衡:奖励抽 1 张牌改为恢复 1 点能量。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class HeronCompassion : AyakaCardBase
{
    public override bool GainsBlock => true;
    private const int ExhaustPerPile = 1;
    private const int EnergyPerTwo = 1;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(ExhaustPerPile), new BlockVar(6m, ValueProp.Move) };

    public HeronCompassion()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        int totalExhausted = 0;
        foreach (PileType pileType in new[] { PileType.Draw, PileType.Discard })
        {
            CardPile pile = pileType.GetPile(base.Owner);
            if (pile.Cards.Count == 0)
            {
                continue;
            }
            IEnumerable<CardModel> chosen = await OptionalSelection.FromSimpleGrid(choiceContext,
                new List<CardModel>(pile.Cards), base.Owner,
                new CardSelectorPrefs(OptionalSelection.ExhaustPrompt, 0, base.DynamicVars.Cards.IntValue) { Cancelable = true });
            foreach (CardModel card in chosen)
            {
                if (await CardActionResults.Exhaust(choiceContext, card))
                {
                    totalExhausted++;
                }
            }
        }
        int rewardCount = totalExhausted / 2;
        // 每一组独立给奖，与原版SecondWind逐次格挡一致；敏捷和格挡钩子按每组计算。
        for (int i = 0; i < rewardCount; i++)
        {
            await PlayerCmd.GainEnergy(EnergyPerTwo, base.Owner);
            await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(1m);
        base.DynamicVars.Block.UpgradeValueBy(2m);
    }
}
