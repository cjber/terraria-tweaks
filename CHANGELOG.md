# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

## [1.2.0] - 2026-12-30

### Added

- Machine translations for French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish.
- The Stinky tooltip and stacking message use Terraria's abbreviations for minutes and seconds in your language.

## [1.1.1] - 2026-12-21

### Fixed

- The Galebound set bonus tooltip no longer repeats the set label.

### Changed

- The mod is now named Tinkerer's Tweaks. Only the display name changed: the internal name, `.tmod` file name and settings file are the same, so existing worlds and settings keep working.

## [1.1.0] - 2026-12-18

### Changed

- The mod's internal name is now TweaksForTerraria so it can be published to the Steam Workshop. The display name stays Terraria Tweaks. Settings saved under the old name are not carried over, and the Mod.Call API is reached with `ModLoader.TryGetMod("TweaksForTerraria", ...)`.

### Added

- A 480x480 Workshop icon.
- Suds Rink, a build-and-fight system around Soapy Boots, with a "Suds Rink" settings section:
  - Slick Soap Blocks (5 Soap Bars and 10 Stone Blocks make 10) and Slick Soap Platforms. Soapy Boots speed up twice as fast on them and never brake while you hold a direction. Non-boss enemies standing on them stay Lathered and slide when hit.
  - Momentum: each Slide Strike on a different enemy builds a stack, up to 5. Each stack adds 4% Slide Strike damage and 2 mph top speed, and stacks fall one at a time after 3 seconds without a strike. The buff shows the stack count.
  - The Soap Bar Launcher, a Hardmode ranged weapon crafted from 12 Hallowed Bars and 20 Soap Bars at a Mythril or Orichalcum Anvil. It fires Soap Bars for 30 damage, lathers what it hits and bounces once off Slick Soap.

## [1.0.0] - 2026-12-18

### Added

- One server-side config with a section per feature and a switch to turn each feature off.
- Master Ninja Gear dash i-frames with the configurable 5 to 60 tick window, optional Tabi and other-dash settings, and modded accessory slot support.
- Converted ammo effects: debuffs, piercing, bounces, homing with target lead, explosions, crystal shards, Holy Arrow stars and Luminite trails, with per-category switches.
- Tiered Goblin Tinkerer reforges with four progression tiers, prefix readout, chat announcement, modded prefix toggle and tier shift.
- Lucky Horseshoe accessory list with every-accessory option, exclusion list, tooltip toggle, fall immunity toggle and the Mod.Call API.
- Greater Stink Potion with duration stacking, configurable duration and cap, chat announcement, two recipes and Gold Chest loot.
- Optional Galebound ranger armor set with direct and Vortex exchange recipes and set bonus, ammo conservation and movement speed toggles.
- Slide Strike: running into an enemy at 25 mph or faster in Soapy Boots hits it for damage and knockback that grow with speed.
- Soap Bar: a thrown item that lathers the enemy it hits and enemies near it. Lathered enemies take 25% more Slide Strike damage and fly twice as far.
- Soapy Boots, Grippy Soapy Boots and Turbo Soapy Boots, slippery boots that build speed gradually to 40 or 50 mph and slide when you let go, with Work Bench and Tinkerer's Workshop recipes and Shimmer recycling back to Soapy Boots.
- Soapy Boots settings: a feature switch, top speed and braking multipliers from 0.5 to 2.0, and a bubble effects toggle.
- Bubble trail of larger blue and white bubbles while running at speed, and a soft splash with bubbles when a slide starts.

