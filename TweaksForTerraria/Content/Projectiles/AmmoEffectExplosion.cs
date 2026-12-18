using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TweaksForTerraria.Content.Projectiles;

/// <summary>
/// Invisible one-tick hitbox used to apply the area damage of Explosive Bullets and Hellfire Arrows to a
/// converted projectile.
/// </summary>
public sealed class AmmoEffectExplosion : ModProjectile
{
    public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.ExplosiveBullet;

    public override void SetDefaults()
    {
        Projectile.width = 80;
        Projectile.height = 80;
        Projectile.friendly = true;
        Projectile.hostile = false;
        Projectile.tileCollide = false;
        Projectile.ignoreWater = true;
        Projectile.penetrate = -1;
        Projectile.timeLeft = 2;
        Projectile.alpha = 255;
        Projectile.hide = true;
        Projectile.noEnchantments = true;
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
    }

    public override bool PreDraw(ref Microsoft.Xna.Framework.Color lightColor) => false;

    public override void AI()
    {
        int size = (int)Projectile.ai[0];
        if (size <= 0)
        {
            size = 80;
        }
        var center = Projectile.Center;
        Projectile.width = size;
        Projectile.height = size;
        Projectile.position = center - new Microsoft.Xna.Framework.Vector2(size * 0.5f);
        Projectile.Damage();
        Projectile.Kill();
    }
}
