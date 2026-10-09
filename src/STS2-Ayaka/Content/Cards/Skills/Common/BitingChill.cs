using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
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
/// 寒意蚀骨(普通技能):获得 7 点格挡。轻击:失去 4 点格挡,对所有敌人造成 4 点伤害。
/// 升级:格挡不变,轻击失去 3 点格挡、全体伤害 5。
/// 先获得格挡后结算轻击段(原案顺序);失去格挡走 CreatureCmd.LoseBlock。
/// </summary>
[RegisterCard(typeof(AyakaCardPool))]
public sealed class BitingChill : AyakaCardBase
{
    public override ParityEffects NativeParityEffects => ParityEffects.Light;

    public override bool GainsBlock => true;

    private HashSet<CardKeyword>? _keywords;
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        _keywords ??= AyakaKeywords.Build(AyakaKeywords.LightHit);

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(7m, ValueProp.Move),
        new DamageVar(4m, ValueProp.Move),
        new IntVar("LightBlockLoss", 4m),
    };

    public BitingChill()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(base.Owner.Creature, base.DynamicVars.Block, cardPlay);
        await AyakaParity.ApplyEffect(cardPlay, choiceContext, AyakaParity.HitKind.Light, async () =>
        {
            await Compat.AyakaCreatureCmdShim.LoseBlock(choiceContext, base.Owner.Creature, base.DynamicVars["LightBlockLoss"].BaseValue, base.Owner.Creature);
            await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(base.CombatState!)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        });
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars["LightBlockLoss"].UpgradeValueBy(-1m);
    }
}
