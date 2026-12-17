using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace TerrariaTweaksCapture.Common;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. It stages fixed scenes in a freshly
/// generated world, drives the real game UI, and saves the game backbuffer as PNGs. It only runs
/// when TERRARIA_TWEAKS_CAPTURE=1 is set and is never included in the mod package.
/// </summary>
public class CaptureSystem : ModSystem
{
    private const string Prefix = "TERRARIA_TWEAKS_CAPTURE";
    private const string CapturePlayerName = "Capture";

    private static readonly string[] ShotFiles =
    {
        "dash-iframes.png",
        "ammo-effects.png",
        "tinkerer-prefixes.png",
        "horseshoe-accessories.png",
        "greater-stink-potion.png",
        "galebound-armor.png",
        "config.png",
    };

    private const int ShotDash = 0;
    private const int ShotAmmo = 1;
    private const int ShotTinkerer = 2;
    private const int ShotHorseshoe = 3;
    private const int ShotStink = 4;
    private const int ShotArmor = 5;
    private const int ShotConfig = 6;

    private bool active;
    private bool playerOnly;
    private bool playerDone;
    private int playerFrames;
    private bool done;
    private string captureDir = "";

    private int shotIndex = -1;
    private int savedCount;
    private int phase;
    private int timer;
    private bool waitingForSave;
    private string pendingFile = "";
    private int drawTimer;

    private int baseX;
    private int groundY;
    private Vector2 cameraFocus;
    private bool hasCameraFocus;

    private int helmetType;
    private int breastplateType;
    private int leggingsType;
    private int potionType;
    private int meowmereType;
    private int vortexBeaterType;
    private int masterNinjaGearType;
    private int hermesBootsType;
    private int shadowflameBowType;

    private readonly List<StagedNpc> stagedNpcs = new();
    private bool projectileFired;
    private bool buffAdded;
    private bool secondBuffAdded;
    private bool reforgeOpened;
    private int hoverTargetType;
    private bool scanStarted;
    private int scanX;
    private int scanY;
    private int scanStartX;
    private int scanEndX;
    private int scanStartY;
    private int scanEndY;
    private int foundX;
    private int foundY;

