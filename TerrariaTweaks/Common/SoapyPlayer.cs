using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TerrariaTweaks.Common;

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

    private void SpawnBubble()
    {
        // A small cluster of blue and white soap bubbles of mixed sizes that drift up and back from the heel.
        for (int i = 0; i < 3; i++)
        {
            Vector2 position = new(Player.Center.X - Player.direction * (4f + 5f * i), Player.Bottom.Y - 6f - 4f * i);
            Dust dust = Dust.NewDustDirect(
                position,
                8,
                8,
                i == 1 ? DustID.BubbleBurst_White : DustID.BubbleBurst_Blue,
                -Player.velocity.X * 0.1f,
                -0.5f - 0.3f * i,
                0,
                default,
                1.4f + 0.4f * i);
            dust.noGravity = true;
        }
    }
}
