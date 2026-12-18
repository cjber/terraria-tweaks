using System;

namespace TweaksForTerraria.Common;

/// <summary>
/// Terraria-free Suds Rink rules: how Slick Soap changes the boots' movement, how Momentum stacks grow and fall,
/// and how a knocked-back enemy slides across slick tiles.
/// </summary>
public static class SudsRink
{
    public const float SlickAccelerationFactor = 2f;
    public const int MaxMomentumStacks = 5;
    public const float DamagePerStack = 0.04f;
    public const float MphPerStack = 2f;
    public const int StackWindowTicks = 180;
    public const int StackFallIntervalTicks = 60;
    public const int EnemySlideTicks = 45;
    public const float EnemySlideDecay = 0.97f;
    public const float EnemySlideMinSpeed = 0.2f;

    /// <summary>
    /// The boots' profile on a slick tile: acceleration doubles, and while a direction is held the player
    /// brakes no harder than they accelerate, so turning or overshooting the cap never grabs the floor.
    /// </summary>
    public static SoapyMovementProfile Slick(SoapyMovementProfile profile, bool directionHeld)
    {
        if (profile.MaxSpeed <= 0f || profile.Acceleration <= 0f || profile.Deceleration <= 0f)
            return profile;
        float acceleration = profile.Acceleration * SlickAccelerationFactor;
        return profile with { Acceleration = acceleration, Deceleration = directionHeld ? acceleration : profile.Deceleration };
    }

    /// <summary>Raises the top speed by <see cref="MphPerStack"/> for each Momentum stack.</summary>
    public static SoapyMovementProfile WithMomentum(SoapyMovementProfile profile, int stacks)
    {
        if (profile.MaxSpeed <= 0f)
            return profile;
        return profile with { MaxSpeed = profile.MaxSpeed + ClampStacks(stacks) * MphPerStack / SoapyMovement.PixelsPerTickPerMph };
    }

    /// <summary>The Slide Strike damage factor for a stack count.</summary>
    public static float DamageFactor(int stacks) => 1f + ClampStacks(stacks) * DamagePerStack;

    public static int ClampStacks(int stacks) => Math.Clamp(stacks, 0, MaxMomentumStacks);

    /// <summary>Carries a knocked-back enemy's horizontal speed along a slick tile; stops it once it is slow.</summary>
    public static float SlideStep(float velocityX)
    {
        float next = velocityX * EnemySlideDecay;
        return Math.Abs(next) < EnemySlideMinSpeed ? 0f : next;
    }
}

/// <summary>
/// Momentum stacks. A Slide Strike on a different enemy than the last adds a stack up to the cap and restarts the
/// window; a strike on the same enemy only restarts the window. Once the window passes with no strike, one stack
/// falls and then one more each interval until none are left.
/// </summary>
public struct MomentumTracker
{
    private int lastEnemy;
    private int idleTicks;

    public int Stacks { get; private set; }

    public void Strike(int enemyId)
    {
        if (Stacks == 0 || enemyId != lastEnemy)
            Stacks = Math.Min(SudsRink.MaxMomentumStacks, Stacks + 1);
        lastEnemy = enemyId;
        idleTicks = 0;
    }

    /// <summary>Advances one tick; true when a stack just fell.</summary>
    public bool Tick()
    {
        if (Stacks == 0)
            return false;
        idleTicks++;
        if (idleTicks < SudsRink.StackWindowTicks)
            return false;
        Stacks--;
        idleTicks = SudsRink.StackWindowTicks - SudsRink.StackFallIntervalTicks;
        return true;
    }

    public void Reset()
    {
        Stacks = 0;
        lastEnemy = 0;
        idleTicks = 0;
    }
}
