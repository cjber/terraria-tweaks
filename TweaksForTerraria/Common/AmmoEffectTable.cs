using System;
using System.Collections.Generic;
using System.Numerics;

namespace TweaksForTerraria.Common;

/// <summary>Player-configurable groups of preserved ammo effects.</summary>
[Flags]
public enum AmmoEffectFlags
{
    None = 0,
    Debuffs = 1,
    Piercing = 2,
    Movement = 4,
    ImpactEffects = 8,
    All = Debuffs | Piercing | Movement | ImpactEffects,
}

/// <summary>Debuffs that vanilla arrows and bullets can inflict.</summary>
public enum AmmoDebuff
{
    OnFire,
    Frostburn,
    CursedFlames,
    Ichor,
    Venom,
    Confused,
    Midas,
}

/// <summary>A debuff roll with a chance of the full duration and an optional fallback duration.</summary>
public sealed class DebuffSpec
{
    public AmmoDebuff Debuff { get; }
    public int ChanceNumerator { get; }
    public int ChanceDenominator { get; }
    public int DurationTicks { get; }
    public int FallbackDurationTicks { get; }

    public DebuffSpec(AmmoDebuff debuff, int chanceNumerator, int chanceDenominator, int durationTicks, int fallbackDurationTicks = 0)
    {
        Debuff = debuff;
        ChanceNumerator = chanceNumerator;
        ChanceDenominator = chanceDenominator;
        DurationTicks = durationTicks;
        FallbackDurationTicks = fallbackDurationTicks;
    }
}

/// <summary>The unique effects an ammo item carries beyond its raw damage and knockback.</summary>
public sealed class AmmoEffectProfile
{
    public int AmmoItemId { get; init; }
    public int BaseProjectileId { get; init; }
    public int Pierce { get; init; }
    public int TileBounces { get; init; }
    public bool FirstBounceDamage66 { get; init; }
    public bool Homing { get; init; }
    public bool HomingAfterBounce { get; init; }
    public bool Explosion { get; init; }
    public int ExplosionSize { get; init; }
    public bool ForceSingleHitExplosion { get; init; }
    public bool CrystalShards { get; init; }
    public int CrystalShardCount { get; init; }
    public bool HolyStar { get; init; }
    public bool LunarTrail { get; init; }
    public bool DamageDecayPerHit { get; init; }
    public bool IgnoreWater { get; init; }
    public int ExtraUpdates { get; init; }
    public float Light { get; init; }
    public IReadOnlyList<DebuffSpec> Debuffs { get; init; } = Array.Empty<DebuffSpec>();
}

/// <summary>Tracks how many tile bounces a converted projectile has left and whether the next bounce halves damage.</summary>
public sealed class BounceCounter
{
    private readonly bool halveFirstBounce;
    private int remaining;
    private bool firstBounceUsed;

    public BounceCounter(int bounces, bool halveFirstBounce)
    {
        remaining = Math.Max(0, bounces);
        this.halveFirstBounce = halveFirstBounce;
    }

    public int Remaining => remaining;

    public bool TryBounce(out bool halveDamage)
    {
        halveDamage = false;
        if (remaining <= 0)
        {
            return false;
        }
        remaining--;
        if (halveFirstBounce && !firstBounceUsed)
        {
            firstBounceUsed = true;
            halveDamage = true;
        }
        return true;
    }
}

/// <summary>
/// Pure lookup and rules for vanilla arrow and bullet effects, free of Terraria types so tests can run without tModLoader.
/// Item ids are Terraria ItemID values and projectile ids are ProjectileID values.
/// </summary>
public static class AmmoEffectTable
{
    private static readonly Dictionary<int, AmmoEffectProfile> Profiles = CreateProfiles();

    public static IReadOnlyCollection<AmmoEffectProfile> All => Profiles.Values;

    public static bool TryGet(int ammoItemId, out AmmoEffectProfile profile) =>
        Profiles.TryGetValue(ammoItemId, out profile);

    /// <summary>
    /// True when a weapon converted the ammo into a projectile other than the one the ammo normally fires.
    /// </summary>
    public static bool IsConversion(int ammoItemId, int firedProjectileId, out AmmoEffectProfile profile) =>
        Profiles.TryGetValue(ammoItemId, out profile) && firedProjectileId != profile.BaseProjectileId;

    /// <summary>
    /// Combines the converted projectile's own piercing with the ammo's piercing.
    /// 0 means the ammo has no piercing effect; -1 means infinite piercing.
    /// </summary>
    public static int MergePierce(int projectilePenetrate, int ammoPierce)
    {
        if (ammoPierce == 0)
        {
            return projectilePenetrate;
        }
        if (ammoPierce < 0 || projectilePenetrate < 0)
        {
            return -1;
        }
        return Math.Max(projectilePenetrate, ammoPierce);
    }

