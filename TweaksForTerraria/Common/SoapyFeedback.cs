using System;

namespace TweaksForTerraria.Common;

/// <summary>A bubble or splash effect the boots ask the game to show on this tick.</summary>
public enum SoapyEffect
{
    None = 0,
    SlideStart = 1,
    SlideBubble = 2,
    RunBubble = 3
}

/// <summary>
/// Pure bubble-feedback rules, free of Terraria types so tests can run without tModLoader.
/// The client advances this once per tick while the boots can drive movement.
/// </summary>
public struct SoapyFeedback
{
    public const float MinSlideSpeed = 1.0f;
    public const float MinRunSpeed = 4.0f;
    public const int SlideInterval = 4;
    public const int RunInterval = 3;

    private bool sliding;
    private int slideTicks;
    private int runTicks;

    /// <summary>
    /// Returns the effect to show for this tick. Releasing the keys at speed starts a slide with a
    /// splash, then drops bubbles every few ticks; holding a direction above the run threshold drops
    /// a bubble on a faster interval. Effects off, airborne or slow movement clear the state.
    /// </summary>
    public SoapyEffect Advance(float velocityX, int direction, bool enabled, bool grounded)
    {
        if (!enabled || !grounded)
            return Reset();

        float speed = Math.Abs(velocityX);
        if (direction == 0)
        {
            runTicks = 0;
            if (speed < MinSlideSpeed)
                return Reset();
            if (!sliding)
            {
                sliding = true;
                slideTicks = 0;
                return SoapyEffect.SlideStart;
            }
            slideTicks++;
            return slideTicks % SlideInterval == 0 ? SoapyEffect.SlideBubble : SoapyEffect.None;
        }

        sliding = false;
        slideTicks = 0;
        if (speed < MinRunSpeed)
        {
            runTicks = 0;
            return SoapyEffect.None;
        }
        runTicks++;
        return runTicks % RunInterval == 0 ? SoapyEffect.RunBubble : SoapyEffect.None;
    }

    public SoapyEffect Reset()
    {
        sliding = false;
        slideTicks = 0;
        runTicks = 0;
        return SoapyEffect.None;
    }
}
