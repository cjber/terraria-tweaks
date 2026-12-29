using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Graphics;
using Terraria.ID;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.UI;

namespace TweaksForTerrariaCapture.Common;

/// <summary>
/// Test-only client screenshot helper for scripts/capture.sh. It stages the scenes in a freshly generated
/// world, drives the real game and saves the backbuffer as PNGs. It only runs when TWEAKS_FOR_TERRARIA_CAPTURE=1
/// is set and is never part of the Tinkerer's Tweaks package.
/// </summary>
public class CaptureSystem : ModSystem
{
    private const string Prefix = "TWEAKS_FOR_TERRARIA_CAPTURE";
    private const string CapturePlayerName = "Capture";

    private static readonly string[] ShotFiles =
    {
        "ammo-effects.png",
        "ninja-dash.png",
        "soapy-boots.png",
        "slide-strike.png",
        "soap-bar.png",
        "tinkerer-prefixes.png",
        "horseshoe-accessories.png",
        "greater-stink-potion.png",
        "galebound-armor.png",
        "config.png",
        "header.png",
        "suds-rink.png",
        "soap-launcher.png",
    };

    private const int ShotAmmo = 0;
    private const int ShotNinja = 1;
    private const int ShotSoapy = 2;
    private const int ShotStrike = 3;
    private const int ShotSoapBar = 4;
    private const int ShotTinkerer = 5;
    private const int ShotHorseshoe = 6;
    private const int ShotStink = 7;
    private const int ShotArmor = 8;
    private const int ShotConfig = 9;
    private const int ShotHeader = 10;
    private const int ShotRink = 11;
    private const int ShotLauncher = 12;

    // Pack slot in the bottom row, so the tooltip opens over the world and not over other slots.
    private const int HorseshoeSlot = 43;

    private static readonly int[] ShotOrder =
    {
        ShotAmmo, ShotNinja, ShotSoapy, ShotHeader, ShotStrike, ShotSoapBar, ShotRink, ShotLauncher, ShotHorseshoe, ShotStink, ShotArmor, ShotTinkerer, ShotConfig,
    };

    private const int ShotTimeout = 3600;

    internal static bool Scripted;
    internal static bool Use;
    internal static int Move;
    internal static int DashStep = -1;
    internal static bool Aiming;
    internal static Vector2 AimPoint;

    private bool active;
    private bool playerOnly;
    private int[] order = ShotOrder;
    private bool playerDone;
    private int playerFrames;
    private bool done;
    private string captureDir = "";

    private int shotIndex = -1;
    private int shotTicks;
    private (TileTypeData, WallTypeData, LiquidData, TileWallWireStateData)[] siteTiles;
    private int[] siteSurface = Array.Empty<int>();
    private int savedCount;
    private int unclear;
    private int timer;
    private int phase;
    private bool waitingForSave;
    private bool layersLogged;

    private int baseX;
    private int groundY;
    private int surfaceLeft;
    private int[] surface = Array.Empty<int>();

    // Share of the frame height above the floor line; the rest of the frame shows ground.
    private float groundLine = 0.78f;
    private float zoom = 2f;
    private float screenFraction = 0.5f;
    private float staticFocusX = float.NaN;
    private float lastFloor;

    private readonly List<StagedNpc> stagedNpcs = new();
    private readonly HashSet<int> struckZombies = new();
    private Vector2 runStart;
    private int attempt;
    private int hoverType;
    private int hoverAttempt;
    private int hoverSettled;
    private int configFrames;
    private Mod tweaks;

    private struct StagedNpc
    {
        public int Index;
        public Vector2 Position;
        public int Direction;
    }

    public override void Load()
    {
        active = Environment.GetEnvironmentVariable("TWEAKS_FOR_TERRARIA_CAPTURE") == "1" && !Main.dedServ;
        if (!active)
            return;
        playerOnly = Environment.GetEnvironmentVariable("TWEAKS_FOR_TERRARIA_CAPTURE_PLAYER_ONLY") == "1";
        captureDir = Environment.GetEnvironmentVariable("TWEAKS_FOR_TERRARIA_CAPTURE_DIR") ?? "";
        if (string.IsNullOrEmpty(captureDir))
            captureDir = Path.Combine(Directory.GetCurrentDirectory(), ".cache", "capture", "out");
        Directory.CreateDirectory(captureDir);
        // TWEAKS_FOR_TERRARIA_CAPTURE_SHOTS=a.png,b.png restages only those shots, to iterate on a scene.
        string only = Environment.GetEnvironmentVariable("TWEAKS_FOR_TERRARIA_CAPTURE_SHOTS");
        if (!string.IsNullOrEmpty(only))
        {
            string[] names = only.Split(',');
            order = ShotOrder.Where(shot => names.Contains(ShotFiles[shot])).ToArray();
        }
        Main.OnPostDraw += OnPostDraw;
        // Hovering a slot or buff draws the cursor outside the Cursor interface layer, so skip every cursor draw while staging a shot.
        On_Main.DrawCursor += (orig, bonus, smart) => { if (!Staging) orig(bonus, smart); };
        On_Main.DrawThickCursor += (orig, smart) => Staging ? Vector2.Zero : orig(smart);
        Mod.Logger.Info($"{Prefix} START dir={captureDir}");
    }

    public override void Unload()
    {
        if (active)
            Main.OnPostDraw -= OnPostDraw;
        Scripted = false;
        Use = false;
        Move = 0;
        DashStep = -1;
        Aiming = false;
    }

    public override void PostSetupContent()
    {
        if (!active || Main.dedServ)
            return;
        string players = Main.PlayerPath;
        if (string.IsNullOrEmpty(players))
            players = Path.Combine(Main.SavePath, "Players");
        string path = Path.Combine(players, CapturePlayerName + ".plr");
        if (File.Exists(path))
            return;
        Directory.CreateDirectory(players);
        var player = new Player { name = CapturePlayerName, difficulty = 0, statLifeMax = 400, statLife = 400, statManaMax = 200, statMana = 200 };
        PlayerFileData.CreateAndSave(player);
        Mod.Logger.Info($"{Prefix} created capture player");
    }

