using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Cards;

namespace AyakaMod.Content.Integrations.RandomForeseer.Cards;

/// <summary>Explicit coverage; newly added cards cannot silently inherit an approximate forecast.</summary>
internal static class CardMirrors
{
    private static readonly Dictionary<Type, Action<MirrorPlay>> Handlers = Create();
    private static Dictionary<Type, Action<MirrorPlay>> Create()
    {
        var handlers = new Dictionary<Type, Action<MirrorPlay>>();
        DirectAttackMirrors.Register(handlers);
        MultiAttackMirrors.Register(handlers);
        ParityAttackMirrors.Register(handlers);
        UtilityAttackMirrors.Register(handlers);
        return handlers;
    }
    public static bool Supports(CardModel card) => Handlers.ContainsKey(card.GetType());
    public static void Play(MirrorPlay play) => Handlers[play.Card.GetType()](play);
}
