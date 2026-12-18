using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;
using TweaksForTerraria.Content.Projectiles;

namespace TweaksForTerraria.Content.Items;

/// <summary>A Hardmode launcher that fires Soap Bars. A Soap Bar adds 9 damage, so a shot hits for 30.</summary>
public sealed class SoapBarLauncher : ModItem
{
    public override void SetDefaults()
    {
        Item.width = 40;
        Item.height = 20;
        Item.damage = 21;
        Item.DamageType = DamageClass.Ranged;
        Item.knockBack = 3f;
        Item.useStyle = ItemUseStyleID.Shoot;
        Item.useTime = 28;
        Item.useAnimation = 28;
        Item.noMelee = true;
        Item.autoReuse = true;
        Item.useAmmo = ModContent.ItemType<SoapBar>();
        Item.shoot = ModContent.ProjectileType<SoapBarShot>();
        Item.shootSpeed = 11f;
        Item.UseSound = SoundID.Item61;
        Item.rare = ItemRarityID.Pink;
        Item.value = Item.sellPrice(gold: 5);
    }

    public override bool CanUseItem(Player player) => TweaksConfig.Instance.EnableSoapLauncher;

    public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
    {
        type = ModContent.ProjectileType<SoapBarShot>();
    }

    public override Vector2? HoldoutOffset() => new Vector2(-6f, 0f);

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.HallowedBar, 12)
            .AddIngredient<SoapBar>(20)
            .AddTile(TileID.MythrilAnvil)
            .AddCondition(TweaksConditions.SoapLauncher, TweaksConditions.SoapLauncherEnabled)
            .Register();
    }
}
