# Cheat console quick reference

For the live actions a native mod cannot trigger. Checked against the command code of game version 0.14.3. Not yet run in game.

**Open it:** load a save, **Options -> Cheats** on, then click the cheat (star) button. `Tab` completes names, `Up`/`Down` recalls commands, `help` lists everything.

**Cheats change the save.** Make a backup save first.

## Resources

| Goal | Command |
|---|---|
| One full, finite pile at the mouse cursor | `add_resource_pile Metal false` |
| The same at a map position | `add_resource_pile Metal 10 30 false` |
| Delivery truck with several goods | `start_shipment Metal 100 Fuel 50 RepairParts 20` |

**Always end `add_resource_pile` with `false`.** Without it the pile is endless. When an endless pile spoils it turns into Trash and stays endless, so it refills forever. The same goes for endless explosives.

Ready to copy:

```text
add_resource_pile Planks false
add_resource_pile Bricks false
add_resource_pile Metal false
add_resource_pile Cement false
add_resource_pile Tarp false
add_resource_pile Stone false
add_resource_pile Fuel false
add_resource_pile RepairParts false
add_resource_pile Machinery false
add_resource_pile Electronics false
add_resource_pile FoodRations false
add_resource_pile PurifiedWater false
add_resource_pile StrongMedicine false
add_resource_pile GunAmmo false
add_resource_pile AntiAirAmmo false
add_resource_pile PlaneBombs false
add_resource_pile Intel false
add_resource_pile LuxuryGoods false
add_resource_pile MilitaryConstruction false
add_resource_pile Camouflage false
```

## Aircraft and airstrips

| Goal | Command |
|---|---|
| New aircraft with a pilot (DLC locks still apply) | `spawn_plane spitfire` |
| Fuel, health, integrity of **all** aircraft | `set_airplane_fuel 100` / `set_airplane_health 100` / `set_airplane_integrity 100` |
| All airstrips to the top tier | `set_all_airstrips_tier 5` |
| One airstrip | `list_airstrips`, then `set_airstrip_tier [id] 5` |
| Limit damage when scrambling | `set_max_scramble_damage 0` |

Aircraft ids: `gladiator` `hurricane` `spitfire` `meteor` `mustangmk1` `vampire` `beaufighter` `typhoon` `tempest` `kittyhawk` `blenheim` `hampden` `stirling` `lancaster` `b17raf` `mosquito` `defiant` `flamingo` `lysander`

## Crew

| Goal | Command | Undo |
|---|---|---|
| New crew by truck | `deliver_crew 4` | |
| Full morale now | `set_crew_morale 100` | |
| Stop morale changing | `freeze_morale true` | `freeze_morale false` |
| No blast or mission injuries | `set_invulnerable_characters true` | `set_invulnerable_characters false` |

## Base, rank and HQ

| Goal | Command | Undo |
|---|---|---|
| Top rank (**permanent**, quotas rise with it) | `set_air_base_rank 6` | |
| Victory points | `set_victory_points 999` | |
| No weekly HQ requirements | `hq_strikes_parameter 0` | `hq_strikes_parameter 1` |

## Raids, fire and spoilage

| Goal | Command | Undo |
|---|---|---|
| **No raids** | `change_attack_severity_parameter 0` | `change_attack_severity_parameter 2` |
| No fires | `disable_fires true` | `disable_fires false` |
| No spoilage at all (trash still decays) | `change_resource_degradation_rate_parameter 0` | `change_resource_degradation_rate_parameter 1` |

`attacks_rate_parameter` only goes from 1 to 3. It cannot switch raids off.

## Time

| Goal | Command | Undo |
|---|---|---|
| Hold the clock at noon | `freeze_time 12 0` | `freeze_time off` |
| Stay in the work phase | `force_day_phase Work` | `force_day_phase off` |
| Next day | `skip_day` | |

`go_to_day_phase` also freezes the clock. Follow it with `freeze_time off`.

## Before you remove the mod

Switch off any cheat you left on with its Undo command, then save. Invulnerability, fires off, raid level, spoilage and HQ settings belong to the save, so removing the mod does not reset them.
