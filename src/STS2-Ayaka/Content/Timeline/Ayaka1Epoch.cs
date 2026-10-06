using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Nodes.Screens.Timeline;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace AyakaMod.Content.Timeline;

/// <summary>
/// 第一章·高塔的传说(杂项纪元,Dehya1Epoch/Navia1Epoch 同款):白鹭公主听闻高塔传闻,乘船抵达尖塔。
/// 角色不锁定(「安装后即可游玩」,组织同型裁定):本章仅作剧情节点,解锁文案为仪式性展示;
/// 揭示条件=完成一局绫华(Ayaka 类上的 [UnlockEpochAfterRunAs])。
/// </summary>
[RegisterEpoch]
[RegisterStoryEpoch(typeof(AyakaStory))]
[AutoTimelineSlot(EpochEra.Blight0)]
public sealed class Ayaka1Epoch : ModEpochTemplate
{
    public override string Id => "STS2_AYAKA_EPOCH_1";

    public override string StoryId => "Ayaka";

    /// <summary>缩略图槽覆盖(原版 epoch_atlas 图集无 mod 条目会 NOPE);大图走原版全局路径推导(stories.sh 已供图)。</summary>
    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Ayaka/images/timeline/sts2_ayaka_epoch_1_thumb.png");

    public override void QueueUnlocks()
    {
        LocString locString = new LocString("epochs", Id + ".unlock");
        NTimelineScreen.Instance.QueueMiscUnlock(locString.GetFormattedText() ?? "");
    }
}
