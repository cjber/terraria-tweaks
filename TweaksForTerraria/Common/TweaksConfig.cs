using System.Collections.Generic;
using System.ComponentModel;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace TweaksForTerraria.Common;

/// <summary>Server settings for every tweak in the bundle, grouped into one section per feature.</summary>
public sealed class TweaksConfig : ModConfig
{
    public static TweaksConfig Instance => ModContent.GetInstance<TweaksConfig>();

    public override ConfigScope Mode => ConfigScope.ServerSide;

    [Header("MasterNinjaDash")]
    [DefaultValue(true)]
    public bool EnableDashIFrames { get; set; } = true;

    [Range(DashIFrames.MinTicks, DashIFrames.MaxTicks)]
    [Increment(5)]
    [Slider]
    [DefaultValue(DashIFrames.DefaultTicks)]
    public int IFrameTicks { get; set; } = DashIFrames.DefaultTicks;

    [DefaultValue(false)]
    public bool IncludeTabi { get; set; }

    [DefaultValue(false)]
    public bool IncludeOtherDashes { get; set; }

    [Header("ConvertedAmmo")]
    [DefaultValue(true)]
    public bool EnableAmmoEffects { get; set; } = true;

    [DefaultValue(true)]
    public bool PreserveDebuffs { get; set; } = true;

    [DefaultValue(true)]
    public bool PreservePiercing { get; set; } = true;

    [DefaultValue(true)]
    public bool PreserveMovement { get; set; } = true;

    [DefaultValue(true)]
    public bool PreserveImpactEffects { get; set; } = true;

    [Header("TinkererPrefixes")]
    [DefaultValue(true)]
    public bool EnablePrefixProgression { get; set; } = true;

    [DefaultValue(true)]
    public bool ShowTierReadout { get; set; } = true;

    [DefaultValue(true)]
    public bool AnnounceTierUnlock { get; set; } = true;

    [DefaultValue(true)]
    public bool AllowModdedPrefixes { get; set; } = true;

    [DefaultValue(0)]
    [Range(PrefixProgression.MinTierShift, PrefixProgression.MaxTierShift)]
    public int TierShift { get; set; } = 0;

    [Header("LuckyHorseshoe")]
    [DefaultValue(true)]
    public bool EnableHorseshoeAccessories { get; set; } = true;

    public List<ItemDefinition> Accessories { get; set; } = new();

    [DefaultValue(true)]
    public bool GrantFallImmunity { get; set; } = true;

    [DefaultValue(false)]
    public bool AllAccessories { get; set; }

    public List<ItemDefinition> ExcludedAccessories { get; set; } = new();

    [DefaultValue(true)]
    public bool ShowTooltip { get; set; } = true;

    [Header("GreaterStinkPotion")]
    [DefaultValue(true)]
    public bool EnableGreaterStinkPotion { get; set; } = true;

    [DefaultValue(true)]
    public bool StackDuration { get; set; } = true;

    [Range(StinkDuration.MinCapMinutes, StinkDuration.MaxCapMinutes)]
    [Increment(5)]
    [Slider]
    [DefaultValue(StinkDuration.DefaultCapMinutes)]
    public int MaxStackMinutes { get; set; } = StinkDuration.DefaultCapMinutes;

    [Range(StinkDuration.MinGreaterMinutes, StinkDuration.MaxGreaterMinutes)]
    [Increment(5)]
    [Slider]
    [DefaultValue(StinkDuration.DefaultGreaterMinutes)]
    public int GreaterPotionMinutes { get; set; } = StinkDuration.DefaultGreaterMinutes;

    [DefaultValue(true)]
    public bool NotifyOnStack { get; set; } = true;

    [Header("GaleboundArmor")]
    [DefaultValue(true)]
    public bool EnableGaleboundArmor { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableSetBonus { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableAmmoConservation { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableMovementSpeedBonus { get; set; } = true;

    [Header("SoapyBoots")]
    [DefaultValue(true)]
    public bool EnableSoapyBoots { get; set; } = true;

    [DefaultValue(SoapyMovement.DefaultSpeedMultiplier)]
    [Range(SoapyMovement.MinMultiplier, SoapyMovement.MaxMultiplier)]
    [Increment(0.05f)]
    public float SoapySpeedMultiplier { get; set; } = SoapyMovement.DefaultSpeedMultiplier;

    [DefaultValue(SoapyMovement.DefaultBrakingMultiplier)]
    [Range(SoapyMovement.MinMultiplier, SoapyMovement.MaxMultiplier)]
    [Increment(0.05f)]
    public float SoapyBrakingMultiplier { get; set; } = SoapyMovement.DefaultBrakingMultiplier;

    [DefaultValue(true)]
    public bool SoapyBubbleEffects { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableSlideStrike { get; set; } = true;

    [DefaultValue(SlideStrike.DefaultMultiplier)]
    [Range(SlideStrike.MinMultiplier, SlideStrike.MaxMultiplier)]
    [Increment(0.05f)]
    public float SlideStrikeDamageMultiplier { get; set; } = SlideStrike.DefaultMultiplier;

    [Header("SudsRink")]
    [DefaultValue(true)]
    public bool EnableSlickSoap { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableMomentum { get; set; } = true;

    [DefaultValue(true)]
    public bool EnableSoapLauncher { get; set; } = true;

    public override ModConfig Clone()
    {
        var clone = (TweaksConfig)MemberwiseClone();
        clone.Accessories = Accessories is null ? new List<ItemDefinition>() : new List<ItemDefinition>(Accessories);
        clone.ExcludedAccessories = ExcludedAccessories is null ? new List<ItemDefinition>() : new List<ItemDefinition>(ExcludedAccessories);
        return clone;
    }

    public override void OnChanged()
    {
        // Item types from other mods resolve only after every mod has loaded its content.
        if (HorseshoeSystem.ContentReady)
        {
            HorseshoeSystem.ApplyConfig();
        }
    }
}