    public override void OnWorldLoad()
    {
        if (!active || playerOnly || Main.dedServ)
            return;
        tweaks = ModLoader.GetMod("TweaksForTerraria");
        FindForestSite();
        Mod.Logger.Info($"{Prefix} base=({baseX},{groundY})");
    }

    private bool Staging => active && !playerOnly && !done && !Main.dedServ && !Main.gameMenu && shotIndex >= 0;

    public override void ModifyScreenPosition()
    {
        if (!Staging)
            return;
        // The game zooms about the screen centre, so the unzoomed view is centred on the focus.
        Player player = Main.LocalPlayer;
        float x = float.IsNaN(staticFocusX) ? player.Center.X + (0.5f - screenFraction) * Main.screenWidth / zoom : staticFocusX;
        float y = lastFloor - (groundLine - 0.5f) * Main.screenHeight / zoom;
        Main.screenPosition = (new Vector2(x, y) - new Vector2(Main.screenWidth, Main.screenHeight) / 2f).Floor();
    }

    public override void ModifyTransformMatrix(ref SpriteViewMatrix transform)
    {
        if (Staging)
            transform.Zoom = new Vector2(zoom);
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        if (!Staging)
            return;
        if (!layersLogged)
        {
            layersLogged = true;
            Mod.Logger.Info($"{Prefix} layers: " + string.Join(" | ", layers.ConvertAll(layer => layer.Name)));
        }
        foreach (GameInterfaceLayer layer in layers)
        {
            if (layer.Name == "Vanilla: Settings Button")
                layer.Active = false;
        }
    }

    public override void PostUpdateEverything()
    {
        if (!active || playerOnly || done || Main.dedServ || Main.gameMenu || waitingForSave)
            return;
        Player player = Main.LocalPlayer;
        if (player == null || !player.active)
            return;
        if (shotIndex < 0)
        {
            StartShot(order[savedCount]);
            return;
        }
        Ambient(player);
        KeepScene(player);
        if (player.velocity.Y == 0f)
            lastFloor = player.Bottom.Y;
        timer++;
        shotTicks++;
        bool ready = shotIndex switch
        {
            ShotAmmo => AmmoReady(player),
            ShotNinja => NinjaReady(player),
            ShotSoapy or ShotHeader => SoapyReady(player),
            ShotTinkerer => TinkererReady(player),
            ShotHorseshoe or ShotArmor => HoverReady(player),
            ShotStink => StinkReady(player),
            ShotStrike => StrikeReady(player),
            ShotSoapBar => SoapBarReady(player),
            ShotRink => RinkReady(player),
            ShotLauncher => LauncherReady(player),
            _ => ConfigReady(),
        };
        if (ready)
            waitingForSave = true;
        else if (shotTicks > ShotTimeout)
        {
            // Keep the frame and the remaining shots for review, and fail the run at the end.
            Mod.Logger.Error($"{Prefix} UNCLEAR {ShotFiles[shotIndex]} never reached a clean composition");
            unclear++;
            waitingForSave = true;
        }
    }

    // ---- staging ----

