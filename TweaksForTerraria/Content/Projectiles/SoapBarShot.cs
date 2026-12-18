using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Projectiles;

/// <summary>
/// A Soap Bar fired from the launcher. It spins in flight, lathers what it hits and bounces once off Slick Soap;
/// any other tile, or a second bounce, ends it.
/// </summary>
public sealed class SoapBarShot : ModProjectile
{
    private const int GravityDelayTicks = 18;
    private const float Gravity = 0.2f;
    private const float BounceKeep = 0.8f;

    private bool Bounced
    {
        get => Projectile.ai[1] == 1f;
        set => Projectile.ai[1] = value ? 1f : 0f;
    }

    public override void SetDefaults()
    {
        Projectile.width = 14;
        Projectile.height = 14;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Ranged;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 240;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
    }

    public override void AI()
    {
        Projectile.rotation += 0.4f * (Projectile.velocity.X >= 0f ? 1f : -1f);
        Projectile.ai[0]++;
        if (Projectile.ai[0] > GravityDelayTicks)
            Projectile.velocity.Y = System.Math.Min(Projectile.velocity.Y + Gravity, 16f);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => SoapBarProjectile.Lather(target);

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        if (Bounced || !LandedOnSlick())
            return true;
        Bounced = true;
        Projectile.timeLeft = System.Math.Max(Projectile.timeLeft, 90);
        if (Projectile.velocity.X != oldVelocity.X)
            Projectile.velocity.X = -oldVelocity.X * BounceKeep;
        if (Projectile.velocity.Y != oldVelocity.Y)
            Projectile.velocity.Y = -oldVelocity.Y * BounceKeep;
        SoundEngine.PlaySound(SoundID.Item85 with { Volume = 0.5f, Pitch = 0.3f }, Projectile.Center);
        return false;
    }

    private bool LandedOnSlick()
    {
        // The shot stopped against the tile it moved into: check the tile one step along each blocked axis.
        Point center = Projectile.Center.ToTileCoordinates();
        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if (SudsTiles.IsSlick(center.X + x, center.Y + y))
                    return true;
            }
        }
        return false;
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.SplashWeak with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
        for (int i = 0; i < 10; i++)
        {
            Dust dust = Dust.NewDustDirect(Projectile.Center - new Vector2(8f), 16, 16,
                i % 2 == 0 ? DustID.BubbleBurst_White : DustID.BubbleBurst_Blue, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2.5f, 0f), 0, default, 1.6f);
            dust.noGravity = true;
        }
    }
}