    /// <summary>Combines the mod's feature switch and group switches into one flag set.</summary>
    public static AmmoEffectFlags FlagsFor(bool enabled, bool debuffs, bool piercing, bool movement, bool impactEffects)
    {
        if (!enabled)
        {
            return AmmoEffectFlags.None;
        }

        return (debuffs ? AmmoEffectFlags.Debuffs : AmmoEffectFlags.None) |
               (piercing ? AmmoEffectFlags.Piercing : AmmoEffectFlags.None) |
               (movement ? AmmoEffectFlags.Movement : AmmoEffectFlags.None) |
               (impactEffects ? AmmoEffectFlags.ImpactEffects : AmmoEffectFlags.None);
    }

    public static bool RollDebuff(DebuffSpec spec, int roll) => roll < spec.ChanceNumerator;

    public static int DebuffDuration(DebuffSpec spec, int roll) =>
        RollDebuff(spec, roll) ? spec.DurationTicks : spec.FallbackDurationTicks;

    /// <summary>
    /// Returns a copy of the profile with effects outside the enabled groups removed.
    /// </summary>
    public static AmmoEffectProfile Restrict(AmmoEffectProfile profile, AmmoEffectFlags flags)
    {
        if (flags == AmmoEffectFlags.All)
        {
            return profile;
        }

        bool debuffs = (flags & AmmoEffectFlags.Debuffs) != 0;
        bool piercing = (flags & AmmoEffectFlags.Piercing) != 0;
        bool movement = (flags & AmmoEffectFlags.Movement) != 0;
        bool impact = (flags & AmmoEffectFlags.ImpactEffects) != 0;
        return new AmmoEffectProfile
        {
            AmmoItemId = profile.AmmoItemId,
            BaseProjectileId = profile.BaseProjectileId,
            Pierce = piercing ? profile.Pierce : 0,
            TileBounces = movement ? profile.TileBounces : 0,
            FirstBounceDamage66 = movement && profile.FirstBounceDamage66,
            Homing = movement && profile.Homing,
            HomingAfterBounce = movement && profile.HomingAfterBounce,
            Explosion = impact && profile.Explosion,
            ExplosionSize = impact ? profile.ExplosionSize : 0,
            ForceSingleHitExplosion = impact && profile.ForceSingleHitExplosion,
            CrystalShards = impact && profile.CrystalShards,
            CrystalShardCount = impact ? profile.CrystalShardCount : 0,
            HolyStar = impact && profile.HolyStar,
            LunarTrail = impact && profile.LunarTrail,
            DamageDecayPerHit = piercing && profile.DamageDecayPerHit,
            IgnoreWater = movement && profile.IgnoreWater,
            ExtraUpdates = movement ? profile.ExtraUpdates : 0,
            Light = impact ? profile.Light : 0f,
            Debuffs = debuffs ? profile.Debuffs : Array.Empty<DebuffSpec>(),
        };
    }

    /// <summary>
    /// Estimates where a moving target will be when a shot of the given speed reaches it.
    /// Falls back to the target's current position when interception has no positive solution.
    /// </summary>
    public static Vector2 PredictTargetPoint(Vector2 projectilePosition, float projectileSpeed, Vector2 targetPosition, Vector2 targetVelocity)
    {
        if (projectileSpeed <= 0f || targetVelocity == Vector2.Zero)
        {
            return targetPosition;
        }

        Vector2 offset = targetPosition - projectilePosition;
        float a = Vector2.Dot(targetVelocity, targetVelocity) - projectileSpeed * projectileSpeed;
        float b = 2f * Vector2.Dot(offset, targetVelocity);
        float c = Vector2.Dot(offset, offset);
        float bestTime = -1f;
        if (MathF.Abs(a) < 0.0001f)
        {
            if (MathF.Abs(b) >= 0.0001f)
            {
                float time = -c / b;
                if (time > 0f)
                {
                    bestTime = time;
                }
            }
        }
        else
        {
            float discriminant = b * b - 4f * a * c;
            if (discriminant >= 0f)
            {
                float root = MathF.Sqrt(discriminant);
                float first = (-b - root) / (2f * a);
                float second = (-b + root) / (2f * a);
                if (first > 0f && (bestTime < 0f || first < bestTime))
                {
                    bestTime = first;
                }
                if (second > 0f && (bestTime < 0f || second < bestTime))
                {
                    bestTime = second;
                }
            }
        }

        if (bestTime <= 0f)
        {
            return targetPosition;
        }
        return targetPosition + targetVelocity * bestTime;
    }

    /// <summary>Turns an angle toward a target angle by at most maxStep radians, taking the shortest arc.</summary>
    public static float TurnToward(float currentAngle, float targetAngle, float maxStep)
    {
        float delta = targetAngle - currentAngle;
        while (delta > MathF.PI)
        {
            delta -= 2f * MathF.PI;
        }
        while (delta < -MathF.PI)
        {
            delta += 2f * MathF.PI;
        }
        return currentAngle + Math.Clamp(delta, -maxStep, maxStep);
    }