    private void StartShot(int file)
    {
        int index = file;
        shotIndex = index;
        timer = 0;
        shotTicks = 0;
        phase = 0;
        attempt = 0;
        hoverAttempt = 0;
        hoverSettled = 0;
        Scripted = true;
        Use = false;
        Move = 0;
        DashStep = -1;
        Aiming = false;
        staticFocusX = float.NaN;
        stagedNpcs.Clear();
        struckZombies.Clear();
        Main.hideUI = index is ShotAmmo or ShotNinja or ShotSoapy or ShotHeader or ShotStrike or ShotSoapBar or ShotLauncher;
        Main.playerInventory = false;
        Main.InReforgeMenu = false;
        Main.HoverItem = new Item();
        Main.hoverItemName = "";
        Main.mouseText = false;
        SetMouse(5, Main.screenHeight - 5);
        ClearEntities();
        InGameNotificationsTracker.Clear();
        Main.chatMonitor.Clear();
        RestoreSite();
        Main.hardMode = false;
        NPC.downedBoss1 = false;
        NPC.downedBoss2 = false;
        NPC.downedBoss3 = false;

        Player player = Main.LocalPlayer;
        ClearPlayer(player);
        FillPack(player);
        player.direction = 1;

        switch (index)
        {
            case ShotAmmo:
                Wear(player, ItemID.FrostHelmet, ItemID.FrostBreastplate, ItemID.FrostLeggings);
                Set(player, 0, ItemID.ShadowFlameBow);
                Set(player, 54, ItemID.IchorArrow, 300);
                StageHallowDay(player);
                break;
            case ShotNinja:
                Wear(player, ItemID.NinjaHood, ItemID.NinjaShirt, ItemID.NinjaPants);
                player.armor[3].SetDefaults(ItemID.MasterNinjaGear);
                player.armor[4].SetDefaults(ItemID.CloudinaBottle);
                Set(player, 0, ItemID.Katana);
                LevelRunway(baseX - 14, baseX + 12);
                runStart = new Vector2((baseX - 9) * 16f + 8f - player.width / 2f, SurfaceAt(baseX - 9) * 16f - player.height);
                Stand(player, 2.6f, 0.5f, -9);
                staticFocusX = (baseX + 1) * 16f + 8f;
                SpawnStaged(NPCID.Zombie, baseX - 1, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 2, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 5, -1, 50000);
                break;
            case ShotSoapy:
            case ShotHeader:
                Wear(player, ItemID.MythrilHelmet, ItemID.MythrilChainmail, ItemID.MythrilGreaves);
                player.armor[3].SetDefaults(ModContent.Find<ModItem>("TweaksForTerraria", "SoapyBoots").Type);
                Set(player, 0, ItemID.Picksaw);
                LevelRunway(baseX - 44, baseX + 30);
                HallowSite();
                Stand(player, 3f, 0.72f, -40);
                break;
            case ShotStrike:
                Wear(player, ItemID.MythrilHelmet, ItemID.MythrilChainmail, ItemID.MythrilGreaves);
                player.armor[3].SetDefaults(ModContent.Find<ModItem>("TweaksForTerraria", "TurboSoapyBoots").Type);
                Set(player, 0, ItemID.Picksaw);
                LevelRunway(baseX - 50, baseX + 34);
                runStart = new Vector2((baseX - 42) * 16f + 8f - player.width / 2f, SurfaceAt(baseX - 42) * 16f - player.height);
                Stand(player, 4f, 0.3f, -42, 0.76f);
                SpawnStrikeZombies(-8, -1, 6, 13);
                break;
            case ShotSoapBar:
                Wear(player, ItemID.MythrilHelmet, ItemID.MythrilChainmail, ItemID.MythrilGreaves);
                player.armor[3].SetDefaults(ModContent.Find<ModItem>("TweaksForTerraria", "SoapyBoots").Type);
                Set(player, 0, ModContent.Find<ModItem>("TweaksForTerraria", "SoapBar").Type, 99);
                LevelRunway(baseX - 14, baseX + 14);
                Stand(player, 4.5f, 0.25f, -6, 0.76f);
                SpawnStaged(NPCID.Zombie, baseX - 1, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 1, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 3, -1, 50000);
                break;
            case ShotRink:
                Wear(player, ItemID.MythrilHelmet, ItemID.MythrilChainmail, ItemID.MythrilGreaves);
                player.armor[3].SetDefaults(ModContent.Find<ModItem>("TweaksForTerraria", "TurboSoapyBoots").Type);
                Set(player, 0, ItemID.Picksaw);
                LevelRunway(baseX - 40, baseX + 34);
                BuildRink(baseX - 40, baseX + 34);
                runStart = new Vector2((baseX - 32) * 16f + 8f - player.width / 2f, SurfaceAt(baseX - 32) * 16f - player.height);
                Stand(player, 2.8f, 0.3f, -32, 0.82f);
                SpawnStrikeZombies(-18, -11, -4, 3, 10, 17);
                break;
            case ShotLauncher:
                Main.hardMode = true;
                Wear(player, ItemID.HallowedHelmet, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                Set(player, 0, ModContent.Find<ModItem>("TweaksForTerraria", "SoapBarLauncher").Type);
                Set(player, 54, ModContent.Find<ModItem>("TweaksForTerraria", "SoapBar").Type, 300);
                LevelRunway(baseX - 14, baseX + 18);
                BuildRink(baseX - 14, baseX + 18);
                Stand(player, 4f, 0.25f, -6, 0.76f);
                SpawnStaged(NPCID.Zombie, baseX + 2, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 5, -1, 50000);
                SpawnStaged(NPCID.Zombie, baseX + 8, -1, 50000);
                break;
            case ShotTinkerer:
                Main.hardMode = true;
                NPC.downedBoss1 = true;
                BuildRoom();
                Wear(player, ItemID.HallowedHelmet, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                player.armor[3].SetDefaults(ItemID.HermesBoots);
                Set(player, 0, ItemID.Meowmere);
                Stand(player, 2f, 0.45f, -3);
                staticFocusX = (baseX + 1) * 16f + 8f;
                SpawnStaged(NPCID.GoblinTinkerer, baseX + 1, -1, 250);
                SpawnStaged(NPCID.Guide, baseX + 14, 1, 250);
                break;
            case ShotHorseshoe:
                Wear(player, ItemID.HallowedHelmet, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                player.armor[3].SetDefaults(ItemID.CloudinaBottle);
                player.armor[4].SetDefaults(ItemID.BandofRegeneration);
                Set(player, 0, ItemID.TerraBlade);
                Set(player, HorseshoeSlot, ItemID.HermesBoots);
                hoverType = ItemID.HermesBoots;
                ListHermesBoots();
                Stand(player, 4f, 0.72f, 0, 0.76f);
                break;
            case ShotStink:
                Wear(player, ItemID.MoltenHelmet, ItemID.MoltenBreastplate, ItemID.MoltenGreaves);
                Set(player, 0, ModContent.Find<ModItem>("TweaksForTerraria", "GreaterStinkPotion").Type, 5);
                Stand(player, 4f, 0.5f, 0, 0.76f);
                break;
            case ShotArmor:
                Wear(
                    player,
                    ModContent.Find<ModItem>("TweaksForTerraria", "GaleboundHelmet").Type,
                    ModContent.Find<ModItem>("TweaksForTerraria", "GaleboundBreastplate").Type,
                    ModContent.Find<ModItem>("TweaksForTerraria", "GaleboundLeggings").Type);
                player.armor[3].SetDefaults(ItemID.CloudinaBottle);
                Set(player, 0, ItemID.VortexBeater);
                Set(player, 54, ItemID.ChlorophyteBullet, 300);
                hoverType = ModContent.Find<ModItem>("TweaksForTerraria", "GaleboundBreastplate").Type;
                Stand(player, 3f, 0.7f, 0, 0.76f);
                break;
            default:
                Wear(player, ItemID.HallowedHelmet, ItemID.HallowedPlateMail, ItemID.HallowedGreaves);
                Stand(player, 2f, 0.16f, 0);
                break;
        }
        // Cutting and building over the ground fells trees, which drop wood into the frame.
        foreach (Item item in Main.item) item.active = false;
        Lighting.Clear();
        Mod.Logger.Info($"{Prefix} STAGED {ShotFiles[file]}");
    }

    /// <summary>
    /// Puts the site back as the world generated it, so no shot inherits the tiles an earlier one built.
    /// The first call records it.
    /// </summary>
    private void RestoreSite()
    {
        const int halfWidth = 80;
        const int above = 60;
        const int below = 30;
        bool record = siteTiles == null;
        if (record)
        {
            siteTiles = new (TileTypeData, WallTypeData, LiquidData, TileWallWireStateData)[(halfWidth * 2 + 1) * (above + below + 1)];
            siteSurface = (int[])surface.Clone();
        }
        else
            siteSurface.CopyTo(surface, 0);
        int i = 0;
        for (int x = baseX - halfWidth; x <= baseX + halfWidth; x++)
        {
            for (int y = groundY - above; y <= groundY + below; y++, i++)
            {
                Tile tile = Main.tile[x, y];
                if (record)
                    siteTiles[i] = (tile.Get<TileTypeData>(), tile.Get<WallTypeData>(), tile.Get<LiquidData>(), tile.Get<TileWallWireStateData>());
                else
                    (tile.Get<TileTypeData>(), tile.Get<WallTypeData>(), tile.Get<LiquidData>(), tile.Get<TileWallWireStateData>()) = siteTiles[i];
            }
        }
    }

    /// <summary>Lists Hermes Boots in the mod's own config, as a player would in the accessory picker.</summary>
    private void ListHermesBoots()
    {
        ModConfig config = tweaks?.GetConfig("TweaksConfig");
        var list = config?.GetType().GetProperty("Accessories")?.GetValue(config) as List<ItemDefinition>;
        if (list == null)
        {
            Fail("TweaksForTerraria accessory list not found");
            return;
        }
        if (!list.Exists(entry => entry.Type == ItemID.HermesBoots))
            list.Add(new ItemDefinition(ItemID.HermesBoots));
        config.OnChanged();
    }

    /// <summary>Stands the player on the surface at an offset from the site centre and sets the camera.</summary>
    private void Stand(Player player, float shotZoom, float playerScreenFraction, int offsetTiles, float ground = 0.86f)
    {
        groundLine = ground;
        zoom = shotZoom;
        screenFraction = playerScreenFraction;
        int x = baseX + offsetTiles;
        player.position = new Vector2(x * 16f + 8f - player.width / 2f, SurfaceAt(x) * 16f - player.height);
        player.velocity = Vector2.Zero;
        player.fallStart = player.fallStart2 = (int)(player.position.Y / 16f);
        lastFloor = player.Bottom.Y;
    }

    private void Ambient(Player player)
    {
        Main.dayTime = true;
        Main.time = shotIndex is ShotStrike or ShotRink ? 41000.0 : 16200.0;
        Main.dayRate = 0.0;
        Main.raining = false;
        Main.maxRaining = 0f;
        Main.bloodMoon = false;
        Main.eclipse = false;
        Main.pumpkinMoon = false;
        Main.snowMoon = false;
        Main.invasionType = 0;
        Main.UIScale = 1f;
        Main.hideUI = shotIndex is ShotAmmo or ShotNinja or ShotSoapy or ShotHeader or ShotStrike or ShotSoapBar or ShotLauncher;
        player.statMana = player.statManaMax2;
        if (shotIndex != ShotNinja)
            player.statLife = player.statLifeMax2;
        for (int i = 0; i < Main.combatText.Length && shotIndex is not (ShotStrike or ShotRink); i++)
            Main.combatText[i].active = false;
        for (int i = 0; i < Main.popupText.Length; i++)
            Main.popupText[i].active = false;
    }

    private void KeepScene(Player player)
    {
        foreach (StagedNpc staged in stagedNpcs)
        {
            NPC npc = Main.npc[staged.Index];
            if (!npc.active)
                continue;
            if (shotIndex is ShotStrike or ShotRink)
                continue;
            npc.velocity = Vector2.Zero;
            npc.position = staged.Position;
            npc.direction = staged.Direction;
            npc.spriteDirection = staged.Direction;
            if (shotIndex is ShotAmmo or ShotLauncher)
                npc.life = npc.lifeMax;
        }
        if (shotIndex is ShotRink or ShotLauncher)
        {
            foreach (Item item in Main.item)
                item.active = false;
            InGameNotificationsTracker.Clear();
        }
        if (shotIndex == ShotRink)
        {
            foreach (StagedNpc staged in stagedNpcs)
            {
                NPC npc = Main.npc[staged.Index];
                if (npc.active && npc.immune[Main.myPlayer] > 0)
                    struckZombies.Add(staged.Index);
                npc.life = npc.lifeMax;
            }
        }
        // Idle shots keep the player exactly where the camera expects him.
        if (shotIndex is ShotTinkerer or ShotHorseshoe or ShotArmor or ShotStink or ShotConfig)
            player.velocity = Vector2.Zero;
    }

    // ---- shots ----

    private bool AmmoReady(Player player)
    {
        NPC target = Main.npc[stagedNpcs[0].Index];
        Aiming = true;
        AimPoint = target.Center;
        Use = timer >= 40;
        if (timer < 90 || !target.HasBuff(BuffID.Ichor))
            return false;
        foreach (Projectile shot in Main.projectile)
        {
            if (!shot.active || shot.owner != player.whoAmI || !shot.arrow || !InFrame(shot.Center, 0f))
                continue;
            if (Vector2.Distance(shot.Center, player.Center) > 70f && Vector2.Distance(shot.Center, target.Center) > 50f)
                return true;
        }
        return false;
    }

    private bool NinjaReady(Player player)
    {
        if (phase == 0)
        {
            // Back to the start line, unhurt, with every zombie in place.
            player.position = runStart;
            player.velocity = Vector2.Zero;
            player.immune = false;
            player.immuneTime = 0;
            player.dashDelay = 0;
            player.dashTime = 0;
            player.statLife = player.statLifeMax2;
            DashStep = -1;
            phase = 1;
            timer = 0;
            return false;
        }
        if (phase == 1)
        {
            if (timer >= 25)
            {
                DashStep = 0;
                phase = 2;
                timer = 0;
            }
            return false;
        }
        bool dashing = player.dashDelay < 0 && player.velocity.X > 5f;
        bool overlap = false;
        foreach (StagedNpc staged in stagedNpcs)
        {
            if (player.Hitbox.Intersects(Main.npc[staged.Index].Hitbox))
                overlap = true;
        }
        bool flicker = player.immuneAlpha is >= 25 and <= 100;
        if (dashing && overlap && player.immune && flicker && player.statLife == player.statLifeMax2 && InFrame(player.Center, 40f))
        {
            DashStep = -1;
            return true;
        }
        if (timer > 80)
        {
            attempt++;
            phase = 0;
            if (attempt > 40)
                Fail("the ninja dash never framed cleanly");
        }
        return false;
    }

    private void SpawnStrikeZombies(params int[] offsets)
    {
        stagedNpcs.Clear();
        foreach (NPC old in Main.npc)
            old.active = false;
        int lathered = ModContent.Find<ModBuff>("TweaksForTerraria", "Lathered").Type;
        foreach (int offset in offsets)
        {
            SpawnStaged(NPCID.Zombie, baseX + offset, -1, 50000);
            NPC npc = Main.npc[stagedNpcs[stagedNpcs.Count - 1].Index];
            npc.knockBackResist = 1f;
            npc.AddBuff(lathered, 3600);
        }
    }

    private bool StrikeReady(Player player)
    {
        Move = 1;
        if (player.Center.X > (baseX + 20) * 16f || timer > 600)
        {
            player.position = runStart;
            player.velocity = Vector2.Zero;
            timer = 0;
            SpawnStrikeZombies(-8, -1, 6, 13);
            return false;
        }
        bool struck = false;
        int visible = 0;
        foreach (StagedNpc staged in stagedNpcs)
        {
            NPC npc = Main.npc[staged.Index];
            if (npc.active && npc.immune[player.whoAmI] > 10 && Math.Abs(npc.velocity.X) > 3f && InFrame(npc.Center, 60f))
                struck = true;
            if (npc.active && InFrame(npc.Center, 60f))
                visible++;
        }
        return struck && visible >= 2 && player.velocity.X >= 6.5f && InFrame(player.Center, 60f);
    }

    /// <summary>Slick Soap Blocks for the floor and a short run of Slick Soap Platforms overhead.</summary>
    private void BuildRink(int from, int to)
    {
        int block = ModContent.Find<ModTile>("TweaksForTerraria", "SlickSoapBlock").Type;
        int platform = ModContent.Find<ModTile>("TweaksForTerraria", "SlickSoapPlatform").Type;
        // Trees and plants over the rink would break and drop loose wood across the frame.
        for (int x = from - 4; x <= to + 4; x++)
        {
            for (int y = groundY - 40; y < groundY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile && !Main.tileSolid[tile.TileType])
                    tile.HasTile = false;
            }
        }
        for (int x = from; x <= to; x++)
        {
            Tile floor = Main.tile[x, groundY];
            floor.HasTile = true;
            floor.TileType = (ushort)block;
            floor.Slope = SlopeType.Solid;
            floor.IsHalfBlock = false;
        }
        for (int x = from + 8; x <= to - 8; x++)
        {
            Tile ledge = Main.tile[x, groundY - 7];
            ledge.HasTile = true;
            ledge.TileType = (ushort)platform;
            ledge.Slope = SlopeType.Solid;
            ledge.IsHalfBlock = false;
        }
        WorldGen.RangeFrame(from - 2, groundY - 10, to + 2, groundY + 2);
    }

    private bool RinkReady(Player player)
    {
        Move = 1;
        if (player.Center.X > (baseX + 24) * 16f || timer > 900)
        {
            player.position = runStart;
            player.velocity = Vector2.Zero;
            player.ClearBuff(ModContent.Find<ModBuff>("TweaksForTerraria", "Momentum").Type);
            timer = 0;
            struckZombies.Clear();
            SpawnStrikeZombies(-18, -11, -4, 3, 10, 17);
            return false;
        }
        int struck = struckZombies.Count;
        int flying = 0;
        foreach (StagedNpc staged in stagedNpcs)
        {
            NPC npc = Main.npc[staged.Index];
            if (!npc.active)
                continue;
            if (npc.immune[player.whoAmI] > 10 && Math.Abs(npc.velocity.X) > 3f && InFrame(npc.Center, 60f))
                flying++;
        }
        bool momentum = player.HasBuff(ModContent.Find<ModBuff>("TweaksForTerraria", "Momentum").Type);
        return momentum && struck >= 3 && flying >= 1 && player.velocity.X >= 8f && InFrame(player.Center, 60f);
    }

    private bool LauncherReady(Player player)
    {
        NPC target = Main.npc[stagedNpcs[0].Index];
        Aiming = true;
        AimPoint = target.Center;
        Use = timer >= 30 && timer % 25 < 6;
        int shotType = ModContent.Find<ModProjectile>("TweaksForTerraria", "SoapBarShot").Type;
        foreach (Projectile shot in Main.projectile)
        {
            if (shot.active && shot.type == shotType && shot.owner == player.whoAmI && InFrame(shot.Center, 0f)
                && Vector2.Distance(shot.Center, player.Center) > 60f && Vector2.Distance(shot.Center, target.Center) > 24f)
                return true;
        }
        return false;
    }

    private bool SoapBarReady(Player player)
    {
        NPC target = Main.npc[stagedNpcs[1].Index];
        Aiming = true;
        AimPoint = target.Center;
        Use = timer >= 30 && timer % 40 < 6;
        int lathered = ModContent.Find<ModBuff>("TweaksForTerraria", "Lathered").Type;
        int bubbles = 0;
        foreach (Dust dust in Main.dust)
        {
            if (dust.active && dust.type is DustID.BubbleBurst_Blue or DustID.BubbleBurst_White && InFrame(dust.position, 0f))
                bubbles++;
        }
        bool all = true;
        foreach (StagedNpc staged in stagedNpcs)
            all &= Main.npc[staged.Index].HasBuff(lathered);
        return all && bubbles >= 8;
    }

    private bool SoapyReady(Player player)
    {
        // Run the whole level strip with the right key held; the boots build speed gradually, so the
        // shot waits for top speed with a trail of bubbles behind the player on screen.
        Move = 1;
        // Nothing may knock the runner off his stride.
        foreach (NPC npc in Main.npc)
            npc.active = false;
        if (player.Center.X > (baseX + 26) * 16f)
        {
            player.position = new Vector2((baseX - 40) * 16f, SurfaceAt(baseX - 40) * 16f - player.height);
            player.velocity = Vector2.Zero;
            timer = 0;
            return false;
        }
        int bubbles = 0;
        foreach (Dust dust in Main.dust)
        {
            if (dust.active && dust.type is DustID.BubbleBurst_Blue or DustID.BubbleBurst_White && InFrame(dust.position, 0f))
                bubbles++;
        }
        return timer > 30 && player.velocity.X >= 7.9f && player.velocity.Y == 0f && bubbles >= 8;
    }

    private bool TinkererReady(Player player)
    {
        int goblin = stagedNpcs[0].Index;
        bool open = Main.InReforgeMenu && player.talkNPC == goblin && Main.reforgeItem.type == ItemID.Meowmere;
        if (phase == 1 && !open)
        {
            // The game closed the menu again: say why, then open it afresh.
            Mod.Logger.Warn($"{Prefix} reforge menu closed: reforge={Main.InReforgeMenu} talk={player.talkNPC} item={Main.reforgeItem.type} dx={Math.Abs(player.Center.X - Main.npc[goblin].Center.X):0}");
            phase = 0;
            timer = 0;
        }
        if (phase == 0 && timer >= 40)
        {
            player.SetTalkNPC(goblin);
            Main.InReforgeMenu = true;
            Main.playerInventory = true;
            Main.reforgeItem.SetDefaults(ItemID.Meowmere);
            Mod.Logger.Info($"{Prefix} opened reforge menu with goblin {goblin}");
            phase = 1;
            timer = 0;
        }
        return phase == 1 && open && timer >= 90;
    }

    private bool HoverReady(Player player)
    {
        if (timer < 30)
            return false;
        Main.playerInventory = true;
        // Sweep the equipment column on the right of the inventory for the worn item; the tooltip then
        // opens to its left, over the pack, and leaves the slots visible.
        int column = hoverAttempt / 23;
        int row = hoverAttempt % 23;
        if (shotIndex == ShotHorseshoe)
            SetMouse(42 + HorseshoeSlot % 10 * 47, 45 + HorseshoeSlot / 10 * 47);
        else
            SetMouse(1590 - column * 20, 130 + row * 20);
        if (timer < 40)
            return false;
        bool worn = Main.HoverItem.type == hoverType && (shotIndex != ShotArmor || Main.HoverItem.wornArmor);
        if (worn)
        {
            if (hoverSettled == 0)
                hoverSettled = timer;
            return timer >= hoverSettled + 60;
        }
        hoverSettled = 0;
        if (timer % 6 == 0)
            hoverAttempt++;
        if (hoverAttempt > 8 * 23)
            Fail($"could not hover the worn item type {hoverType}");
        return false;
    }

    private bool StinkReady(Player player)
    {
        int index = player.FindBuffIndex(BuffID.Stinky);
        int time = index >= 0 ? player.buffTime[index] : 0;
        if (phase == 0)
        {
            // Drink two real potions, a short pause apart.
            Use = timer % 45 < 3 && timer >= 30;
            if (time >= 70000)
            {
                Use = false;
                phase = 1;
                timer = 0;
            }
            return false;
        }
        if (timer < 40)
            return false;
        // Buff icons sit 38 px apart; hover the Stinky one, which is not always first.
        SetMouse(48 + 38 * index, 92);
        return timer >= 100;
    }

    private bool ConfigReady()
    {
        if (phase == 0 && timer >= 40)
        {
            ModConfig config = tweaks?.GetConfig("TweaksConfig");
            if (config == null)
            {
                Fail("TweaksForTerraria config not found");
                return false;
            }
            config.Open(null, null, true, false);
            Mod.Logger.Info($"{Prefix} opened config UI");
            phase = 1;
            timer = 0;
        }
        return false;
    }

    private bool InFrame(Vector2 point, float margin)
    {
        Vector2 onScreen = (point - Main.screenPosition - new Vector2(Main.screenWidth, Main.screenHeight) / 2f) * zoom;
        return Math.Abs(onScreen.X) <= Main.screenWidth / 2f - margin && Math.Abs(onScreen.Y) <= Main.screenHeight / 2f - margin;
    }

    // ---- scene building ----

    /// <summary>A Unicorn charging across a Hallow meadow in full daylight.</summary>
    private void StageHallowDay(Player player)
    {
        HallowSite();
        Stand(player, 3f, 0.3f, -6);
        SpawnStaged(NPCID.Unicorn, baseX + 6, -1, 50000);
    }

    private void HallowSite()
    {
        for (int x = baseX - 50; x <= baseX + 50; x += 6)
        {
            for (int y = groundY - 24; y <= groundY + 12; y += 6)
                WorldGen.Convert(x, y, BiomeConversionID.Hallow, 4);
        }
        WorldGen.RangeFrame(baseX - 56, groundY - 30, baseX + 56, groundY + 18);
    }

    /// <summary>Cuts the natural ground between two columns to one level so a runner never meets a step.</summary>
    private void LevelRunway(int from, int to)
    {
        for (int x = from; x <= to; x++)
        {
            for (int y = groundY - 10; y < groundY; y++)
            {
                Tile tile = Main.tile[x, y];
                if (tile.HasTile && Main.tileSolid[tile.TileType])
                    tile.HasTile = false;
            }
            for (int y = groundY; y <= groundY + 4; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.HasTile = true;
                tile.TileType = y == groundY ? TileID.Grass : TileID.Dirt;
            }
            surface[x - surfaceLeft] = groundY;
        }
        WorldGen.RangeFrame(from - 2, groundY - 12, to + 2, groundY + 6);
    }

    private void SpawnStaged(int type, int tileX, int direction, int life, int liftTiles = 0)
    {
        float floor = SurfaceAt(tileX) * 16f - liftTiles * 16f;
        if (shotIndex == ShotTinkerer)
            floor = groundY * 16f;
        int index = NPC.NewNPC(new EntitySource_Misc("TweaksForTerrariaCapture"), tileX * 16 + 8, (int)floor - 20, type);
        NPC npc = Main.npc[index];
        npc.position = new Vector2(tileX * 16f + 8f - npc.width / 2f, floor - npc.height);
        npc.townNPC = type is NPCID.GoblinTinkerer or NPCID.Guide;
        npc.homeless = npc.townNPC;
        npc.lifeMax = life;
        npc.life = life;
        npc.knockBackResist = 0f;
        npc.direction = direction;
        npc.netUpdate = true;
        stagedNpcs.Add(new StagedNpc { Index = index, Position = npc.position, Direction = direction });
    }

    /// <summary>A timber hall that fills the frame: planked wall, floor, roof, furniture and light.</summary>
    private void BuildRoom()
    {
        const int half = 23;
        int ceiling = groundY - 19;
        int left = baseX - half - 1;
        int right = baseX + half + 1;
        for (int x = left - 2; x <= right + 2; x++)
        {
            for (int y = ceiling - 6; y <= groundY + 8; y++)
            {
                Tile tile = Main.tile[x, y];
                tile.ClearEverything();
                if (y > groundY)
                {
                    tile.HasTile = true;
                    tile.TileType = TileID.Dirt;
                }
                else if (x >= left && x <= right && y >= ceiling - 1)
                {
                    tile.WallType = WallID.Planked;
                }
            }
        }
        for (int x = left; x <= right; x++)
        {
            SetTile(x, groundY, TileID.WoodBlock);
            SetTile(x, ceiling - 1, TileID.WoodBlock);
            SetTile(x, ceiling - 2, TileID.WoodBlock);
            Tile roof = Main.tile[x, ceiling - 1];
            roof.WallType = WallID.None;
        }
        for (int y = ceiling - 2; y <= groundY; y++)
        {
            SetTile(left, y, TileID.WoodBlock);
            SetTile(right, y, TileID.WoodBlock);
        }
        WorldGen.RangeFrame(left - 2, ceiling - 6, right + 2, groundY + 8);

        int floor = groundY - 1;
        PlaceFurniture(TileID.Bookcases, -20, floor);
        PlaceFurniture(TileID.Bookcases, -17, floor);
        PlaceFurniture(TileID.Tables, -12, floor);
        PlaceFurniture(TileID.Chairs, -14, floor);
        PlaceFurniture(TileID.WorkBenches, -8, floor);
        PlaceFurniture(TileID.Lamps, 9, floor);
        PlaceFurniture(TileID.Beds, 13, floor);
        PlaceFurniture(TileID.Bookcases, 18, floor);
        PlaceFurniture(TileID.Tables, 21, floor);
        foreach (int offset in new[] { -19, -9, 0, 9, 19 })
            PlaceFurniture(TileID.Chandeliers, offset, ceiling);
        foreach (int offset in new[] { -22, -14, -5, 5, 14, 22 })
            WorldGen.PlaceTile(baseX + offset, groundY - 9, TileID.Torches, mute: true, forced: true);
        WorldGen.RangeFrame(left - 2, ceiling - 6, right + 2, groundY + 8);
    }

    private void PlaceFurniture(int type, int offsetX, int y)
    {
        if (!WorldGen.PlaceObject(baseX + offsetX, y, type, mute: true))
            Mod.Logger.Warn($"{Prefix} could not place tile {type} at offset {offsetX}");
    }

    private static void SetTile(int x, int y, int type)
    {
        Tile tile = Main.tile[x, y];
        tile.HasTile = true;
        tile.TileType = (ushort)type;
        tile.TileFrameX = 0;
        tile.TileFrameY = 0;
    }

    // The tinkerer hall is built on the flattened site, so everything stands on its floor.
    private int SurfaceAt(int x) => shotIndex == ShotTinkerer ? groundY : surface[Math.Clamp(x - surfaceLeft, 0, surface.Length - 1)];

    /// <summary>Picks the flattest stretch of natural, wooded grassland near spawn.</summary>
    private void FindForestSite()
    {
        const int reach = 30;
        const int core = 14;
        surfaceLeft = Math.Max(200, Main.spawnTileX - 800);
        int right = Math.Min(Main.maxTilesX - 200, Main.spawnTileX + 800);
        surface = new int[right - surfaceLeft + 1];
        for (int x = surfaceLeft; x <= right; x++)
            surface[x - surfaceLeft] = GrassSurface(x);
        foreach (bool strict in new[] { true, false })
        {
            int best = int.MinValue;
            for (int x = surfaceLeft + reach; x <= right - reach; x++)
            {
                int trees = 0;
                int coreLow = int.MaxValue, coreHigh = 0, low = int.MaxValue, high = 0, steepest = 0;
                bool grass = true;
                for (int dx = -reach; dx <= reach && grass; dx++)
                {
                    int y = surface[x + dx - surfaceLeft];
                    grass = y > 0;
                    if (!grass)
                        break;
                    low = Math.Min(low, y);
                    high = Math.Max(high, y);
                    if (dx > -reach)
                        steepest = Math.Max(steepest, Math.Abs(y - surface[x + dx - 1 - surfaceLeft]));
                    if (Math.Abs(dx) <= core)
                    {
                        coreLow = Math.Min(coreLow, y);
                        coreHigh = Math.Max(coreHigh, y);
                    }
                    if (Main.tile[x + dx, y - 1].HasTile && Main.tile[x + dx, y - 1].TileType == TileID.Trees)
                        trees++;
                }
                if (!grass || (strict && steepest > 1))
                    continue;
                int score = trees * 2 - (coreHigh - coreLow) * 6 - (high - low);
                if (score <= best)
                    continue;
                best = score;
                baseX = x;
                groundY = surface[x - surfaceLeft];
            }
            if (best != int.MinValue)
                return;
        }
        Fail("no wooded grassland near spawn");
    }

    /// <summary>The y of open-air grass in a column, or 0 when the surface there is anything else.</summary>
    private static int GrassSurface(int x)
    {
        for (int y = Main.spawnTileY - 60; y < Main.spawnTileY + 60; y++)
        {
            Tile tile = Main.tile[x, y];
            if (tile.LiquidAmount > 0 || tile.WallType != WallID.None)
                return 0;
            if (tile.HasTile && Main.tileSolid[tile.TileType])
                return tile.TileType == TileID.Grass ? y : 0;
        }
        return 0;
    }

    // ---- player and world state ----

    private static void Set(Player player, int slot, int type, int stack = 1)
    {
        player.inventory[slot].SetDefaults(type);
        player.inventory[slot].stack = stack;
    }

    private static void Wear(Player player, int helmet, int body, int legs)
    {
        player.armor[0].SetDefaults(helmet);
        player.armor[1].SetDefaults(body);
        player.armor[2].SetDefaults(legs);
    }

    /// <summary>A believable end-game pack: tools, potions, building blocks, bars and coins.</summary>
    private static void FillPack(Player player)
    {
        Set(player, 1, ItemID.Picksaw);
        Set(player, 2, ItemID.Pwnhammer);
        Set(player, 3, ItemID.MagicMirror);
        Set(player, 5, ItemID.GreaterHealingPotion, 28);
        Set(player, 6, ItemID.GreaterManaPotion, 15);
        Set(player, 7, ItemID.RecallPotion, 6);
        Set(player, 8, ItemID.Torch, 99);
        Set(player, 9, ItemID.Rope, 120);
        int[] stock = { ItemID.Wood, ItemID.StoneBlock, ItemID.DirtBlock, ItemID.GoldBar, ItemID.IronBar, ItemID.Gel, ItemID.Cobweb, ItemID.Silk, ItemID.Feather, ItemID.IronskinPotion, ItemID.SwiftnessPotion, ItemID.RegenerationPotion };
        int[] stacks = { 999, 999, 450, 36, 62, 99, 80, 24, 12, 7, 5, 4 };
        for (int i = 0; i < stock.Length; i++)
            Set(player, 10 + i * 2, stock[i], stacks[i]);
        Set(player, 52, ItemID.GoldCoin, 62);
        Set(player, 53, ItemID.PlatinumCoin, 3);
    }

    private static void ClearEntities()
    {
        foreach (NPC npc in Main.npc) npc.active = false;
        foreach (Item item in Main.item) item.active = false;
        foreach (Projectile projectile in Main.projectile) projectile.active = false;
        foreach (Gore gore in Main.gore) gore.active = false;
        foreach (Dust dust in Main.dust) dust.active = false;
    }

    private static void ClearPlayer(Player player)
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
        player.dashDelay = 0;
        player.dashTime = 0;
        player.SetTalkNPC(-1);
    }

    private static void SetMouse(int x, int y)
    {
        Main.mouseX = x;
        Main.mouseY = y;
        PlayerInput.MouseX = x;
        PlayerInput.MouseY = y;
    }

    // ---- saving ----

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
        if (shotIndex == ShotConfig && phase == 1 && !waitingForSave && !done)
        {
            // The open config pauses a single-player game and stops PostUpdateEverything, so the shot counts drawn frames.
            SetMouse(-50, -50);
            if (++configFrames >= 60)
            {
                configFrames = 0;
                waitingForSave = true;
            }
            return;
        }
        if (!waitingForSave || done)
            return;
        string name = ShotFiles[shotIndex];
        try
        {
            if (shotIndex == ShotHeader)
                DrawTitle();
            SaveScreenshot(Path.Combine(captureDir, name));
        }
        catch (Exception exception)
        {
            Fail($"could not save {name}: {exception}");
            return;
        }
        Mod.Logger.Info($"{Prefix} SAVED {name}");
        waitingForSave = false;
        shotIndex = -1;
        Scripted = false;
        if (Main.InGameUI.IsVisible)
            Main.InGameUI.SetState(null);
        if (++savedCount < order.Length)
            return;
        done = true;
        if (unclear > 0)
        {
            Mod.Logger.Error($"{Prefix} FAIL {unclear} shot(s) never reached a clean composition");
            Main.instance.Exit();
            return;
        }
        Mod.Logger.Info($"{Prefix} DONE");
        Main.instance.Exit();
    }

