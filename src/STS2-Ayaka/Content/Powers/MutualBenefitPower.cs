using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaMod.Content.Keywords;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 相得益彰待定标记(技能卡[相得益彰]施加):下一张打出的牌无论第几张,轻击与重击效果各完整
/// 结算一次(裁定 K7,先轻后重)。由 AyakaParity.EffectFires 在该牌首次查询时消耗;未消耗前
/// 一直保留(设计无时限)。
/// </summary>
[RegisterPower]
public sealed class MutualBenefitPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override System.Collections.Generic.IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
}
