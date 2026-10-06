using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 白鹭发簪授予的临时敏捷:原生 TemporaryDexterityPower 具名子类
/// (施加即同步真实敏捷,回合结束自动移除;文案走原版词条,无需本地化)。
/// </summary>
[RegisterPower]
public sealed class HeronHairpinDexterityPower : TemporaryDexterityPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<Relics.HeronHairpin>();
}
