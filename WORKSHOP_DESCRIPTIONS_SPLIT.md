# Workshop text for the separate mods

One block per item, in the format of the main mod's page. Steam shows the Collection on each item by itself, so no links are needed.

Leave **Auto Supplies** and **Easy Rank-Up** out of the Collection: the game switches every new mod on, and a rank is permanent.

## Collection: God Mode: Pick Your Cheats

Published. The text is in [COLLECTION_DESCRIPTION.txt](COLLECTION_DESCRIPTION.txt).

## instant_build

```text
[h1]God Mode: Instant Building[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Instant building[/b] - every building, prop, parking spot and airstrip surface takes 1 minute of work. Someone still has to walk there.
[*][b]Quick cleanup[/b] - deconstructing, crating and clearing rubble take about a minute.
[*][b]Costs stay normal[/b] - you still have to gather and deliver the resources.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
set_all_airstrips_tier 5
add_resource_pile Planks false
freeze_time 12 0
[/code]
Always end add_resource_pile with [b]false[/b]. Endless piles that spoil become endless trash.

For a full list go to: https://blindflugstudios.github.io/goa-modkit/latest/basics/cheats/

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]A worker still has to reach the site.
[*]Sites already being worked on may keep their old time.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. A few rows had to be written whole (22 buildings, because of game limits). No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Build times go back to normal on the next load. Finished buildings stay.
[/list]
```

## free_building

```text
[h1]God Mode: Free Building[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Free building[/b] - walls, floors, roofs, doors, windows, parking spots and airstrip surfaces are free.
[*][b]Objects cost 1 material[/b] - furniture, workbenches, guns and everything else you can move.
[*][b]Build times stay normal[/b] - pair it with Instant Building for both.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
set_all_airstrips_tier 5
spawn_plane spitfire
[/code]

For a full list go to: https://blindflugstudios.github.io/goa-modkit/latest/basics/cheats/

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Building sites placed before you subscribed keep their old costs.
[*]Objects cost 1 material because the game packs them in a crate for delivery or moving, and deletes empty crates. If a moved object got stuck as an unfinished site before version 1.1.1, cancel it and build it again.
[*]Deconstructing gives little or nothing back while this is on.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. A few rows had to be written whole (24 cost rows, because of game limits). No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Costs go back to normal on the next load. Sites placed while it was on keep their low cost.
[/list]
```

## fast_economy

```text
[h1]God Mode: Fast Economy[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Crafting[/b] - 1 minute per project, 1 of each input, 5x output.
[*][b]Harvesting[/b] - 1 minute, bigger loads, and sources that refill do so in an hour.
[*][b]Farming[/b] - crops ripen in a day with 5x food and 2x seeds, and the field work takes a minute.
[*][b]Trees[/b] - young trees grow in one to two days.
[*][b]Shipments[/b] - resource shipments bring 3x.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
add_resource_pile Metal false
start_shipment Metal 100 Fuel 50
change_harvest_rate_parameter 2
[/code]
Always end add_resource_pile with [b]false[/b]. Endless piles that spoil become endless trash.

For a full list go to: https://blindflugstudios.github.io/goa-modkit/latest/basics/cheats/

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Trees, rocks and pits already on the map keep what they hold; only new ones are richer.
[*]Crops planted before you subscribed keep their old growth time and yield.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Times and recipes go back to normal on the next load. Goods, planted crops and richer sources you already have stay.
[/list]
```

## big_storage

```text
[h1]God Mode: Big Storage[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Carrying[/b] - crew carry 10x.
[*][b]Stacks[/b] - 5x stacks are paused during the War Effort vote, so shipments stay fair. They return after 17 February 2027.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
add_resource_pile Metal false
start_shipment Metal 100 Fuel 50
[/code]
Always end add_resource_pile with [b]false[/b]. Endless piles that spoil become endless trash.

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Piles made with an earlier version keep their larger size.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Limits go back to normal on the next load. Piles made while it was on keep their larger size.
[/list]
```

## no_degradation

```text
[h1]God Mode: No Degradation[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Indoors[/b] - goods do not spoil on a floor under a roof, including newly made food.
[*][b]In the open[/b] - goods spoil about 60x slower.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
change_resource_degradation_rate_parameter 0
set_airplane_integrity 100
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Goods under a roof but without a floor spoil at the normal rate, and old perishable piles keep spoiling indoors.
[*]Aircraft parked in the open still lose integrity. Park them under a roof or use set_airplane_integrity 100.
[*]Trash that was already lying in an open-air storage decays very slowly. New trash decays at about the normal rate.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Spoiling goes back to normal on the next load.
[/list]
```

## super_crew

