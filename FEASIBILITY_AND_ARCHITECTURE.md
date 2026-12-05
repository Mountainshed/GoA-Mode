# Ground of Aces God Mode: Feasibility and Architecture

Phase 1 report, updated after Phase 2. The choice in section 8 was **pure native**. The mod is built in `mod/` and deployed locally. First in-game checks passed on 2026-11-23: free and fast walls, free aircraft, 0 fuel on new missions, morale refills. Switching the mod off and on again worked on a small new base; removal with aircraft ordered while on is **untested** (skipped by choice). No game file or existing save has been changed.

**Evidence labels**

| Label | Meaning |
|---|---|
| **[D]** | Official modkit docs (`goa-modkit`, main branch) |
| **[C]** | Read in the decompiled code of your installed build |
| **[T]** | Executed offline against your installed build's own DLLs or data |
| **[G]** | Still needs an in-game test |

**Apart from those checks, nothing here has been tested in the running game.**

## 1. Verdict

A 100% native Workshop mod can deliver most of the God Mode list. Three things shape the design:

1. **There is no script route to the cheat console.** The scripting API has no "run cheat" call and no UI or hotkey call [C]. On-demand actions stay in the built-in console.
2. **Aircraft repair and refuel times cannot be changed natively** (section 5). *Corrected in Phase 2:* maintenance, rearming and painting **can** be sped up through crew skill percentages in `CharacterStatsCheck` [C].
3. **One mod can hold only one command file per table**, so modules have to be merged at build time (section 6).

## 2. Local environment

| Item | Value |
|---|---|
| Game | `<Steam library>\steamapps\common\Ground of Aces`, version 0.14.3, build 25961595, Unity 6000.3.20f1, Mono |
| **Mods folder** | `%USERPROFILE%\AppData\LocalLow\Blindflug Studios\Squadron_Leader_Demo_release\Mods` (exists, empty) |
| Docs' Mods path | `...\Blindflug Studios\Ground Of Aces\Mods`. **Not used by this build**: the game uses `Application.persistentDataPath` [C] and the product name is `Squadron_Leader_Demo_release` |
| Saves | 5 `.goasave` files, newest 2026-10-17. Back these up first |
| Last launch | `Player.log` is from 2026-10-17 and the build was updated 2026-11-07, so **there is no log from a launch of this version yet** |
| Workshop subscriptions | No Workshop content folder found for this game |

The deploy script will read the product name from the game's `app.info` instead of hardcoding the docs' path.

## 3. Mod format

```text
<mod folder>/
  config.json     Id, Name, Author, Version, LoadOrder (+ SupportedGameVersions)
  preview.png     exact lower-case name, mod root, PNG, at most 1 MiB
  CSV/            <Table>.json command files and/or <Table>.csv row files
  Missions/       .py scripts (the only script folder), mission .json
  Quests/         quest .json
```

- `Id` must match `^[a-z0-9][a-z0-9_.-]{2,63}$` [C].
- `SupportedGameVersions` is not in the docs, but the game reads it and **adds the current version to your `config.json` when you upload** [C]. We will ship `["0.14"]`.
- Command files use `Add`, `Replace` or `Remove`, with **at most 200 commands per file**. Row CSVs allow at most 200 rows. Table and column names are exact-case; row ids are not.
- Only `ResourceCost` and `PropsInfluence` accept added or removed rows.
- Workshop items load first, then local mods. Within each group the order is `LoadOrder`, then id. Last wins per cell.
- Tables and scripts reload on level load. New folders need **Refresh**.
- **Upload is public immediately** and sends no description [D]. The description is pasted on the Steam page.
- The per-mod **Scripting** switch has no effect in this build: scripts run whenever the mod is enabled [D][C].

## 4. Native Feasibility Matrix

### Column A: works natively (CSV commands + documented Python API)

