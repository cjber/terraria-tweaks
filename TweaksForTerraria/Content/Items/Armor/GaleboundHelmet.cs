using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Items.Armor;

[AutoloadEquip(EquipType.Head)]
public class GaleboundHelmet : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 1;
    }

    public override void SetDefaults()
    {
        Item.width = 24;
        Item.height = 22;
        Item.value = Item.sellPrice(gold: 7);
        Item.rare = ItemRarityID.Purple;
        Item.defense = RangerArmorStats.HelmetDefense;
    }

    public override void UpdateEquip(Player player)
    {
        if (!TweaksConfig.Instance.EnableGaleboundArmor)
            return;
        player.GetDamage(DamageClass.Ranged) += RangerArmorStats.HelmetRangedDamage;
        player.GetCritChance(DamageClass.Ranged) += RangerArmorStats.HelmetRangedCrit;
    }

    public override bool IsArmorSet(Item head, Item body, Item legs)
    {
        return RangerArmorStats.IsFullSet(
            head.type,
            body.type,
            legs.type,
            ModContent.ItemType<GaleboundHelmet>(),
            ModContent.ItemType<GaleboundBreastplate>(),
            ModContent.ItemType<GaleboundLeggings>());
    }

    public override void UpdateArmorSet(Player player)
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGaleboundArmor || !config.EnableSetBonus)
        {
            player.setBonus = Language.GetTextValue("Mods.TweaksForTerraria.SetBonus.Disabled");
            return;
        }
        player.setBonus = Language.GetTextValue("Mods.TweaksForTerraria.SetBonus.Galebound");
        player.GetDamage(DamageClass.Ranged) += RangerArmorStats.SetBonusRangedDamage;
        player.GetCritChance(DamageClass.Ranged) += RangerArmorStats.SetBonusRangedCrit;
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.LunarBar, RangerArmorStats.HelmetLuminiteBars)
            .AddIngredient(ItemID.FragmentVortex, RangerArmorStats.HelmetVortexFragments)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
        CreateRecipe()
            .AddIngredient(ItemID.VortexHelmet)
            .AddTile(TileID.LunarCraftingStation)
            .AddCondition(TweaksConditions.GaleboundArmor, TweaksConditions.GaleboundEnabled)
            .Register();
    }
}
