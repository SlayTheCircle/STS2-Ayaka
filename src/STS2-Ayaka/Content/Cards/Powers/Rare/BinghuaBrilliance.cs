using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.CardPools;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Cards;

/// <summary>
/// 冰华绚烂(稀有,系族[冰华] K5):你打出[打击]时,抽 1 张[防御]。你打出[防御]时,抽 1 张[打击]。
/// 升级费用 2→1。
/// 原案差异(记裁定档):基础表为「攻击/虚无/单向(打击→防御)」,升级表为「能力/双向」——
/// 卡牌类型不可随升级变化,按升级表终态形状实现(能力,双向,无虚无),待 Mirror 复核。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BinghuaBrilliance : AyakaCardBase
{
    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new PowerVar<BinghuaBrilliancePower>(1m),
    };

    public BinghuaBrilliance()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await PowerCmd.Apply<BinghuaBrilliancePower>(choiceContext, base.Owner.Creature, 1, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.EnergyCost.UpgradeBy(-1);
    }
}
