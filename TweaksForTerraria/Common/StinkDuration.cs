using System;

namespace TweaksForTerraria.Common;

/// <summary>Pure duration rules for the Stinky buff, free of Terraria types so tests can run without tModLoader.</summary>
public static class StinkDuration
{
    public const int TicksPerSecond = 60;
    public const int TicksPerMinute = 60 * TicksPerSecond;

    public const int DefaultGreaterMinutes = 10;
    public const int MinGreaterMinutes = 5;
    public const int MaxGreaterMinutes = 60;

    /// <summary>Duration granted by one Greater Stink Potion with default settings: 10 minutes.</summary>
    public const int GreaterPotionTicks = DefaultGreaterMinutes * TicksPerMinute;

    public const int DefaultCapMinutes = 30;
    public const int MinCapMinutes = 10;
    public const int MaxCapMinutes = 120;

    public static int MinutesToTicks(int minutes) =>
        Math.Clamp(minutes, MinCapMinutes, MaxCapMinutes) * TicksPerMinute;

    public static int GreaterPotionTicksFor(int minutes) =>
        Math.Clamp(minutes, MinGreaterMinutes, MaxGreaterMinutes) * TicksPerMinute;

    /// <summary>
    /// Buff time after drinking a Stinky potion while the buff is active: the durations add up
    /// to the cap, and a single drink is never cut short by the cap.
    /// </summary>
    public static int Stack(int currentTicks, int addedTicks, int capTicks)
    {
        currentTicks = Math.Max(currentTicks, 0);
        addedTicks = Math.Max(addedTicks, 0);
        long sum = (long)currentTicks + addedTicks;
        return (int)Math.Min(sum, Math.Max(capTicks, Math.Max(currentTicks, addedTicks)));
    }

    /// <summary>Formats buff time for in-game messages, rounding partial seconds up.</summary>
    public static string FormatDuration(int ticks)
    {
        if (ticks <= 0)
            return "0 seconds";
        long totalSeconds = ((long)ticks + TicksPerSecond - 1) / TicksPerSecond;
        long minutes = totalSeconds / 60;
        long seconds = totalSeconds % 60;
        if (minutes > 0 && seconds > 0)
            return $"{minutes} {Unit(minutes, "minute")} {seconds} {Unit(seconds, "second")}";
        if (minutes > 0)
            return $"{minutes} {Unit(minutes, "minute")}";
        return $"{seconds} {Unit(seconds, "second")}";
    }

    private static string Unit(long value, string unit) => value == 1 ? unit : unit + "s";
}
