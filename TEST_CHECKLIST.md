# In-game test checklist

Offline checks pass, and the first in-game checks on 2026-11-23 (game 0.14.3) passed. About 30 minutes for the rest. Stop at the first failure and note the step.

Ticked by the player's report:

- [x] A wooden wall costs nothing, and a new wall finishes quickly.
- [x] Ordering an aircraft costs 0 victory points, and a new mission needs 0 fuel.
- [x] Crew morale refills at midday, midnight or a shift change.

Ticked from the game log: the upkeep script loaded on all 3 mod-on map loads, with no exceptions and no `goa_god_mode:` lines in that session.

**Not tested: everything unticked below, above all the full version of section 5.**

## 1. Install

- [ ] Close the game. Back up saves and deploy:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\deploy-local.ps1 -BackupSaves
```

- [ ] Start the game, **Main Menu -> Mods -> Refresh**. "God Mode (Native)" is listed with its picture and is not marked as unsupported. Switch it on.
- [ ] Load a **test** save, then save it at once under a new name. Use only that copy below.
- [ ] Open `%USERPROFILE%\AppData\LocalLow\Blindflug Studios\Squadron_Leader_Demo_release\Player.log`. Search for `Exception`, `goa_god_mode` and `Python`. No new errors.

## 2. Tables

- [x] Build menu shows no resource cost for a wooden wall, and a new wall completes quickly.
- [ ] A roof, a workbench, a parking spot and an airstrip tile also complete quickly, without getting stuck.
- [ ] Deconstruct one of them, and cancel one unfinished site. No error.
- [ ] Workbench: a recipe takes about 1 minute and gives 5x.
- [ ] Harvest a tree and a rock. Plant a crop; it is ripe the next day.
- [ ] A pile shows the larger stack size. A crew member carries more.
- [ ] Food outside loses almost no integrity over a day.
- [ ] Crew do not lose energy while working. Walking is faster. An existing injured crew member recovers.
- [x] Order an aircraft for 0 points. The required fuel shows 0 on **new** missions.
- [ ] Fly that mission: the aircraft returns, no landing accident.
- [ ] Maintain, rearm and refuel an aircraft. All three finish.
- [ ] Run `attack 3`: one fighter, little damage, no spreading fire. Scramble a fighter: it takes no damage.
- [ ] HQ window opens and shows 0 required missions. Run `skip_day` past Monday: no strike, no error.

## 3. Script

- [x] Morale refills at the next midnight, midday or phase change. (To force it: `set_crew_morale 10`, then `skip_day`.)
- [ ] Run `injure_random_character 1`. That person is healed after finishing a meal or a sleep.
- [ ] Run `set_airplane_health 50`, fly a mission. The aircraft is at full health after landing.
- [ ] `Player.log` has no line containing `goa_god_mode:`.

## 4. Console

- [ ] `add_resource_pile Metal false` makes one normal pile. `start_shipment Metal 100` sends a truck.
- [ ] `change_attack_severity_parameter 0`, then `freeze_time 12 0` and `freeze_time off` work.
- [ ] Undo every cheat you used, then save.

## 5. Save safety (the important one)

**2026-11-23, basic round trip, from the game log and the decoded final save:** one session with three map loads: mod on, off, on. Saved after each load, no exceptions, normal shutdown. It was a new base (172 seconds played, about 29 game hours). While the mod was off, brick wall sites were placed at the normal 2 bricks, and piles with the larger capacity stayed usable next to new piles with normal capacity. More than a full game day passed with the mod off. After switching it on again, average morale jumped to 100 at midday. Crew maximum health is the normal value.

**Skipped by choice on 2026-11-23, so still open:** the save holds no aircraft and no console-made pile (no cheat was ever used on that base). Four free concrete wall sites are in it, but it was saved with the mod on and has not been loaded with the mod off since.

- [ ] Save with: a full oversized pile, a new aircraft, an unfinished free site, a growing crop.
- [ ] Main menu, **Mods**, switch the mod **off**, load that save. It loads, with no `Exception` in `Player.log`.
- [x] With the mod off, build costs are normal again, a full day passes and oversized piles survive. (From the decoded save.)
- [ ] Haul from an oversized pile and fly one mission with the mod off.
- [ ] Save, switch the mod **on**, load again. Still fine.
- [x] Load one untouched original save with the mod off. It loads, with no exceptions, and the save files stayed identical to the backup.

## 6. Separate mods (toggles)

- [x] Switch tests of the separate mods, reported as all working by the player on 2026-11-23. Log of the last session: two map loads (upkeep off, then on), no exceptions, normal shutdown. A save made with Auto Upkeep off shows new tent walls at the normal cost of 2.

## If something fails

Switch modules off in `modules.json`, then run `scripts\build.ps1` and `scripts\deploy-local.ps1` and load the save again to find the module. Most likely suspects, because they rest on reading code only: `free_building` (zero-cost sites), `super_aircraft` (zero fuel), `safe_base` (one-tick fires), `easy_hq` (zero quota), `big_storage` (piles after disabling).

Undo everything with `scripts\deploy-local.ps1 -Remove` and restore the `Saves-backup-...` folder.
