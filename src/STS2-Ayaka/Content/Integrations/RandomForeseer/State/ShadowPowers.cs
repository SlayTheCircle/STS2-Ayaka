using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;

namespace AyakaMod.Content.Integrations.RandomForeseer.State;

/// <summary>Detached power collection overlay. Never inserts copies into live Creature.Powers.</summary>
internal sealed class ShadowPowers
{
    private readonly Dictionary<(Creature, Type), PowerModel> _copies = new();
    private static readonly PropertyInfo Owner = typeof(PowerModel).GetProperty(nameof(PowerModel.Owner))!;

    public int Amount<T>(Creature creature) where T : PowerModel
        => _copies.TryGetValue((creature, typeof(T)), out var copy) ? copy.Amount : creature.GetPower<T>()?.Amount ?? 0;

    public void Set<T>(Creature creature, int amount) where T : PowerModel
    {
        var key = (creature, typeof(T));
        if (!_copies.TryGetValue(key, out var power))
        {
            power = (PowerModel)(creature.GetPower<T>() ?? ModelDb.Power<T>()).MutableClone();
            Owner.SetValue(power, creature);
            _copies.Add(key, power);
        }
        power.SetAmount(amount, silent: true);
    }

    public IEnumerable<AbstractModel> Overlay(IEnumerable<AbstractModel> listeners, bool includeModPowers = true)
    {
        var seen = new HashSet<(Creature, Type)>();
        foreach (var listener in listeners)
        {
            if (listener is PowerModel power && _copies.TryGetValue((power.Owner, power.GetType()), out var copy))
            {
                seen.Add((power.Owner, power.GetType()));
                if (copy.Amount != 0) { yield return copy; }
            }
            else { yield return listener; }
        }
        foreach (var pair in _copies)
        {
            if (pair.Value.Amount != 0 && !seen.Contains(pair.Key)
                && (includeModPowers || pair.Value.GetType().Assembly == typeof(CardModel).Assembly)) { yield return pair.Value; }
        }
    }
}
