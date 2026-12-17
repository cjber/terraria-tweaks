# Terraria Tweaks

Seven small Terraria changes in one mod, each in its own section of a single config. Turn on the ones you want and switch off the rest under Settings > Mod Configuration > Terraria Tweaks.

## Master Ninja Gear dash i-frames

The Master Ninja Gear dash grants brief invincibility frames from the first frame of the dash. Enemy contact and attacks do nothing while the window lasts, and the player flickers like after any other hit. The window is 20 ticks by default and can be set from 5 to 60 ticks. It works from any vanilla or modded accessory slot.

Two optional settings also grant the i-frames on the Tabi dash, or on other equipped dashes while wearing a triggering accessory. Both are off by default. The gear's separate dodge chance is unchanged.

## Converted ammo effects

Converting bows and guns such as the Marrow, Ice Bow, Shadowflame Bow, Blood Rain Bow, Pulse Bow and Pew-matic Horn replace the ammo's projectile but normally drop the rest of its effects. This keeps them:

- Debuffs: Flaming Arrow, Frostburn Arrow, Cursed Arrow and Bullet, Ichor Arrow and Bullet, Venom Arrow and Bullet, Nano Bullet and Golden Bullet.
- Piercing: Unholy Arrow, Jester's Arrow, Meteor Shot, High Velocity Bullet, Bone Arrow, Luminite Arrow and Bullet.
- Bouncing and homing: Chlorophyte Arrow, Nano Bullet and Chlorophyte Bullet. Homing shots lead moving targets.
- Impact effects: Explosive Bullet and Hellfire Arrow explosions, Crystal Bullet shards, Holy Arrow stars and the Luminite Arrow trail.

The settings switch the whole feature off or turn off debuffs, piercing, bouncing and homing, and impact effects separately. Shots that already fire the ammo's own projectile are left alone.

## Goblin Tinkerer prefixes

Goblin Tinkerer reforges roll from a prefix pool that opens with world progression:

- Early Game: a fresh world, 45 of 84 vanilla prefixes. Drawbacks and small bonuses such as Keen, Quick, Light and Jagged can roll.
- Pre-Hardmode: after any pre-hardmode boss, 64 of 84. Savage, Sighted, Rapid and Murderous join.
- Hardmode: after the Wall of Flesh, 74 of 84. Superior, Deadly, Ruthless, Celestial and Lucky join.
- Mechanical Bosses: after any Mechanical Boss or later boss, including Queen Slime, all 84. Godly, Demonic, Legendary, Unreal, Mythical, Warding, Menacing and Violent join.

A readout beside the reforge menu shows the current tier and how many vanilla prefixes are available. The first time the menu opens at a new tier, the mod announces it in chat. Natural loot rolls and other prefix paths stay vanilla. Prefixes from other mods still roll by default.

Settings switch the feature or readout off, toggle the chat announcement and modded prefixes, and shift the tier from -3 to 3 so prefixes open sooner or are held back.

## Lucky Horseshoe accessories

List any accessory in the config to give it the Lucky Horseshoe's luck and, if you want, its fall damage immunity. Vanilla and modded accessories appear in the picker. Hermes Boots, for example, then show a tooltip line and raise luck by 0.05 while equipped.

Turn on Grant every accessory to cover the whole game, and use the exclusion list for any you want to leave out. The luck uses the vanilla Lucky Horseshoe flag, so it does not stack with a real horseshoe or with several listed accessories, and it is shared with nearby teammates like the vanilla item.

The feature has its own switch, a fall immunity toggle and a tooltip toggle. Other mods can register accessories through the Mod.Call API with no hard dependency:

```csharp
if (ModLoader.TryGetMod("TerrariaTweaks", out Mod tweaks))
    tweaks.Call("AddAccessory", ModContent.ItemType<MyLuckyCharm>(), true);
```

