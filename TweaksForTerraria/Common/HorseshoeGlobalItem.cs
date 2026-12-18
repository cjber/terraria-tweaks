using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TweaksForTerraria.Common;

/// <summary>Applies the Lucky Horseshoe's effects to every listed accessory, the same way the vanilla item does.</summary>
public sealed class HorseshoeGlobalItem : GlobalItem
{
    public override void UpdateAccessory(Item item, Player player, bool hideVisual)
    {
        HorseshoeEffect effect = HorseshoeSystem.Registry.EffectFor(item.type, item.accessory);
        if (effect.Luck)
            player.hasLuck_LuckyHorseshoe = true;
        if (effect.FallImmunity)
            player.noFallDmg = true;
    }

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        if (!item.accessory)
            return;
        HorseshoeEffect effect = HorseshoeSystem.Registry.EffectFor(item.type, item.accessory);
        string key = HorseshoeText.TooltipKey(effect, HorseshoeSystem.ShowTooltip);
        if (key is null)
            return;
        tooltips.Add(new TooltipLine(Mod, "LuckyHorseshoe", Language.GetTextValue(key)));
    }
}
