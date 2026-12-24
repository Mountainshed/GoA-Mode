# Workshop page text

Published on 2026-11-23; the last text to go live was for update 1.1.0 on 2026-12-20; the 1.1.1 changes below are not on the page yet: https://steamcommunity.com/sharedfiles/filedetails/?id=3845024369

The game sends no description when you upload. Updates to the existing items go through `scripts/WorkshopUploader` (Steam running and signed in): `check` verifies owner and titles, `upload` sends only the files and a change note, `getdesc`/`setdesc` save and send the descriptions. Save the live text with `getdesc` first so edits made on the page are not lost. It describes the default module set; edit it if you switch modules.

**Before you upload:** set `Author` in `assets/config.json`, run `scripts/build.ps1`, and redeploy with `scripts/deploy-local.ps1`, because the game uploads the deployed folder. Upload makes the item **public immediately**. Keep untested items out of this text; they belong in [TEST_CHECKLIST.md](TEST_CHECKLIST.md).

```text
[h1]God Mode All In One[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

[h2]What it does[/h2]
[list]
[*][b]Instant building[/b] - every building, prop, parking spot and airstrip surface takes 1 minute of work. Someone still has to walk there.
[*][b]Free building[/b] - walls, floors, roofs, doors, windows, parking spots and airstrip surfaces are free. Furniture, workbenches, guns and other objects cost 1 material.
[*][b]Fast economy[/b] - crafting and harvesting take 1 minute, recipes need 1 of each input and give 5x, crops ripen in a day, shipments are 3x.
[*][b]Big storage[/b] - carrying is 10x. Bigger stacks are paused during the War Effort vote.
[*][b]No degradation[/b] - goods do not spoil on a floor under a roof, and spoil about 60x slower in the open.
[*][b]Super crew[/b] - no morale or energy loss from work, war or raids, faster walking, fast recovery, faster aircraft maintenance, rearming and painting, no crew injuries from mission damage.
[*][b]Super aircraft[/b] - free to order, no fuel use, no landing accidents, top mission stats, no damage in scrambles.
[*][b]Safe base[/b] - raids are a single fighter, bombs do almost nothing, fires do not spread.
[*][b]Easy HQ[/b] - no weekly quota, more mission offers, 8 shipment slots at every rank.
[*][b]Auto upkeep[/b] - refills crew morale through the day, heals crew after meals and sleep, repairs aircraft on landing.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
add_resource_pile Metal false
start_shipment Metal 100 Fuel 50
spawn_plane spitfire
set_all_airstrips_tier 5
change_attack_severity_parameter 0
set_airplane_integrity 100
freeze_time 12 0
[/code]
Always end add_resource_pile with [b]false[/b]. Endless piles that spoil become endless trash.

[b]For a full list go to:[/b] https://blindflugstudios.github.io/goa-modkit/latest/basics/cheats/

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair. This mod leaves stack sizes and transport capacity normal until the vote ends on 17 February 2027.
[*]Aircraft repair and refuelling times, training times and a few others are locked by the game.
[*]Aircraft parked in the open still lose integrity. Park them under a roof or use set_airplane_integrity 100.
[*]Goods under a roof but without a floor spoil at the normal rate, and old perishable piles keep spoiling indoors.
[*]Trash that was already lying in an open-air storage decays very slowly. New trash decays at about the normal rate.
[*]Building sites placed before you subscribed keep their old costs.
[*]Objects cost 1 material because the game packs them in a crate for delivery or moving, and deletes empty crates. If a moved object got stuck as an unfinished site before version 1.1.1, cancel it and build it again.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 200. A few rows had to be written whole (22 buildings and 24 cost rows, because of game limits). No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Game values go back to normal on the next load. Things you already have stay: buildings, goods, oversized piles, extra aircraft, victory points, longer fire protection.
[*]The mod never changes building health, aircraft health or crew health limits, and never changes your base rank.
[/list]

Contains one Python script that uses only the documented modding API.
Switching the mod off and on again was tested on a small new base and loaded without errors.
```
