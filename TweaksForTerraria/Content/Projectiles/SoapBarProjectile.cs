using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Content.Buffs;

namespace TweaksForTerraria.Content.Projectiles;

/// <summary>A thrown Soap Bar. It lathers the enemy it hits and any enemy close to it, then bursts into bubbles.</summary>
public sealed class SoapBarProjectile : ModProjectile
{
    public const int LatherTicks = 60 * 10;
    public const float SplashRadius = 64f;

    public override void SetDefaults()
    {
        Projectile.width = 14;
        Projectile.height = 14;
        Projectile.friendly = true;
        Projectile.DamageType = DamageClass.Throwing;
        Projectile.penetrate = 1;
        Projectile.timeLeft = 180;
        Projectile.aiStyle = ProjAIStyleID.ThrownProjectile;
        // Slide Strike sets npc.immune for its own cooldown; a thrown bar must still land right after one.
        Projectile.usesLocalNPCImmunity = true;
        Projectile.localNPCHitCooldown = -1;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) => Lather(target);

    /// <summary>Lathers an enemy and every enemy within the splash radius of it.</summary>
    public static void Lather(NPC target)
    {
        foreach (NPC npc in Main.npc)
        {
            if (npc.active && !npc.friendly && Vector2.Distance(npc.Center, target.Center) <= SplashRadius + npc.width / 2f)
                npc.AddBuff(ModContent.BuffType<Lathered>(), LatherTicks);
        }
    }

    public override void OnKill(int timeLeft)
    {
        SoundEngine.PlaySound(SoundID.SplashWeak with { Volume = 0.5f, Pitch = 0.4f }, Projectile.Center);
        for (int i = 0; i < 12; i++)
        {
            Dust dust = Dust.NewDustDirect(Projectile.Center - new Vector2(8f), 16, 16,
                i % 2 == 0 ? DustID.BubbleBurst_White : DustID.BubbleBurst_Blue, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2.5f, 0f), 0, default, 1.8f);
            dust.noGravity = true;
        }
    }
}
