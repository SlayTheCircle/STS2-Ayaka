using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

// 0.107.1 稳定版垫片(其三):CreatureCmd.LoseBlock 在 0.111 带选择语境与移除者两参,0.107.1 只有
// (creature, amount)。静态方法无法用扩展方法吸收,调用点统一走本辅助类,两目标各自映射
// (语境/remover 在 0.107.1 无处可传,丢弃——现调用方均为无交互效果,不受影响)。

namespace AyakaMod.Content.Compat;

internal static class AyakaCreatureCmdShim
{
#if !MOD_GAME_0107_1
    public static Task LoseBlock(PlayerChoiceContext choiceContext, Creature target, decimal amount, Creature? remover)
        => CreatureCmd.LoseBlock(choiceContext, target, amount, remover);
#else
    public static Task LoseBlock(PlayerChoiceContext choiceContext, Creature target, decimal amount, Creature? remover)
        => CreatureCmd.LoseBlock(target, amount);
#endif
}
