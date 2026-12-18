using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Potion = TweaksForTerraria.Content.Items.GreaterStinkPotion;

namespace TweaksForTerraria.Common;

/// <summary>Stocks some generated Gold Chests with a Greater Stink Potion after world generation.</summary>
public sealed class StinkLootSystem : ModSystem
{
    public override void PostWorldGen()
    {
        if (!TweaksConfig.Instance.EnableGreaterStinkPotion)
        {
            return;
        }

        int potionType = ModContent.ItemType<Potion>();
        for (int i = 0; i < Main.chest.Length; i++)
        {
            Chest chest = Main.chest[i];
            if (chest == null)
                continue;
            if (chest.x < 0 || chest.x >= Main.maxTilesX || chest.y < 0 || chest.y >= Main.maxTilesY)
                continue;
            Tile tile = Main.tile[chest.x, chest.y];
            if (!tile.HasTile || tile.TileType != TileID.Containers)
                continue;
            int style = tile.TileFrameX / 36;
            int roll = WorldGen.genRand.Next(StinkLoot.ChanceDenominator);
            if (!StinkLoot.ShouldStock(style, roll))
                continue;
            for (int slot = 0; slot < Chest.maxItems; slot++)
            {
                Item item = chest.item[slot];
                if (item != null && !item.IsAir)
                    continue;
                item = new Item();
                item.SetDefaults(potionType);
                item.stack = StinkLoot.PotionStack;
                chest.item[slot] = item;
                break;
            }
        }
    }
}
