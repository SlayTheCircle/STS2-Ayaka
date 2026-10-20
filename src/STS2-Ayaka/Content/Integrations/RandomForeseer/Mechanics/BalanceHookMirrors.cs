using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using AyakaMod.Content.Powers;
using AyakaMod.Content.Mechanics;
using AyakaMod.Content.Integrations.RandomForeseer.Protocol;
using AyakaMod.Content.Integrations.RandomForeseer.State;

namespace AyakaMod.Content.Integrations.RandomForeseer.Mechanics;

/// <summary>平衡调整对应的预测钩子；伤害只写入预测器影子状态。</summary>
internal static class BalanceHookMirrors
{
    public static bool TryInvoke(AbstractModel listener, object context, string hook, PredictionSession session)
    {
        if (listener is FrostvowPower frostvow && hook is "AfterCardGeneratedForCombatMirrors" or "AfterCardExhaustedMirrors")
        {
            var source = ReflectedMembers.Get(context, "Card")!;
            var card = PredictionSession.Preview(source);
            if (card.Type == CardType.Status && card.Owner.Creature == frostvow.Owner && session.RandomEnemy(card.Owner) is { } enemy)
            { Damage(session, enemy, frostvow); }
            return true;
        }
        if (listener is KamisatoSwordArtPower swordArt && hook == "AfterCardPlayedMirrors")
        {
            var play = ReflectedMembers.Get<CardPlay>(context, "CardPlay");
            var power = (PowerModel)listener;
            if (play.GetPlayer().Creature != power.Owner) { return true; }
            var mirror = new Cards.MirrorPlay(session, ReflectedMembers.Get(context, "Card")!, play);
            if ((AyakaFamilies.IsStrike(play.Card) || AyakaFamilies.IsDefend(play.Card))
                && session.CountFamily(play.GetPlayer(), c => AyakaFamilies.IsStrike(c) || AyakaFamilies.IsDefend(c), false) % swordArt.TriggerThreshold == 0)
            { mirror.Draw(1); }
            if ((AyakaFamilies.IsBinghua(play.Card) || AyakaFamilies.IsFrostwind(play.Card))
                && session.CountFamily(play.GetPlayer(), c => AyakaFamilies.IsBinghua(c) || AyakaFamilies.IsFrostwind(c), false) % swordArt.TriggerThreshold == 0)
            { ReflectedMembers.Call(session.Simulator, "GainEnergy", play.GetPlayer(), 1m); }
            return true;
        }
        return false;
    }

    private static void Damage(PredictionSession session, Creature target, FrostvowPower power)
    {
        if (session.Bindings.Legacy)
        {
            ReflectedMembers.Call(session.Simulator, "Damage", new[] { target }, (decimal)power.Amount,
                ValueProp.Unpowered | ValueProp.Move, power.Owner, null);
        }
        else
        {
            ReflectedMembers.Call(session.Simulator, "Damage", new[] { target }, (decimal)power.Amount,
                ValueProp.Unpowered | ValueProp.Move, power.Owner, null, null);
        }
    }
}
