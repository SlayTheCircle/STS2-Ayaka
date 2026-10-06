using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Timeline;

namespace AyakaMod.Content.RelicPools;

/// <summary>遗物池(TypeList 模式):成员由 [RegisterRelic(typeof(AyakaRelicPool))] 特性聚合。</summary>
public sealed class AyakaRelicPool : TypeListRelicPoolModel
{
    public override string EnergyColorName => "ironclad";

    public override Color LabOutlineColor => new Color("E8B23A");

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
