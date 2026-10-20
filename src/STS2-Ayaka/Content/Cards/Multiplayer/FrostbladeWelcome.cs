using System.Collections.Generic;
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
public sealed class FrostbladeWelcome : AyakaMultiplayerCardBase
{
    public FrostbladeWelcome() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new[]
        { HoverTipFactory.FromPower<FrostbladeWelcomePower>(), HoverTipFactory.Static(StaticHoverTip.Block) };
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
        { new DamageVar(7m, ValueProp.Move), new PowerVar<FrostbladeWelcomePower>(8m) };

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target!).Execute(choiceContext);
        if (cardPlay.Target!.IsAlive)
        {
            await PowerCmd.Apply<FrostbladeWelcomePower>(choiceContext, cardPlay.Target,
                DynamicVars["FrostbladeWelcomePower"].BaseValue, Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["FrostbladeWelcomePower"].UpgradeValueBy(2m);
    }
}
