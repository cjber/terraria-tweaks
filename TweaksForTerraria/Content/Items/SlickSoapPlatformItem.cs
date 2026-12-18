using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;
using TweaksForTerraria.Content.Tiles;

namespace TweaksForTerraria.Content.Items;

public sealed class SlickSoapPlatformItem : ModItem
{
    public override string Name => "SlickSoapPlatform";

    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 200;
    }

    public override void SetDefaults()
    {
        Item.DefaultToPlaceableTile(ModContent.TileType<SlickSoapPlatform>());
        Item.width = 16;
        Item.height = 16;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(copper: 10);
    }

    public override bool CanUseItem(Player player) => TweaksConfig.Instance.EnableSlickSoap;

    public override void AddRecipes()
    {
        CreateRecipe(2)
            .AddIngredient<SlickSoapBlockItem>()
            .AddTile(TileID.WorkBenches)
            .AddCondition(TweaksConditions.SlickSoap, TweaksConditions.SlickSoapEnabled)
            .Register();
        Recipe.Create(ModContent.ItemType<SlickSoapBlockItem>())
            .AddIngredient<SlickSoapPlatformItem>(2)
            .AddTile(TileID.WorkBenches)
            .AddCondition(TweaksConditions.SlickSoap, TweaksConditions.SlickSoapEnabled)
            .Register();
    }
}
