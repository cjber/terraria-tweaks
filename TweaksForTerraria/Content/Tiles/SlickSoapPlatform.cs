using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace TweaksForTerraria.Content.Tiles;

/// <summary>A soap platform. The sheet holds a middle cell and a left and right end cap, chosen from the neighbours.</summary>
public sealed class SlickSoapPlatform : ModTile
{
    private const int Cell = 16;

    public override void SetStaticDefaults()
    {
        Main.tileLighted[Type] = true;
        Main.tileFrameImportant[Type] = true;
        Main.tileSolidTop[Type] = true;
        Main.tileSolid[Type] = true;
        Main.tileNoAttach[Type] = true;
        Main.tileTable[Type] = true;
        Main.tileLavaDeath[Type] = true;
        TileID.Sets.Platforms[Type] = true;
        TileID.Sets.DisableSmartCursor[Type] = true;
        TileObjectData.newTile.CoordinateHeights = new[] { 16 };
        TileObjectData.newTile.CoordinateWidth = 16;
        TileObjectData.newTile.CoordinatePadding = 2;
        TileObjectData.newTile.StyleHorizontal = true;
        TileObjectData.newTile.StyleMultiplier = 27;
        TileObjectData.newTile.StyleWrapLimit = 27;
        TileObjectData.newTile.UsesCustomCanPlace = true;
        TileObjectData.newTile.LavaDeath = true;
        TileObjectData.addTile(Type);
        AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
        DustType = DustID.BubbleBurst_Blue;
        HitSound = SoundID.Item85;
        VanillaFallbackOnModDeletion = TileID.Platforms;
        AdjTiles = new int[] { TileID.Platforms };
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
        int cell = !Joined(i - 1, j) ? 1 : !Joined(i + 1, j) ? 2 : 0;
        spriteBatch.Draw(texture, position, new Rectangle(0, cell * Cell, Cell, Cell), Lighting.GetColor(i, j), 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        return false;
    }

    private static bool Joined(int i, int j)
    {
        Tile tile = Framing.GetTileSafely(i, j);
        return tile.HasTile && tile.TileType == ModContent.TileType<SlickSoapPlatform>();
    }
}
