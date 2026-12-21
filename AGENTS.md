# AGENTS.md

tModLoader (Terraria) mod. Tinkerer's Tweaks bundles eight switchable gameplay tweaks: Master Ninja Gear dash i-frames, preserved ammo effects on converted shots, tiered Goblin Tinkerer reforges, Lucky Horseshoe accessories, the Greater Stink Potion, the optional Galebound ranger armor set and slippery Soapy Boots with Slide Strike and thrown Soap Bars, and the Suds Rink of Slick Soap tiles, Momentum and the Soap Bar Launcher.

Mod sources live in `TweaksForTerraria/`. Terraria-free rules live in `TweaksForTerraria/Common/` and are tested by `tests/` (a console project). One server-side `TweaksConfig` in `Common/TweaksConfig.cs` holds every setting, grouped with `[Header]` sections. The test-only capture helper lives in `tests/capture/TweaksForTerrariaCapture/` and is not shipped.

## Commands

- Setup: .NET 8 SDK and tModLoader 1.4.4 (`TML_DIR` overrides the Steam path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build into `.tml-save/`, package to `dist/tweaks-for-terraria.tmod`). Fails when tModLoader is missing.
- Tests only: `dotnet run --project tests`.
- Load smoke: `scripts/smoke.sh` after the gate (headless server on a small world, running the `TWEAKS_FOR_TERRARIA_TEST=1` checks in `TweaksTestSystem`).
- Captures: `scripts/capture.sh` after the gate (Xvfb client, needs `xrandr`, with the helper mod on a fresh fixed-seed world; writes `docs/screenshots/`).
- Icon: `python3 scripts/make_icon.py` (rebuilds the four icons from its pixel grid).
- Release: push a signed `vX.Y.Z` tag on `main` matching `TweaksForTerraria/build.txt`; `release.yml` checks the tag, builds with the tModLoader pinned in `scripts/tml-version.txt` and attaches the `.tmod` and CHANGELOG notes to the GitHub release. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

## Conventions

- Keep the mod folder, assembly name, root namespace and `Mod` class named `TweaksForTerraria`.
- Keep Terraria-free rules in `TweaksForTerraria/Common/` and test them in `tests/Program.cs`; link new pure files into `tests/Tests.csproj`.
- User-facing text lives in `TweaksForTerraria/Localization/en-US_Mods.TweaksForTerraria.hjson`; keep keys at the top level, without a nested `Mods.TweaksForTerraria` block.
- The Lucky Horseshoe `Mod.Call` API (`AddAccessory`, `RemoveAccessory`, `GrantsLuck`, `GrantsFallImmunity`) is public; keep the command names and error behaviour.
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data. Captures use `.cache/capture/` and a temporary Steam only when none is running.
- Do not commit `bin/`, `obj/`, `.tml-save/`, `dist/`, `.cache/`, `.build/` or `.tmod` files.
- Use hyphens, commas or colons; no em or en dashes.
- Record player-facing changes under `## [Unreleased]` in `CHANGELOG.md`.

## Standards

- `repo-standards`
- `game-mod`
- `terraria-mod`

## Waivers

None.
