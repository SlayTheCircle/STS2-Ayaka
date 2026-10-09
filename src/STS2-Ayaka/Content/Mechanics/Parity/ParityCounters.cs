using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Linq;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace AyakaMod.Content.Mechanics.Parity;

/// <summary>每Owner每轮触发数；读取不创建或重置状态，跨战按实例隔离。</summary>
internal static class ParityCounters
{
    private sealed class State
    {
        public ICombatState? Combat;
        public int Round;
        public int Light;
        public int Heavy;
    }

    private static readonly ConditionalWeakTable<Player, State> States = new();

    public static int Read(Player player, AyakaParity.HitKind kind)
    {
        if (!States.TryGetValue(player, out State? state)
            || !ReferenceEquals(state.Combat, player.Creature.CombatState)
            || state.Round != player.Creature.CombatState?.RoundNumber)
        {
            return 0;
        }
        return kind == AyakaParity.HitKind.Light ? state.Light : state.Heavy;
    }

    public static async Task Register(CardPlay play, PlayerChoiceContext context, AyakaParity.HitKind kind, int fires)
    {
        Player player = ParityPlayDispatch.PlayerOf(play);
        State state = States.GetValue(player, _ => new State());
        if (!ReferenceEquals(state.Combat, player.Creature.CombatState)
            || state.Round != player.Creature.CombatState?.RoundNumber)
        {
            state.Combat = player.Creature.CombatState;
            state.Round = state.Combat?.RoundNumber ?? 0;
            state.Light = state.Heavy = 0;
        }
        for (int i = 0; i < fires; i++)
        {
            if (kind == AyakaParity.HitKind.Light) { state.Light++; }
            else { state.Heavy++; }
            foreach (AyakaParity.IParityListener listener in player.Creature.Powers.OfType<AyakaParity.IParityListener>().ToArray())
            {
                await listener.OnParityTriggered(context, kind, play.Card);
            }
        }
    }
}
