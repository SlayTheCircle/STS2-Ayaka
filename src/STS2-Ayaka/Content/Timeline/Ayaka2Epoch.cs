using System;
using System.Collections.Generic;
using AyakaMod.Content.Cards;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace AyakaMod.Content.Timeline;

/// <summary>
/// 第二章·荒疫的传播(卡牌纪元):解锁落雪如灰/白鹭之舞/雪漫山门（模型身份保持）
/// (裁定 A3:解锁文案用「成灰」口径)。
/// 揭示条件=用绫华通关一次([UnlockEpochAfterWinAs],Ayaka 类);池过滤见 AyakaCardPool.FilterThroughEpochs。
/// 基类 CardUnlockEpochTemplate 自动提供 UnlockText/QueueUnlocks(恰好 3 件)。
/// </summary>
[RegisterEpoch]
[RegisterStoryEpoch(typeof(AyakaStory))]
[AutoTimelineSlot(EpochEra.Flourish0)]
public sealed class Ayaka2Epoch : CardUnlockEpochTemplate
{
    /// <summary>解锁物类型(单一来源):模板 QueueUnlocks/UnlockText 与池门控共用。</summary>
    public static readonly Type[] CardUnlockTypes =
    {
        typeof(AshfallSweep), typeof(HeronDance), typeof(SnowboundGate),
    };

    public override string Id => "STS2_AYAKA_EPOCH_2";

    public override string StoryId => "Ayaka";

    public override EpochAssetProfile AssetProfile => new(
        PackedPortraitPath: "res://STS2-Ayaka/images/timeline/sts2_ayaka_epoch_2_thumb.png");

    protected override IEnumerable<Type> CardTypes => CardUnlockTypes;
}
