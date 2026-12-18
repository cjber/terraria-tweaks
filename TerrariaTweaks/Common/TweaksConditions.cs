using Terraria.Localization;

namespace TerrariaTweaks.Common;

/// <summary>Recipe conditions and localisation keys shared by the bundle's craftable content.</summary>
public static class TweaksConditions
{
    public static readonly LocalizedText GreaterStinkPotion =
        Language.GetOrRegister("Mods.TerrariaTweaks.Conditions.GreaterStinkPotion", () => "Greater Stink Potion is turned on in the mod settings");

    public static readonly LocalizedText GaleboundArmor =
        Language.GetOrRegister("Mods.TerrariaTweaks.Conditions.GaleboundArmor", () => "Galebound armor is turned on in the mod settings");

    public static readonly LocalizedText SoapyBoots =
        Language.GetOrRegister("Mods.TerrariaTweaks.Conditions.SoapyBoots", () => "Soapy Boots are turned on in the mod settings");

    public static readonly LocalizedText SlideStrike =
        Language.GetOrRegister("Mods.TerrariaTweaks.Conditions.SlideStrike", () => "Slide Strike is turned on in the mod settings");

    public static bool GreaterStinkEnabled() => TweaksConfig.Instance.EnableGreaterStinkPotion;

    public static bool GaleboundEnabled() => TweaksConfig.Instance.EnableGaleboundArmor;

    public static bool SoapyBootsEnabled() => TweaksConfig.Instance.EnableSoapyBoots;

    public static bool SlideStrikeEnabled() => TweaksConfig.Instance.EnableSlideStrike;
}
