using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 绞剑迅击的临时力量流失:原生 TemporaryStrengthPower 的 DOWN 子类(IsPositive=false +
/// 正数量施加,原版 PiercingWailPower/MonarchsGazeStrengthDownPower 约定——先失去,
/// 回合结束引擎自动恢复);文案自动落到减益与「失去力量」词条,无需本地化。
/// 图标接线(2026-10-07):本类因 DOWN 语义须继承原版 Temporary 族而非 AyakaPowerBase,
/// 按接口直挂图标覆盖——RitsuLib PowerIconPathPatch 以 IModPowerAssetOverrides 为判据
/// (不要求 ModPowerTemplate 继承链);小图+大图同喂,防「只喂小图、VFX 缺图」事故
/// (实测教训见 AyakaPowerBase 头注)。母版:美术包 图标/绞剑迅击-图标.png。
/// </summary>
[RegisterPower]
public sealed class TangleSlashStrengthPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public override AbstractModel OriginModel => ModelDb.Card<Cards.TangleSlash>();

    protected override bool IsPositive => false;

    private string? ResolveIcon()
    {
        string path = $"res://{ModEntry.ModId}/images/powers/{GetType().Name}.png";
        return Godot.ResourceLoader.Exists(path) ? path : null;
    }

    public PowerAssetProfile AssetProfile => new(IconPath: ResolveIcon(), BigIconPath: ResolveIcon());

    public string? CustomIconPath => AssetProfile.IconPath;

    public string? CustomBigIconPath => AssetProfile.BigIconPath;
}
