using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Compat;

/// <summary>选牌收益所需的真实消耗结果；旧版Exhaust不返回结果，以原版消耗历史确认动作。</summary>
internal static class CardActionResults
{
    public static async Task<bool> Exhaust(PlayerChoiceContext context, CardModel card)
    {
#if MOD_GAME_0107_1
        var history = CombatManager.Instance.History;
        int before = history.Entries.OfType<CardExhaustedEntry>().Count(e => ReferenceEquals(e.Card, card));
        await CardCmd.Exhaust(context, card);
        return history.Entries.OfType<CardExhaustedEntry>().Count(e => ReferenceEquals(e.Card, card)) > before;
#else
        return await CardCmd.Exhaust(context, card) is { success: true };
#endif
    }
}
