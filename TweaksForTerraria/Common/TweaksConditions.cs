using Terraria.Localization;

namespace TweaksForTerraria.Common;

/// <summary>Recipe conditions and localisation keys shared by the bundle's craftable content.</summary>
public static class TweaksConditions
{
    public static readonly LocalizedText GreaterStinkPotion =
        Language.GetText("Mods.TweaksForTerraria.Conditions.GreaterStinkPotion");

    public static readonly LocalizedText GaleboundArmor =
        Language.GetText("Mods.TweaksForTerraria.Conditions.GaleboundArmor");

    public static readonly LocalizedText SoapyBoots =
        Language.GetText("Mods.TweaksForTerraria.Conditions.SoapyBoots");

    public static readonly LocalizedText SlideStrike =
        Language.GetText("Mods.TweaksForTerraria.Conditions.SlideStrike");

    public static readonly LocalizedText SlickSoap =
        Language.GetText("Mods.TweaksForTerraria.Conditions.SlickSoap");

    public static readonly LocalizedText SoapLauncher =
        Language.GetText("Mods.TweaksForTerraria.Conditions.SoapLauncher");

    public static bool GreaterStinkEnabled() => TweaksConfig.Instance.EnableGreaterStinkPotion;

    public static bool GaleboundEnabled() => TweaksConfig.Instance.EnableGaleboundArmor;

    public static bool SoapyBootsEnabled() => TweaksConfig.Instance.EnableSoapyBoots;

    public static bool SlideStrikeEnabled() => TweaksConfig.Instance.EnableSlideStrike;

    public static bool SlickSoapEnabled() => TweaksConfig.Instance.EnableSlickSoap;

    public static bool SoapLauncherEnabled() => TweaksConfig.Instance.EnableSoapLauncher;
}
