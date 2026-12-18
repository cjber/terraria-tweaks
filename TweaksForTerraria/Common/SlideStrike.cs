using System;

namespace TweaksForTerraria.Common;

/// <summary>
/// Terraria-free Slide Strike rules: a player on Soapy Boots who runs into an enemy at speed hits it for damage
/// and knockback that grow with speed. A Lathered enemy takes more damage and flies further.
/// </summary>
public static class SlideStrike
{
    public const float MinMph = 25f;
    public const int BaseDamage = 10;
    public const float DamagePerMph = 1.2f;
    public const float BaseKnockback = 4f;
    public const float KnockbackPerMph = 0.12f;
    public const float LatheredDamageFactor = 1.25f;
    public const float LatheredKnockbackFactor = 2f;
    public const int CooldownTicks = 20;
    public const float MinMultiplier = 0.5f;
    public const float MaxMultiplier = 2.0f;
    public const float DefaultMultiplier = 1.0f;

    public static float Mph(float velocityX) => Math.Abs(velocityX) * SoapyMovement.PixelsPerTickPerMph;

    public static bool Triggers(float velocityX) => Mph(velocityX) >= MinMph;

    public static int Damage(float velocityX, bool lathered, float multiplier, float momentumFactor = 1f)
    {
        float mph = Mph(velocityX);
        if (mph < MinMph)
            return 0;
        float damage = BaseDamage + (mph - MinMph) * DamagePerMph;
        if (lathered)
            damage *= LatheredDamageFactor;
        return Math.Max(1, (int)MathF.Round(damage * ClampMultiplier(multiplier) * momentumFactor));
    }

    public static float Knockback(float velocityX, bool lathered)
    {
        float knockback = BaseKnockback + Mph(velocityX) * KnockbackPerMph;
        return lathered ? knockback * LatheredKnockbackFactor : knockback;
    }

    public static float ClampMultiplier(float multiplier)
    {
        if (float.IsNaN(multiplier) || float.IsInfinity(multiplier))
            return DefaultMultiplier;
        return Math.Clamp(multiplier, MinMultiplier, MaxMultiplier);
    }
}
