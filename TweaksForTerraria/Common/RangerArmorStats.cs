namespace TweaksForTerraria.Common;

/// <summary>
/// Pure stat, recipe and set rules for the Galebound armor set.
/// Free of Terraria types so tests can run without tModLoader.
/// </summary>
public static class RangerArmorStats
{
    public const int HelmetDefense = 20;
    public const int BreastplateDefense = 22;
    public const int LeggingsDefense = 18;

    public const float HelmetRangedDamage = 0.12f;
    public const float HelmetRangedCrit = 8f;

    public const float BreastplateRangedDamage = 0.10f;
    public const float BreastplateRangedCrit = 5f;
    public const float BreastplateAmmoConservation = 0.20f;

    public const float LeggingsRangedDamage = 0.08f;
    public const float LeggingsMoveSpeed = 0.10f;

    public const float SetBonusRangedDamage = 0.12f;
    public const float SetBonusRangedCrit = 5f;

    public const int HelmetLuminiteBars = 6;
    public const int HelmetVortexFragments = 8;
    public const int BreastplateLuminiteBars = 12;
    public const int BreastplateVortexFragments = 12;
    public const int LeggingsLuminiteBars = 10;
    public const int LeggingsVortexFragments = 10;

    public static int TotalDefense() => HelmetDefense + BreastplateDefense + LeggingsDefense;

    public static float RangedDamageBonus(bool includeSetBonus) =>
        HelmetRangedDamage + BreastplateRangedDamage + LeggingsRangedDamage +
        (includeSetBonus ? SetBonusRangedDamage : 0f);

    public static float RangedCritBonus(bool includeSetBonus) =>
        HelmetRangedCrit + BreastplateRangedCrit +
        (includeSetBonus ? SetBonusRangedCrit : 0f);

    /// <summary>
    /// True when the three equipped item types are exactly the Galebound helmet, breastplate and leggings.
    /// Unresolved mod item types (-1) never match.
    /// </summary>
    public static bool IsFullSet(
        int headItemType,
        int bodyItemType,
        int legsItemType,
        int helmetType,
        int breastplateType,
        int leggingsType) =>
        helmetType > 0 && headItemType == helmetType &&
        breastplateType > 0 && bodyItemType == breastplateType &&
        leggingsType > 0 && legsItemType == leggingsType;
}
