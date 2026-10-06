using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Timeline;

namespace AyakaMod.Content.CardPools;

/// <summary>
/// 卡池(TypeList 模式):池成员由各卡类上的 [RegisterCard(typeof(AyakaCardPool))] 特性自动聚合,
/// 本类只负责主题属性。增删卡 = 增删卡类文件,无需改动本文件。
/// 能量图标不覆写走原版默认;自备图标后覆写 Big/TextEnergyIconPath。
/// 卡框着色:vanilla 全部卡框共用一张底图,颜色即 HSV 着色参数(h, s, v)。
/// </summary>
public sealed class AyakaCardPool : TypeListCardPoolModel
{
    private static readonly Material? _poolFrameMaterial = null;

    public override string Title => "ayaka";

    public override string EnergyColorName => "ironclad";

    public override Material? PoolFrameMaterial => _poolFrameMaterial;

    public override Color DeckEntryCardColor => new Color("E8B23A");

    public override Color EnergyOutlineColor => new Color("8A6210");

    public override bool IsColorless => false;

    // 世界线门控:第二章·荒疫的传播揭示前,章内 3 卡(落雪成灰/白鹭之舞/雪漫山门)不进奖励/商店池。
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
