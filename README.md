![Tinkerer's Tweaks](media/header.png)

Eight gameplay changes for Terraria in one mod, from dash i-frames and kept ammo effects to slippery Soapy Boots and a Slick Soap rink. Every tweak has its own switch in one server-side config.

[![CI](https://github.com/cjber/terraria-tweaks/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/terraria-tweaks/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/terraria-tweaks)](https://github.com/cjber/terraria-tweaks/releases)

![A runner in Turbo Soapy Boots ramming a lathered zombie at dusk](docs/screenshots/slide-strike.png)

## Install

Requires tModLoader for Terraria 1.4.4.

- **Release:** download `tweaks-for-terraria.tmod` from [Releases](https://github.com/cjber/terraria-tweaks/releases), copy it into your tModLoader `Mods` folder and enable **Tinkerer's Tweaks** in Workshop > Manage Mods.
- **From source:** clone this repo, install the .NET 8 SDK, run `scripts/gate.sh` (set `TML_DIR` if tModLoader is not at the default Steam path), then copy `dist/tweaks-for-terraria.tmod` into `Mods` and enable it.

## Quickstart

1. Enable Tinkerer's Tweaks, enter a world and open Settings > Mod Configuration > Tinkerer's Tweaks.
2. Each feature has a heading and a switch. Leave everything on for the defaults, or turn off what you do not want; changes apply when you save.
3. On a multiplayer world the host's settings apply to everyone and reach clients on join.

## Slide Strike

Run fast in Soapy Boots and the boots hit back. At 25 mph or faster, touching an enemy deals damage and knockback that grow with your speed: 10 damage at 25 mph, 28 at 40 mph and 40 at 50 mph. Each enemy can be struck once every 20 ticks, and a setting scales the damage from 0.5 to 2.0.

## Soap Bar and Lathered

Craft 10 Soap Bars at a Work Bench from 5 Gel, 1 Silk and 1 Bottled Water, then throw them. The bar lathers the enemy it hits and every enemy within 64 pixels for 10 seconds. Lathered enemies take 25% more Slide Strike damage and twice the knockback.

![A Soap Bar bursting on a group of zombies in a forest](docs/screenshots/soap-bar.png)

A thrown Soap Bar bursts on the first zombie and lathers the two behind it.

## Soapy Boots

Slippery boots that build speed from a standstill and keep you sliding when you let go. Craft them at a Work Bench from 15 Gel, 5 Silk and 1 Bottled Water, equip them and hold left or right. The Stopwatch shows your speed.

- **Soapy Boots:** reach 40 mph and slide about 33 tiles.
- **Grippy Soapy Boots:** the same top speed with harder braking, a slide of about 14 tiles. Upgrade with 1 Soapy Boots, 10 Cobweb and 3 Silk at a Tinkerer's Workshop.
- **Turbo Soapy Boots:** reach 50 mph and slide about 62 tiles. Upgrade with 1 Soapy Boots, 5 Feather and 1 Swiftness Potion.

Throw an upgrade into Shimmer to get Soapy Boots back. The boots drive movement on foot only; mounts, grapples, liquids and crowd control behave as usual.

![A runner in Soapy Boots at speed leaving a trail of bubbles](docs/screenshots/soapy-boots.png)

Soapy Boots at speed, with the bubble trail behind.

## Suds Rink

Slick Soap turns a floor into a rink. Craft 10 Slick Soap Blocks at a Work Bench from 5 Soap Bars and 10 Stone Blocks, then craft 2 Slick Soap Platforms from 1 block. While you stand on Slick Soap in Soapy Boots you build speed twice as fast, and enemies on it keep Lathered and slide when hit.

Every Slide Strike on a different enemy within 3 seconds adds a stack of Momentum, up to 5. Each stack adds 4% Slide Strike damage and 2 mph of top speed, and after 3 seconds without a strike, stacks fall one at a time, a second apart.

![A runner in Turbo Soapy Boots chaining Slide Strikes across a Slick Soap rink with Momentum active](docs/screenshots/suds-rink.png)

Turbo Soapy Boots on a Slick Soap rink, with Momentum building as the zombies fly.

The Soap Bar Launcher fires Soap Bars as ammo. Craft it at a Mythril Anvil from 12 Hallowed Bars and 20 Soap Bars. Each shot lathers what it hits and bounces once off Slick Soap.

![The Soap Bar Launcher firing a bar at lathered zombies on Slick Soap](docs/screenshots/soap-launcher.png)

A Soap Bar Launcher shot flying at zombies on Slick Soap.

## Master Ninja Gear dash i-frames

The Master Ninja Gear dash grants invincibility frames from its first frame, so contact and attacks do nothing while the window lasts. The window is 20 ticks by default, set from 5 to 60. Two optional settings extend it to the Tabi and other dashes.

![Ninja gear dash passing through a row of zombies while flickering](docs/screenshots/ninja-dash.png)

A Master Ninja Gear dash through a row of zombies: the player flickers with i-frames and takes no damage.

## Converted ammo effects

Converting weapons such as the Marrow, Ice Bow, Shadowflame Bow and Pulse Bow replace the ammo's projectile and normally drop its other effects. This carries them onto the new shot:

- Debuffs from Flaming, Frostburn, Cursed, Ichor, Venom, Nano and Golden ammo.
- Piercing from Unholy, Jester's, Bone and Luminite ammo, Meteor Shot and High Velocity Bullets.
- Bouncing and homing from Chlorophyte and Nano ammo.
- Explosions, shards, stars and trails from Explosive, Crystal, Hellfire, Holy and Luminite ammo.

![Shadowflame Bow firing Ichor Arrows at a Unicorn in the Hallow](docs/screenshots/ammo-effects.png)

A Shadowflame Bow turns Ichor Arrows into Shadowflame arrows, and they still apply Ichor, tinting the Unicorn yellow.

## Goblin Tinkerer prefixes

Reforges roll from a pool that opens with world progression. A fresh world offers 45 of 84 vanilla prefixes, any early boss opens 64, the Wall of Flesh opens 74 and a Mechanical Boss opens all 84. A readout beside the reforge menu shows the tier, and settings shift it from -3 to 3.

![Reforging a Meowmere at the Goblin Tinkerer with the tier readout and chat announcement](docs/screenshots/tinkerer-prefixes.png)

Reforging a Meowmere with the tier readout and chat announcement.

## Lucky Horseshoe accessories

List any vanilla or modded accessory in the config to give it the Lucky Horseshoe's luck and, if you want, its fall damage immunity. Grant every accessory covers the whole game, and an exclusion list skips the ones you do not want. Other mods can register accessories through `Mod.Call`: `AddAccessory`, `RemoveAccessory`, `GrantsLuck` and `GrantsFallImmunity`.

![Hermes Boots in the pack with the Lucky Horseshoe tooltip line](docs/screenshots/horseshoe-accessories.png)

Hermes Boots in the pack with the added Lucky Horseshoe tooltip line.

## Greater Stink Potion

Grants Stinky for 10 minutes against 4 for the vanilla potion. Craft it from 1 Stink Potion, 1 Deathweed and 1 Fallen Star, or find one in a Gold Chest. Drinking while Stinky adds to the time left, up to 30 minutes by default.

![Stinky active for 20 minutes with a chat message showing the stacked time](docs/screenshots/greater-stink-potion.png)

Two Greater Stink Potions stacked to 20 minutes of Stinky.

## Galebound ranger armor

An optional end-game ranger set with no stealth mode: every bonus applies while moving. The full set gives 60 defense, +42% ranged damage, +18% ranged critical strike chance, a 20% chance not to consume ammo and +10% movement speed. Craft the pieces at an Ancient Manipulator from Luminite Bars and Vortex Fragments.

![The full Galebound set worn with the breastplate tooltip showing the set bonus](docs/screenshots/galebound-armor.png)

The full Galebound set with the breastplate tooltip.

## One config for every tweak

Each tweak has its own heading and switch under Settings > Mod Configuration > Tinkerer's Tweaks. Turn off what you do not want; the rest keep working.

![The Tinkerer's Tweaks settings screen with feature sections](docs/screenshots/config.png)

The grouped settings screen.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Built for tModLoader on Terraria 1.4.4. Works in singleplayer and multiplayer; install it on the host and every client. Settings are server-side, so the host's choices apply to everyone. The mod saves no world data, so worlds load after uninstalling it.

## Development

```bash
dotnet run --project tests   # pure rules, no tModLoader needed
scripts/gate.sh              # format check, tests, mod build into dist/
scripts/smoke.sh             # headless server load and behaviour checks
scripts/capture.sh           # Xvfb client captures on a fresh fixed-seed world
python3 scripts/make_art.py  # redraw the item, projectile and buff art
python3 scripts/make_icon.py # rebuild the icons from the Soap Bar sprite
```

The build needs a local tModLoader install (`TML_DIR` overrides the Steam path) and fails when missing. CI installs the pinned tModLoader from `scripts/tml-version.txt`, runs the gate and smoke check, and uploads `dist/tweaks-for-terraria.tmod`. The capture helper in `tests/capture/TweaksForTerrariaCapture/` is test-only.

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/terraria-tweaks/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
