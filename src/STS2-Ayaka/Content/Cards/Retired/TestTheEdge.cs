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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 一试锋芒(罕见攻击):丢弃最多 3 张牌,然后获得等额的力量。升级 5 张。
/// 先算后耗:力量按实际丢弃数;选牌可取消(0 张则无力量)。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class TestTheEdge : AyakaRetiredCardBase
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[] { HoverTipFactory.FromPower<StrengthPower>() };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new CardsVar(3) };

    public TestTheEdge()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        IEnumerable<CardModel> chosen = await OptionalSelection.FromHand(choiceContext, base.Owner,
            new CardSelectorPrefs(OptionalSelection.DiscardPrompt, 0, base.DynamicVars.Cards.IntValue) { Cancelable = true }, null, this);
        List<CardModel> discarded = new List<CardModel>(chosen);
        await CardCmd.Discard(choiceContext, discarded);
        if (discarded.Count > 0)
        {
            await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner.Creature, discarded.Count, base.Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Cards.UpgradeValueBy(2m);
    }
}
