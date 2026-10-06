using System;
using System.Collections.Generic;
using AyakaMod.Content.Relics;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace AyakaMod.Content.Timeline;

/// <summary>
/// 第三章·无尽的秘宝(遗物纪元):解锁 神里剑谱/古朴棋盘/那一日的祭典面具。
/// 揭示条件=用绫华累计击败 3 个首领([UnlockEpochAfterBossVictories(3)],Ayaka 类);
/// 池过滤见 AyakaRelicPool.GetUnlockedRelics。基类自动提供 UnlockText/QueueUnlocks(恰好 3 件)。
/// </summary>
[RegisterEpoch]
[RegisterStoryEpoch(typeof(AyakaStory))]
[AutoTimelineSlot(EpochEra.Flourish2)]
public sealed class Ayaka3Epoch : RelicUnlockEpochTemplate
{
    /// <summary>解锁物类型(单一来源):模板 QueueUnlocks/UnlockText 与池门控共用。</summary>
    public static readonly Type[] RelicUnlockTypes =
    {
        typeof(KamisatoSwordManual), typeof(WeatheredGoban), typeof(FestivalMask),
    };

    public override string Id => "STS2_AYAKA_EPOCH_3";

    public override string StoryId => "Ayaka";

    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Ayaka/images/timeline/sts2_ayaka_epoch_3_thumb.png");

    protected override IEnumerable<Type> RelicTypes => RelicUnlockTypes;
}
