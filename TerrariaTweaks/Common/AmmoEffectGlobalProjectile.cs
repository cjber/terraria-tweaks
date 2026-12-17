using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaTweaks.Common;

/// <summary>
/// Watches projectiles fired with a converting bow or gun. When the fired projectile differs from the ammo's
/// normal projectile, this copies the ammo's unique effects onto the converted projectile.
/// </summary>
public sealed class AmmoEffectGlobalProjectile : GlobalProjectile
{
    private const float HomingRange = 800f;
    private const float HomingTurnPerUpdate = 0.1f;

    public override bool InstancePerEntity => true;

    public AmmoEffectProfile Profile { get; private set; }

    private BounceCounter bounces;
    private bool holyStarSpawned;
    private bool forceExplodeArmed;
    private bool killEffectsDone;
    private Vector2 spawnCenter;
    private Vector2 spawnVelocity;

    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        if (source is not EntitySource_ItemUse_WithAmmo ammoSource || ammoSource.AmmoItemIdUsed <= 0)
        {
            return;
        }
        if (IsHeldWeaponProxy(projectile.type))
        {
            return;
        }
        if (!AmmoEffectTable.IsConversion(ammoSource.AmmoItemIdUsed, projectile.type, out AmmoEffectProfile profile))
        {
            return;
        }

        TweaksConfig config = TweaksConfig.Instance;
        AmmoEffectFlags flags = AmmoEffectTable.FlagsFor(
            config.EnableAmmoEffects,
            config.PreserveDebuffs,
            config.PreservePiercing,
            config.PreserveMovement,
            config.PreserveImpactEffects);
        if (flags == AmmoEffectFlags.None)
        {
            return;
        }
        profile = AmmoEffectTable.Restrict(profile, flags);
        Profile = profile;
        bounces = new BounceCounter(profile.TileBounces, profile.FirstBounceDamage66);
        spawnCenter = projectile.Center;
        spawnVelocity = projectile.velocity;

