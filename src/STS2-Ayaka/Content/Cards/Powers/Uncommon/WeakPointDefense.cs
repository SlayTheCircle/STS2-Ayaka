using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.HoverTips;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 弱点防御(普通能力,1 费):你的[防御]牌额外获得 4 点格挡。升级 +6。
/// 2026-10-27 平衡:罕见 2 费降为普通 1 费,重击条件光环改为无条件光环
/// (处理 backlog #1)。0.3.0 使用独立 WeakPointDefenseAuraPower 保持名称与图标来源一致;
/// 原 WeakPointDefenseAuraPower 与 WeakPointDefensePower 仅供旧战斗中存档恢复,不再施加。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class WeakPointDefense : AyakaCardBase
{
    protected override HashSet<CardTag> CanonicalTags => new HashSet<CardTag> { CardTag.Defend };

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => new IHoverTip[]
    {
        HoverTipFactory.Static(StaticHoverTip.Block),
        AyakaFamilyHoverTips.Defend,
    };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<WeakPointDefenseAuraPower>(4m),
    };

    public WeakPointDefense()
        : base(1, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<WeakPointDefenseAuraPower>(choiceContext, base.Owner.Creature, base.DynamicVars["WeakPointDefenseAuraPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["WeakPointDefenseAuraPower"].UpgradeValueBy(2m);
    }
}
