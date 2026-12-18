using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Items.Armor;

[AutoloadEquip(EquipType.Legs)]
public class GaleboundLeggings : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 22;
        Item.value = Item.sellPrice(gold: 8);
        Item.rare = ItemRarityID.Purple;
        Item.defense = RangerArmorStats.LeggingsDefense;
    }

    public override void UpdateEquip(Player player)
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGaleboundArmor)
            return;
        player.GetDamage(DamageClass.Ranged) += RangerArmorStats.LeggingsRangedDamage;
        if (config.EnableMovementSpeedBonus)
            player.moveSpeed += RangerArmorStats.LeggingsMoveSpeed;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.LunarBar, RangerArmorStats.LeggingsLuminiteBars)
            .AddIngredient(ItemID.FragmentVortex, RangerArmorStats.LeggingsVortexFragments)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
        CreateRecipe()
            .AddIngredient(ItemID.VortexLeggings)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
    }
}