```text
[h1]God Mode: Super Crew[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Morale[/b] - no mood, confidence or energy loss from work, war or raids.
[*][b]Speed[/b] - faster walking, and no slowdown from exhaustion or injury.
[*][b]Recovery[/b] - injuries heal fast and bleeding is slow.
[*][b]Skills[/b] - top mission skill bonuses, and faster aircraft maintenance, rearming and painting.
[*][b]Safety[/b] - no crew injuries from mission damage, and no breakdowns.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
set_crew_morale 100
deliver_crew 4
set_invulnerable_characters true
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Aircraft repair and refuelling times, training times and a few others are locked by the game.
[*]Crew can still be hurt by bombs, fire and accidents.
[*]Walking speed is capped by the game.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Crew values go back to normal on the next load. The mod never changes crew health limits.
[/list]
```

## super_aircraft

```text
[h1]God Mode: Super Aircraft[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Free orders[/b] - every aircraft costs 0 victory points.
[*][b]No fuel use[/b] - new missions and scrambles need no fuel.
[*][b]Safe landings[/b] - no landing accidents.
[*][b]Top stats[/b] - high mission stats for every aircraft, and no damage in scrambles.
[*][b]Bigger fleet[/b] - up to 48 aircraft and 999 victory points.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
spawn_plane spitfire
set_airplane_integrity 100
set_airplane_fuel 100
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Missions already offered keep their old fuel need.
[*]Aircraft can still be damaged on missions.
[*]Aircraft repair and refuelling times are locked by the game.
[*]Aircraft parked in the open still lose integrity. Park them under a roof or use set_airplane_integrity 100.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Values go back to normal on the next load. Extra aircraft and victory points you already have stay.
[*]The mod never changes aircraft health limits.
[/list]
```

## safe_base

```text
[h1]God Mode: Safe Base[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Raids[/b] - a single fighter.
[*][b]Bombs[/b] - do almost nothing and start no fires.
[*][b]Fires[/b] - do not spread, burn out quickly and are put out in a minute.
[*][b]Stores[/b] - fuel and ammunition no longer explode, and goods do not catch fire.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
change_attack_severity_parameter 0
disable_fires true
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Raids still happen. Use change_attack_severity_parameter 0 for none at all.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Raids, bombs and fires go back to normal on the next load. Longer fire protection you already have stays.
[*]The mod never changes building health.
[/list]
```

## easy_hq

```text
[h1]God Mode: Easy HQ[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]No weekly quota[/b] - no minimum missions or success rate.
[*][b]More missions[/b] - 18 offers a week at every rank.
[*][b]Shipments[/b] - 8 shipment slots at every rank.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
hq_strikes_parameter 0
set_victory_points 999
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]The shipment slots apply from your next rank-up.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses table commands that change single values, so it mixes with other mods unless both change the same value. The mod that loads last wins; this one has load order 210. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]Quotas go back to normal on the next load. Shipment slots stay until your next rank-up.
[*]The mod never changes your base rank.
[/list]
```

## auto_upkeep

```text
[h1]God Mode: Auto Upkeep[/h1]
A pure Steam Workshop mod. No mod loader, no plugins, no extra downloads: press Subscribe and play.

One feature of God Mode as its own mod, with its own switch in Main Menu -> Mods. Mix it with the others in the set, or use it alone.

[h2]What it does[/h2]
[list]
[*][b]Morale[/b] - refills crew mood, energy and confidence at midnight, midday and every shift change.
[*][b]Healing[/b] - heals crew after meals and sleep.
[*][b]Repairs[/b] - repairs aircraft health on landing.
[/list]

[h2]Pair it with the built-in cheats[/h2]
Options -> Cheats adds a star button with a console for live actions:
[code]
set_crew_morale 100
set_airplane_health 100
set_airplane_integrity 100
[/code]

For a full list, type help in the cheat console.

[h2]Known limits[/h2]
[list]
[*]War Effort vote: please send shipments only from saves without cheats or mods, so the community vote stays fair.
[*]Integrity and fuel are not refilled. Use set_airplane_integrity 100 and set_airplane_fuel 100.
[*]Aircraft that are written off are left alone.
[*]Switching it on or off takes effect when you next load a save.
[*]Do not use it together with God Mode All In One, which already includes it.
[/list]

[h2]Compatibility[/h2]
Made for game versions 0.14 and 0.15. Uses one script and changes no game tables, so it mixes with other mods. No game files are replaced.

[h2]Save safety[/h2]
[list]
[*]Back up your saves before adding any mod.
[*]To remove it: undo any console cheats, save, then switch the mod off in Main Menu -> Mods, or unsubscribe.
[*]The script stops when the mod is off. Morale, health and repairs already given stay.
[/list]

Contains one Python script that uses only the documented modding API.
```
