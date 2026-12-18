# Changelog

All notable changes to this project are documented here, in [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) form.

## [Unreleased]

- Slide Strike: running into an enemy at 25 mph or faster in Soapy Boots hits it for damage and knockback that grow with speed.
- Soap Bar: a thrown item that lathers the enemy it hits and enemies near it. Lathered enemies take 25% more Slide Strike damage and fly twice as far.
- New icon drawn from the Soap Bar.

### Added

- Soapy Boots, Grippy Soapy Boots and Turbo Soapy Boots, slippery boots that build speed gradually to 40 or 50 mph and slide when you let go, with Work Bench and Tinkerer's Workshop recipes and Shimmer recycling back to Soapy Boots.
- Soapy Boots settings: a feature switch, top speed and braking multipliers from 0.5 to 2.0, and a bubble effects toggle.
- Bubble trail of larger blue and white bubbles while running at speed, and a soft splash with bubbles when a slide starts.

### Changed

- The mod icon is now a diagonal spanner.

## [1.0.0] - 2026-12-17

### Added

- One server-side config with a section per feature and a switch to turn each feature off.
- Master Ninja Gear dash i-frames with the configurable 5 to 60 tick window, optional Tabi and other-dash settings, and modded accessory slot support.
- Converted ammo effects: debuffs, piercing, bounces, homing with target lead, explosions, crystal shards, Holy Arrow stars and Luminite trails, with per-category switches.
- Tiered Goblin Tinkerer reforges with four progression tiers, prefix readout, chat announcement, modded prefix toggle and tier shift.
- Lucky Horseshoe accessory list with every-accessory option, exclusion list, tooltip toggle, fall immunity toggle and the Mod.Call API.
- Greater Stink Potion with duration stacking, configurable duration and cap, chat announcement, two recipes and Gold Chest loot.
- Optional Galebound ranger armor set with direct and Vortex exchange recipes and set bonus, ammo conservation and movement speed toggles.
- Headless server smoke check, pure unit tests and Xvfb captures.
