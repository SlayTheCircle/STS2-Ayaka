using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Interop.AutoRegistration;
using AyakaKeywords = AyakaMod.Content.Keywords.AyakaKeywords;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 刀光剑影(能力卡[刀光剑影]施加):你每回合第一次触发的重击效果会额外触发一次(裁定 K9:
/// 额外触发不影响奇偶判定)。触发放大由 AyakaParity.EffectFires 读取本标记实现,本类只作存在标记。
/// </summary>
[RegisterPower]
public sealed class BladeEchoPower : AyakaPowerBase
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override System.Collections.Generic.IEnumerable<IHoverTip> AdditionalHoverTips =>
        AyakaKeywords.HoverTips(Keywords.AyakaKeywords.HeavyHit);
}
