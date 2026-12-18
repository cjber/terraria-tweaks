using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TweaksForTerraria.Common;

/// <summary>Tells players that the vanilla Stink Potion takes part in duration stacking.</summary>
public sealed class StinkTooltips : GlobalItem
{
    public override bool AppliesToEntity(Item entity, bool lateInstantiation) => entity.type == ItemID.StinkPotion;

    public override void ModifyTooltips(Item item, List<TooltipLine> tooltips)
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGreaterStinkPotion || !config.StackDuration)
            return;
        tooltips.Add(new TooltipLine(
            Mod,
            "StinkPotionStack",
            Language.GetTextValue("Mods.TweaksForTerraria.Tooltips.StinkPotionStacks", config.MaxStackMinutes)));
    }
}
