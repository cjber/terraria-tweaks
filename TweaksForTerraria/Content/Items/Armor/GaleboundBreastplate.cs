using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Items.Armor;

[AutoloadEquip(EquipType.Body)]
public class GaleboundBreastplate : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
        ArmorIDs.Body.Sets.HidesTopSkin[Item.bodySlot] = true;
    }

    public override void SetDefaults()
    {
        Item.width = 30;
        Item.height = 24;
        Item.value = Item.sellPrice(gold: 9);
        Item.rare = ItemRarityID.Purple;
        Item.defense = RangerArmorStats.BreastplateDefense;
    }

    public override void UpdateEquip(Player player)
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGaleboundArmor)
            return;
        player.GetDamage(DamageClass.Ranged) += RangerArmorStats.BreastplateRangedDamage;
        player.GetCritChance(DamageClass.Ranged) += RangerArmorStats.BreastplateRangedCrit;
        if (config.EnableAmmoConservation)
            player.ammoCost80 = true;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.LunarBar, RangerArmorStats.BreastplateLuminiteBars)
            .AddIngredient(ItemID.FragmentVortex, RangerArmorStats.BreastplateVortexFragments)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
        CreateRecipe()
            .AddIngredient(ItemID.VortexBreastplate)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
    }
}
