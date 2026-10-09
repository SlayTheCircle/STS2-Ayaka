using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace AyakaRuntimeReview.HoverTips;

// Reads the same tip collections consumed by NHoverTipSet, without simulating tooltip wiring.
internal static class HoverTipFixtures
{
    public static Dictionary<string, object?> Capture()
    {
        var models = ModelDb.AllCards.Cast<AbstractModel>().Concat(ModelDb.AllRelics)
            .Concat(ModelDb.AllPotions).Concat(ModelDb.AllPowers);
        var rows = new List<object>();
        foreach (var model in models.Where(m => m.GetType().Assembly.GetName().Name == "STS2-Ayaka")
            .OrderBy(m => m.Id.ToString()))
        {
            CaptureRow(model, rows);
            if (model is CardModel { MaxUpgradeLevel: > 0 } card)
            {
                var upgraded = (CardModel)card.MutableClone();
                upgraded.UpgradeInternal();
                upgraded.FinalizeUpgradeInternal();
                CaptureRow(upgraded, rows);
            }
        }
        return new() { ["type"] = "hover_tips", ["rows"] = rows };
    }

    private static void CaptureRow(AbstractModel model, List<object> rows)
    {
        string description = model switch
        {
            CardModel c => c.GetDescriptionForPile(PileType.None),
            RelicModel r => r.HoverTip.Description,
            PotionModel p => p.HoverTip.Description,
            PowerModel p => p.GetDumbHoverTip().Description,
            _ => throw new ArgumentException(model.Id.ToString())
        };
        IHoverTip[] raw = (model switch
        {
            CardModel c => c.HoverTips,
            RelicModel r => r.HoverTipsExcludingRelic,
            PotionModel p => p.ExtraHoverTips,
            PowerModel p => p.HoverTips,
            _ => throw new ArgumentException(model.Id.ToString())
        }).ToArray();
        rows.Add(new
        {
            id = model.Id.ToString(), model = model.GetType().Name,
            title = model switch
            {
                CardModel c => c.TitleLocString.GetFormattedText(),
                RelicModel r => r.Title.GetFormattedText(),
                PotionModel p => p.Title.GetFormattedText(),
                PowerModel p => p.Title.GetFormattedText(),
                _ => ""
            },
            kind = model is CardModel ? "card" : model is RelicModel ? "relic" : model is PotionModel ? "potion" : "power",
            upgraded = model is CardModel c2 && c2.IsUpgraded,
            description,
            keywords = model is CardModel c3 ? c3.Keywords.Select(k => k.ToString()).ToArray() : Array.Empty<string>(),
            raw_tip_ids = raw.Select(t => t.Id).ToArray(),
            tips = IHoverTip.RemoveDupes(raw).Select(Describe).ToArray()
        });
    }

    private static object Describe(IHoverTip tip) => tip switch
    {
        CardHoverTip c => new
        {
            kind = "card", id = tip.Id, model = c.Card.GetType().Name,
            upgraded = c.Card.IsUpgraded, description = c.Card.GetDescriptionForPile(PileType.None)
        },
        HoverTip h => new { kind = "text", id = tip.Id, title = h.Title, description = h.Description },
        _ => throw new InvalidOperationException("Unknown hover tip type " + tip.GetType())
    };
}