The commands are `AddAccessory` (item type and optional fall immunity), `RemoveAccessory`, `GrantsLuck` and `GrantsFallImmunity`. Command names ignore case; bad arguments throw an `ArgumentException` naming the problem.

## Greater Stink Potion

A Greater Stink Potion grants Stinky for 10 minutes by default, compared with 4 minutes for the vanilla Stink Potion. Craft it from 1 Stink Potion, 1 Deathweed and 1 Fallen Star at a Placed Bottle or Alchemy Table. An Alchemy Table also turns 3 Stink Potions, 2 Deathweed and 2 Fallen Stars into 3 Greater Stink Potions.

Drinking a Stink Potion or Greater Stink Potion while Stinky is active adds to the time left instead of resetting it, up to 30 minutes by default. A chat line reports the new total unless turned off. The Stinky buff tooltip shows the time left and the stacking cap, and both potion tooltips mention the cap. Generated Gold Chests have a 1 in 6 chance to contain one.

Settings switch the feature off, toggle duration stacking and the chat line, set the stacking cap from 10 to 120 minutes and set the potion's duration from 5 to 60 minutes.

## Galebound ranger armor

An optional end-game ranger set with no stealth mode, no stealth meter and no crouch bonus. Every bonus applies immediately, even while moving.

- Galebound Helmet (20 defense): +12% ranged damage, +8% ranged critical strike chance.
- Galebound Breastplate (22 defense): +10% ranged damage, +5% ranged critical strike chance, 20% chance not to consume ammo.
- Galebound Leggings (18 defense): +8% ranged damage, +10% movement speed.
- Set bonus: +12% ranged damage and +5% ranged critical strike chance.

With the full set the totals are 60 defense, +42% ranged damage, +18% ranged critical strike chance, a 20% chance not to consume ammo and +10% movement speed.

Craft the pieces at an Ancient Manipulator from Luminite Bars and Vortex Fragments, or exchange the matching Vortex piece for a Galebound one at the same station. Settings switch the feature off and toggle the set bonus, ammo conservation and movement speed bonus separately.

## Soapy Boots

Slippery boots that build speed from a standstill to a high top speed, then slide when you let go. Craft Soapy Boots at a Work Bench from 15 Gel, 5 Silk and 1 Bottled Water, equip them and hold left or right. The Stopwatch shows your speed.

- **Soapy Boots:** accelerate gradually to 40 mph and brake at the same rate, so letting go slides you about 33 tiles.
- **Grippy Soapy Boots:** accelerate faster and brake much harder at the same 40 mph, cutting the slide to about 14 tiles. Upgrade with 1 Soapy Boots, 10 Cobweb and 3 Silk at a Tinkerer's Workshop.
- **Turbo Soapy Boots:** accelerate much faster to 50 mph and slide about 62 tiles. Upgrade with 1 Soapy Boots, 5 Feather and 1 Swiftness Potion at a Tinkerer's Workshop.

Throw either upgrade into Shimmer to get Soapy Boots back and try the other branch. If you wear more than one tier, the best applies. The boots drive movement on foot only: mounts, grapples, ropes, liquids, Shimmer, movement debuffs, sitting, sleeping and crowd control behave as usual. Running at speed leaves bubbles, and letting go at speed starts a slide with a soft splash.

Settings switch the feature off, scale top speed and braking from 0.5 to 2.0, and toggle the bubble effects.

## Compatibility

Built for tModLoader on Terraria 1.4.4. Works in singleplayer and multiplayer; install it on the world host and on clients. All settings are server-side, so the host's choices apply to everyone in the world and are sent to players who join. The mod saves no world data, so a world stays loadable if you uninstall it.

The Galebound set and Soapy Boots add items and recipes and does not change vanilla armor, Vortex armor or stealth behaviour. The Lucky Horseshoe feature uses the vanilla Lucky Horseshoe flags, so it does not conflict with other luck or fall damage mods. The Stink changes replace only the Stinky reapply rule.
