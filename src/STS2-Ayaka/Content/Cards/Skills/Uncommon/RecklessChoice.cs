using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Mechanics.Parity;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冒险决策(罕见技能,0 费):获得 10 点格挡。轻击:丢弃你所有的手牌。重击:给予你 3 层易伤。
/// 升级格挡 15。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class RecklessChoice : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Both;

    private const int HeavyVulnerableStacks = 3;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<VulnerablePower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[] { new BlockVar(10m, ValueProp.Move) };

    public RecklessChoice()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            List<CardModel> hand = new List<CardModel>(PileType.Hand.GetPile(base.Owner).Cards);
            if (hand.Count > 0)
            {
                await CardCmd.Discard(choiceContext, hand);
            }
        });
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Heavy, async () =>
        {
            await PowerCmd.Apply<VulnerablePower>(choiceContext, base.Owner.Creature, HeavyVulnerableStacks, base.Owner.Creature, this);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Block.UpgradeValueBy(5m);
    }
}
