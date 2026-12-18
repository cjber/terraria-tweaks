using TweaksForTerraria.Common;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TweaksForTerraria.Content.Items.Accessories;

public abstract class SoapyBootsBase : ModItem
{
    protected abstract SoapyBootsTier Tier { get; }

    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 24;
        Item.accessory = true;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(silver: 50);
    }

    public override void UpdateAccessory(Player player, bool hideVisual)
    {
        player.GetModPlayer<SoapyPlayer>().Equip(Tier);
    }
}

public sealed class SoapyBoots : SoapyBootsBase
{
    protected override SoapyBootsTier Tier => SoapyBootsTier.Soapy;

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.Gel, 15)
            .AddIngredient(ItemID.Silk, 5)
            .AddIngredient(ItemID.BottledWater)
            .AddTile(TileID.WorkBenches)
            .AddCondition(TweaksConditions.SoapyBoots, TweaksConditions.SoapyBootsEnabled)
            .Register();
    }
}

public sealed class GrippySoapyBoots : SoapyBootsBase
{
    protected override SoapyBootsTier Tier => SoapyBootsTier.Grippy;

    public override void SetStaticDefaults()
    {
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SoapyBoots>();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.rare = ItemRarityID.Green;
        Item.value = Item.sellPrice(silver: 80);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<SoapyBoots>()
            .AddIngredient(ItemID.Cobweb, 10)
            .AddIngredient(ItemID.Silk, 3)
            .AddTile(TileID.TinkerersWorkbench)
            .AddCondition(TweaksConditions.SoapyBoots, TweaksConditions.SoapyBootsEnabled)
            .Register();
    }
}

public sealed class TurboSoapyBoots : SoapyBootsBase
{
    protected override SoapyBootsTier Tier => SoapyBootsTier.Turbo;

    public override void SetStaticDefaults()
    {
        ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<SoapyBoots>();
    }

    public override void SetDefaults()
    {
        base.SetDefaults();
        Item.rare = ItemRarityID.Orange;
        Item.value = Item.sellPrice(gold: 1);
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient<SoapyBoots>()
            .AddIngredient(ItemID.Feather, 5)
            .AddIngredient(ItemID.SwiftnessPotion)
            .AddTile(TileID.TinkerersWorkbench)
            .AddCondition(TweaksConditions.SoapyBoots, TweaksConditions.SoapyBootsEnabled)
            .Register();
    }
}
