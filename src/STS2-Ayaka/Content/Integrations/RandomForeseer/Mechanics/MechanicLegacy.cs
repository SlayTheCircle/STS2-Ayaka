using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Integrations.RandomForeseer.State;
using AyakaMod.Content.Relics;

namespace AyakaMod.Content.Integrations.RandomForeseer.Mechanics;

internal static class MechanicLegacy
{
    public static void Block(PredictionSession session, Creature creature, decimal amount)
    {
        foreach (var relic in creature.Player!.Relics)
        { if (relic is HeronTrinketBase heron) { MechanicMirrors.HeronBlock(session, heron, creature, amount); } }
    }
    public static void Hit(PredictionSession session, Creature dealer, Creature target, ValueProp props, object source)
    {
        foreach (var relic in dealer.Player!.Relics)
        { if (relic is HeronTrinketBase heron) { MechanicMirrors.HeronHit(session, heron, dealer, target, props, source); } }
    }
}