| Feature | Mechanism | Notes |
|---|---|---|
| Near-instant building | `BuildingComponents.Build Time` | 216 of 217 rows are above 1. **A worker must still walk to the site**: completion is evaluated only once work time exists [C] |
| Free building | `ResourceCost` cells to `0` | **Never `Remove` rows**: the cancel path uses the lookup result without a null check [C] |
| Free or fast airstrips | `AirstripTiers.Build Time`, zeroed surface rows | Keep the five surface materials unique: the validator rejects duplicates [C] |
| Fast crafting, cheap recipes | `WorkbenchProjectData` | 25 recipes. Input `None`/`0` is already used by shipped rows |
| Harvest speed and yield, fast crops | `MapObjects`, `GardeningData`, `GrowingData` | |
| Storage and carry capacity | `ResourceData` stack and carry limits | Pile capacity is stored on each pile (section 7) |
| Very slow spoilage | `NotUnderRoofDegradationPenalty` -0.98, biome penalties 0, `Always Degrades` FALSE | *Corrected:* raising `Initial Integrity` would mark every existing pile as nearly spoiled. This way goods on a roofed floor do not spoil, and goods outside spoil at 1/60 [C]. Covered goods without a floor keep the normal rate |
| Free or cheap aircraft, large fuel tanks | `VehicleData`, `MaxVictoryPoints`, `AirplanesLimit` | Aircraft keep health and fuel capacity from delivery (section 7) |
| No fuel burn | `FuelConsumptionPerKilometer`, `ScrambleFuelNeeded` | New missions show 0 required fuel in game; flying one with 0 fuel is still **[G]**. Missions already offered keep their old fuel need |
| No landing accidents | `BadLandingDefaultChance` negative | The roll is `Random(0..99) <= chance - tier - rank`, so 0 could still fail at tier 0 [C] |
| Softer air combat | `ScrambleData`, `PlaneArmor`, aircraft power ranges | `Stealthiness` max must stay at or below 100 [D] |
| Lighter raids | `AttacksComposition` | True "no raids" is in column B. Zero-plane raids are **[G]** and not planned |
| Weaker fires | `FireLifetimeTicks`, spread chances, extinguish minutes | |
| Easier HQ and rank-up | `AirBaseData` quotas and rank requirements | *Corrected:* rank is saved and never lowered, so easy rank-up is a separate module, off by default [C] |
| Crew recovery | Aid, recovery and bleed-interval entries | *Corrected:* `CharacterBaseHealth` is **not** touched. Max health is recalculated on an endurance rank-up, so after removal an injured person could drop to 0 [C]. `CharacterBleedAmountPerTick` doubles as the heal amount, so it stays too [C] |
| No crew breakdowns | `MoraleValues.MoraleBreakingThreshold`, game-over threshold | Both at -100, the bottom of the scale |
| Crew walking speed | `Biomes.Character Speed Modifier` | **Hard-capped** by a Unity-side maximum I cannot read from the tables [C] |
| Crew work speed | `CharacterStatsCheck` percentages | Engineering speeds maintenance and painting, Bombing speeds rearming, Endurance adds walking speed [C]. Other work through short task times |
| Morale top-up | `characters_api.SetMorale(category, 100)` | Whole crew in one call |
| Crew healing | `characters_api.ModifyHealth(id, +n, False)` | Clamped to max health [C]. Only for crew ids delivered by events |
| Aircraft health top-up | `airplanes_api.SetAirplaneHealth` | Clamped to max [C]. Only for aircraft ids delivered by events |
| Supply drops | `resources_api.SpawnNextTo` | Needs a character id from an event. **One pile, clamped to Stack Limit** [C] |

**Python timing.** `midnight`, `midday` and `day_phase_change` fire in normal play. `hour_changed` is **tutorial-only**, so there is no hourly timer. Per-activity events (`plane_landing`, `task_completed`, and others) also supply ids.

**Python API limits.** No list of crew or aircraft, no set-fuel, no set-integrity, no rank, victory points, time, raids, shipments or aircraft spawning. `ReduceAirplaneFuel` with a negative number would add fuel, but **unclamped and unreadable** [C], so it will not be used.

**Script safety.** The event system calls handlers with no try/except [C], so one exception can break event processing for that tick. Every handler will be wrapped. Forbidden imports (`clr`, `System`, `os`, and the rest of the docs' list) will not be used.

### Column B: needs the built-in cheat console

Enable **Options -> Cheats**, then use the toolbar button. Scripts cannot streamline these through the documented API.

| Goal | Command | What the code does |
|---|---|---|
| Finite resource pile | `add_resource_pile Metal false` (at cursor) | Creates **one full stack** (clamped to Stack Limit) [C] |
| Shipment | `start_shipment Metal 100 Fuel 50` | |
| Aircraft | `spawn_plane spitfire` | Still respects DLC locks [C] |
| All aircraft stats | `set_airplane_fuel 100`, `set_airplane_health 100`, `set_airplane_integrity 100` | Applies to **all** aircraft |
| Airstrips | `set_all_airstrips_tier 5` | |
| Rank, victory points | `set_air_base_rank 6`, `set_victory_points 999` | Victory points ignore the cap here [C] |
| Crew | `deliver_crew 4`, `set_crew_morale 100`, `freeze_morale true`, `set_invulnerable_characters true` | Invulnerability covers blast damage and mission-outcome injuries only [C] |
| Time | `freeze_time 12 0` / `off`, `force_day_phase Work` / `off`, `skip_day` | |
| **No raids** | `change_attack_severity_parameter 0` | `0` = NoAttacks [C] |
| No spoilage | `change_resource_degradation_rate_parameter 0` | `0` = off |
| No HQ requirements | `hq_strikes_parameter 0` | 0 none, 1 normal, 2 no strikes |
| No fires | `disable_fires true` | |

Traps confirmed in code:

- **Infinite trash:** an infinite pile whose integrity reaches 0 turns into Trash and **keeps its infinite flag**, so it refills forever [C]. Always end the command with `false`.
- `attacks_rate_parameter` is clamped to 1-3, so it **cannot disable raids**.
- Invulnerability and fire-off are stored on the base entity with no "don't save" marker [C], so expect them to **persist in the save** and to need switching off by hand. Time, phase and morale freezes switch game systems off, and whether they survive a reload is **[G]**.

### Column C: not possible without an external loader

| Feature | Why |
|---|---|
| Custom tabbed overlay, HUD buttons, Options checkboxes | Scripts get eight API objects, none for UI. Only `Blindflug.Source` is loaded into the script runtime [C] |
| Custom or rebindable hotkeys (F8, show/hide) | No input API |
| Cheat console macros or bound commands | No API to `CheatsHandler` |
| True zero-worker instant building | Completion requires worker time [C] |
| Faster aircraft repair and refuel | Multi-line `TaskValues` rows, rejected in both formats [C] |

I recommend **against** a loader: the console already covers the live actions.

### Grey zone: native but undocumented (off unless you approve)

Scripts can import the game's own cheat classes and `Contexts` **[T: imports resolved in the game's IronPython 3.4.1]**. Classes that need only `Contexts` include fuel, health, fires, invulnerability, raid severity, spoilage, HQ strikes and skip day. I could not execute them outside the game, so whether they work is **[G]**.

