using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.Default;

namespace TweaksForTerraria.Common;

/// <summary>Grants i-frames for the configured part of each Master Ninja Gear dash.</summary>
public sealed class NinjaDashPlayer : ModPlayer
{
    private int dashTick;

    public override void PostUpdate()
    {
        TweaksConfig config = TweaksConfig.Instance;
        bool wearingTrigger = false;
        for (int i = DashIFrames.FirstAccessorySlot; i <= DashIFrames.LastAccessorySlot; i++)
        {
            if (DashIFrames.IsTriggerAccessory(Player.armor[i].type, config.IncludeTabi))
            {
                wearingTrigger = true;
                break;
            }
        }
        if (!wearingTrigger)
        {
            AccessorySlotLoader slotLoader = LoaderManager.Get<AccessorySlotLoader>();
            ModAccessorySlotPlayer modSlots = Player.GetModPlayer<ModAccessorySlotPlayer>();
            if (modSlots != null)
            {
                for (int i = 0; i < modSlots.SlotCount; i++)
                {
                    if (DashIFrames.IsTriggerAccessory(slotLoader.Get(i, Player).FunctionalItem.type, config.IncludeTabi))
                    {
                        wearingTrigger = true;
                        break;
                    }
                }
            }
        }

        bool dashing = DashIFrames.IsDashActive(
            wearingTrigger,
            Player.mount.Active,
            Player.dashDelay,
            Player.dash,
            Player.dashType,
            config.IncludeOtherDashes);

        int grant = DashIFrames.NextGrant(dashing, config.EnableDashIFrames, ref dashTick, config.IFrameTicks);
        if (grant > 0)
        {
            Player.immune = true;
            Player.immuneTime = DashIFrames.CombineImmuneTime(Player.immuneTime, grant);
        }
    }
}
