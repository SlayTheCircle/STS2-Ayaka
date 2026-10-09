using AyakaMod.Content.Keywords;
using MegaCrit.Sts2.Core.HoverTips;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 保养油膏待定标记(药水[刀剑保养油膏]施加):下一次触发的轻击或重击效果改为触发 3 次
/// (裁定 R4:只放大首个实际结算段;与相得益彰相遇时轻段吃掉油膏,重段单发)。
/// 由 AyakaParity.EffectFires 读取并消耗。图标复用药水母版(美术无独立图标)。
/// </summary>
[RegisterPower]
public sealed class MaintenanceOilPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(AyakaKeywords.LightHit, AyakaKeywords.HeavyHit);
}
