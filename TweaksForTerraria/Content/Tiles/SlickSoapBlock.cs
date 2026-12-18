using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Tiles;

/// <summary>
/// A solid soap block. The sheet holds three interior cells and four edge overlays; the tile draws its own edges
/// from its neighbours, so it never uses vanilla block framing.
/// </summary>
public sealed class SlickSoapBlock : ModTile
{
    private const int Cell = 16;

    public override void SetStaticDefaults()
    {
        Main.tileSolid[Type] = true;
        Main.tileMergeDirt[Type] = false;
        Main.tileBlockLight[Type] = true;
        Main.tileFrameImportant[Type] = false;
        TileID.Sets.GeneralPlacementTiles[Type] = true;
        DustType = DustID.BubbleBurst_Blue;
        HitSound = SoundID.Item85;
        MinPick = 0;
        MineResist = 0.5f;
        VanillaFallbackOnModDeletion = TileID.Stone;
        AddMapEntry(new Color(112, 184, 230), CreateMapEntryName());
    }

    public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) => false;

    public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
    {
        Tile tile = Main.tile[i, j];
        if (tile.IsHalfBlock || tile.Slope != SlopeType.Solid)
            return true;

        Texture2D texture = Terraria.GameContent.TextureAssets.Tile[Type].Value;
        Vector2 zero = Main.drawToScreen ? Vector2.Zero : new Vector2(Main.offScreenRange, Main.offScreenRange);
        Vector2 position = new Vector2(i * 16 - (int)Main.screenPosition.X, j * 16 - (int)Main.screenPosition.Y) + zero;
        Color light = Lighting.GetColor(i, j);
        int variant = (i * 7 + j * 13) % 3;
        spriteBatch.Draw(texture, position, Source(variant == 0 ? 0 : 4 + variant), light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        if (!Same(i, j - 1))
            spriteBatch.Draw(texture, position, Source(1), light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        if (!Same(i, j + 1))
            spriteBatch.Draw(texture, position, Source(2), light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        if (!Same(i - 1, j))
            spriteBatch.Draw(texture, position, Source(3), light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        if (!Same(i + 1, j))
            spriteBatch.Draw(texture, position, Source(4), light, 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        return false;
    }

    private bool Same(int i, int j)
    {
        Tile tile = Framing.GetTileSafely(i, j);
        return tile.HasTile && tile.TileType == Type;
    }

    private static Rectangle Source(int cell) => new(0, cell * Cell, Cell, Cell);
}
