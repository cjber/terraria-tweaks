using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TweaksForTerraria.Common;

/// <summary>Adds Stinky durations together when a Stinky potion is drunk while the buff is active.</summary>
public sealed class StinkStacking : GlobalBuff
{
    public override bool ReApply(int type, Player player, int time, int buffIndex)
    {
        if (type != BuffID.Stinky)
            return false;
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGreaterStinkPotion || !config.StackDuration)
            return false;
        int before = player.buffTime[buffIndex];
        int after = StinkDuration.Stack(before, time, StinkDuration.MinutesToTicks(config.MaxStackMinutes));
        player.buffTime[buffIndex] = after;
        if (config.NotifyOnStack && after > before && Main.netMode != NetmodeID.Server && player.whoAmI == Main.myPlayer)
        {
            Main.NewText(
                Language.GetTextValue("Mods.TweaksForTerraria.Messages.Stacked", StinkDuration.FormatDuration(after, Language.GetTextValue)),
                120,
                220,
                120);
        }
        return true;
    }

    public override void ModifyBuffText(int type, ref string buffName, ref string tip, ref int rare)
    {
        if (type != BuffID.Stinky)
            return;
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGreaterStinkPotion)
            return;
        Player player = Main.LocalPlayer;
        if (player == null)
            return;
        int index = player.FindBuffIndex(BuffID.Stinky);
        if (index < 0)
            return;
        string extra = Language.GetTextValue(
            "Mods.TweaksForTerraria.BuffTooltips.Remaining",
            StinkDuration.FormatDuration(player.buffTime[index], Language.GetTextValue));
        if (config.StackDuration)
        {
            extra += "\n" + Language.GetTextValue(
                "Mods.TweaksForTerraria.BuffTooltips.Cap",
                config.MaxStackMinutes);
        }
        tip += "\n" + extra;
    }
}