        if (profile.Pierce != 0)
        {
            int merged = AmmoEffectTable.MergePierce(projectile.penetrate, profile.Pierce);
            if (merged != projectile.penetrate)
            {
                projectile.penetrate = merged;
                projectile.maxPenetrate = merged;
            }
        }
        if (profile.IgnoreWater)
        {
            projectile.ignoreWater = true;
        }
        if (profile.Light > projectile.light)
        {
            projectile.light = profile.Light;
        }
        if (profile.ExtraUpdates > 0 && projectile.extraUpdates < profile.ExtraUpdates)
        {
            projectile.extraUpdates = profile.ExtraUpdates;
        }
    }

    public override void OnHitNPC(Projectile projectile, NPC target, NPC.HitInfo hit, int damageDone)
    {
        if (Profile == null)
        {
            return;
        }

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }

        foreach (DebuffSpec spec in Profile.Debuffs)
        {
            int roll = Main.rand.Next(spec.ChanceDenominator);
            int duration = AmmoEffectTable.DebuffDuration(spec, roll);
            if (duration > 0)
            {
                target.AddBuff(ToBuffId(spec.Debuff), duration);
            }
        }

        if (Profile.DamageDecayPerHit && projectile.damage > 0)
        {
            projectile.damage = Math.Max(0, (int)(projectile.damage * 0.96f));
            projectile.netUpdate = true;
        }

        if (Profile.HolyStar && !holyStarSpawned)
        {
            holyStarSpawned = true;
            SpawnHallowStar(projectile);
        }

        if (Profile.ForceSingleHitExplosion && !forceExplodeArmed)
        {
            forceExplodeArmed = true;
            if (projectile.timeLeft > 1)
            {
                projectile.timeLeft = 1;
                projectile.netUpdate = true;
            }
        }
    }

    public override bool OnTileCollide(Projectile projectile, Vector2 oldVelocity)
    {
        if (Profile == null)
        {
            return true;
        }
        if (Profile.TileBounces > 0 && bounces != null && bounces.TryBounce(out bool halveDamage))
        {
            if (halveDamage)
            {
                projectile.damage = (int)(projectile.damage * 0.66f);
            }
            if (projectile.velocity.X != oldVelocity.X)
            {
                projectile.velocity.X = -oldVelocity.X;
            }
            if (projectile.velocity.Y != oldVelocity.Y)
            {
                projectile.velocity.Y = -oldVelocity.Y;
            }
            if (Profile.HomingAfterBounce)
            {
                AimAtTarget(projectile);
            }
            return false;
        }
        return true;
    }

    public override void PostAI(Projectile projectile)
    {
        if (Profile == null || !Profile.Homing)
        {
            return;
        }
        NPC target = FindTarget(projectile);
        if (target == null)
        {
            return;
        }
        float speed = projectile.velocity.Length();
        if (speed < 0.01f)
        {
            return;
        }
        Vector2 aimPoint = PredictedTargetPoint(projectile, target, speed);
        float current = projectile.velocity.ToRotation();
        float desired = (aimPoint - projectile.Center).ToRotation();
        float next = AmmoEffectTable.TurnToward(current, desired, HomingTurnPerUpdate);
        projectile.velocity = next.ToRotationVector2() * speed;
    }

    public override void OnKill(Projectile projectile, int timeLeft)
    {
        if (Profile == null || killEffectsDone || Main.netMode == NetmodeID.MultiplayerClient)
        {
            return;
        }
        killEffectsDone = true;

        if (Profile.Explosion)
        {
            SpawnExplosion(projectile);
        }
        if (Profile.CrystalShards)
        {
            SpawnCrystalShards(projectile);
        }
        if (Profile.HolyStar && !holyStarSpawned)
        {
            holyStarSpawned = true;
            SpawnHallowStar(projectile);
        }
        if (Profile.LunarTrail)
        {
            SpawnLunarTrail(projectile);
        }
    }

    private static bool IsHeldWeaponProxy(int projectileType) =>
        projectileType == ProjectileID.VortexBeater || projectileType == ProjectileID.Phantasm ||
        projectileType == ProjectileID.DD2PhoenixBow || projectileType == ProjectileID.Celeb2Weapon;

    private static int ToBuffId(AmmoDebuff debuff) => debuff switch
    {
        AmmoDebuff.OnFire => BuffID.OnFire,
        AmmoDebuff.Frostburn => BuffID.Frostburn,
        AmmoDebuff.CursedFlames => BuffID.CursedInferno,
        AmmoDebuff.Ichor => BuffID.Ichor,
        AmmoDebuff.Venom => BuffID.Venom,
        AmmoDebuff.Confused => BuffID.Confused,
        AmmoDebuff.Midas => BuffID.Midas,
        _ => 0,
    };

    private static NPC FindTarget(Projectile projectile)
    {
        NPC best = null;
        float bestDistance = HomingRange;
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (!npc.active || !npc.CanBeChasedBy(projectile))
            {
                continue;
            }
            float distance = Vector2.Distance(projectile.Center, npc.Center);
            if (distance >= bestDistance)
            {
                continue;
            }
            if (!Collision.CanHit(projectile.position, projectile.width, projectile.height, npc.position, npc.width, npc.height))
            {
                continue;
            }
            best = npc;
            bestDistance = distance;
        }
        return best;
    }

    private static void AimAtTarget(Projectile projectile)
    {
        NPC target = FindTarget(projectile);
        if (target == null)
        {
            return;
        }
        Vector2 aimPoint = PredictedTargetPoint(projectile, target, projectile.velocity.Length());
        Vector2 direction = aimPoint - projectile.Center;
        if (direction == Vector2.Zero)
        {
            return;
        }
        direction.Normalize();
        projectile.velocity = direction * projectile.velocity.Length();
    }

    private static Vector2 PredictedTargetPoint(Projectile projectile, NPC target, float speed)
    {
        var shot = new System.Numerics.Vector2(projectile.Center.X, projectile.Center.Y);
        var targetPosition = new System.Numerics.Vector2(target.Center.X, target.Center.Y);
        var targetVelocity = new System.Numerics.Vector2(target.velocity.X, target.velocity.Y);
        System.Numerics.Vector2 predicted = AmmoEffectTable.PredictTargetPoint(shot, speed, targetPosition, targetVelocity);
        return new Vector2(predicted.X, predicted.Y);
    }

    private void SpawnExplosion(Projectile projectile)
    {
        int explosionType = ModContent.ProjectileType<Content.Projectiles.AmmoEffectExplosion>();
        Projectile.NewProjectile(
            projectile.GetSource_FromThis(),
            projectile.Center.X,
            projectile.Center.Y,
            0f,
            0f,
            explosionType,
            projectile.damage,
            projectile.knockBack,
            projectile.owner,
            Profile.ExplosionSize);
    }

    private void SpawnCrystalShards(Projectile projectile)
    {
        int count = Profile.CrystalShardCount > 0 ? Profile.CrystalShardCount : 3;
        for (int i = 0; i < count; i++)
        {
            float vx = -projectile.velocity.X * Main.rand.Next(40, 70) * 0.01f + Main.rand.Next(-20, 21) * 0.4f;
            float vy = -projectile.velocity.Y * Main.rand.Next(40, 70) * 0.01f + Main.rand.Next(-20, 21) * 0.4f;
            Projectile.NewProjectile(
                projectile.GetSource_FromThis(),
                projectile.position.X + vx,
                projectile.position.Y + vy,
                vx,
                vy,
                ProjectileID.CrystalShard,
                (int)(projectile.damage * 0.5),
                0f,
                projectile.owner);
        }
    }

    private static void SpawnHallowStar(Projectile projectile)
    {
        float sourceX = projectile.position.X + Main.rand.Next(-400, 400);
        float sourceY = projectile.position.Y - Main.rand.Next(600, 900);
        float dx = projectile.position.X + projectile.width * 0.5f - sourceX;
        float dy = projectile.position.Y + projectile.height * 0.5f - sourceY;
        float length = MathF.Sqrt(dx * dx + dy * dy);
        const float speed = 22f;
        if (length > 0f)
        {
            float scale = speed / length;
            dx *= scale;
            dy *= scale;
        }
        int star = Projectile.NewProjectile(
            projectile.GetSource_FromThis(),
            sourceX,
            sourceY,
            dx,
            dy,
            ProjectileID.HallowStar,
            projectile.damage / 3,
            projectile.knockBack,
            projectile.owner);
        if (star >= 0 && star < Main.maxProjectiles)
        {
            Main.projectile[star].ai[1] = projectile.position.Y;
            Main.projectile[star].ai[0] = 1f;
        }
    }

    private void SpawnLunarTrail(Projectile projectile)
    {
        Projectile.NewProjectile(
            projectile.GetSource_FromThis(),
            spawnCenter.X,
            spawnCenter.Y,
            spawnVelocity.X,
            spawnVelocity.Y,
            ProjectileID.MoonlordArrowTrail,
            projectile.damage,
            projectile.knockBack,
            projectile.owner);
    }
}
