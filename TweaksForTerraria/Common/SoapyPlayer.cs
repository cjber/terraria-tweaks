using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TweaksForTerraria.Common;

/// <summary>Applies the equipped Soapy Boots tier to the player's horizontal movement.</summary>
public sealed class SoapyPlayer : ModPlayer
{
    private SoapyFeedback feedback;

    public SoapyBootsTier ActiveTier { get; private set; }

    public SoapyMovementProfile Profile
    {
        get
        {
            SoapyMovementProfile profile = SoapyMovement.Profile(ActiveTier);
            TweaksConfig config = TweaksConfig.Instance;
            return SoapyMovement.Configure(profile, config.SoapySpeedMultiplier, config.SoapyBrakingMultiplier);
        }
    }

    public override void ResetEffects()
    {
        ActiveTier = SoapyBootsTier.None;
    }

    /// <summary>Called by each boots item from UpdateAccessory; the best equipped tier applies.</summary>
    public void Equip(SoapyBootsTier tier)
    {
        if (!TweaksConfig.Instance.EnableSoapyBoots)
            return;
        ActiveTier = SoapyMovement.Better(ActiveTier, tier);
    }

    private bool CanDrive => ActiveTier != SoapyBootsTier.None && SoapyMovement.CanDrive(
        Player.dead,
        Player.mount.Active,
        Player.grappling[0] != -1,
        Player.pulley,
        Player.tongued,
        Player.frozen,
        Player.webbed,
        Player.stoned,
        Player.wet,
        Player.honeyWet,
        Player.shimmerWet,
        Player.lavaWet,
        Player.shimmering,
        Player.CCed,
        Player.sitting.isSitting,
        Player.sleeping.isSleeping);

    public override void PostUpdateRunSpeeds()
    {
        if (!CanDrive)
            return;

        // Turn off vanilla run acceleration and braking; PreUpdateMovement replaces both with
        // the tier's momentum step. The slightly larger cap keeps vanilla turning active.
        Player.runAcceleration = 0f;
        Player.runSlowdown = 0f;
        Player.maxRunSpeed = Profile.MaxSpeed + 0.01f;
        Player.accRunSpeed = Player.maxRunSpeed;
    }

    public override void PreUpdateMovement()
    {
        if (!CanDrive)
        {
            feedback.Reset();
            return;
        }

        int direction = (Player.controlRight ? 1 : 0) - (Player.controlLeft ? 1 : 0);
        Player.velocity.X = SoapyMovement.Step(Player.velocity.X, direction, Profile);

        if (Main.netMode == NetmodeID.Server)
            return;

        bool effectsEnabled = TweaksConfig.Instance.SoapyBubbleEffects;
        SoapyEffect effect = feedback.Advance(
            Player.velocity.X,
            direction,
            effectsEnabled,
            Player.oldVelocity.Y == 0f);
        switch (effect)
        {
            case SoapyEffect.SlideStart:
                SoundEngine.PlaySound(SoundID.SplashWeak with { Volume = 0.45f, Pitch = 0.35f }, Player.Center);
                SpawnBubble();
                break;
            case SoapyEffect.SlideBubble:
            case SoapyEffect.RunBubble:
                SpawnBubble();
                break;
        }
    }

    public override void PostUpdate()
    {
        if (!CanDrive || Player.whoAmI != Main.myPlayer)
            return;
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableSlideStrike || !SlideStrike.Triggers(Player.velocity.X))
            return;

        int latheredType = ModContent.BuffType<Content.Buffs.Lathered>();
        foreach (NPC npc in Main.npc)
        {
            if (!npc.active || npc.friendly || npc.dontTakeDamage || npc.immortal || npc.immune[Player.whoAmI] > 0
                || !Player.Hitbox.Intersects(npc.Hitbox))
                continue;
            bool lathered = npc.HasBuff(latheredType);
            int damage = SlideStrike.Damage(Player.velocity.X, lathered, config.SlideStrikeDamageMultiplier);
            float knockback = SlideStrike.Knockback(Player.velocity.X, lathered);
            int hitDirection = Player.velocity.X > 0f ? 1 : -1;
            Player.ApplyDamageToNPC(npc, damage, knockback, hitDirection, false);
            npc.immune[Player.whoAmI] = SlideStrike.CooldownTicks;
            if (Main.netMode != NetmodeID.Server)
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f, Volume = 0.6f }, npc.Center);
        }
    }

    private void SpawnBubble()
    {
        // A cluster of blue and white soap bubbles of mixed sizes that drift up and back from the heel.
        for (int i = 0; i < 4; i++)
        {
            Vector2 position = new(Player.Center.X - Player.direction * (2f + 6f * i), Player.Bottom.Y - 8f - 6f * i);
            Dust dust = Dust.NewDustDirect(
                position,
                8,
                8,
                i % 2 == 1 ? DustID.BubbleBurst_White : DustID.BubbleBurst_Blue,
                -Player.velocity.X * 0.12f,
                -0.5f - 0.3f * i,
                0,
                default,
                2f + 0.5f * i);
            dust.noGravity = true;
        }
    }
}
