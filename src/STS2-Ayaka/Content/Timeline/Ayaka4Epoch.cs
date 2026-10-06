using System;
using System.Collections.Generic;
using AyakaMod.Content.Potions;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace AyakaMod.Content.Timeline;

/// <summary>
/// 第四章·尽头的疑问(药水纪元):解锁 刀剑保养油膏/清茶/来自枫丹的香薰。
/// 揭示条件=用绫华通关进阶 1([UnlockEpochAfterAscensionOneWin],Ayaka 类,vanilla 第七章同型);
/// 池过滤见 AyakaPotionPool.GetUnlockedPotions。基类自动提供 UnlockText/QueueUnlocks(恰好 3 件)。
/// </summary>
[RegisterEpoch]
[RegisterStoryEpoch(typeof(AyakaStory))]
[AutoTimelineSlot(EpochEra.Invitation6)]
public sealed class Ayaka4Epoch : PotionUnlockEpochTemplate
{
    /// <summary>解锁物类型(单一来源):模板 QueueUnlocks/UnlockText 与池门控共用。</summary>
    public static readonly Type[] PotionUnlockTypes =
    {
        typeof(MaintenanceOil), typeof(ClearTea), typeof(FontaineIncense),
    };

    public override string Id => "STS2_AYAKA_EPOCH_4";

    public override string StoryId => "Ayaka";

    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Ayaka/images/timeline/sts2_ayaka_epoch_4_thumb.png");

    protected override IEnumerable<Type> PotionTypes => PotionUnlockTypes;
}
