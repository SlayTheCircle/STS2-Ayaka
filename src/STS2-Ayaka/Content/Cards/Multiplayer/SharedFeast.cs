using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Cards;

[RegisterCard(typeof(AyakaCardPool))]
public sealed class SharedFeast : AyakaMultiplayerCardBase
{
    public SharedFeast() : base(2, CardType.Skill, CardRarity.Rare, OtherPlayer) { }
    public override bool GainsBlock => true;
    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
        { HoverTipFactory.FromCard<FrostveilGate>(), HoverTipFactory.FromPower<SharedFeastPower>() };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        { new BlockVar(12m, ValueProp.Move), new PowerVar<SharedFeastPower>(2m) };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var ally = cardPlay.Target!;
        await CreatureCmd.GainBlock(ally, DynamicVars.Block, cardPlay);
        int gates = PileType.Hand.GetPile(Owner).Cards.Count(card => card is FrostveilGate);
        if (gates > 0)
        {
            await PowerCmd.Apply<SharedFeastPower>(choiceContext, ally,
                gates * DynamicVars["SharedFeastPower"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);
        DynamicVars["SharedFeastPower"].UpgradeValueBy(1m);
    }
}
