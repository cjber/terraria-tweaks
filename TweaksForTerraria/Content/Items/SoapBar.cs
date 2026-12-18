using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;
using TweaksForTerraria.Content.Projectiles;

namespace TweaksForTerraria.Content.Items;

public sealed class SoapBar : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 16;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.ammo = Item.type;
        Item.damage = 9;
        Item.DamageType = DamageClass.Throwing;
        Item.knockBack = 2f;
        Item.useStyle = ItemUseStyleID.Swing;
        Item.useTime = 20;
        Item.useAnimation = 20;
        Item.noUseGraphic = true;
        Item.noMelee = true;
        Item.shoot = ModContent.ProjectileType<SoapBarProjectile>();
        Item.shootSpeed = 9f;
        Item.UseSound = SoundID.Item1;
        Item.rare = ItemRarityID.Blue;
        Item.value = Item.sellPrice(copper: 20);
    }

    public override bool CanUseItem(Player player) => TweaksConfig.Instance.EnableSlideStrike;

    public override void AddRecipes()
    {
        CreateRecipe(10)
            .AddIngredient(ItemID.Gel, 5)
            .AddIngredient(ItemID.Silk, 1)
            .AddIngredient(ItemID.BottledWater)
            .AddTile(TileID.WorkBenches)
            .AddCondition(TweaksConditions.SlideStrike, TweaksConditions.SlideStrikeEnabled)
            .Register();
    }
}
