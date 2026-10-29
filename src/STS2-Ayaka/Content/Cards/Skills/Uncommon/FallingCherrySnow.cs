using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using AyakaMod.Content.Mechanics.Selection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 落樱飞雪(罕见技能):将至多 2 张手牌变化为[霜见雪关扉]。升级费用 1→0。
/// 2026-10-27 平衡:效果由「消耗手中状态牌回能抽牌」整句重写为变化生成,
/// 不再自体消耗;变化走原版 CardCmd.TransformTo(Begone 先例),选择仍可 0..2 张并可取消。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class FallingCherrySnow : AyakaCardBase
{
    private const int MaxCardsToTransform = 2;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromCard<FrostveilGate>(),
    };

    public FallingCherrySnow()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        foreach (CardModel card in await OptionalSelection.FromHand(choiceContext, base.Owner,
            new CardSelectorPrefs(OptionalSelection.TransformPrompt, 0, MaxCardsToTransform) { Cancelable = true }, null, this))
        {
            await CardCmd.TransformTo<FrostveilGate>(card);
        }
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
