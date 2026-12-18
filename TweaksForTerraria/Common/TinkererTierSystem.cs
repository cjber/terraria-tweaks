using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace TweaksForTerraria.Common;

/// <summary>
/// Shows the current reforge tier beside the Goblin Tinkerer reforge UI and announces a new tier
/// in chat the first time the reforge menu opens after it is reached.
/// </summary>
public class TinkererTierSystem : ModSystem
{
    private const string LayerName = "TweaksForTerraria: Tier Readout";
    private const string LocalizationPrefix = "Mods.TweaksForTerraria.";

    private readonly TierAnnouncementTracker announcementTracker = new();

    public override void OnWorldUnload()
    {
        announcementTracker.Reset();
        ReforgePrefixGlobalItem.Reset();
    }

    public override void OnWorldLoad()
    {
        announcementTracker.Reset();
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        int index = layers.FindIndex(layer => layer.Name == "Vanilla: Inventory");
        if (index < 0)
        {
            index = layers.Count - 1;
        }

        layers.Insert(index + 1, new LegacyGameInterfaceLayer(LayerName, DrawTierReadout, InterfaceScaleType.UI));
    }

    public override void PostUpdateEverything()
    {
        if (Main.dedServ || Main.gameMenu)
        {
            return;
        }

        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnablePrefixProgression || !IsReforgingWithGoblinTinkerer())
        {
            return;
        }

        ProgressionState progression = WorldProgression.Current();
        int baseTier = PrefixProgression.BaseTierForWorld(progression);
        int tier = PrefixProgression.ClampTier(baseTier + config.TierShift);
        if (config.AnnounceTierUnlock && announcementTracker.Observe(tier))
        {
            AnnounceTier(tier, baseTier, config.TierShift);
        }
    }

    private static bool IsReforgingWithGoblinTinkerer()
    {
        if (!Main.InReforgeMenu)
        {
            return false;
        }

        Player player = Main.LocalPlayer;
        if (player == null || player.talkNPC < 0 || player.talkNPC >= Main.npc.Length)
        {
            return false;
        }

        NPC npc = Main.npc[player.talkNPC];
        return npc != null && npc.active && npc.type == NPCID.GoblinTinkerer;
    }

    private static string Text(string key)
    {
        return Language.GetTextValue(LocalizationPrefix + key);
    }

    private static string TierName(int tier)
    {
        return Language.GetTextValue(LocalizationPrefix + "Tiers." + PrefixProgression.TierKey(tier));
    }

    private static string NextRequirement(int baseTier, int tierShift)
    {
        string requirementKey = PrefixProgression.NextRequirementKeyForWorld(baseTier, tierShift);
        if (requirementKey.Length == 0)
        {
            return Text("Messages.TierHeldByShift");
        }

        return Language.GetTextValue(
            LocalizationPrefix + "Messages.NextRequirement",
            Text("Requirements." + requirementKey));
    }

    private static void AnnounceTier(int tier, int baseTier, int tierShift)
    {
        int unlocked = PrefixProgression.UnlockedPrefixCount(tier);
        int total = PrefixProgression.TierByPrefix.Count;
        string next = tier >= PrefixProgression.MaxTier
            ? Text("Messages.AllVanillaAvailable")
            : NextRequirement(baseTier, tierShift);
        string message = Language.GetTextValue(
            LocalizationPrefix + "Messages.TierAnnouncement",
            tier + 1,
            PrefixProgression.TierCount,
            TierName(tier),
            unlocked,
            total,
            next);
        Main.NewText(message, (byte)255, (byte)214, (byte)120);
    }

    private bool DrawTierReadout()
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnablePrefixProgression || !config.ShowTierReadout || !IsReforgingWithGoblinTinkerer())
        {
            return true;
        }

        int tier = PrefixProgression.TierForWorld(WorldProgression.Current(), config.TierShift);
        int unlocked = PrefixProgression.UnlockedPrefixCount(tier);
        int total = PrefixProgression.TierByPrefix.Count;
        string title = Language.GetTextValue(
            LocalizationPrefix + "Messages.TierReadoutTitle",
            tier + 1,
            PrefixProgression.TierCount,
            TierName(tier));
        string detail = Language.GetTextValue(
            LocalizationPrefix + "Messages.TierReadoutDetail",
            unlocked,
            total);
        Vector2 position = new(336f, 310f);
        Color titleColor = new(255, 214, 120);
        Color detailColor = new(225, 225, 225);
        var panel = new Rectangle(326, 304, 300, 48);

        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, panel, new Color(12, 24, 30) * 0.82f);
        Main.spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(panel.X, panel.Y, 3, panel.Height), titleColor);
        Utils.DrawBorderString(Main.spriteBatch, title, position, titleColor, 0.85f);
        Utils.DrawBorderString(Main.spriteBatch, detail, position + new Vector2(0f, 22f), detailColor, 0.75f);
        return true;
    }
}
