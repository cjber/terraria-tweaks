using System.Collections.Generic;

namespace TweaksForTerraria.Common;

/// <summary>
/// World progression flags that decide which reforge tier is reached.
/// Pure data so the rules can be tested without tModLoader loaded.
/// </summary>
public readonly record struct ProgressionState(
    bool PreHardmodeBossDefeated,
    bool HardMode,
    bool MechanicalBossDefeated,
    bool LateBossDefeated);

/// <summary>
/// Pure rules mapping vanilla prefix IDs and world progression to the Goblin Tinkerer reforge pool.
/// Kept free of Terraria types so the tests project compiles and runs without tModLoader.
/// </summary>
public static class PrefixProgression
{
    public const int MaxTier = 3;
    public const int TierCount = 4;
    public const int MinTierShift = -MaxTier;
    public const int MaxTierShift = MaxTier;

    private static readonly string[] TierKeys =
    {
        "EarlyGame",
        "PreHardmode",
        "Hardmode",
        "MechanicalBosses",
    };

    private static readonly Dictionary<int, int> PrefixTiers = BuildPrefixTiers();

    /// <summary>All vanilla prefixes (1 through 84) and the tier that opens each one.</summary>
    public static IReadOnlyDictionary<int, int> TierByPrefix => PrefixTiers;

    /// <summary>Localisation key suffix for a tier name, or empty for an invalid tier.</summary>
    public static string TierKey(int tier)
    {
        return tier >= 0 && tier < TierKeys.Length ? TierKeys[tier] : "";
    }

    /// <summary>Returns the tier for a vanilla prefix ID, or -1 for modded or unknown IDs.</summary>
    public static int TierForPrefix(int prefixId)
    {
        return PrefixTiers.TryGetValue(prefixId, out int tier) ? tier : -1;
    }

    /// <summary>
    /// A prefix can roll when its tier is open. Modded or unknown prefixes are governed separately
    /// so other mods keep their own prefix behavior unless the player opts out.
    /// </summary>
    public static bool IsAllowed(int prefixId, int unlockedTier, bool allowModdedPrefixes = true)
    {
        int tier = TierForPrefix(prefixId);
        if (tier < 0)
        {
            return allowModdedPrefixes;
        }

        return tier <= unlockedTier;
    }

    public static int ClampTier(int tier)
    {
        if (tier < 0)
        {
            return 0;
        }

        if (tier > MaxTier)
        {
            return MaxTier;
        }

        return tier;
    }

    /// <summary>Resolves the world progression tier before any player tier shift.</summary>
    public static int BaseTierForWorld(ProgressionState state)
    {
        if (state.LateBossDefeated || state.MechanicalBossDefeated)
        {
            return 3;
        }

        if (state.HardMode)
        {
            return 2;
        }

        return state.PreHardmodeBossDefeated ? 1 : 0;
    }

    /// <summary>
    /// Resolves the effective tier from world progression plus the configured shift.
    /// </summary>
    public static int TierForWorld(ProgressionState state, int tierShift = 0)
    {
        return ClampTier(BaseTierForWorld(state) + tierShift);
    }

    /// <summary>Requirement key that advances from the given tier to the next, or empty at max tier.</summary>
    public static string NextRequirementKey(int tier)
    {
        return tier switch
        {
            0 => "AnyBoss",
            1 => "WallOfFlesh",
            2 => "MechanicalBoss",
            _ => "",
        };
    }

    /// <summary>
    /// Requirement key for the next world-progression step that raises the effective tier under
    /// the given shift, or empty when no vanilla prefix can become available.
    /// </summary>
    public static string NextRequirementKeyForWorld(int baseTier, int tierShift)
    {
        int clampedBase = ClampTier(baseTier);
        int current = ClampTier(clampedBase + tierShift);
        if (current >= MaxTier)
        {
            return "";
        }

        for (int nextBase = clampedBase + 1; nextBase <= MaxTier; nextBase++)
        {
            if (ClampTier(nextBase + tierShift) > current)
            {
                return NextRequirementKey(nextBase - 1);
            }
        }

        return "";
    }

    /// <summary>Returns how many vanilla prefixes are available at the given tier.</summary>
    public static int UnlockedPrefixCount(int unlockedTier)
    {
        int count = 0;
        foreach (int tier in PrefixTiers.Values)
        {
            if (tier <= unlockedTier)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Filters an ordered prefix list to the ones available at the given tier.</summary>
    public static List<int> AllowedPrefixes(IEnumerable<int> prefixIds, int unlockedTier, bool allowModdedPrefixes = true)
    {
        var allowed = new List<int>();
        foreach (int prefixId in prefixIds)
        {
            if (IsAllowed(prefixId, unlockedTier, allowModdedPrefixes))
            {
                allowed.Add(prefixId);
            }
        }

        return allowed;
    }

    /// <summary>
    /// Picks an index from positive weights using a roll in [0, 1). Returns -1 when no weight is
    /// positive or the roll is outside the range.
    /// </summary>
    public static int PickIndex(IReadOnlyList<double> weights, double roll)
    {
        if (weights.Count == 0 || roll < 0.0 || roll >= 1.0)
        {
            return -1;
        }

        double total = 0.0;
        for (int i = 0; i < weights.Count; i++)
        {
            if (weights[i] > 0.0)
            {
                total += weights[i];
            }
        }

        if (total <= 0.0)
        {
            return -1;
        }

        double target = roll * total;
        double cumulative = 0.0;
        int lastPositive = -1;
        for (int i = 0; i < weights.Count; i++)
        {
            if (weights[i] <= 0.0)
            {
                continue;
            }

            lastPositive = i;
            cumulative += weights[i];
            if (target < cumulative)
            {
                return i;
            }
        }

        return lastPositive;
    }

    private static Dictionary<int, int> BuildPrefixTiers()
    {
        var tiers = new Dictionary<int, int>();

        void Add(int tier, params int[] prefixIds)
        {
            foreach (int prefixId in prefixIds)
            {
                tiers.Add(prefixId, tier);
            }
        }

        // Tier 0: Early Game. Minor modifiers and drawbacks such as Keen, Quick, Light and Jagged,
        // plus the lowest accessory prefixes.
        Add(
            0,
            1, 2, 3, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 19, 22, 23, 24, 27, 29, 30, 31, 32, 33,
            36, 38, 39, 40, 41, 42, 44, 45, 47, 48, 49, 50, 52, 54, 56, 58,
            62, 66, 67, 69, 73, 77);

        // Tier 1: Pre-Hardmode bosses. Solid mid-grade modifiers such as Savage, Sharp, Sighted,
        // Rapid, Powerful and Murderous, plus the +2 accessory prefixes.
        Add(
            1,
            4, 5, 16, 17, 18, 21, 25, 26, 28, 35, 46, 51, 53, 55, 61,
            63, 70, 74, 78);

        // Tier 2: Hardmode. Strong modifiers such as Deadly, Superior, Ruthless and Celestial,
        // plus the +3 accessory prefixes.
        Add(
            2,
            20, 34, 37, 43, 57,
            64, 68, 71, 75, 79);

        // Tier 3: Mechanical Bosses and later. Top modifiers such as Godly, Demonic, Legendary,
        // Unreal and Mythical, plus Warding, Menacing, Quick and Violent accessories.
        Add(
            3,
            59, 60, 81, 82, 83, 84,
            65, 72, 76, 80);

        return tiers;
    }
}
