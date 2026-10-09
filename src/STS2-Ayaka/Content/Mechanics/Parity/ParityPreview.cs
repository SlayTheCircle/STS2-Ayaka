using MegaCrit.Sts2.Core.Models;
using AyakaMod.Content.Powers;

namespace AyakaMod.Content.Mechanics.Parity;

internal static class ParityPreview
{
    public static ParityDecision For(CardModel card)
    {
        var creature = card.Owner.Creature;
        return ParityDecision.Calculate(ParityEligibility.For(card), ParityHistory.Next(card.Owner),
            AyakaParity.IsSuppressed(card.Owner), creature.GetPower<MutualBenefitPower>() is not null,
            creature.GetPower<MaintenanceOilPower>() is not null,
            creature.GetPower<BladeEchoPower>() is not null
                && ParityCounters.Read(card.Owner, AyakaParity.HitKind.Heavy) == 0);
    }
}
