using System.Collections.Generic;

namespace TweaksForTerraria.Common;

/// <summary>Terraria-free rules for the Master Ninja Gear dash i-frames, so tests can run without tModLoader.</summary>
public static class DashIFrames
{
    public const int MinTicks = 5;
    public const int MaxTicks = 60;
    public const int DefaultTicks = 20;

    /// <summary>The vanilla Player.dash and Player.dashType value used by the Tabi and Master Ninja Gear.</summary>
    public const int NinjaDashType = 1;

    /// <summary>ItemID.MasterNinjaGear.</summary>
    public const int MasterNinjaGearItemId = 984;

    /// <summary>ItemID.Tabi.</summary>
    public const int TabiItemId = 977;

    /// <summary>Functional accessory slots in Player.armor.</summary>
    public const int FirstAccessorySlot = 3;
    public const int LastAccessorySlot = 9;

    public static bool IsMasterNinjaGear(int itemType) => itemType == MasterNinjaGearItemId;

    public static bool IsTriggerAccessory(int itemType, bool includeTabi)
    {
        return itemType == MasterNinjaGearItemId || (includeTabi && itemType == TabiItemId);
    }

    public static bool WearsTriggerAccessory(IReadOnlyList<int> accessoryTypes, bool includeTabi)
    {
        if (accessoryTypes == null)
            return false;
        for (int i = 0; i < accessoryTypes.Count; i++)
        {
            if (IsTriggerAccessory(accessoryTypes[i], includeTabi))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Whether this tick is part of a vanilla dash that should grant i-frames. Player.dashDelay is negative
    /// while a dash is in progress; Player.dash and Player.dashType are the equipped dash ids.
    /// </summary>
    public static bool IsDashActive(bool wearingTrigger, bool mounted, int dashDelay, int dash, int dashType, bool includeOtherDashes)
    {
        if (!wearingTrigger || mounted || dashDelay >= 0)
            return false;
        if (includeOtherDashes)
            return true;
        return dash == NinjaDashType && dashType == NinjaDashType;
    }

    public static int ClampTicks(int ticks)
    {
        if (ticks < MinTicks)
            return MinTicks;
        if (ticks > MaxTicks)
            return MaxTicks;
        return ticks;
    }

    /// <summary>
    /// Remaining immune time to grant on this tick of the dash, or 0 once the i-frame window is over.
    /// The window starts on dash tick 0 and lasts ClampTicks(durationTicks) ticks.
    /// </summary>
    public static int GrantOnDashTick(int dashTick, int durationTicks)
    {
        if (dashTick < 0)
            return 0;
        int duration = ClampTicks(durationTicks);
        return dashTick < duration ? duration - dashTick : 0;
    }

    /// <summary>Never shortens immunity the player already has.</summary>
    public static int CombineImmuneTime(int currentImmuneTime, int grant)
    {
        return grant > currentImmuneTime ? grant : currentImmuneTime;
    }

    /// <summary>
    /// Advances the dash i-frame window by one tick and returns the immunity time to grant.
    /// Turning the effect off mid-dash skips the grant without restarting the window.
    /// </summary>
    public static int NextGrant(bool dashing, bool enabled, ref int dashTick, int durationTicks)
    {
        if (!dashing)
        {
            dashTick = 0;
            return 0;
        }
        int grant = enabled ? GrantOnDashTick(dashTick, durationTicks) : 0;
        dashTick++;
        return grant;
    }
}
