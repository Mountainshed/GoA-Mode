# God Mode All In One for Ground of Aces

A pure Steam Workshop mod by Tarkan Rider: table commands and one Python script, no loader.

> **Unofficial.** A fan-made mod for Ground of Aces. It is not made, endorsed or supported by Blindflug Studios. The game's code and art are not included. The only game content in this repository is the built-in values of 46 table rows that the mod format requires to be written whole.

## Install, remove, warnings

- **Easiest:** subscribe on the Steam Workshop (links below) and switch the mod on in Main Menu -> Mods.
- **By hand:** copy `mod/` (all-in-one) or any folder in `mods/` into `%USERPROFILE%\AppData\LocalLow\Blindflug Studios\<product name>\Mods`, then press Refresh in the Mods window. The product name is in the game's `GroundOfAces_Data\app.info`; `scripts/deploy-local.ps1` finds it for you.
- **Remove:** undo any console cheats, save, then switch the mod off or unsubscribe. With the scripts: `scripts\deploy-local.ps1 -Remove` (or `-Split -Remove`).
- **Back up your saves first.** Game values return to normal when the mod is off, but things built or gained while it was on stay in the save (see the Modules table).
- **Made for** Ground of Aces 0.14 and 0.15. Don't use the all-in-one together with the separate mods.

Published 2026-11-23 as version 1.0.0: https://steamcommunity.com/sharedfiles/filedetails/?id=3845024369

Separate mods published 2026-11-23 in small batches: [Instant Building](https://steamcommunity.com/sharedfiles/filedetails/?id=3845039562), [Free Building](https://steamcommunity.com/sharedfiles/filedetails/?id=3845040098), [Fast Economy](https://steamcommunity.com/sharedfiles/filedetails/?id=3845040907), [Big Storage](https://steamcommunity.com/sharedfiles/filedetails/?id=3845054137), [No Degradation](https://steamcommunity.com/sharedfiles/filedetails/?id=3845073813), [Super Crew](https://steamcommunity.com/sharedfiles/filedetails/?id=3845073976), [Super Aircraft](https://steamcommunity.com/sharedfiles/filedetails/?id=3845074161), [Safe Base](https://steamcommunity.com/sharedfiles/filedetails/?id=3845077711), [Easy HQ](https://steamcommunity.com/sharedfiles/filedetails/?id=3845077890), [Auto Upkeep](https://steamcommunity.com/sharedfiles/filedetails/?id=3845078020). Collection: [God Mode: Pick Your Cheats](https://steamcommunity.com/sharedfiles/filedetails/?id=3845079062), text in `COLLECTION_DESCRIPTION.txt`.

To update one, build, deploy, then Upload in the Mods window and pick the **existing** item. Updates replace the files only; edit the description on the Steam page.

| Path | What it is |
|---|---|
| `mod/` | The finished mod folder, ready to copy or upload. **Generated**, do not edit |
| `mods/` | Every module as its own small mod. **Generated**, do not edit |
| `modules/` | One folder per module: the source |
| `modules.json` | On/off switch per module |
| `assets/` | `config.json`, `preview.png`, and `split.json` with the titles of the separate mods |
| `scripts/build.ps1` | Merge the enabled modules into `mod/` and validate. `-Regenerate` after a game update |
| `scripts/validate.ps1` | All offline checks |
| `scripts/build-split.ps1` | Build `mods/`; check each alone, stacked against the all-in-one, and in both load orders |
| `scripts/deploy-local.ps1` | Copy `mod/` into the game's Mods folder. `-Split` for the separate mods, `-BackupSaves`, `-Remove`, `-WhatIf` |
| `CHEAT_CONSOLE_QUICKREF.md` | Console commands for live actions |
| `TEST_CHECKLIST.md` | Manual in-game test. Some items are still open |
| `WORKSHOP_DESCRIPTION.md` | Text for the Steam page |
| `WORKSHOP_DESCRIPTIONS_SPLIT.md` | Text for the separate mods and the Collection |
| `FEASIBILITY_AND_ARCHITECTURE.md` | What is and is not possible, and why |

Deploying needs only PowerShell. Building and validating also need the .NET 8 SDK or newer, .NET Framework 4.8 and the installed game. The tools load the game's own DLLs at run time; no game code or data is copied into `mod/` apart from the built-in values of the 46 rows that must be written whole.

## Modules

| Module | Default | Changes | Left in the save after removal |
|---|---|---|---|
| `instant_build` | on | Build times to 1 minute, quick deconstruction, crating, rubble | Nothing |
| `free_building` | on | Building costs to 0; anything delivered or movable costs 1, because the game deletes the crate of an object that costs nothing | Sites placed while on keep their low cost |
| `fast_economy` | on | Crafting, harvesting, farming, shipments | Larger remaining contents in pumps, tanks and new terrain objects; planted crops keep their yield |
| `big_storage` | on | Carrying 10x (5x stacks paused, see below) | Piles created while on keep the larger capacity |
| `no_degradation` | on | Goods spoil about 60x slower outside, not at all on a roofed floor | Nothing |
| `super_crew` | on | Crew skill modifiers, morale, recovery, faster servicing | A bleeding timer set while on |
| `super_aircraft` | on | Free orders, no fuel use, no landing accidents, top stats | Extra aircraft and victory points |
| `safe_base` | on | One-fighter raids, weak bombs, tame fires | Fire protection timers |
| `easy_hq` | on | No weekly quota, more missions, 8 shipment slots | Shipment slots until the next rank-up |
| `auto_upkeep` | on | Script: morale, healing, aircraft repair | One small counter record per handler |
| `auto_supplies` | **off** | Script: four small piles per day beside working crew | The piles, and the counter records |
| `easy_rank_up` | **off** | Rank needs 1 tier-1 airstrip and 1 parking spot | **The rank itself.** The game never lowers it, and the normal quotas of that rank apply afterwards |

A module changes only its own cells. The build stops if two modules set the same one.

## Paused during the War Effort vote (until 17 February 2027)

The game's community vote counts shipped stacks, and it does not block modded saves. So that the mods do not skew it, version 1.1.0 leaves these at the game's values:

- `big_storage`: `ResourceData` `Stack Limit` (was 5x)
- `super_aircraft`: `VehicleData` `Transport Capacity` (was 80-100)

Version 1.0.0 in the Git history has the old values. Restore them after the vote.

## Deliberately not changed

- **Crew maximum health.** The game recalculates it when endurance rises, so after removal an injured person could drop to zero health.
- **Aircraft health, integrity and tank size.** They are stored on each aircraft.
- **Building health.** Stored on each object.
- **Injury thresholds and bleeding amount.** The bleeding amount is also the healing amount.
- **Runway tier of aircraft.** Big aircraft would be stuck on small strips after removal.

## License

MIT, see [LICENSE](LICENSE). It covers this repository's own code, data files, docs and images only. It does not cover Ground of Aces, its code, art or data (including the built-in values of the 46 rows mentioned above), which belong to Blindflug Studios, nor the .NET, Steam or other tools used to build or run it.

## Author

Tarkan Rider
