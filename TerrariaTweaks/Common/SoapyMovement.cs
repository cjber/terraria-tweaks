using System;

namespace TerrariaTweaks.Common;

/// <summary>The Soapy Boots accessory tiers. Higher values win when several are equipped.</summary>
public enum SoapyBootsTier
{
    None = 0,
    Soapy = 1,
    Grippy = 2,
    Turbo = 3
}

/// <summary>Movement constants for one tier, in Terraria pixels per tick.</summary>
public readonly record struct SoapyMovementProfile(float MaxSpeed, float Acceleration, float Deceleration);

/// <summary>
/// Pure horizontal momentum rules, free of Terraria types so tests can run without tModLoader.
/// The mod applies <see cref="Step"/> once per tick to the player's velocity.X while boots are equipped.
/// </summary>
public static class SoapyMovement
{
    public const float PixelsPerTickPerMph = 5f;
    public const float MinMultiplier = 0.5f;
    public const float MaxMultiplier = 2.0f;
    public const float DefaultSpeedMultiplier = 1.0f;
    public const float DefaultBrakingMultiplier = 1.0f;

    public static SoapyMovementProfile Profile(SoapyBootsTier tier) => tier switch
    {
        SoapyBootsTier.Soapy => new SoapyMovementProfile(8.0f, 0.06f, 0.06f),
        SoapyBootsTier.Grippy => new SoapyMovementProfile(8.0f, 0.08f, 0.14f),
        SoapyBootsTier.Turbo => new SoapyMovementProfile(10.0f, 0.12f, 0.05f),
        _ => default
    };

    public static float TopSpeedMph(SoapyBootsTier tier) => Profile(tier).MaxSpeed * PixelsPerTickPerMph;

    /// <summary>Picks the better of two equipped tiers, so equipping several cannot weaken the boots.</summary>
    public static SoapyBootsTier Better(SoapyBootsTier current, SoapyBootsTier incoming) =>
        incoming > current ? incoming : current;

    /// <summary>Keeps a config multiplier inside the documented range, falling back to 1 for bad values.</summary>
    public static float ClampMultiplier(float multiplier)
    {
        if (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            return 1.0f;
        return Math.Clamp(multiplier, MinMultiplier, MaxMultiplier);
    }

    /// <summary>
    /// Applies the config multipliers to a tier profile. Top speed scales with speedMultiplier
    /// and deceleration scales with brakingMultiplier; acceleration stays at the tier value.
    /// </summary>
    public static SoapyMovementProfile Configure(SoapyMovementProfile profile, float speedMultiplier, float brakingMultiplier)
    {
        if (profile.MaxSpeed <= 0f || profile.Acceleration <= 0f || profile.Deceleration <= 0f)
            return profile;
        return new SoapyMovementProfile(
            profile.MaxSpeed * ClampMultiplier(speedMultiplier),
            profile.Acceleration,
            profile.Deceleration * ClampMultiplier(brakingMultiplier));
    }

    /// <summary>
    /// True when the boots may drive horizontal movement. Mounts, grapples, ropes, sitting, sleeping,
    /// crowd control, movement debuffs and liquids keep their vanilla handling.
    /// </summary>
    public static bool CanDrive(
        bool dead,
        bool mounted,
        bool grappling,
        bool pulley,
        bool tongued,
        bool frozen,
        bool webbed,
        bool stoned,
        bool wet,
        bool honeyWet,
        bool shimmerWet,
        bool lavaWet,
        bool shimmering,
        bool cc,
        bool sitting,
        bool sleeping) =>
        !dead && !mounted && !grappling && !pulley && !tongued && !frozen && !webbed && !stoned
        && !wet && !honeyWet && !shimmerWet && !lavaWet && !shimmering
        && !cc && !sitting && !sleeping;

    /// <summary>
    /// Advances horizontal velocity by one tick. Pressing a direction accelerates toward top speed
    /// at the tier's acceleration; releasing decelerates to a stop at the tier's deceleration.
    /// Pushing against current motion brakes at the deceleration rate before accelerating the other way.
    /// </summary>
    public static float Step(float velocityX, int direction, SoapyMovementProfile profile)
    {
        if (profile.MaxSpeed <= 0f || profile.Acceleration <= 0f || profile.Deceleration <= 0f)
            return velocityX;

        direction = Math.Sign(direction);
        if (direction == 0)
            return MoveToward(velocityX, 0f, profile.Deceleration);

        if (velocityX != 0f && Math.Sign(velocityX) != direction)
            return MoveToward(velocityX, 0f, profile.Deceleration);

        float target = direction * profile.MaxSpeed;
        if (Math.Abs(velocityX) > profile.MaxSpeed)
            return MoveToward(velocityX, target, profile.Deceleration);

        return MoveToward(velocityX, target, profile.Acceleration);
    }

    private static float MoveToward(float current, float target, float maxDelta)
    {
        if (current < target)
            return Math.Min(current + maxDelta, target);
        if (current > target)
            return Math.Max(current - maxDelta, target);
        return target;
    }
}
