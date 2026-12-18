using System;
using System.Collections.Generic;

namespace TweaksForTerraria.Common;

/// <summary>What an accessory grants while equipped. Every granting accessory gives the luck.</summary>
public readonly record struct HorseshoeEffect(bool Luck, bool FallImmunity)
{
    public static HorseshoeEffect None => default;
}

/// <summary>
/// Item types that carry the Lucky Horseshoe's effects, from the player's config list, the all-accessories
/// option and other mods' <c>Mod.Call</c> registrations. Holds no Terraria types so the tests run without tModLoader.
/// </summary>
public sealed class HorseshoeRegistry
{
    // Item type to whether it also negates fall damage.
    private readonly Dictionary<int, bool> configured = new();
    private readonly Dictionary<int, bool> registered = new();
    private readonly HashSet<int> excluded = new();
    private bool allAccessories;
    private bool blanketFallImmunity;

    /// <summary>Whether the config's feature switch is on. When off, every lookup grants nothing.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Replaces the config list. Unloaded or empty entries (type 0 or below) are skipped. When
    /// <paramref name="allAccessories"/> is true, every accessory not in <paramref name="excludedItemTypes"/>
    /// grants the effect too.
    /// </summary>
    public void SetConfigured(
        IEnumerable<int> itemTypes,
        bool fallImmunity,
        bool allAccessories = false,
        IEnumerable<int> excludedItemTypes = null)
    {
        configured.Clear();
        excluded.Clear();
        this.allAccessories = allAccessories;
        blanketFallImmunity = fallImmunity;
        if (itemTypes is not null)
        {
            foreach (int type in itemTypes)
            {
                if (type > 0)
                    configured[type] = fallImmunity;
            }
        }
        if (excludedItemTypes is not null)
        {
            foreach (int type in excludedItemTypes)
            {
                if (type > 0)
                    excluded.Add(type);
            }
        }
    }

    public void Register(int itemType, bool fallImmunity)
    {
        if (itemType <= 0)
            throw new ArgumentOutOfRangeException(nameof(itemType), itemType, "Item type must be a loaded item type above 0.");
        registered[itemType] = fallImmunity;
    }

    public bool Unregister(int itemType) => registered.Remove(itemType);

    /// <summary>
    /// The combined effect: luck if either source lists the item or the all-accessories option covers it;
    /// fall immunity if either source grants it. Explicit entries win over the all-accessories exclusion list.
    /// </summary>
    public HorseshoeEffect EffectFor(int itemType, bool isAccessory = true)
    {
        if (!Enabled || itemType <= 0)
            return HorseshoeEffect.None;
        bool inConfig = configured.TryGetValue(itemType, out bool configFall);
        bool inRegistry = registered.TryGetValue(itemType, out bool registryFall);
        bool blanket = allAccessories && isAccessory && !excluded.Contains(itemType);
        if (!inConfig && !inRegistry && !blanket)
            return HorseshoeEffect.None;
        bool fallImmunity = (inConfig && configFall) || (inRegistry && registryFall) || (blanket && blanketFallImmunity);
        return new HorseshoeEffect(true, fallImmunity);
    }

    public void Clear()
    {
        configured.Clear();
        registered.Clear();
        excluded.Clear();
        allAccessories = false;
        blanketFallImmunity = false;
        Enabled = true;
    }
}
