using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;
using TweaksForTerraria.Content.Tiles;

namespace TweaksForTerraria.Content.Items;

public sealed class SlickSoapBlockItem : ModItem
{
    public override string Name => "SlickSoapBlock";

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 100;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SlickSoapBlock>());
        Item.width = 16;
        Item.height = 16;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(copper: 20);
    }

    public override bool CanUseItem(Player player) => TweaksConfig.Instance.EnableSlickSoap;

    public override void AddRecipes()
    {
        CreateRecipe(10)
            .AddIngredient<SoapBar>(5)
            .AddIngredient(ItemID.StoneBlock, 10)
            .AddTile(TileID.WorkBenches)
            .AddCondition(TweaksConditions.SlickSoap, TweaksConditions.SlickSoapEnabled)
            .Register();
    }
}
