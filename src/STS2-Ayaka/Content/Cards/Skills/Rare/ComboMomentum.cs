using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Keywords;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 连击之势(稀有技能):本回合内,你每触发一次轻击效果,便在本回合内获得 1 点力量。
/// 升级费用 1→0。监听型临时增益,回合结束整体消散。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class ComboMomentum : AyakaCardBase
{
    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.FromPower<StrengthPower>(),
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<ComboMomentumPower>(1m),
    };

    public ComboMomentum()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<ComboMomentumPower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
