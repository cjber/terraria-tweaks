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
    private MomentumTracker momentum;

    /// <summary>The buff shows no timer: each strike refreshes it, and it ends with the stacks.</summary>
    private const int MomentumBuffTicks = 60 * 60 * 10;

    public SoapyBootsTier ActiveTier { get; private set; }

    public int MomentumStacks => momentum.Stacks;

    /// <summary>The boots' movement for this tick: the tier and config, plus Momentum and Slick Soap underfoot.</summary>
    private SoapyMovementProfile ProfileFor(int direction)
    {
        SoapyMovementProfile profile = SoapyMovement.Profile(ActiveTier);
        TweaksConfig config = TweaksConfig.Instance;
        profile = SoapyMovement.Configure(profile, config.SoapySpeedMultiplier, config.SoapyBrakingMultiplier);
        // Stacks are counted on the owner's client only; other machines see none.
        if (Player.whoAmI == Main.myPlayer)
            profile = SudsRink.WithMomentum(profile, momentum.Stacks);
        if (SudsTiles.IsStandingOnSlick(Player.position, Player.width, Player.height))
            profile = SudsRink.Slick(profile, direction != 0);
        return profile;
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
        Player.maxRunSpeed = ProfileFor(0).MaxSpeed + 0.01f;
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
        Player.velocity.X = SoapyMovement.Step(Player.velocity.X, direction, ProfileFor(direction));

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
        if (Player.whoAmI == Main.myPlayer)
            TickMomentum();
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
            float momentumFactor = config.EnableMomentum ? SudsRink.DamageFactor(momentum.Stacks) : 1f;
            int damage = SlideStrike.Damage(Player.velocity.X, lathered, config.SlideStrikeDamageMultiplier, momentumFactor);
            float knockback = SlideStrike.Knockback(Player.velocity.X, lathered);
            int hitDirection = Player.velocity.X > 0f ? 1 : -1;
            Player.ApplyDamageToNPC(npc, damage, knockback, hitDirection, false);
            npc.immune[Player.whoAmI] = SlideStrike.CooldownTicks;
            if (config.EnableMomentum)
                AddMomentum(npc.whoAmI);
            if (Main.netMode != NetmodeID.Server)
                SoundEngine.PlaySound(SoundID.Item1 with { Pitch = -0.3f, Volume = 0.6f }, npc.Center);
        }
    }

    private void AddMomentum(int enemyId)
    {
        momentum.Strike(enemyId);
        int buff = ModContent.BuffType<Content.Buffs.Momentum>();
        Player.AddBuff(buff, MomentumBuffTicks);
    }

    private void TickMomentum()
    {
        if (!TweaksConfig.Instance.EnableMomentum || Player.dead)
        {
            momentum.Reset();
            return;
        }
        // Cancelling the buff, or any effect that clears it, drops the stacks with it.
        if (momentum.Stacks > 0 && !Player.HasBuff(ModContent.BuffType<Content.Buffs.Momentum>()))
        {
            momentum.Reset();
            return;
        }
        momentum.Tick();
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
