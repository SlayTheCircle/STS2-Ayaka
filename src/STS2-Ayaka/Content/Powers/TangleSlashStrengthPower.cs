using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace AyakaMod.Content.Powers;

/// <summary>
/// 绞剑迅击的临时力量流失:原生 TemporaryStrengthPower 具名子类(负数施加=先失去,
/// 回合结束引擎自动恢复);文案走原版词条,无需本地化。
/// </summary>
[RegisterPower]
public sealed class TangleSlashStrengthPower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => ModelDb.Card<Cards.TangleSlash>();
}