    /// <summary>Sets the mod's name in the game's own title font over the header scene.</summary>
    private static void DrawTitle()
    {
        Main.spriteBatch.Begin();
        Utils.DrawBorderStringBig(Main.spriteBatch, "Tinkerer's Tweaks", new Vector2(520f, 370f), Color.White, 2.2f, 0.5f, 0.5f);
        Utils.DrawBorderStringBig(Main.spriteBatch, "Eight switchable gameplay tweaks", new Vector2(520f, 450f), new Color(255, 240, 160), 0.8f, 0.5f, 0.5f);
        Main.spriteBatch.End();
    }

    private static void SaveScreenshot(string path)
    {
        GraphicsDevice graphics = Main.instance.GraphicsDevice;
        int width = graphics.PresentationParameters.BackBufferWidth;
        int height = graphics.PresentationParameters.BackBufferHeight;
        var data = new Color[width * height];
        graphics.GetBackBufferData(data);
        using var texture = new Texture2D(graphics, width, height);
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

/// <summary>Plays the scripted controls of the current shot, as a player at the keyboard would.</summary>
public class CapturePlayer : ModPlayer
{
    public override void SetControls()
    {
        if (!CaptureSystem.Scripted)
            return;
        if (CaptureSystem.Use)
            Player.controlUseItem = true;
        if (CaptureSystem.Move > 0)
            Player.controlRight = true;
        else if (CaptureSystem.Move < 0)
            Player.controlLeft = true;
        if (CaptureSystem.DashStep >= 0)
        {
            // Double-tap right: press, release for one tick, press again and hold.
            int step = CaptureSystem.DashStep++;
            if (step != 1 && step < 40)
                Player.controlRight = true;
            if (step >= 40)
                CaptureSystem.DashStep = -1;
        }
    }

    public override bool PreItemCheck()
    {
        if (CaptureSystem.Scripted && CaptureSystem.Aiming)
        {
            Main.mouseX = (int)(CaptureSystem.AimPoint.X - Main.screenPosition.X);
            Main.mouseY = (int)(CaptureSystem.AimPoint.Y - Main.screenPosition.Y);
        }
        return true;
    }
}
