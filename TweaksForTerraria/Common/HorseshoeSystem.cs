using System.Collections.Generic;
using System.Linq;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace TweaksForTerraria.Common;

/// <summary>Applies the Lucky Horseshoe accessory list and keeps the Mod.Call registry in one place.</summary>
public sealed class HorseshoeSystem : ModSystem
{
    public static HorseshoeRegistry Registry { get; } = new();

    internal static bool ContentReady { get; private set; }

    internal static bool ShowTooltip
    {
        get
        {
            TweaksConfig config = TweaksConfig.Instance;
            return config != null && config.EnableHorseshoeAccessories && config.ShowTooltip;
        }
    }

    public override void PostSetupContent()
    {
        ContentReady = true;
        ApplyConfig();
    }

    public override void OnWorldLoad()
    {
        // A multiplayer client receives the host's server-side config while joining, before the world loads.
        // Apply it again so the list and tooltips match the host's.
        ApplyConfig();
    }

    public override void Unload()
    {
        ContentReady = false;
        Registry.Clear();
    }

    internal static void ApplyConfig()
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (config == null)
        {
            return;
        }

        Registry.Enabled = config.EnableHorseshoeAccessories;
        Registry.SetConfigured(
            Types(config.Accessories),
            config.GrantFallImmunity,
            config.AllAccessories,
            Types(config.ExcludedAccessories));
    }

    private static IEnumerable<int> Types(List<ItemDefinition> definitions) =>
        definitions is null ? Enumerable.Empty<int>() : definitions.Select(definition => definition?.Type ?? 0);
}
