# God Mode: automatic crew and aircraft upkeep.
#
# Uses only documented scripting objects (characters_api, airplanes_api, logger) and documented events.
# It writes nothing to the event log, stores no data and creates no files.
#
# The game calls event handlers without a safety net, so every handler catches its own errors, and each
# returns False so that nothing is added to the handler's saved occurrence count.

from Blindflug.MinorEvents import MinorEvent
from Blindflug.Game.Characters.Morale import MoraleCategory
from Blindflug.Tasks import Task

KEEP_MORALE_FULL = True     # mood, energy and confidence, whole crew, at each time event below
HEAL_CREW = True            # a crew member is healed after finishing a meal or a sleep
REPAIR_AIRCRAFT = True      # aircraft health is refilled on every landing

_FULL_MORALE = 100.0        # the game clamps this to its own maximum
_FULL_HEAL = 1000.0         # clamped to the crew member's maximum health
_FULL_REPAIR = 1000000      # clamped to the aircraft's maximum health


def _warn(where, error):
    try:
        logger.Log("goa_god_mode: {} skipped: {}".format(where, error))
    except Exception:
        pass


def _refill_morale():
    if not KEEP_MORALE_FULL:
        return
    for category in (MoraleCategory.Mood, MoraleCategory.Energy, MoraleCategory.Confidence):
        characters_api.SetMorale(category, _FULL_MORALE)


@event_handler(MinorEvent.MIDNIGHT)
def godmode_midnight(year, month, day):
    try:
        _refill_morale()
    except Exception as error:
        _warn("midnight morale", error)
    return False


@event_handler(MinorEvent.MIDDAY)
def godmode_midday(year, month, day):
    try:
        _refill_morale()
    except Exception as error:
        _warn("midday morale", error)
    return False


@event_handler(MinorEvent.DAY_PHASE_CHANGE)
def godmode_day_phase(previous_phase, new_phase):
    try:
        _refill_morale()
    except Exception as error:
        _warn("day phase morale", error)
    return False


@event_handler(MinorEvent.TASK_COMPLETED)
def godmode_heal_crew(character_id, task_type):
    # Only after eating or sleeping: those can only be finished by someone who is alive.
    try:
        if HEAL_CREW and (task_type == Task.Eat or task_type == Task.Sleep):
            characters_api.ModifyHealth(character_id, _FULL_HEAL, False)
    except Exception as error:
        _warn("crew healing", error)
    return False


@event_handler(MinorEvent.PLANE_LANDING)
def godmode_repair_aircraft(airplane_entity_id, character_id):
    # Fires once per person aboard; repeating it is harmless. A written-off aircraft (no health) is left alone.
    try:
        if REPAIR_AIRCRAFT and airplanes_api.GetAirplaneHealth(airplane_entity_id) > 0:
            airplanes_api.SetAirplaneHealth(airplane_entity_id, _FULL_REPAIR)
    except Exception as error:
        _warn("aircraft repair", error)
    return False