It needs no loader, but it bypasses the documented API, may break on any update, and can write state into saves. Not recommended for the main mod.

## 5. Where the shipped build differs from the docs or the brief

| Claim | Reality in 0.14.3 |
|---|---|
| Docs: Mods path under `Ground Of Aces` | `Squadron_Leader_Demo_release` |
| Docs: values above 2x built-in are rejected | No such rule in the validator [C] |
| Docs: rows with empty `Users Limit` or `Dimensions` cannot be patched | `FieldKitchen` and `PropagandaPoster` were **accepted** by the game's own editor code [T] |
| Docs: `window_hangar` is a multi-line cost row | It is now `bigdoor_hangar` [T] |
| Docs tables | 26 of 30 match your build. `BuildingComponents`, `ResourceCost`, `GardeningData` and `Variables` differ (for example `MaxVictoryPoints` is 24, not 12) [T] |
| Brief: one command file per module | Not possible within one mod (section 6) |
| Brief: rapid maintenance and refuel via CSV | `RepairAirplane`, `MaintainAirplane`, `Refuel`, `RefillAirplaneAmmo` and `RepairEquipment` are locked in `TaskValues`; crew skills speed some of them up (section 1) |
| Checking `Player.log` for rejected commands | The released game logs errors only [D], so rejections are invisible. This is why offline validation matters |

## 6. Proposed architecture

A command file's name **is** its table name, so a mod can contain only one `Variables.json`, yet several modules need that table. Proposal: keep modules separate as source and merge the enabled ones into one Workshop-ready folder.

```text
modules/                     source, one folder per module
  instant_build/  free_building/  fast_economy/  big_storage/  no_degradation/
  super_crew/  super_aircraft/  safe_base/  easy_hq/  auto_upkeep/
  auto_supplies/  easy_rank_up/          (both off by default)
modules.json                 on/off switch per module
mod/                         generated, ready to copy or upload
scripts/build.ps1            merge enabled modules; fail on conflicting cells
scripts/validate.*           JSON, limits, game validator, script syntax
scripts/deploy-local.ps1     copy mod/ to the detected Mods folder
CHEAT_CONSOLE_QUICKREF.md, WORKSHOP_DESCRIPTION.md
```

- **200-command limit:** `BuildingComponents` needs 216 changes and `ResourceCost` 218. The overflow, plus the 10 multi-line cost rows that commands cannot touch, goes into a small row-only `<Table>.csv`. Everything else stays as `Replace` commands.
- **Offline validation:** I ran the game's real `ModTableEditor` and `ModCsvRowValidator` offline, and they accepted good commands and rejected bad ones [T]. Every change is now run through them by `scripts/validate.ps1`.
- **Script syntax:** checked with the game's own IronPython [T: f-strings and imports work].
- Decompiled game code stays in scratch and will not be committed or published.

## 7. Save safety

| Change | After disabling the mod |
|---|---|
| Most table values | Rebuilt from game data on every load, so originals return [D] |
| Aircraft health, integrity, fuel capacity | **Keep modded values** on aircraft delivered while enabled [D]. Plan: leave `Health` at 100 and change fuel use instead of capacity |
| Pile capacity | Stored per pile [C]. Plan: generous but moderate limits; reload behavior is **[G]** |
| Placed building health | Stored per object [C]. Plan: do not modify it |
| Script event log lines | The text belongs to the mod. Plan: write none by default |
| Script counters | One small handler record per handler remains. I expect this to be harmless: **[G]** |
| Console cheats | Saved with the game [D] |

"Loads cleanly after disabling" was confirmed on a small new base (TEST_CHECKLIST.md). Aircraft ordered with the mod on and late-game bases were not tested.

## 8. Decision (option 1 chosen)

1. **Pure native, documented API only (recommended).** Columns A and B plus the console quick reference.
2. **Native plus the grey-zone bridge** as a separate module, off by default and excluded from the Workshop build.
3. **External C# companion.** Only needed for column C. Not recommended.

Default assumptions unless you object: the merged single-mod layout from section 6, build time `1` rather than `0`, and no changes to `VehicleData.Health`.
