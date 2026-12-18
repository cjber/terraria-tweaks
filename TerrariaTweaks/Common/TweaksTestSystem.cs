using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.Utilities;
using TerrariaTweaks.Content.Items.Accessories;
using TerrariaTweaks.Content.Items.Armor;
using Potion = TerrariaTweaks.Content.Items.GreaterStinkPotion;

namespace TerrariaTweaks.Common;

/// <summary>
/// Server-side checks run by scripts/smoke.sh when TERRARIA_TWEAKS_TEST=1. They log PASS/FAIL
/// lines that the smoke script reads; the normal game never sets the variable.
/// </summary>
public sealed class TweaksTestSystem : ModSystem
{
    private const string Prefix = "TERRARIA_TWEAKS_TEST";
    private bool ran;

    private static readonly string[] LocalizationKeys =
    {
        "Mods.TerrariaTweaks.DisplayName",
        "Mods.TerrariaTweaks.Description",
        "Mods.TerrariaTweaks.Projectiles.AmmoEffectExplosion.DisplayName",
        "Mods.TerrariaTweaks.Tooltips.Luck",
        "Mods.TerrariaTweaks.Tooltips.LuckAndFallImmunity",
        "Mods.TerrariaTweaks.Tooltips.StinkPotionStacks",
        "Mods.TerrariaTweaks.BuffTooltips.Remaining",
        "Mods.TerrariaTweaks.BuffTooltips.Cap",
        "Mods.TerrariaTweaks.Messages.Stacked",
        "Mods.TerrariaTweaks.Messages.TierAnnouncement",
        "Mods.TerrariaTweaks.Messages.NextRequirement",
        "Mods.TerrariaTweaks.Messages.AllVanillaAvailable",
        "Mods.TerrariaTweaks.Messages.TierHeldByShift",
        "Mods.TerrariaTweaks.Messages.TierReadoutTitle",
        "Mods.TerrariaTweaks.Messages.TierReadoutDetail",
        "Mods.TerrariaTweaks.Tiers.EarlyGame",
        "Mods.TerrariaTweaks.Tiers.PreHardmode",
        "Mods.TerrariaTweaks.Tiers.Hardmode",
        "Mods.TerrariaTweaks.Tiers.MechanicalBosses",
        "Mods.TerrariaTweaks.Requirements.AnyBoss",
        "Mods.TerrariaTweaks.Requirements.WallOfFlesh",
        "Mods.TerrariaTweaks.Requirements.MechanicalBoss",
        "Mods.TerrariaTweaks.Conditions.GreaterStinkPotion",
        "Mods.TerrariaTweaks.Conditions.GaleboundArmor",
        "Mods.TerrariaTweaks.Items.GreaterStinkPotion.DisplayName",
        "Mods.TerrariaTweaks.Items.GreaterStinkPotion.Tooltip",
        "Mods.TerrariaTweaks.Items.GreaterStinkPotion.TooltipStack",
        "Mods.TerrariaTweaks.Items.GreaterStinkPotion.TooltipNoStack",
        "Mods.TerrariaTweaks.Items.GreaterStinkPotion.TooltipDisabled",
        "Mods.TerrariaTweaks.Items.GaleboundHelmet.DisplayName",
        "Mods.TerrariaTweaks.Items.GaleboundHelmet.Tooltip",
        "Mods.TerrariaTweaks.Items.GaleboundBreastplate.DisplayName",
        "Mods.TerrariaTweaks.Items.GaleboundBreastplate.Tooltip",
        "Mods.TerrariaTweaks.Items.GaleboundLeggings.DisplayName",
        "Mods.TerrariaTweaks.Items.GaleboundLeggings.Tooltip",
        "Mods.TerrariaTweaks.SetBonus.Galebound",
        "Mods.TerrariaTweaks.SetBonus.Disabled",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.DisplayName",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.MasterNinjaDash",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.ConvertedAmmo",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.TinkererPrefixes",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.LuckyHorseshoe",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.GreaterStinkPotion",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.GaleboundArmor",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableDashIFrames.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableDashIFrames.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IFrameTicks.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IFrameTicks.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IncludeTabi.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IncludeTabi.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IncludeOtherDashes.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.IncludeOtherDashes.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableAmmoEffects.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableAmmoEffects.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveDebuffs.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveDebuffs.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreservePiercing.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreservePiercing.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveMovement.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveMovement.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveImpactEffects.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.PreserveImpactEffects.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnablePrefixProgression.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnablePrefixProgression.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ShowTierReadout.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ShowTierReadout.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AnnounceTierUnlock.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AnnounceTierUnlock.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AllowModdedPrefixes.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AllowModdedPrefixes.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.TierShift.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.TierShift.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableHorseshoeAccessories.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableHorseshoeAccessories.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Accessories.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Accessories.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.GrantFallImmunity.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.GrantFallImmunity.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AllAccessories.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.AllAccessories.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ExcludedAccessories.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ExcludedAccessories.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ShowTooltip.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.ShowTooltip.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableGreaterStinkPotion.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableGreaterStinkPotion.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.StackDuration.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.StackDuration.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.MaxStackMinutes.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.MaxStackMinutes.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.GreaterPotionMinutes.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.GreaterPotionMinutes.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.NotifyOnStack.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.NotifyOnStack.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableGaleboundArmor.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableGaleboundArmor.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSetBonus.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSetBonus.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableAmmoConservation.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableAmmoConservation.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableMovementSpeedBonus.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableMovementSpeedBonus.Tooltip",
        "Mods.TerrariaTweaks.Items.SoapyBoots.DisplayName",
        "Mods.TerrariaTweaks.Items.SoapyBoots.Tooltip",
        "Mods.TerrariaTweaks.Items.GrippySoapyBoots.DisplayName",
        "Mods.TerrariaTweaks.Items.GrippySoapyBoots.Tooltip",
        "Mods.TerrariaTweaks.Items.TurboSoapyBoots.DisplayName",
        "Mods.TerrariaTweaks.Items.TurboSoapyBoots.Tooltip",
        "Mods.TerrariaTweaks.Items.SoapBar.DisplayName",
        "Mods.TerrariaTweaks.Items.SoapBar.Tooltip",
        "Mods.TerrariaTweaks.Buffs.Lathered.DisplayName",
        "Mods.TerrariaTweaks.Buffs.Lathered.Description",
        "Mods.TerrariaTweaks.Projectiles.SoapBarProjectile.DisplayName",
        "Mods.TerrariaTweaks.Conditions.SlideStrike",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSlideStrike.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSlideStrike.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SlideStrikeDamageMultiplier.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SlideStrikeDamageMultiplier.Tooltip",
        "Mods.TerrariaTweaks.Conditions.SoapyBoots",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.Headers.SoapyBoots",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSoapyBoots.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.EnableSoapyBoots.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapySpeedMultiplier.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapySpeedMultiplier.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapyBrakingMultiplier.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapyBrakingMultiplier.Tooltip",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapyBubbleEffects.Label",
        "Mods.TerrariaTweaks.Configs.TweaksConfig.SoapyBubbleEffects.Tooltip",
    };

