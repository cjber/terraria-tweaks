using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TweaksForTerraria.Content.Tiles;

namespace TweaksForTerraria.Common;

/// <summary>Finds Slick Soap under a character's feet.</summary>
public static class SudsTiles
{
    public static bool IsSlick(int x, int y)
    {
        Tile tile = Framing.GetTileSafely(x, y);
        return tile.HasTile && (tile.TileType == ModContent.TileType<SlickSoapBlock>() || tile.TileType == ModContent.TileType<SlickSoapPlatform>());
    }

    /// <summary>True when any tile directly under the hitbox is Slick Soap and the setting is on.</summary>
    public static bool IsStandingOnSlick(Vector2 position, int width, int height)
    {
        if (!TweaksConfig.Instance.EnableSlickSoap)
            return false;
        int y = (int)((position.Y + height + 1f) / 16f);
        int left = (int)(position.X / 16f);
        int right = (int)((position.X + width - 1f) / 16f);
        for (int x = left; x <= right; x++)
        {
            if (IsSlick(x, y))
                return true;
        }
        return false;
    }
}
