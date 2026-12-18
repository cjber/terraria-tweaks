using Terraria.Localization;

namespace TweaksForTerraria.Common;

/// <summary>Recipe conditions and localisation keys shared by the bundle's craftable content.</summary>
public static class TweaksConditions
{
    public static readonly LocalizedText GreaterStinkPotion =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.GreaterStinkPotion", () => "Greater Stink Potion is turned on in the mod settings");

    public static readonly LocalizedText GaleboundArmor =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.GaleboundArmor", () => "Galebound armor is turned on in the mod settings");

    public static readonly LocalizedText SoapyBoots =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.SoapyBoots", () => "Soapy Boots are turned on in the mod settings");

    public static readonly LocalizedText SlideStrike =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.SlideStrike", () => "Slide Strike is turned on in the mod settings");

    public static readonly LocalizedText SlickSoap =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.SlickSoap", () => "Slick Soap is turned on in the mod settings");

    public static readonly LocalizedText SoapLauncher =
        Language.GetOrRegister("Mods.TweaksForTerraria.Conditions.SoapLauncher", () => "The Soap Bar Launcher is turned on in the mod settings");

    public static bool GreaterStinkEnabled() => TweaksConfig.Instance.EnableGreaterStinkPotion;

    public static bool GaleboundEnabled() => TweaksConfig.Instance.EnableGaleboundArmor;

    public static bool SoapyBootsEnabled() => TweaksConfig.Instance.EnableSoapyBoots;

    public static bool SlideStrikeEnabled() => TweaksConfig.Instance.EnableSlideStrike;

    public static bool SlickSoapEnabled() => TweaksConfig.Instance.EnableSlickSoap;

    public static bool SoapLauncherEnabled() => TweaksConfig.Instance.EnableSoapLauncher;
}
