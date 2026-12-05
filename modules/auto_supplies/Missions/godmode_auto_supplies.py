# God Mode: one small daily supply drop. Optional module, off by default because it creates real resource piles.
#
# At midnight a drop becomes due. The next crew members to finish a task each get one finite pile beside them.
# A pile is limited by the game to that resource's Stack Limit. Nothing is stored, so loading a save cancels
# a drop that was still due.

from Blindflug.MinorEvents import MinorEvent
from Blindflug.GameResources import ResourceType

# (resource, amount) delivered once per day. Edit freely; names are the game's ResourceType names.
DAILY_DROP = [
    (ResourceType.FoodRations, 30),
    (ResourceType.Fuel, 20),
    (ResourceType.RepairParts, 10),
    (ResourceType.PurifiedWater, 20),
]

_due = []


def _warn(where, error):
    try:
        logger.Log("goa_god_mode: {} skipped: {}".format(where, error))
    except Exception:
        pass


@event_handler(MinorEvent.MIDNIGHT)
def godmode_supplies_due(year, month, day):
    try:
        _due[:] = DAILY_DROP
    except Exception as error:
        _warn("supply schedule", error)
    return False


@event_handler(MinorEvent.TASK_COMPLETED)
def godmode_supplies_drop(character_id, task_type):
    try:
        if _due:
            voxel_object_id = characters_api.GetVoxelObjectId(character_id)
            if voxel_object_id != 0:
                resource, amount = _due[0]
                if resources_api.SpawnNextTo(voxel_object_id, resource, amount):
                    _due.pop(0)
    except Exception as error:
        del _due[:]
        _warn("supply drop", error)
    return False