    public override void OnWorldLoad()
    {
        if (ran || Environment.GetEnvironmentVariable("TERRARIA_TWEAKS_TEST") != "1")
            return;
        if (Main.netMode == NetmodeID.MultiplayerClient)
            return;
        ran = true;

        int passed = 0;
        int failed = 0;

        void Check(string name, bool ok)
        {
            if (ok)
                passed++;
            else
            {
                failed++;
                Mod.Logger.Info($"{Prefix} FAIL {name}");
            }
        }

        TweaksConfig config = TweaksConfig.Instance;
        Check("mod loaded", Mod != null);
        Check("config is registered", config != null);
        if (config == null)
        {
            Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
            return;
        }

        bool savedEnableDash = config.EnableDashIFrames;
        int savedTicks = config.IFrameTicks;
        bool savedTabi = config.IncludeTabi;
        bool savedOtherDashes = config.IncludeOtherDashes;
        bool savedAmmoEnabled = config.EnableAmmoEffects;
        bool savedDebuffs = config.PreserveDebuffs;
        bool savedPiercing = config.PreservePiercing;
        bool savedMovement = config.PreserveMovement;
        bool savedImpact = config.PreserveImpactEffects;
        bool savedPrefixEnabled = config.EnablePrefixProgression;
        bool savedShowReadout = config.ShowTierReadout;
        bool savedAnnounce = config.AnnounceTierUnlock;
        bool savedAllowModded = config.AllowModdedPrefixes;
        int savedTierShift = config.TierShift;
        bool savedHorseshoeEnabled = config.EnableHorseshoeAccessories;
        List<ItemDefinition> savedAccessories = new(config.Accessories ?? new List<ItemDefinition>());
        bool savedGrantFall = config.GrantFallImmunity;
        bool savedAllAccessories = config.AllAccessories;
        List<ItemDefinition> savedExcluded = new(config.ExcludedAccessories ?? new List<ItemDefinition>());
        bool savedShowTooltip = config.ShowTooltip;
        bool savedStinkEnabled = config.EnableGreaterStinkPotion;
        bool savedStack = config.StackDuration;
        int savedCap = config.MaxStackMinutes;
        int savedMinutes = config.GreaterPotionMinutes;
        bool savedNotify = config.NotifyOnStack;
        bool savedArmorEnabled = config.EnableGaleboundArmor;
        bool savedSetBonus = config.EnableSetBonus;
        bool savedAmmoConservation = config.EnableAmmoConservation;
        bool savedMoveSpeed = config.EnableMovementSpeedBonus;
        bool savedSoapyEnabled = config.EnableSoapyBoots;
        bool savedSlideEnabled = config.EnableSlideStrike;

        bool savedHardMode = Main.hardMode;
        bool savedSlimeKing = NPC.downedSlimeKing;
        bool savedBoss1 = NPC.downedBoss1;
        bool savedBoss2 = NPC.downedBoss2;
        bool savedBoss3 = NPC.downedBoss3;
        bool savedQueenBee = NPC.downedQueenBee;
        bool savedDeerclops = NPC.downedDeerclops;
        bool savedMechBoss1 = NPC.downedMechBoss1;
        bool savedMechBoss2 = NPC.downedMechBoss2;
        bool savedMechBoss3 = NPC.downedMechBoss3;
        bool savedMechBossAny = NPC.downedMechBossAny;
        bool savedQueenSlime = NPC.downedQueenSlime;
        bool savedPlantBoss = NPC.downedPlantBoss;
        bool savedGolemBoss = NPC.downedGolemBoss;
        bool savedFishron = NPC.downedFishron;
        bool savedEmpressOfLight = NPC.downedEmpressOfLight;
        bool savedMartians = NPC.downedMartians;
        bool savedAncientCultist = NPC.downedAncientCultist;
        bool savedMoonlord = NPC.downedMoonlord;

        void ResetFlags()
        {
            Main.hardMode = false;
            NPC.downedSlimeKing = false;
            NPC.downedBoss1 = false;
            NPC.downedBoss2 = false;
            NPC.downedBoss3 = false;
            NPC.downedQueenBee = false;
            NPC.downedDeerclops = false;
            NPC.downedMechBoss1 = false;
            NPC.downedMechBoss2 = false;
            NPC.downedMechBoss3 = false;
            NPC.downedMechBossAny = false;
            NPC.downedQueenSlime = false;
            NPC.downedPlantBoss = false;
            NPC.downedGolemBoss = false;
            NPC.downedFishron = false;
            NPC.downedEmpressOfLight = false;
            NPC.downedMartians = false;
            NPC.downedAncientCultist = false;
            NPC.downedMoonlord = false;
        }

        void SetTierFlags(int tier)
        {
            ResetFlags();
            if (tier >= 1)
                NPC.downedBoss1 = true;
            if (tier >= 2)
                Main.hardMode = true;
            if (tier >= 3)
                NPC.downedMechBoss1 = true;
        }

        try
        {
            Check("config is server-side", config.Mode == ConfigScope.ServerSide);
            foreach (string key in LocalizationKeys)
                Check("text " + key, IsLocalised(key));

            // Master Ninja Gear dash i-frames.
            Check("dash i-frames on by default", config.EnableDashIFrames);
            Check("dash window defaults to 20 ticks", config.IFrameTicks == DashIFrames.DefaultTicks);
            Check("Tabi off by default", !config.IncludeTabi);
            Check("other dashes off by default", !config.IncludeOtherDashes);
            Check("dash window range keeps the default valid", DashIFrames.ClampTicks(config.IFrameTicks) == DashIFrames.DefaultTicks);
            Check("Master Ninja Gear id matches Terraria", DashIFrames.MasterNinjaGearItemId == ItemID.MasterNinjaGear);
            Check("Tabi id matches Terraria", DashIFrames.TabiItemId == ItemID.Tabi);
            Check("Master Ninja Gear item exists", ContentSamples.ItemsByType[DashIFrames.MasterNinjaGearItemId] != null);
            Check("Master Ninja Gear is an accessory", ContentSamples.ItemsByType[DashIFrames.MasterNinjaGearItemId]?.accessory == true);
            Check("Tabi is an accessory", ContentSamples.ItemsByType[DashIFrames.TabiItemId]?.accessory == true);
            Check("ninja dash type is 1", DashIFrames.NinjaDashType == 1);
            Check("gear only triggers by default", DashIFrames.IsTriggerAccessory(ItemID.MasterNinjaGear, false));
            Check("Tabi stays off by default", !DashIFrames.IsTriggerAccessory(ItemID.Tabi, false));
            Check("Tabi can be enabled", DashIFrames.IsTriggerAccessory(ItemID.Tabi, true));

            // Converted ammo effects.
            Check("converted ammo effects on by default", config.EnableAmmoEffects);
            Check("debuffs preserved by default", config.PreserveDebuffs);
            Check("piercing preserved by default", config.PreservePiercing);
            Check("movement preserved by default", config.PreserveMovement);
            Check("impact effects preserved by default", config.PreserveImpactEffects);
            Check("all effect groups active by default",
                AmmoEffectTable.FlagsFor(config.EnableAmmoEffects, config.PreserveDebuffs, config.PreservePiercing, config.PreserveMovement, config.PreserveImpactEffects)
                == AmmoEffectFlags.All);
            Check("ammo feature switch clears every group",
                AmmoEffectTable.FlagsFor(false, true, true, true, true) == AmmoEffectFlags.None);
            Check("ammo group switches work separately",
                AmmoEffectTable.FlagsFor(true, false, true, false, true) == (AmmoEffectFlags.Piercing | AmmoEffectFlags.ImpactEffects));
            int explosionType = ModContent.ProjectileType<Content.Projectiles.AmmoEffectExplosion>();
            Check("explosion projectile registered", explosionType > 0);
            Check("profiles cover 23 ammo types", AmmoEffectTable.All.Count == 23);
            foreach (AmmoEffectProfile profile in AmmoEffectTable.All)
            {
                string label = $"item {profile.AmmoItemId}";
                bool itemExists = ContentSamples.ItemsByType.TryGetValue(profile.AmmoItemId, out Item ammoItem);
                Check($"{label} exists", itemExists);
                if (itemExists)
                {
                    Check($"{label} is ammo", ammoItem.ammo > 0);
                    Check($"{label} fires its base projectile {profile.BaseProjectileId}", ammoItem.shoot == profile.BaseProjectileId);
                    Check($"{label} has a name", !string.IsNullOrWhiteSpace(ammoItem.Name));
                }
                bool projectileExists = ContentSamples.ProjectilesByType.ContainsKey(profile.BaseProjectileId);
                Check($"{label} base projectile {profile.BaseProjectileId} exists", projectileExists);
                if (projectileExists)
                    Check($"{label} base projectile has a name", !string.IsNullOrWhiteSpace(Lang.GetProjectileName(profile.BaseProjectileId).Value));
            }

            // Goblin Tinkerer prefixes.
            Check("reforge global item loaded", ModContent.GetInstance<ReforgePrefixGlobalItem>() != null);
            Check("tier system loaded", ModContent.GetInstance<TinkererTierSystem>() != null);
            Check("prefix table has 84 vanilla prefixes", PrefixProgression.TierByPrefix.Count == 84);
            Check("config defaults: tiered reforges", config.EnablePrefixProgression);
            Check("config defaults: show tier readout", config.ShowTierReadout);
            Check("config defaults: announce new tiers", config.AnnounceTierUnlock);
            Check("config defaults: allow modded prefixes", config.AllowModdedPrefixes);
            Check("config defaults: tier shift is 0", config.TierShift == 0);

            ResetFlags();
            Check("fresh flags are base tier 0", WorldProgression.Current() == new ProgressionState(false, false, false, false));

            bool PreFlag(Action apply)
            {
                ResetFlags();
                apply();
                return WorldProgression.Current().PreHardmodeBossDefeated;
            }

            bool MechFlag(Action apply)
            {
                ResetFlags();
                apply();
                return WorldProgression.Current().MechanicalBossDefeated;
            }

            bool LateFlag(Action apply)
            {
                ResetFlags();
                apply();
                return WorldProgression.Current().LateBossDefeated;
            }

            Check("Slime King counts as a pre-hardmode boss", PreFlag(() => { NPC.downedSlimeKing = true; }));
            Check("Eye of Cthulhu counts as a pre-hardmode boss", PreFlag(() => { NPC.downedBoss1 = true; }));
            Check("Eater of Worlds or Brain of Cthulhu counts as a pre-hardmode boss", PreFlag(() => { NPC.downedBoss2 = true; }));
            Check("Skeletron counts as a pre-hardmode boss", PreFlag(() => { NPC.downedBoss3 = true; }));
            Check("Queen Bee counts as a pre-hardmode boss", PreFlag(() => { NPC.downedQueenBee = true; }));
            Check("Deerclops counts as a pre-hardmode boss", PreFlag(() => { NPC.downedDeerclops = true; }));
            ResetFlags();
            Main.hardMode = true;
            Check("Hardmode flag is read", WorldProgression.Current().HardMode);
            ResetFlags();
            Check("Destroyer counts as a mechanical boss", MechFlag(() => { NPC.downedMechBoss1 = true; }));
            Check("Twins count as a mechanical boss", MechFlag(() => { NPC.downedMechBoss2 = true; }));
            Check("Skeletron Prime counts as a mechanical boss", MechFlag(() => { NPC.downedMechBoss3 = true; }));
            Check("any mechanical boss flag is read", MechFlag(() => { NPC.downedMechBossAny = true; }));
            Check("Queen Slime counts as a late boss", LateFlag(() => { NPC.downedQueenSlime = true; }));
            Check("Plantera counts as a late boss", LateFlag(() => { NPC.downedPlantBoss = true; }));
            Check("Golem counts as a late boss", LateFlag(() => { NPC.downedGolemBoss = true; }));
            Check("Duke Fishron counts as a late boss", LateFlag(() => { NPC.downedFishron = true; }));
            Check("Empress of Light counts as a late boss", LateFlag(() => { NPC.downedEmpressOfLight = true; }));
            Check("Martian Madness counts as a late boss", LateFlag(() => { NPC.downedMartians = true; }));
            Check("Lunatic Cultist counts as a late boss", LateFlag(() => { NPC.downedAncientCultist = true; }));
            Check("Moon Lord counts as a late boss", LateFlag(() => { NPC.downedMoonlord = true; }));

            ReforgePrefixGlobalItem reforge = ModContent.GetInstance<ReforgePrefixGlobalItem>();
            if (reforge != null)
            {
                config.EnablePrefixProgression = true;
                config.AllowModdedPrefixes = true;
                config.TierShift = 0;
                int[] itemIds = { ItemID.Meowmere, ItemID.SDMG, ItemID.LastPrism, ItemID.Shackle };
                bool allPicksAllowed = true;
                bool allPicksApply = true;
                bool sawMaxTier = false;
                for (int tier = 0; tier <= PrefixProgression.MaxTier; tier++)
                {
                    SetTierFlags(tier);
                    Check($"world flags resolve to tier {tier}",
                        PrefixProgression.TierForWorld(WorldProgression.Current(), config.TierShift) == tier);
                    foreach (int itemId in itemIds)
                    {
                        Item item = new();
                        item.SetDefaults(itemId);
                        reforge.PreReforge(item);
                        var rand = new UnifiedRandom(1000 + tier * 100 + itemId);
                        for (int roll = 0; roll < 80; roll++)
                        {
                            int prefix = reforge.ChoosePrefix(item, rand);
                            if (prefix <= 0 || !PrefixProgression.IsAllowed(prefix, tier, config.AllowModdedPrefixes))
                                allPicksAllowed = false;
                            else if (!item.CanApplyPrefix(prefix))
                                allPicksApply = false;
                            if (PrefixProgression.TierForPrefix(prefix) == PrefixProgression.MaxTier)
                                sawMaxTier = true;
                        }
                        reforge.PostReforge(item);
                    }
                    Item lootItem = new();
                    lootItem.SetDefaults(ItemID.Meowmere);
                    Check($"natural prefix roll stays vanilla at tier {tier}",
                        reforge.ChoosePrefix(lootItem, new UnifiedRandom(42 + tier)) == -1);
                }
                Check("reforge picks stay inside the open tier", allPicksAllowed);
                Check("reforge picks apply to their item", allPicksApply);
                Check("top tier prefixes appear once tier 3 is open", sawMaxTier);

                Item noPrefixItem = new();
                noPrefixItem.SetDefaults(ItemID.DirtBlock);
                reforge.PreReforge(noPrefixItem);
                int blockedPick = reforge.ChoosePrefix(noPrefixItem, new UnifiedRandom(11));
                reforge.PostReforge(noPrefixItem);
                Check("reforge with no prefix pool refuses vanilla fallback", blockedPick == 0);

                config.EnablePrefixProgression = false;
                SetTierFlags(0);
                Item disabledItem = new();
                disabledItem.SetDefaults(ItemID.Meowmere);
                reforge.PreReforge(disabledItem);
                int disabledPick = reforge.ChoosePrefix(disabledItem, new UnifiedRandom(7));
                reforge.PostReforge(disabledItem);
                config.EnablePrefixProgression = true;
                Check("disabled config leaves reforge rolls to vanilla", disabledPick == -1);

                config.TierShift = 1;
                SetTierFlags(0);
                Item shiftedItem = new();
                shiftedItem.SetDefaults(ItemID.Meowmere);
                reforge.PreReforge(shiftedItem);
                var shiftedRand = new UnifiedRandom(99);
                bool shiftedAllowed = true;
                for (int roll = 0; roll < 80; roll++)
                {
                    int prefix = reforge.ChoosePrefix(shiftedItem, shiftedRand);
                    if (prefix <= 0 || !PrefixProgression.IsAllowed(prefix, 1, true))
                        shiftedAllowed = false;
                }
                reforge.PostReforge(shiftedItem);
                config.TierShift = 0;
                Check("tier shift opens one tier sooner", shiftedAllowed);

                config.TierShift = -2;
                SetTierFlags(2);
                Item heldItem = new();
                heldItem.SetDefaults(ItemID.Meowmere);
                reforge.PreReforge(heldItem);
                var heldRand = new UnifiedRandom(199);
                bool heldAllowed = true;
                for (int roll = 0; roll < 80; roll++)
                {
                    int prefix = reforge.ChoosePrefix(heldItem, heldRand);
                    if (prefix <= 0 || !PrefixProgression.IsAllowed(prefix, 0, true))
                        heldAllowed = false;
                }
                reforge.PostReforge(heldItem);
                config.TierShift = 0;
                Check("negative tier shift holds reforges back", heldAllowed);

                config.AllowModdedPrefixes = false;
                SetTierFlags(0);
                Item unmoddedItem = new();
                unmoddedItem.SetDefaults(ItemID.Meowmere);
                reforge.PreReforge(unmoddedItem);
                var unmoddedRand = new UnifiedRandom(211);
                bool unmoddedAllowed = true;
                int unmoddedPicks = 0;
                for (int roll = 0; roll < 80; roll++)
                {
                    int prefix = reforge.ChoosePrefix(unmoddedItem, unmoddedRand);
                    if (prefix <= 0 || !PrefixProgression.IsAllowed(prefix, 0, false))
                        unmoddedAllowed = false;
                    else
                        unmoddedPicks++;
                }
                reforge.PostReforge(unmoddedItem);
                config.AllowModdedPrefixes = true;
                Check("blocked modded prefixes still allow vanilla reforge rolls", unmoddedAllowed && unmoddedPicks > 0);
            }

            // Lucky Horseshoe accessories.
            Check("horseshoe feature on by default", config.EnableHorseshoeAccessories);
            Check("config starts with an empty accessory list", config.Accessories != null && config.Accessories.Count == 0);
            Check("config defaults to negating fall damage", config.GrantFallImmunity);
            Check("config defaults to not granting every accessory", !config.AllAccessories);
            Check("config starts with an empty exclusion list", config.ExcludedAccessories != null && config.ExcludedAccessories.Count == 0);
            Check("config defaults to showing the tooltip line", config.ShowTooltip);

            Check("AddAccessory returns true", Mod.Call("AddAccessory", ItemID.HermesBoots, false) is true);
            Check("AddAccessory registers the accessory", Mod.Call("GrantsLuck", ItemID.HermesBoots) is true);
            Check("AddAccessory records fall immunity", Mod.Call("GrantsFallImmunity", ItemID.HermesBoots) is false
                && Mod.Call("AddAccessory", ItemID.HermesBoots, true) is true
                && Mod.Call("GrantsFallImmunity", ItemID.HermesBoots) is true);
            Check("RemoveAccessory removes the accessory", Mod.Call("RemoveAccessory", ItemID.HermesBoots) is true
                && Mod.Call("GrantsLuck", ItemID.HermesBoots) is false
                && Mod.Call("RemoveAccessory", ItemID.HermesBoots) is false);

            config.Accessories = new List<ItemDefinition> { new(ItemID.HermesBoots) };
            config.GrantFallImmunity = true;
            config.AllAccessories = false;
            config.ExcludedAccessories = new List<ItemDefinition>();
            config.ShowTooltip = true;
            HorseshoeSystem.ApplyConfig();
            Check("config list grants luck and fall immunity",
                HorseshoeSystem.Registry.EffectFor(ItemID.HermesBoots) == new HorseshoeEffect(true, true));

            HorseshoeGlobalItem globalItem = ModContent.GetInstance<HorseshoeGlobalItem>();
            Item hermes = ContentSamples.ItemsByType[ItemID.HermesBoots].Clone();
            List<TooltipLine> tooltips = new();
            globalItem.ModifyTooltips(hermes, tooltips);
            Check("tooltip shows luck and fall immunity", tooltips.Count == 1
                && tooltips[0].Text == Language.GetTextValue(HorseshoeText.LuckAndFallImmunityKey));

            config.GrantFallImmunity = false;
            HorseshoeSystem.ApplyConfig();
            Check("config list can grant luck only",
                HorseshoeSystem.Registry.EffectFor(ItemID.HermesBoots) == new HorseshoeEffect(true, false));
            tooltips.Clear();
            globalItem.ModifyTooltips(hermes, tooltips);
            Check("tooltip shows luck only", tooltips.Count == 1
                && tooltips[0].Text == Language.GetTextValue(HorseshoeText.LuckKey));

            config.ShowTooltip = false;
            tooltips.Clear();
            globalItem.ModifyTooltips(hermes, tooltips);
            Check("tooltip line can be hidden", tooltips.Count == 0);

            Player player = new();
            globalItem.UpdateAccessory(hermes, player, hideVisual: false);
            Check("equipping a luck-only accessory sets the luck flag", player.hasLuck_LuckyHorseshoe && !player.noFallDmg);

            config.GrantFallImmunity = true;
            config.ShowTooltip = true;
            HorseshoeSystem.ApplyConfig();
            player = new Player();
            globalItem.UpdateAccessory(hermes, player, hideVisual: false);
            Check("equipping a full accessory sets both vanilla flags", player.hasLuck_LuckyHorseshoe && player.noFallDmg);

            config.Accessories = new List<ItemDefinition>();
            HorseshoeSystem.ApplyConfig();
            player = new Player();
            globalItem.UpdateAccessory(hermes, player, hideVisual: false);
            Check("unlisted accessory sets no flags", !player.hasLuck_LuckyHorseshoe && !player.noFallDmg);

            config.Accessories = new List<ItemDefinition>();
            config.GrantFallImmunity = false;
            config.AllAccessories = true;
            config.ShowTooltip = true;
            HorseshoeSystem.ApplyConfig();
            Check("every accessory option grants accessories",
                HorseshoeSystem.Registry.EffectFor(ItemID.ShinyRedBalloon, isAccessory: true) == new HorseshoeEffect(true, false));
            Check("every accessory option skips non-accessories",
                ContentSamples.ItemsByType[ItemID.CopperShortsword].accessory == false
                && HorseshoeSystem.Registry.EffectFor(ItemID.CopperShortsword, isAccessory: false) == HorseshoeEffect.None);

            config.ExcludedAccessories = new List<ItemDefinition> { new(ItemID.HermesBoots) };
            HorseshoeSystem.ApplyConfig();
            Check("exclusion list leaves an accessory out",
                HorseshoeSystem.Registry.EffectFor(ItemID.HermesBoots, isAccessory: true) == HorseshoeEffect.None
                && HorseshoeSystem.Registry.EffectFor(ItemID.ShinyRedBalloon, isAccessory: true) == new HorseshoeEffect(true, false));

            config.EnableHorseshoeAccessories = false;
            HorseshoeSystem.ApplyConfig();
            tooltips.Clear();
            globalItem.ModifyTooltips(hermes, tooltips);
            Check("turning the feature off removes every effect and tooltip",
                HorseshoeSystem.Registry.EffectFor(ItemID.ShinyRedBalloon, isAccessory: true) == HorseshoeEffect.None
                && tooltips.Count == 0
                && Mod.Call("GrantsLuck", ItemID.HermesBoots) is false);
            config.EnableHorseshoeAccessories = true;

            config.Accessories = new List<ItemDefinition>();
            config.GrantFallImmunity = true;
            config.AllAccessories = false;
            config.ExcludedAccessories = new List<ItemDefinition>();
            config.ShowTooltip = true;
            HorseshoeSystem.ApplyConfig();
            Check("restored defaults clear the effect",
                HorseshoeSystem.Registry.EffectFor(ItemID.HermesBoots, isAccessory: true) == HorseshoeEffect.None);

            // Greater Stink Potion.
            Check("Greater Stink Potion feature on by default", config.EnableGreaterStinkPotion);
            Check("stacking is on by default", config.StackDuration);
            Check("cap defaults to 30 minutes", config.MaxStackMinutes == StinkDuration.DefaultCapMinutes);
            Check("cap range is 10 to 120 minutes", StinkDuration.MinCapMinutes == 10 && StinkDuration.MaxCapMinutes == 120);
            Check("Greater Stink Potion duration defaults to 10 minutes", config.GreaterPotionMinutes == StinkDuration.DefaultGreaterMinutes);
            Check("stacking chat announcement is on by default", config.NotifyOnStack);

            int potionType = ModContent.ItemType<Potion>();
            Check("Greater Stink Potion item is registered", ItemLoader.GetItem(potionType) != null);
            Item sample = ContentSamples.ItemsByType[potionType];
            Check("Greater Stink Potion grants Stinky", sample.buffType == BuffID.Stinky);
            Check("Greater Stink Potion grants 10 minutes by default", sample.buffTime == StinkDuration.GreaterPotionTicks);
            Check("Greater Stink Potion is consumable", sample.consumable);
            Check("Greater Stink Potion stacks", sample.maxStack > 1);
            Check("Greater Stink Potion recipe exists", HasRecipe(potionType, 1, TileID.Bottles,
                (ItemID.StinkPotion, 1), (ItemID.Deathweed, 1), (ItemID.FallenStar, 1)));
            Check("bulk Greater Stink Potion recipe exists at an Alchemy Table", HasRecipe(potionType, 3, TileID.AlchemyTable,
                (ItemID.StinkPotion, 3), (ItemID.Deathweed, 2), (ItemID.FallenStar, 2)));

            config.GreaterPotionMinutes = 15;
            Item configured = new();
            configured.SetDefaults(potionType);
            Check("config changes the Greater Stink Potion duration", configured.buffTime == 15 * StinkDuration.TicksPerMinute);
            config.GreaterPotionMinutes = savedMinutes;

            StinkStacking stacking = ModContent.GetInstance<StinkStacking>();
            Check("stacking handler is registered", stacking != null);
            if (stacking != null)
            {
                Player stinkPlayer = new();
                stinkPlayer.whoAmI = 254;
                stinkPlayer.buffType[0] = BuffID.Stinky;
                stinkPlayer.buffTime[0] = StinkDuration.GreaterPotionTicks;
                bool handled = stacking.ReApply(BuffID.Stinky, stinkPlayer, StinkDuration.GreaterPotionTicks, 0);
                Check("drinking while Stinky adds the durations",
                    handled && stinkPlayer.buffTime[0] == 20 * StinkDuration.TicksPerMinute);
                stinkPlayer.buffTime[0] = 25 * StinkDuration.TicksPerMinute;
                stacking.ReApply(BuffID.Stinky, stinkPlayer, StinkDuration.GreaterPotionTicks, 0);
                Check("stacking stops at the configured cap", stinkPlayer.buffTime[0] == 30 * StinkDuration.TicksPerMinute);

                config.StackDuration = false;
                stinkPlayer.buffTime[0] = StinkDuration.GreaterPotionTicks;
                bool handledOff = stacking.ReApply(BuffID.Stinky, stinkPlayer, StinkDuration.GreaterPotionTicks, 0);
                Check("turning stacking off leaves the vanilla reapply rule",
                    !handledOff && stinkPlayer.buffTime[0] == StinkDuration.GreaterPotionTicks);
                config.StackDuration = true;

                config.EnableGreaterStinkPotion = false;
                bool handledFeatureOff = stacking.ReApply(BuffID.Stinky, stinkPlayer, StinkDuration.GreaterPotionTicks, 0);
                Check("turning the Stink feature off leaves the vanilla reapply rule", !handledFeatureOff);
                Check("turning the Stink feature off hides its recipes", !TweaksConditions.GreaterStinkEnabled());
                config.EnableGreaterStinkPotion = true;
            }

            // Galebound armor.
            Check("Galebound armor feature on by default", config.EnableGaleboundArmor);
            Check("set bonus is on by default", config.EnableSetBonus);
            Check("ammo conservation is on by default", config.EnableAmmoConservation);
            Check("movement speed bonus is on by default", config.EnableMovementSpeedBonus);

            int helmet = ModContent.ItemType<GaleboundHelmet>();
            int breastplate = ModContent.ItemType<GaleboundBreastplate>();
            int leggings = ModContent.ItemType<GaleboundLeggings>();
            Check("helmet item is registered", ItemLoader.GetItem(helmet) != null);
            Check("breastplate item is registered", ItemLoader.GetItem(breastplate) != null);
            Check("leggings item is registered", ItemLoader.GetItem(leggings) != null);
            Check("helmet defense is 20", ContentSamples.ItemsByType[helmet].defense == RangerArmorStats.HelmetDefense);
            Check("breastplate defense is 22", ContentSamples.ItemsByType[breastplate].defense == RangerArmorStats.BreastplateDefense);
            Check("leggings defense is 18", ContentSamples.ItemsByType[leggings].defense == RangerArmorStats.LeggingsDefense);
            Check("full set defense totals 60", RangerArmorStats.TotalDefense() == 60);
            Check("full set ranged damage bonus is 42 percent", Math.Abs(RangerArmorStats.RangedDamageBonus(true) - 0.42f) < 0.0001f);
            Check("full set ranged crit bonus is 18 percent", Math.Abs(RangerArmorStats.RangedCritBonus(true) - 18f) < 0.0001f);

            Check("helmet recipe exists", HasRecipe(helmet, 1, TileID.LunarCraftingStation,
                (ItemID.LunarBar, RangerArmorStats.HelmetLuminiteBars), (ItemID.FragmentVortex, RangerArmorStats.HelmetVortexFragments)));
            Check("breastplate recipe exists", HasRecipe(breastplate, 1, TileID.LunarCraftingStation,
                (ItemID.LunarBar, RangerArmorStats.BreastplateLuminiteBars), (ItemID.FragmentVortex, RangerArmorStats.BreastplateVortexFragments)));
            Check("leggings recipe exists", HasRecipe(leggings, 1, TileID.LunarCraftingStation,
                (ItemID.LunarBar, RangerArmorStats.LeggingsLuminiteBars), (ItemID.FragmentVortex, RangerArmorStats.LeggingsVortexFragments)));
            Check("helmet exchange recipe exists", HasRecipe(helmet, 1, TileID.LunarCraftingStation, (ItemID.VortexHelmet, 1)));
            Check("breastplate exchange recipe exists", HasRecipe(breastplate, 1, TileID.LunarCraftingStation, (ItemID.VortexBreastplate, 1)));
            Check("leggings exchange recipe exists", HasRecipe(leggings, 1, TileID.LunarCraftingStation, (ItemID.VortexLeggings, 1)));

            config.EnableGaleboundArmor = false;
            Check("turning the armor feature off hides its recipes", !TweaksConditions.GaleboundEnabled());
            config.EnableGaleboundArmor = true;

            // Soapy Boots.
            Check("Soapy Boots feature on by default", config.EnableSoapyBoots);
            Check("default speed multiplier matches the base rules", config.SoapySpeedMultiplier == SoapyMovement.DefaultSpeedMultiplier);
            Check("default braking multiplier matches the base rules", config.SoapyBrakingMultiplier == SoapyMovement.DefaultBrakingMultiplier);
            Check("bubble effects default on", config.SoapyBubbleEffects);
            Check(
                "default config leaves the Soapy Boots profile unchanged",
                SoapyMovement.Configure(
                    SoapyMovement.Profile(SoapyBootsTier.Soapy),
                    config.SoapySpeedMultiplier,
                    config.SoapyBrakingMultiplier) == SoapyMovement.Profile(SoapyBootsTier.Soapy));

            int soapyType = ModContent.ItemType<SoapyBoots>();
            int grippyType = ModContent.ItemType<GrippySoapyBoots>();
            int turboType = ModContent.ItemType<TurboSoapyBoots>();
            Check("Soapy Boots recipe exists",
                HasRecipe(soapyType, 1, TileID.WorkBenches, (ItemID.Gel, 15), (ItemID.Silk, 5), (ItemID.BottledWater, 1)));
            Check("Grippy Soapy Boots recipe exists",
                HasRecipe(grippyType, 1, TileID.TinkerersWorkbench, (soapyType, 1), (ItemID.Cobweb, 10), (ItemID.Silk, 3)));
            Check("Turbo Soapy Boots recipe exists",
                HasRecipe(turboType, 1, TileID.TinkerersWorkbench, (soapyType, 1), (ItemID.Feather, 5), (ItemID.SwiftnessPotion, 1)));
            Check("Grippy Soapy Boots shimmer restores Soapy Boots", ItemID.Sets.ShimmerTransformToItem[grippyType] == soapyType);
            Check("Turbo Soapy Boots shimmer restores Soapy Boots", ItemID.Sets.ShimmerTransformToItem[turboType] == soapyType);

            config.EnableSoapyBoots = false;
            Check("turning the boots off hides their recipes", !TweaksConditions.SoapyBootsEnabled());
            config.EnableSoapyBoots = true;

            // Slide Strike and the Soap Bar.
            int soapBarType = ModContent.ItemType<Content.Items.SoapBar>();
            Check("Soap Bar recipe exists",
                HasRecipe(soapBarType, 10, TileID.WorkBenches, (ItemID.Gel, 5), (ItemID.Silk, 1), (ItemID.BottledWater, 1)));
            Check("Slide Strike on by default", config.EnableSlideStrike);
            Check("Slide Strike damage multiplier defaults to 1", config.SlideStrikeDamageMultiplier == SlideStrike.DefaultMultiplier);
            Check("Soap Bar throws its own projectile", new Item(soapBarType).shoot == ModContent.ProjectileType<Content.Projectiles.SoapBarProjectile>());
            Check("Lathered is a debuff", Main.debuff[ModContent.BuffType<Content.Buffs.Lathered>()]);
            config.EnableSlideStrike = false;
            Check("turning Slide Strike off hides the Soap Bar recipe and use",
                !TweaksConditions.SlideStrikeEnabled() && !new Item(soapBarType).ModItem.CanUseItem(new Player()));
            config.EnableSlideStrike = true;

            // Lathered damage lands: the strike damage for a lathered Zombie is applied through the player damage path.
            int zombie = NPC.NewNPC(new Terraria.DataStructures.EntitySource_Misc("test"), 400, 400, NPCID.Zombie);
            Check("the test Zombie spawned", zombie < Main.maxNPCs);
            NPC target = Main.npc[zombie];
            target.AddBuff(ModContent.BuffType<Content.Buffs.Lathered>(), 600);
            Check("Lathered applies to an NPC", target.HasBuff(ModContent.BuffType<Content.Buffs.Lathered>()));
            int expected = SlideStrike.Damage(8f, true, 1f);
            int before = target.life;
            Player striker = new();
            striker.whoAmI = 0;
            striker.ApplyDamageToNPC(target, expected, SlideStrike.Knockback(8f, true), 1, false);
            Check("lathered Slide Strike damage hurts the enemy", before - target.life > 0 || !target.active);
            target.active = false;
        }
        catch (Exception exception)
        {
            failed++;
            Mod.Logger.Info($"{Prefix} FAIL exception {exception.GetType().Name}: {exception.Message}");
        }
        finally
        {
            config.EnableDashIFrames = savedEnableDash;
            config.IFrameTicks = savedTicks;
            config.IncludeTabi = savedTabi;
            config.IncludeOtherDashes = savedOtherDashes;
            config.EnableAmmoEffects = savedAmmoEnabled;
            config.PreserveDebuffs = savedDebuffs;
            config.PreservePiercing = savedPiercing;
            config.PreserveMovement = savedMovement;
            config.PreserveImpactEffects = savedImpact;
            config.EnablePrefixProgression = savedPrefixEnabled;
            config.ShowTierReadout = savedShowReadout;
            config.AnnounceTierUnlock = savedAnnounce;
            config.AllowModdedPrefixes = savedAllowModded;
            config.TierShift = savedTierShift;
            config.EnableHorseshoeAccessories = savedHorseshoeEnabled;
            config.Accessories = savedAccessories;
            config.GrantFallImmunity = savedGrantFall;
            config.AllAccessories = savedAllAccessories;
            config.ExcludedAccessories = savedExcluded;
            config.ShowTooltip = savedShowTooltip;
            config.EnableGreaterStinkPotion = savedStinkEnabled;
            config.StackDuration = savedStack;
            config.MaxStackMinutes = savedCap;
            config.GreaterPotionMinutes = savedMinutes;
            config.NotifyOnStack = savedNotify;
            config.EnableGaleboundArmor = savedArmorEnabled;
            config.EnableSetBonus = savedSetBonus;
            config.EnableAmmoConservation = savedAmmoConservation;
            config.EnableMovementSpeedBonus = savedMoveSpeed;
            config.EnableSoapyBoots = savedSoapyEnabled;
            config.EnableSlideStrike = savedSlideEnabled;
            HorseshoeSystem.ApplyConfig();

            Main.hardMode = savedHardMode;
            NPC.downedSlimeKing = savedSlimeKing;
            NPC.downedBoss1 = savedBoss1;
            NPC.downedBoss2 = savedBoss2;
            NPC.downedBoss3 = savedBoss3;
            NPC.downedQueenBee = savedQueenBee;
            NPC.downedDeerclops = savedDeerclops;
            NPC.downedMechBoss1 = savedMechBoss1;
            NPC.downedMechBoss2 = savedMechBoss2;
            NPC.downedMechBoss3 = savedMechBoss3;
            NPC.downedMechBossAny = savedMechBossAny;
            NPC.downedQueenSlime = savedQueenSlime;
            NPC.downedPlantBoss = savedPlantBoss;
            NPC.downedGolemBoss = savedGolemBoss;
            NPC.downedFishron = savedFishron;
            NPC.downedEmpressOfLight = savedEmpressOfLight;
            NPC.downedMartians = savedMartians;
            NPC.downedAncientCultist = savedAncientCultist;
            NPC.downedMoonlord = savedMoonlord;
            ReforgePrefixGlobalItem.Reset();

            Mod.Logger.Info($"{Prefix} DONE pass={passed} fail={failed}");
        }
    }

    // Language.Exists is true for a key with an empty value, so a missing translation that tModLoader filled in
    // with "" would pass; compare the text instead.
    private static bool IsLocalised(string key)
    {
        string text = Language.GetTextValue(key);
        return !string.IsNullOrWhiteSpace(text) && text != key;
    }

    private static bool HasRecipe(int resultType, int resultStack, int tileType, params (int Type, int Stack)[] ingredients)
    {
        for (int i = 0; i < Recipe.numRecipes; i++)
        {
            Recipe recipe = Main.recipe[i];
            if (recipe.createItem.type != resultType || recipe.createItem.stack != resultStack)
                continue;
            if (recipe.requiredItem.Count != ingredients.Length || !recipe.requiredTile.Contains(tileType))
                continue;
            bool all = true;
            foreach ((int type, int stack) in ingredients)
                all &= recipe.requiredItem.Exists(item => item.type == type && item.stack == stack);
            if (all)
                return true;
        }
        return false;
    }
}
