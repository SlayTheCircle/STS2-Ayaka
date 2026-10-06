using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 白鹭折扇授予的临时敏捷:原生 TemporaryDexterityPower 具名子类,回合末引擎自动移除;
/// 文案走原版「临时敏捷」词条,无需本地化。
/// </summary>
[RegisterPower]
public sealed class HeronFanDexterityPower : TemporaryDexterityPower
{
    public override AbstractModel OriginModel => ModelDb.Relic<Relics.HeronFan>();
}
