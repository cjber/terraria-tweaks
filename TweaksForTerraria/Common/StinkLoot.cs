namespace TweaksForTerraria.Common;

/// <summary>Pure loot rules for stocking generated Gold Chests, free of Terraria types.</summary>
public static class StinkLoot
{
    /// <summary>Style index of the vanilla Gold Chest in TileID.Containers.</summary>
    public const int GoldChestStyle = 1;
    public const int ChanceDenominator = 6;
    public const int PotionStack = 1;

    public static bool ShouldStock(int chestStyle, int roll) =>
        chestStyle == GoldChestStyle && roll == 0;
}
