using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace AyakaMod.Content.HoverTips;

/// <summary>
/// Explains referenced families and Ayaka's starting-card group without changing gameplay.
/// Specific generated cards use HoverTipFactory.FromCard separately.
/// </summary>
public static class AyakaFamilyHoverTips
{
    public static IHoverTip Strike => Create("STRIKE");

    public static IHoverTip Defend => Create("DEFEND");

    public static IHoverTip Binghua => Create("BINGHUA");

    public static IHoverTip Frostwind => Create("FROSTWIND");

    public static IHoverTip StartingCards => Create("STARTING_CARDS");

    private static IHoverTip Create(string family)
    {
        // Format on access so a language change does not retain an old translated tip.
        string key = $"STS2_AYAKA_KEYWORD_FAMILY_{family}";
        return new HoverTip(new LocString("card_keywords", key + ".title"),
            new LocString("card_keywords", key + ".description"));
    }
}