    private struct StagedNpc
    {
        public int Index;
        public Vector2 Position;
        public int Direction;
    }

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("TERRARIA_TWEAKS_CAPTURE") == "1" && !Main.dedServ;
        if (!active)
            return;
        playerOnly = Environment.GetEnvironmentVariable("TERRARIA_TWEAKS_CAPTURE_PLAYER_ONLY") == "1";
        captureDir = Environment.GetEnvironmentVariable("TERRARIA_TWEAKS_CAPTURE_DIR") ?? "";
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), ".cache", "capture", "out");
        Directory.CreateDirectory(captureDir);
        Main.OnPostDraw += OnPostDraw;
        Mod.Logger.Info($"{Prefix} START dir={captureDir}");
    }

    public override void Unload()
    {
        if (active)
            Main.OnPostDraw -= OnPostDraw;
    }

    public override void PostSetupContent()
    {
        if (!active || Main.dedServ)
            return;
        EnsureCapturePlayer();
    }

    private void EnsureCapturePlayer()
    {
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
            players = Path.Combine(Main.SavePath, "Players");
        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
            return;
        Directory.CreateDirectory(players);
        Player player = new();
        player.name = CapturePlayerName;
        player.difficulty = 0;
        player.statLifeMax = 400;
        player.statLife = 400;
        player.statManaMax = 200;
        player.statMana = 200;
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    public override void OnWorldLoad()
    {
        if (!active || Main.dedServ)
            return;
        done = false;
        savedCount = 0;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        hasCameraFocus = false;
    }

    public override void ModifyScreenPosition()
    {
        if (!active || done || Main.dedServ || Main.gameMenu || !hasCameraFocus)
            return;
        Main.screenPosition = cameraFocus - new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
    }

    public override void PostUpdateEverything()
    {
        if (!active || done || Main.dedServ || Main.gameMenu)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;

        if (shotIndex < 0)
        {
            if (savedCount >= ShotFiles.Length)
                return;
            StartShot(savedCount);
            return;
        }

        ApplyAmbientState();
        KeepScene(player);
        timer++;

        switch (shotIndex)
        {
            case ShotDash:
                UpdateDashShot(player);
                break;
            case ShotAmmo:
                UpdateAmmoShot(player);
                break;
            case ShotTinkerer:
                UpdateTinkererShot(player);
                break;
            case ShotHorseshoe:
                UpdateTooltipShot(phase, player);
                break;
            case ShotStink:
                UpdateStinkShot(player);
                break;
            case ShotArmor:
                UpdateTooltipShot(phase, player);
                break;
            default:
                UpdateConfigShot();
                break;
        }
    }

    private void StartShot(int index)
    {
        shotIndex = index;
        phase = 0;
        timer = 0;
        waitingForSave = false;
        drawTimer = 0;
        scanStarted = false;
        projectileFired = false;
        buffAdded = false;
        secondBuffAdded = false;
        reforgeOpened = false;
        stagedNpcs.Clear();
        Main.playerInventory = false;
        Main.InReforgeMenu = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        SetMouse(5, Main.screenHeight - 5);
        ClearWorldActors();
        InGameNotificationsTracker.Clear();
        Main.chatMonitor.Clear();
        Main.hardMode = false;
        NPC.downedBoss1 = false;
        NPC.downedBoss2 = false;
        NPC.downedBoss3 = false;

        Player player = Main.LocalPlayer;
        ClearPlayer(player);
        FindItemTypes();

        baseX = Math.Clamp(Main.spawnTileX, 60, Main.maxTilesX - 60);
        groundY = FindGroundY(baseX);
        BuildCamp();
        Lighting.Clear();

        switch (index)
        {
            case ShotDash:
                StageDash(player);
                break;
            case ShotAmmo:
                StageAmmo(player);
                break;
            case ShotTinkerer:
                StageTinkerer(player);
                break;
            case ShotHorseshoe:
                StageHorseshoe(player);
                break;
            case ShotStink:
                StageStink(player);
                break;
            case ShotArmor:
                StageArmor(player);
                break;
            default:
                StageConfig(player);
                break;
        }
        hasCameraFocus = true;
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[index]}");
    }

    private void FindItemTypes()
    {
        helmetType = ModContent.Find<ModItem>("TerrariaTweaks", "GaleboundHelmet").Type;
        breastplateType = ModContent.Find<ModItem>("TerrariaTweaks", "GaleboundBreastplate").Type;
        leggingsType = ModContent.Find<ModItem>("TerrariaTweaks", "GaleboundLeggings").Type;
        potionType = ModContent.Find<ModItem>("TerrariaTweaks", "GreaterStinkPotion").Type;
        meowmereType = ItemID.Meowmere;
        vortexBeaterType = ItemID.VortexBeater;
        masterNinjaGearType = ItemID.MasterNinjaGear;
        hermesBootsType = ItemID.HermesBoots;
        shadowflameBowType = ItemID.ShadowFlameBow;
    }

    private void StageDash(Player player)
    {
        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);
        player.armor[3].SetDefaults(masterNinjaGearType);
        player.inventory[0].SetDefaults(meowmereType);
        player.selectedItem = 0;
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        player.immune = true;
        player.immuneTime = 18;
        player.immuneNoBlink = false;
        player.dash = 1;
        player.dashType = 1;
        player.dashDelay = 10;

        SpawnStagedNpc(NPCID.BlueSlime, baseX + 3, groundY, -1, 5000, 1f);
        SpawnStagedNpc(NPCID.BlueSlime, baseX + 6, groundY, -1, 5000, 1f);
        cameraFocus = new Vector2((baseX + 2f) * 16f, (groundY - 2f) * 16f);
    }

    private void StageAmmo(Player player)
    {
        player.armor[0].SetDefaults(ItemID.ChlorophyteHelmet);
        player.armor[1].SetDefaults(ItemID.ChlorophytePlateMail);
        player.armor[2].SetDefaults(ItemID.ChlorophyteGreaves);
        player.inventory[0].SetDefaults(shadowflameBowType);
        player.inventory[54].SetDefaults(ItemID.IchorArrow);
        player.inventory[54].stack = 300;
        player.selectedItem = 0;
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        SpawnStagedNpc(NPCID.Zombie, baseX + 12, groundY, -1, 50000, 1f);
        cameraFocus = new Vector2((baseX + 6f) * 16f, (groundY - 2f) * 16f);
    }

    private void StageTinkerer(Player player)
    {
        Main.hardMode = true;
        NPC.downedBoss1 = true;
        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);
        player.inventory[0].SetDefaults(meowmereType);
        player.inventory[50].SetDefaults(ItemID.PlatinumCoin);
        player.inventory[50].stack = 99;
        player.selectedItem = 0;
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        SpawnStagedNpc(NPCID.GoblinTinkerer, baseX + 4, groundY, -1, 250, 1f);
        SpawnStagedNpc(NPCID.Guide, baseX - 12, groundY, 1, 250, 1f);
        cameraFocus = new Vector2((baseX + 2f) * 16f, (groundY - 2f) * 16f);
    }

    private void StageHorseshoe(Player player)
    {
        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);
        player.armor[3].SetDefaults(hermesBootsType);
        player.inventory[0].SetDefaults(ItemID.TerraBlade);
        player.inventory[4].SetDefaults(hermesBootsType);
        player.selectedItem = 0;
        float roofTop = (groundY - 7) * 16f;
        player.position = new Vector2((baseX - 10) * 16f + 8f - player.width / 2f, roofTop - player.height);
        player.direction = 1;
        Mod tweaks = ModLoader.GetMod("TerrariaTweaks");
        tweaks?.Call("AddAccessory", hermesBootsType, true);
        cameraFocus = new Vector2((baseX - 10f) * 16f, (groundY - 9f) * 16f);
    }

    private void StageStink(Player player)
    {
        player.armor[0].SetDefaults(ItemID.ChlorophyteHelmet);
        player.armor[1].SetDefaults(ItemID.ChlorophytePlateMail);
        player.armor[2].SetDefaults(ItemID.ChlorophyteGreaves);
        player.inventory[0].SetDefaults(potionType);
        player.inventory[0].stack = 3;
        player.selectedItem = 0;
        player.position = new Vector2((baseX + 1) * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        cameraFocus = new Vector2((baseX + 1.5f) * 16f, (groundY - 2f) * 16f);
    }

    private void StageArmor(Player player)
    {
        player.armor[0].SetDefaults(helmetType);
        player.armor[1].SetDefaults(breastplateType);
        player.armor[2].SetDefaults(leggingsType);
        player.inventory[0].SetDefaults(vortexBeaterType);
        player.inventory[1].SetDefaults(ItemID.ChlorophyteBullet);
        player.inventory[1].stack = 200;
        player.inventory[54].SetDefaults(ItemID.ChlorophyteBullet);
        player.inventory[54].stack = 200;
        player.inventory[4].SetDefaults(breastplateType);
        player.selectedItem = 0;
        player.position = new Vector2((baseX + 1) * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        cameraFocus = new Vector2((baseX + 1.5f) * 16f, (groundY - 2f) * 16f);
    }

    private void StageConfig(Player player)
    {
        player.armor[0].SetDefaults(ItemID.HallowedHelmet);
        player.armor[1].SetDefaults(ItemID.HallowedPlateMail);
        player.armor[2].SetDefaults(ItemID.HallowedGreaves);
        player.position = new Vector2(baseX * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
        player.direction = 1;
        cameraFocus = new Vector2(baseX * 16f, (groundY - 4f) * 16f);
    }

    private void SpawnStagedNpc(int type, int tileX, int floorTileY, int direction, int life, float knockBackResist)
    {
        Vector2 position = new(tileX * 16f, floorTileY * 16f - 60f);
        NPC npc = NPC.NewNPCDirect(new EntitySource_Misc("TerrariaTweaksCapture"), position, type);
        position.Y = floorTileY * 16f - npc.height;
        npc.position = position;
        npc.townNPC = type == NPCID.GoblinTinkerer || type == NPCID.Guide;
        npc.homeless = npc.townNPC;
        npc.lifeMax = life;
        npc.life = life;
        npc.knockBackResist = knockBackResist;
        npc.direction = direction;
        npc.netUpdate = true;
        stagedNpcs.Add(new StagedNpc { Index = npc.whoAmI, Position = position, Direction = direction });
    }

    private void KeepScene(Player player)
    {
        foreach (StagedNpc staged in stagedNpcs)
        {
            if (staged.Index < 0 || staged.Index >= Main.npc.Length)
                continue;
            NPC npc = Main.npc[staged.Index];
            if (!npc.active)
                continue;
            npc.velocity = Vector2.Zero;
            npc.position = staged.Position;
            npc.direction = staged.Direction;
        }
        for (int i = 0; i < Main.popupText.Length; i++)
            Main.popupText[i].active = false;

        if (shotIndex == ShotTinkerer)
        {
            Player p = Main.LocalPlayer;
            p.velocity = Vector2.Zero;
            p.position = new Vector2(baseX * 16f + 8f - p.width / 2f, groundY * 16f - p.height);
            p.direction = 1;
            return;
        }
        if (shotIndex == ShotHorseshoe)
        {
            float roofTop = (groundY - 7) * 16f;
            player.velocity = Vector2.Zero;
            player.position = new Vector2((baseX - 10) * 16f + 8f - player.width / 2f, roofTop - player.height);
            player.direction = 1;
            return;
        }
        if (shotIndex == ShotDash)
        {
            player.position = new Vector2((baseX + 2) * 16f + 8f - player.width / 2f, groundY * 16f - player.height);
            player.direction = 1;
            player.immune = true;
            player.immuneTime = 18;
            player.immuneNoBlink = false;
            player.dash = 1;
            player.dashType = 1;
            player.dashDelay = 10;
            player.velocity = new Vector2(6f, 0f);
            return;
        }
        if (player.position.Y + player.height > groundY * 16f)
        {
            player.position = new Vector2(player.position.X, groundY * 16f - player.height);
            player.velocity = Vector2.Zero;
        }
    }

    private void UpdateDashShot(Player player)
    {
        if (phase == 0 && timer >= 40)
        {
            phase = 1;
            RequestSave();
        }
    }

    private void UpdateAmmoShot(Player player)
    {
        if (phase == 0 && timer >= 50)
        {
            if (!projectileFired)
            {
                projectileFired = true;
                NPC target = stagedNpcs.Count > 0 ? Main.npc[stagedNpcs[0].Index] : null;
                if (target != null && target.active)
                {
                    Vector2 start = player.Center + new Vector2(18f, -6f);
                    Vector2 aim = target.Center + new Vector2(0f, -10f) - start;
                    if (aim != Vector2.Zero)
                        aim.Normalize();
                    aim *= 14f;
                    var source = new EntitySource_ItemUse_WithAmmo(player, player.HeldItem, ItemID.IchorArrow);
                    Projectile.NewProjectile(source, start, aim, ProjectileID.ShadowFlameArrow, 50, 2f, player.whoAmI);
                    Mod.Logger.Info($"{Prefix} fired converted projectile at {target.Center}");
                }
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1)
        {
            NPC target = stagedNpcs.Count > 0 ? Main.npc[stagedNpcs[0].Index] : null;
            if (target != null && target.active && target.HasBuff(BuffID.Ichor) && timer >= 12)
            {
                Mod.Logger.Info($"{Prefix} target has Ichor, life={target.life}/{target.lifeMax}");
                phase = 2;
                RequestSave();
            }
            else if (timer > 160)
            {
                Fail("converted shot did not apply Ichor to the target");
            }
        }
    }

    private void UpdateTinkererShot(Player player)
    {
        if (phase == 0 && timer >= 50)
        {
            if (!reforgeOpened)
            {
                reforgeOpened = true;
                int goblinIndex = stagedNpcs[0].Index;
                player.SetTalkNPC(goblinIndex);
                Main.InReforgeMenu = true;
                Main.playerInventory = true;
                Main.reforgeItem.SetDefaults(meowmereType);
                Mod.Logger.Info($"{Prefix} opened reforge menu with goblin {goblinIndex}");
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 70)
        {
            phase = 2;
            RequestSave();
        }
    }

    private void UpdateTooltipShot(int currentPhase, Player player)
    {
        int targetType = shotIndex == ShotHorseshoe ? hermesBootsType : breastplateType;
        hoverTargetType = targetType;
        if (phase == 0 && timer >= 45)
        {
            Main.playerInventory = true;
            SetMouse(5, Main.screenHeight - 5);
            Main.HoverItem.SetDefaults(ItemID.None);
            scanStarted = false;
            scanStartX = Math.Max(Main.screenWidth - 260, 0);
            scanEndX = Main.screenWidth - 4;
            scanStartY = 70;
            scanEndY = Main.screenHeight - 80;
            scanX = scanStartX;
            scanY = scanStartY;
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1)
        {
            if (scanStarted && Main.HoverItem.type == hoverTargetType)
            {
                foundX = scanX;
                foundY = scanY;
                Mod.Logger.Info($"{Prefix} hovered item type {hoverTargetType} at {foundX},{foundY}");
                phase = 2;
                timer = 0;
                SetMouse(foundX, foundY);
                return;
            }
            if (scanStarted)
            {
                scanY += 12;
                if (scanY > scanEndY)
                {
                    scanY = scanStartY;
                    scanX += 12;
                }
                if (scanX > scanEndX)
                {
                    Fail($"could not find hover slot for item type {targetType} (last hover {Main.HoverItem.type})");
                    return;
                }
            }
            scanStarted = true;
            SetMouse(scanX, scanY);
            Main.HoverItem.SetDefaults(ItemID.None);
            return;
        }
        if (phase == 2)
        {
            SetMouse(foundX, foundY);
            if (timer >= 40)
            {
                phase = 3;
                RequestSave();
            }
        }
    }

    private void UpdateStinkShot(Player player)
    {
        if (phase == 0 && timer >= 50)
        {
            if (!buffAdded)
            {
                buffAdded = true;
                player.AddBuff(BuffID.Stinky, 10 * 60 * 60);
                Mod.Logger.Info($"{Prefix} added first Stinky buff");
            }
            phase = 1;
            timer = 0;
            return;
        }
        if (phase == 1 && timer >= 30)
        {
            if (!secondBuffAdded)
            {
                secondBuffAdded = true;
                player.AddBuff(BuffID.Stinky, 10 * 60 * 60);
                int index = player.FindBuffIndex(BuffID.Stinky);
                int time = index >= 0 ? player.buffTime[index] : 0;
                Mod.Logger.Info($"{Prefix} added second Stinky buff, time={time}");
            }
            phase = 2;
            timer = 0;
            return;
        }
        if (phase == 2 && timer >= 40)
        {
            phase = 3;
            RequestSave();
        }
    }

    private void UpdateConfigShot()
    {
        if (phase == 0 && timer >= 45)
        {
            Mod tweaks = ModLoader.GetMod("TerrariaTweaks");
            ModConfig config = tweaks?.GetConfig("TweaksConfig");
            if (config == null)
            {
                Fail("TerrariaTweaks config not found");
                return;
            }
            config.Open(null, null, true, false);
            Mod.Logger.Info($"{Prefix} opened config UI");
            drawTimer = 0;
            phase = 1;
            timer = 0;
        }
    }

    private void RequestSave()
    {
        waitingForSave = true;
        pendingFile = ShotFiles[shotIndex];
    }

    private void OnPostDraw(GameTime gameTime)
    {
        if (!active || Main.dedServ)
            return;
        if (playerOnly)
        {
            playerFrames++;
            if (playerFrames >= 10 && !playerDone)
            {
                playerDone = true;
                Mod.Logger.Info($"{Prefix} DONE");
                Main.instance.Exit();
            }
            return;
        }
        if (done)
            return;
        if (shotIndex == ShotConfig && phase == 1)
        {
            drawTimer++;
            if (drawTimer >= 45)
            {
                phase = 2;
                pendingFile = ShotFiles[ShotConfig];
                waitingForSave = true;
            }
        }
        if (!waitingForSave)
            return;
        waitingForSave = false;
        string path = Path.Combine(captureDir, pendingFile);
        try
        {
            SaveScreenshot(path);
        }
        catch (Exception exception)
        {
            Fail($"could not save {pendingFile}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {pendingFile}");
        savedCount++;
        shotIndex = -1;
        phase = 0;
        timer = 0;
        if (savedCount >= ShotFiles.Length)
        {
            done = true;
            Mod.Logger.Info($"{Prefix} DONE");
            Main.instance.Exit();
        }
    }

    private void ClearWorldActors()
    {
        for (int i = 0; i < Main.npc.Length; i++)
        {
            if (Main.npc[i] != null && Main.npc[i].active)
                Main.npc[i].active = false;
        }
        for (int i = 0; i < Main.item.Length; i++)
        {
            if (Main.item[i] != null && Main.item[i].active)
                Main.item[i].active = false;
        }
        for (int i = 0; i < Main.projectile.Length; i++)
        {
            if (Main.projectile[i] != null && Main.projectile[i].active)
                Main.projectile[i].active = false;
        }
        for (int i = 0; i < Main.popupText.Length; i++)
            Main.popupText[i].active = false;
    }

    private void ClearPlayer(Player player)
    {
        for (int i = 0; i < player.inventory.Length; i++)
            player.inventory[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.armor.Length; i++)
            player.armor[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.dye.Length; i++)
            player.dye[i].SetDefaults(ItemID.None);
        for (int i = 0; i < player.miscEquips.Length; i++)
        {
            player.miscEquips[i].SetDefaults(ItemID.None);
            player.miscDyes[i].SetDefaults(ItemID.None);
        }
        for (int i = 0; i < player.buffType.Length; i++)
        {
            player.buffType[i] = 0;
            player.buffTime[i] = 0;
        }
        player.statLifeMax = 400;
        player.statLife = 400;
        player.statManaMax = 200;
        player.statMana = 200;
        player.selectedItem = 0;
        player.itemAnimation = 0;
        player.itemTime = 0;
        player.velocity = Vector2.Zero;
        player.immune = false;
        player.immuneTime = 0;
        player.dash = 0;
        player.dashType = 0;
        player.dashDelay = 0;
        player.fallStart = (int)(player.position.Y / 16f);
        player.fallStart2 = player.fallStart;
        player.direction = 1;
        player.SetTalkNPC(-1);
    }

    private void ApplyAmbientState()
    {
        Main.dayTime = true;
        Main.time = 27000.0;
        Main.dayRate = 0.0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.invasionType = 0;
        if (shotIndex == ShotConfig)
            Main.UIScale = 1f;
        else
            Main.UIScale = 1f;
        Main.GameZoomTarget = 2f;
    }

    private int FindGroundY(int x)
    {
        int start = Math.Clamp(Main.spawnTileY - 8, 40, Main.maxTilesY - 60);
        for (int y = start; y < Main.maxTilesY - 40; y++)
        {
            Tile tile = Main.tile[x, y];
            if (!tile.HasTile)
                continue;
            if (tile.TileType == TileID.Grass
                || tile.TileType == TileID.Dirt
                || tile.TileType == TileID.Stone
                || tile.TileType == TileID.Sand
                || tile.TileType == TileID.SnowBlock)
            {
                return y;
            }
        }
        return Math.Clamp(Main.spawnTileY, 60, Main.maxTilesY - 60);
    }

    private void BuildCamp()
    {
        int left = baseX - 18;
        int right = baseX + 18;
        int top = Math.Max(5, groundY - 28);
        int bottom = Math.Min(Main.maxTilesY - 8, groundY + 18);
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.HasTile = false;
                tile.WallType = WallID.None;
                tile.LiquidAmount = 0;
                tile.LiquidType = LiquidID.Water;
                tile.HasActuator = false;
                tile.IsActuated = false;
                tile.RedWire = false;
                tile.GreenWire = false;
                tile.BlueWire = false;
                tile.YellowWire = false;
                tile.TileFrameX = 0;
                tile.TileFrameY = 0;
            }
        }
        for (int x = left; x <= right; x++)
        {
            for (int y = groundY; y <= bottom; y++)
            {
                int type = TileID.Dirt;
                if (y == groundY)
                    type = TileID.Grass;
                else if (y > groundY + 5)
                    type = TileID.Stone;
                SetTile(x, y, type);
            }
        }
        BuildPavilion();
        FrameArea(left, groundY - 26, right, bottom);
    }

    private void BuildPavilion()
    {
        int houseLeft = baseX - 14;
        int houseRight = baseX - 6;
        int topY = groundY - 7;
        for (int x = houseLeft + 1; x < houseRight; x++)
        {
            for (int y = groundY - 6; y < groundY; y++)
            {
                Tile wall = Main.tile[x, y];
                wall.WallType = WallID.Wood;
            }
        }
        for (int y = groundY - 6; y < groundY; y++)
        {
            SetTile(houseLeft, y, TileID.WoodBlock);
            SetTile(houseRight, y, TileID.WoodBlock);
        }
        for (int x = houseLeft - 1; x <= houseRight + 1; x++)
            SetTile(x, topY, TileID.WoodBlock);
        for (int x = houseLeft; x <= houseRight; x++)
            SetTile(x, topY - 1, TileID.WoodBlock);

        WorldGen.PlaceObject(baseX - 12, groundY - 1, TileID.WorkBenches, true, 0);
        WorldGen.PlaceObject(baseX - 10, groundY - 1, TileID.Tables, true, 0);
        WorldGen.PlaceObject(baseX - 9, groundY - 1, TileID.Chairs, true, 0);
        WorldGen.PlaceObject(baseX - 3, groundY - 1, TileID.Campfire, true, 0);
        WorldGen.PlaceTile(baseX - 13, groundY - 4, 4, true);
        WorldGen.PlaceTile(baseX - 7, groundY - 4, 4, true);
        FrameArea(baseX - 16, groundY - 10, baseX + 18, groundY + 2);
    }

    private static void SetTile(int x, int y, int type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = (ushort)type;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
        tile.HasActuator = false;
        tile.IsActuated = false;
        tile.LiquidAmount = 0;
    }

    private void FrameArea(int left, int top, int right, int bottom)
    {
        for (int x = left; x <= right; x++)
        {
            for (int y = top; y <= bottom; y++)
                WorldGen.SquareTileFrame(x, y, resetFrame: true);
        }
    }

    private static void SetMouse(int x, int y)
    {
        Main.mouseX = x;
        Main.mouseY = y;
        PlayerInput.MouseX = x;
        PlayerInput.MouseY = y;
    }

    private void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        Color[] data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using Texture2D texture = new(graphics, width, height);
        texture.SetData(data);
        using FileStream stream = File.Create(path);
        texture.SaveAsPng(stream, width, height);
    }

    private void Fail(string message)
    {
        Mod.Logger.Error($"{Prefix} FAIL {message}");
        done = true;
        Main.instance.Exit();
    }
}
