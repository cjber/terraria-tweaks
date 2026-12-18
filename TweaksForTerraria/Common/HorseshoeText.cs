namespace TweaksForTerraria.Common;

/// <summary>Picks the tooltip line for an accessory, kept free of Terraria types for the tests.</summary>
public static class HorseshoeText
{
    public const string LuckKey = "Mods.TweaksForTerraria.Tooltips.Luck";
    public const string LuckAndFallImmunityKey = "Mods.TweaksForTerraria.Tooltips.LuckAndFallImmunity";

    /// <summary>The localisation key to show, or null when the effect grants nothing or tooltips are turned off.</summary>
    public static string TooltipKey(HorseshoeEffect effect, bool showTooltip)
    {
        if (!showTooltip || !effect.Luck)
            return null;
        return effect.FallImmunity ? LuckAndFallImmunityKey : LuckKey;
    }
}
