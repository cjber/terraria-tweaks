using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TweaksForTerraria.Common;

namespace TweaksForTerraria.Content.Items;

public class GreaterStinkPotion : ModItem
{
    public override void SetStaticDefaults()
    {
        Item.ResearchUnlockCount = 20;
    }

    public override void SetDefaults()
    {
        Item.width = 20;
        Item.height = 30;
        Item.useStyle = ItemUseStyleID.DrinkLiquid;
        Item.useAnimation = 17;
        Item.useTime = 17;
        Item.useTurn = true;
        Item.UseSound = SoundID.Item3;
        Item.maxStack = Item.CommonMaxStack;
        Item.consumable = true;
        Item.rare = ItemRarityID.Green;
        Item.value = Item.sellPrice(silver: 4);
        Item.buffType = BuffID.Stinky;
        Item.buffTime = CurrentBuffTime();
    }

    public override bool CanUseItem(Player player) => TweaksConfig.Instance.EnableGreaterStinkPotion;

    public override bool? UseItem(Player player)
    {
        Item.buffTime = CurrentBuffTime();
        return null;
    }

    public override void ModifyTooltips(List<TooltipLine> tooltips)
    {
        TweaksConfig config = TweaksConfig.Instance;
        if (!config.EnableGreaterStinkPotion)
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "GreaterStinkPotionDisabled",
                Language.GetTextValue("Mods.TweaksForTerraria.Items.GreaterStinkPotion.TooltipDisabled")));
            return;
        }

        if (config.StackDuration)
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "GreaterStinkPotionStack",
                Language.GetTextValue("Mods.TweaksForTerraria.Items.GreaterStinkPotion.TooltipStack", config.MaxStackMinutes)));
        }
        else
        {
            tooltips.Add(new TooltipLine(
                Mod,
                "GreaterStinkPotionNoStack",
                Language.GetTextValue("Mods.TweaksForTerraria.Items.GreaterStinkPotion.TooltipNoStack")));
        }
    }

    public override void AddRecipes()
    {
        CreateRecipe()
            .AddIngredient(ItemID.StinkPotion)
            .AddIngredient(ItemID.Deathweed)
            .AddIngredient(ItemID.FallenStar)
            .AddTile(TileID.Bottles)
            .AddCondition(TweaksConditions.GreaterStinkPotion, TweaksConditions.GreaterStinkEnabled)
            .Register();

        CreateRecipe(3)
            .AddIngredient(ItemID.StinkPotion, 3)
            .AddIngredient(ItemID.Deathweed, 2)
            .AddIngredient(ItemID.FallenStar, 2)
            .AddTile(TileID.AlchemyTable)
            .AddCondition(TweaksConditions.GreaterStinkPotion, TweaksConditions.GreaterStinkEnabled)
            .Register();
    }

    private static int CurrentBuffTime() =>
        StinkDuration.GreaterPotionTicksFor(TweaksConfig.Instance.GreaterPotionMinutes);
}
