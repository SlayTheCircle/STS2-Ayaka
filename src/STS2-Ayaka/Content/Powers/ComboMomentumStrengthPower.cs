using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Content.Patches;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 连击之势授予的临时力量:原生 TemporaryStrengthPower 具名子类(施加即同步真实力量,
/// 回合结束引擎自动移除;文案走原版「临时力量」词条,无需本地化)。
/// </summary>
[RegisterPower]
public sealed class ComboMomentumStrengthPower : TemporaryStrengthPower, IModPowerAssetOverrides
{
    public override AbstractModel OriginModel => ModelDb.Card<Cards.ComboMomentum>();
    // 图标接线(2026-10-07):原版 Temporary 族子类不落在 mod 图标管线(空白+power_atlas 警告),
    // 按 IModPowerAssetOverrides 接口直挂(RitsuLib PowerIconPathPatch 按接口判据);小图+大图同喂。
    // 母版复用方案见 scripts/art/icons.sh 尾部「Temporary 族子类图标」一节。
    private string? ResolveIcon()
    {
        string path = $"res://{ModEntry.ModId}/images/powers/{GetType().Name}.png";
        return Godot.ResourceLoader.Exists(path) ? path : null;
    }

    public PowerAssetProfile AssetProfile => new(IconPath: ResolveIcon(), BigIconPath: ResolveIcon());

    public string? CustomIconPath => AssetProfile.IconPath;

    public string? CustomBigIconPath => AssetProfile.BigIconPath;

}
