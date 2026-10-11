using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Timeline;
using AyakaMod.Content.Visuals;

namespace AyakaMod.Content.RelicPools;

/// <summary>遗物池(TypeList 模式):成员由 [RegisterRelic(typeof(AyakaRelicPool))] 特性聚合。</summary>
public sealed class AyakaRelicPool : TypeListRelicPoolModel
{
    public override string EnergyColorName => AyakaTheme.EnergyColorName;

    public override string? BigEnergyIconPath => AyakaTheme.BigEnergyIconPath;

    public override string? TextEnergyIconPath => AyakaTheme.TextEnergyIconPath;

    public override Color LabOutlineColor => AyakaTheme.Primary;

    // 世界线门控:第三章·无尽的秘宝揭示前,章内 3 遗物(剑谱/棋盘/面具)不进掉落池。
    public override System.Collections.Generic.IEnumerable<RelicModel> GetUnlockedRelics(UnlockState unlockState)
    {
        var list = base.AllRelics.ToList();
        if (!unlockState.IsEpochRevealed<Ayaka3Epoch>())
        {
            list.RemoveAll(r => Ayaka3Epoch.RelicUnlockTypes.Any(t => ModelDb.GetId(t) == r.Id));
        }
        return list;
    }
}
