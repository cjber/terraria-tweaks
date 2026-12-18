using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace TweaksForTerraria.Common;

/// <summary>
/// Restricts Goblin Tinkerer reforge rolls to the prefixes available at the current world tier.
/// Natural loot rolls and other prefix paths are left to vanilla.
/// </summary>
public class ReforgePrefixGlobalItem : GlobalItem
{
    private static Item activeReforgeItem;

    public static void Reset()
    {
        activeReforgeItem = null;
    }

    public override void PreReforge(Item item)
    {
        activeReforgeItem = item;
    }

    public override void PostReforge(Item item)
    {
        if (ReferenceEquals(activeReforgeItem, item))
        {
            activeReforgeItem = null;
        }
    }

    public override int ChoosePrefix(Item item, UnifiedRandom rand)
    {
        if (!ReferenceEquals(activeReforgeItem, item))
        {
            return -1;
        }

        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnablePrefixProgression)
        {
            return -1;
        }

        int tier = PrefixProgression.TierForWorld(WorldProgression.Current(), config.TierShift);
        var prefixes = new List<int>();
        var weights = new List<double>();
        var seen = new HashSet<int>();

        foreach (PrefixCategory category in item.GetPrefixCategories())
        {
            foreach (int prefixId in Item.GetVanillaPrefixes(category))
            {
                if (!seen.Add(prefixId) || !PrefixProgression.IsAllowed(prefixId, tier, config.AllowModdedPrefixes))
                {
                    continue;
                }

                if (!item.CanApplyPrefix(prefixId))
                {
                    continue;
                }

                prefixes.Add(prefixId);
                weights.Add(1.0);
            }

            if (!config.AllowModdedPrefixes)
            {
                continue;
            }

            foreach (ModPrefix modPrefix in PrefixLoader.GetPrefixesInCategory(category))
            {
                if (!seen.Add(modPrefix.Type) || !modPrefix.CanRoll(item))
                {
                    continue;
                }

                if (!item.CanApplyPrefix(modPrefix.Type))
                {
                    continue;
                }

                float chance = modPrefix.RollChance(item);
                if (chance <= 0f)
                {
                    continue;
                }

                prefixes.Add(modPrefix.Type);
                weights.Add(chance);
            }
        }

        if (prefixes.Count == 0)
        {
            // Returning -1 would fall back to the unfiltered vanilla roll; 0 refuses the roll instead.
            return 0;
        }

        int picked = PrefixProgression.PickIndex(weights, rand.NextDouble());
        return picked >= 0 ? prefixes[picked] : 0;
    }
}
