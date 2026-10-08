using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Powers;
using AyakaMod.Content.RelicPools;

namespace AyakaMod.Content.Relics;

/// <summary>
/// 白鹭折扇(白鹭发簪的进阶版):每回合你第一次获得格挡时,在本回合内获得
/// 3 点力量;每回合你的攻击牌第一次命中敌人时,在本回合内获得 3 点敏捷(发簪逻辑 +3/+3 版)。
/// 获取通道:先古事件「欧洛巴斯之触」把发簪原位精炼为本件(RelicCmd.Replace,Dehya 同款);
/// Starter 稀有度不入掉落池。二次「之触」无折扇映射会兜底换成圆环饰(vanilla 既有行为,记边界)。
/// 临时属性走原版 Temporary 族具名子类(折扇专属 OriginModel)。
/// </summary>
[RegisterRelic(typeof(AyakaRelicPool))]
public sealed class HeronFan : HeronTrinketBase
{
    protected override int TempStrengthPerFirstBlock => 3;

    protected override int TempDexterityPerFirstAttackHit => 3;

    protected override Task ApplyStrengthPower(Creature creature)
        => PowerCmd.Apply<HeronFanStrengthPower>(new ThrowingPlayerChoiceContext(), new[] { creature }, TempStrengthPerFirstBlock, creature, null);

    protected override Task ApplyDexterityPower(PlayerChoiceContext choiceContext, Creature creature)
        => PowerCmd.Apply<HeronFanDexterityPower>(choiceContext, new[] { creature }, TempDexterityPerFirstAttackHit, creature, null);

    public override RelicRarity Rarity => RelicRarity.Starter;
}
