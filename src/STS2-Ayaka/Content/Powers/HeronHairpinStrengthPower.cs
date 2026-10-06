using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 白鹭发簪授予的临时力量:原生 TemporaryStrengthPower 具名子类
/// (施加即同步真实力量,回合结束自动移除;文案走原版词条,无需本地化)。
/// </summary>
[RegisterPower]
public sealed class HeronHairpinStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<Relics.HeronHairpin>();
}
