# Terraria Tweaks

Seven gameplay changes for [tModLoader](https://tmodloader.net) on Terraria 1.4.4 in one mod: Master Ninja Gear dash i-frames, preserved ammo effects on converted shots, tiered Goblin Tinkerer reforges, Lucky Horseshoe accessories, the Greater Stink Potion, the optional Galebound ranger armor set and slippery Soapy Boots. Each has its own config section and a switch to turn it off.

[![CI](https://github.com/cjber/terraria-tweaks/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/terraria-tweaks/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/terraria-tweaks)](https://github.com/cjber/terraria-tweaks/releases)

![Shadowflame Bow firing Ichor Arrows at a Unicorn in the Hallow](docs/screenshots/ammo-effects.png)

A Shadowflame Bow firing Ichor Arrows at a Unicorn in the Hallow. The arrows keep the bow's Shadowflame, and the Ichor they carry lands with it and tints the Unicorn yellow.

## Install

Requires tModLoader for Terraria 1.4.4.

- **Release:** download `terraria-tweaks.tmod` from [Releases](https://github.com/cjber/terraria-tweaks/releases), copy it into your tModLoader `Mods` folder and enable **Terraria Tweaks** in Workshop > Manage Mods.
- **From source:** clone this repo, install the .NET 8 SDK, run `scripts/gate.sh` (set `TML_DIR` if tModLoader is not at the default Steam path), then copy `dist/terraria-tweaks.tmod` into `Mods` and enable it.

## Quickstart

1. Enable Terraria Tweaks, enter a world and open Settings > Mod Configuration > Terraria Tweaks.
2. Each feature has a heading and a switch. Leave everything on for the defaults, or turn off what you do not want; changes apply when you save.
3. On a multiplayer world the host's settings apply to everyone and reach clients on join.

![The Terraria Tweaks settings screen with feature sections](docs/screenshots/config.png)

The grouped settings screen.

## Master Ninja Gear dash i-frames

![Ninja gear dash passing through a row of zombies while flickering](docs/screenshots/ninja-dash.png)

A Master Ninja Gear dash through a row of zombies: the player flickers with i-frames and takes no damage.

The Master Ninja Gear dash grants invincibility frames from its first frame. Enemy contact, projectiles and other damage do nothing during the window, and the player flickers like after any other hit. The window is 20 ticks by default, set from 5 to 60 ticks (60 ticks is one second).

The gear works in any vanilla or modded accessory slot. Two optional settings also grant the i-frames on the Tabi dash or other equipped dashes while wearing a triggering accessory; both are off by default. The gear's dodge chance and other dash behaviour stay vanilla, and mounted dashes grant nothing.

## Converted ammo effects

Converting bows and guns such as the Marrow, Ice Bow, Shadowflame Bow, Blood Rain Bow, Pulse Bow and Pew-matic Horn replace the ammo's projectile and normally drop its other effects. This carries them onto the converted shot:

- Debuffs from Flaming, Frostburn, Cursed, Ichor, Venom, Nano and Golden arrows and bullets.
- Piercing from Unholy Arrow, Jester's Arrow, Meteor Shot, High Velocity Bullet, Bone Arrow, Luminite Arrow and Luminite Bullet, including infinite piercing and Luminite Bullet damage decay.
- Bouncing and homing from Chlorophyte Arrow, Nano Bullet and Chlorophyte Bullet, with homing aimed ahead of moving targets.
- Impact effects: Explosive Bullet and Hellfire Arrow explosions, Crystal Bullet shards, Holy Arrow stars and the Luminite Arrow trail.

Settings switch the feature off or turn off debuffs, piercing, bouncing and homing, and impact effects separately. Shots that already fire the ammo's own projectile are unchanged; modded converting weapons work when they fire a different projectile with the ammo's item source.

## Goblin Tinkerer prefixes

Goblin Tinkerer reforges roll from a pool that opens with world progression. A fresh world has 45 of 84 vanilla prefixes: drawbacks and small bonuses such as Keen, Quick, Light and Jagged. Any pre-hardmode boss opens 64, adding Savage, Sighted, Rapid and Murderous. The Wall of Flesh opens 74, adding Superior, Deadly, Ruthless, Celestial and Lucky. Any Mechanical Boss or later boss, including Queen Slime, opens all 84, adding Godly, Demonic, Legendary, Unreal, Mythical, Warding, Menacing and Violent. Settings shift the tier from -3 to 3, toggle modded prefixes, chat and the readout, or switch the feature off.

A readout beside the reforge menu shows the tier and available vanilla prefix count, and chat announces the first opening at a new tier. Only Goblin Tinkerer reforge rolls are filtered; natural loot rolls and other paths stay vanilla. Prefixes from other mods are allowed by default.

![Reforging a Meowmere at the Goblin Tinkerer with the tier readout and chat announcement](docs/screenshots/tinkerer-prefixes.png)

Reforging a Meowmere at the Goblin Tinkerer with the tier readout and chat announcement.

## Lucky Horseshoe accessories

Add accessories in the config to give them the Lucky Horseshoe's luck and, if you want, its fall damage immunity. Vanilla and modded accessories both appear in the picker. Turn on Grant every accessory to cover the whole game, and use the exclusion list to skip any you do not want. The luck uses the vanilla flag, so it does not stack with a real Lucky Horseshoe or several listed accessories, and is shared with nearby teammates. Each granting accessory shows a tooltip line unless turned off.

![Hermes Boots in the inventory with the Lucky Horseshoe tooltip line](docs/screenshots/horseshoe-accessories.png)

Hermes Boots with the added Lucky Horseshoe tooltip line.

Settings switch the feature off and toggle fall immunity and the tooltip line. Other mods can register accessories without a hard dependency:

```csharp
if (ModLoader.TryGetMod("TerrariaTweaks", out Mod tweaks))
    tweaks.Call("AddAccessory", ModContent.ItemType<MyLuckyCharm>(), true);
```

Commands are `AddAccessory` (item type and optional fall immunity), `RemoveAccessory`, `GrantsLuck` and `GrantsFallImmunity`. Names ignore case; bad arguments throw an `ArgumentException` naming the problem.

## Greater Stink Potion

A Greater Stink Potion grants Stinky for 10 minutes by default, against 4 minutes for the vanilla Stink Potion. Craft it from 1 Stink Potion, 1 Deathweed and 1 Fallen Star at a Placed Bottle or Alchemy Table; an Alchemy Table also turns 3 Stink Potions, 2 Deathweed and 2 Fallen Stars into 3. Generated Gold Chests have a 1 in 6 chance to contain one.

Drinking either Stink Potion while Stinky is active adds to the time left instead of resetting it, up to 30 minutes by default. A chat line reports the new total unless turned off, the Stinky buff tooltip shows the time left and cap, and both potion tooltips mention the cap.

![Stinky active for 20 minutes with a chat message showing the stacked time](docs/screenshots/greater-stink-potion.png)

Two Greater Stink Potions stacked to 20 minutes of Stinky, with the chat line showing the total.

Settings switch the feature off, toggle stacking and chat, set the cap (10 to 120 minutes) and potion duration (5 to 60 minutes). Turning it off stops the potion being used, hides its recipes, stops it being added to chests in new worlds, and leaves the vanilla Stinky reapply rule.

## Galebound ranger armor

An optional end-game ranger set with no stealth mode, stealth bar or crouch bonus; bonuses apply even while moving. Galebound Helmet (20 defense) gives +12% ranged damage and +8% ranged critical strike chance. Breastplate (22 defense) gives +10% ranged damage, +5% ranged critical strike chance and a 20% chance not to consume ammo. Leggings (18 defense) give +8% ranged damage and +10% movement speed. The full set adds +12% ranged damage and +5% ranged critical strike chance, for 60 defense, +42% ranged damage, +18% ranged critical strike chance, the ammo chance and +10% speed.

Craft the pieces at an Ancient Manipulator from Luminite Bars and Vortex Fragments, or exchange the matching Vortex piece there. Settings switch the feature off and toggle the set bonus, ammo conservation and movement speed bonus. Turning it off hides recipes and stops bonuses; vanilla armor, Vortex armor and stealth are untouched.

![The full Galebound set worn with the breastplate tooltip showing the set bonus](docs/screenshots/galebound-armor.png)

The full Galebound set with a Vortex Beater and the breastplate tooltip.

## Soapy Boots

![A runner in Soapy Boots at speed leaving a trail of bubbles](docs/screenshots/soapy-boots.png)

Soapy Boots at speed, with the bubble trail behind.

Slippery, momentum-driven boots. You start from a standstill, build up to top speed over a couple of seconds and keep sliding when you let go of the movement keys. Craft **Soapy Boots** at a Work Bench from 15 Gel, 5 Silk and 1 Bottled Water, equip them in an accessory slot and hold left or right; the Stopwatch shows your speed.

| Accessory | Top speed | Acceleration | Braking | How it feels |
| --- | --- | --- | --- | --- |
| **Soapy Boots** | 40 mph | 0.06 px/tick^2 | 0.06 px/tick^2 | Builds speed over about 2.2 seconds and slides about 33 tiles when you let go. |
| **Grippy Soapy Boots** | 40 mph | 0.08 px/tick^2 | 0.14 px/tick^2 | Accelerates faster and brakes much harder, cutting the slide to about 14 tiles. |
| **Turbo Soapy Boots** | 50 mph | 0.12 px/tick^2 | 0.05 px/tick^2 | Reaches 50 mph quickly and slides about 62 tiles when stopping. |

Upgrade at a Tinkerer's Workshop: Grippy Soapy Boots from 1 Soapy Boots, 10 Cobweb and 3 Silk, Turbo Soapy Boots from 1 Soapy Boots, 5 Feather and 1 Swiftness Potion. Throwing either upgrade into Shimmer gives back Soapy Boots, so you can try the other branch. Pushing the other way brakes first and then builds speed in the new direction, and equipping several tiers uses the best one.

The boots drive movement on foot. Mounts, grapples, ropes, liquids, Shimmer, movement debuffs, sitting, sleeping and crowd control keep their normal handling. Running at speed leaves small bubbles, and letting go at speed starts a slide with a soft splash.

Settings switch the feature off, scale top speed and braking from 0.5 to 2.0 and toggle the bubble effects. Turning it off stops the boots driving movement and hides their recipes; boots you already own stay as plain accessories.

## Compatibility

Works in singleplayer and multiplayer with tModLoader for Terraria 1.4.4; install it on the host and every client. All settings are server-side, so the host's settings apply to everyone and reach clients on join. The mod adds items only for the Greater Stink Potion, Galebound set and Soapy Boots and stores no world data, so worlds load after uninstalling it.

## Development

```bash
dotnet run --project tests   # pure rules, no tModLoader needed
scripts/gate.sh              # format check, tests, mod build into dist/
scripts/smoke.sh             # headless server load and behaviour checks
scripts/capture.sh           # Xvfb client captures on a fresh fixed-seed world
python3 scripts/make_icon.py # rebuild the icons from the pixel grid
```

The build needs a local tModLoader install (`TML_DIR` overrides the Steam path) and fails when missing. CI installs the pinned tModLoader from `scripts/tml-version.txt`, runs the gate and smoke check, and uploads `dist/terraria-tweaks.tmod`. The capture helper in `tests/capture/TerrariaTweaksCapture/` is test-only.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
