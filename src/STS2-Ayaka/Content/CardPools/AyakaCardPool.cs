using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Timeline;
using AyakaMod.Content.Visuals;
using AyakaMod.Content.Cards;

namespace AyakaMod.Content.CardPools;

/// <summary>
/// 卡池(TypeList 模式):池成员由各卡类上的 [RegisterCard(typeof(AyakaCardPool))] 特性自动聚合,
/// 本类只负责主题属性。增删卡 = 增删卡类文件,无需改动本文件。
/// 主题与能量图标由 AyakaTheme 统一提供；卡框采用樱花浅粉并单独提亮原版浮雕边框。
/// </summary>
public sealed class AyakaCardPool : TypeListCardPoolModel
{
    public override string Title => "ayaka";

    public override string EnergyColorName => AyakaTheme.EnergyColorName;

    public override string? BigEnergyIconPath => AyakaTheme.BigEnergyIconPath;

    public override string? TextEnergyIconPath => AyakaTheme.TextEnergyIconPath;

    public override Material? PoolFrameMaterial => AyakaTheme.FrameMaterial;

    public override Color DeckEntryCardColor => AyakaTheme.Primary;

    public override Color EnergyOutlineColor => AyakaTheme.Outline;

    public override bool IsColorless => false;

    // 注册仍保留旧模型ID；从所有公开池入口排除退役牌，避免场外随机生成绕过解锁过滤。
    public override System.Collections.Generic.IEnumerable<CardModel> AllCards
        => base.AllCards.Where(card => card is not AyakaRetiredCardBase);

    // 世界线门控:第二章·荒疫的传播揭示前,章内3卡(落雪如灰/白鹭之舞/雪漫山门)不进奖励/商店池。
    protected override System.Collections.Generic.IEnumerable<CardModel> FilterThroughEpochs(
        UnlockState unlockState,
        System.Collections.Generic.IEnumerable<CardModel> cards)
    {
        var list = cards.ToList();
        if (!unlockState.IsEpochRevealed<Ayaka2Epoch>())
        {
            list.RemoveAll(c => Ayaka2Epoch.CardUnlockTypes.Any(t => ModelDb.GetId(t) == c.Id));
        }
        return list;
    }
}
