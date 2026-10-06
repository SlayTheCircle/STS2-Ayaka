using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;
using STS2RitsuLib.Scaffolding.Content;
using AyakaMod.Content.Timeline;

namespace AyakaMod.Content.PotionPools;

/// <summary>药水池(TypeList 模式):成员由 [RegisterPotion(typeof(AyakaPotionPool))] 特性聚合。</summary>
public sealed class AyakaPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => "ironclad";

    public override Color LabOutlineColor => new Color("E8B23A");

    // 世界线门控:第四章·尽头的疑问揭示前,章内 3 药水(油膏/清茶/香薰)不进奖励池。
    public override System.Collections.Generic.IEnumerable<PotionModel> GetUnlockedPotions(UnlockState unlockState)
    {
        var list = base.AllPotions.ToList();
        if (!unlockState.IsEpochRevealed<Ayaka4Epoch>())
        {
            list.RemoveAll(p => Ayaka4Epoch.PotionUnlockTypes.Any(t => ModelDb.GetId(t) == p.Id));
        }
        return list;
    }
}