    private static Dictionary<int, AmmoEffectProfile> CreateProfiles()
    {
        AmmoEffectProfile[] profiles =
        {
            // Arrows.
            new()
            {
                AmmoItemId = 41,
                BaseProjectileId = 2,
                Light = 1f,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.OnFire, 1, 3, 180) },
            },
            new()
            {
                AmmoItemId = 47,
                BaseProjectileId = 4,
                Pierce = 5,
                Light = 0.35f,
            },
            new()
            {
                AmmoItemId = 51,
                BaseProjectileId = 5,
                Pierce = -1,
                Light = 0.4f,
                IgnoreWater = true,
                ExtraUpdates = 1,
            },
            new()
            {
                AmmoItemId = 265,
                BaseProjectileId = 41,
                Explosion = true,
                ExplosionSize = 64,
                ForceSingleHitExplosion = true,
                Light = 0.3f,
            },
            new()
            {
                AmmoItemId = 516,
                BaseProjectileId = 91,
                HolyStar = true,
            },
            new()
            {
                AmmoItemId = 545,
                BaseProjectileId = 103,
                Light = 1f,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.CursedFlames, 1, 1, 420) },
            },
            new()
            {
                AmmoItemId = 988,
                BaseProjectileId = 172,
                Light = 1f,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Frostburn, 1, 3, 180) },
            },
            new()
            {
                AmmoItemId = 1235,
                BaseProjectileId = 225,
                TileBounces = 3,
                FirstBounceDamage66 = true,
                HomingAfterBounce = true,
                ExtraUpdates = 1,
            },
            new()
            {
                AmmoItemId = 1334,
                BaseProjectileId = 278,
                Light = 1f,
                ExtraUpdates = 1,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Ichor, 1, 1, 600) },
            },
            new()
            {
                AmmoItemId = 1341,
                BaseProjectileId = 282,
                ExtraUpdates = 1,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Venom, 1, 1, 600) },
            },
            new()
            {
                AmmoItemId = 3003,
                BaseProjectileId = 474,
                Pierce = 2,
            },
            new()
            {
                AmmoItemId = 3568,
                BaseProjectileId = 639,
                Pierce = 4,
                IgnoreWater = true,
                LunarTrail = true,
                ExtraUpdates = 2,
            },

            // Bullets.
            new()
            {
                AmmoItemId = 234,
                BaseProjectileId = 36,
                Pierce = 2,
                TileBounces = 1,
                ExtraUpdates = 1,
            },
            new()
            {
                AmmoItemId = 515,
                BaseProjectileId = 89,
                Light = 0.5f,
                CrystalShards = true,
                CrystalShardCount = 3,
            },
            new()
            {
                AmmoItemId = 546,
                BaseProjectileId = 104,
                Light = 0.5f,
                ExtraUpdates = 2,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.CursedFlames, 1, 1, 420) },
            },
            new()
            {
                AmmoItemId = 1179,
                BaseProjectileId = 207,
                Homing = true,
                ExtraUpdates = 2,
            },
            new()
            {
                AmmoItemId = 1302,
                BaseProjectileId = 242,
                Pierce = 3,
                IgnoreWater = true,
                ExtraUpdates = 7,
            },
            new()
            {
                AmmoItemId = 1335,
                BaseProjectileId = 279,
                Light = 0.5f,
                ExtraUpdates = 2,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Ichor, 1, 1, 600) },
            },
            new()
            {
                AmmoItemId = 1342,
                BaseProjectileId = 283,
                Light = 0.5f,
                ExtraUpdates = 2,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Venom, 1, 1, 600) },
            },
            new()
            {
                AmmoItemId = 1350,
                BaseProjectileId = 285,
                TileBounces = 1,
                FirstBounceDamage66 = true,
                HomingAfterBounce = true,
                ExtraUpdates = 2,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Confused, 1, 3, 180, 60) },
            },
            new()
            {
                AmmoItemId = 1351,
                BaseProjectileId = 286,
                Explosion = true,
                ExplosionSize = 80,
                ExtraUpdates = 2,
            },
            new()
            {
                AmmoItemId = 1352,
                BaseProjectileId = 287,
                Light = 0.5f,
                ExtraUpdates = 2,
                Debuffs = new[] { new DebuffSpec(AmmoDebuff.Midas, 1, 1, 120) },
            },
            new()
            {
                AmmoItemId = 3567,
                BaseProjectileId = 638,
                Pierce = -1,
                IgnoreWater = true,
                DamageDecayPerHit = true,
                ExtraUpdates = 5,
            },
        };

        var lookup = new Dictionary<int, AmmoEffectProfile>();
        foreach (AmmoEffectProfile profile in profiles)
        {
            lookup.Add(profile.AmmoItemId, profile);
        }
        return lookup;
    }
}
