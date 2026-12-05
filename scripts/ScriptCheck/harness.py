# Executed by ScriptCheck inside the game's IronPython. SOURCE and NAME are provided.
# The stand-ins accept only calls the documented API has, with the documented number of arguments.

from Blindflug.MinorEvents import MinorEvent
from Blindflug.GameResources import ResourceType
from Blindflug.Game.Characters.Morale import MoraleCategory
from Blindflug.DayPhases import DayPhase
from Blindflug.Tasks import Task


class Api(object):
    def __init__(self, allowed):
        self._allowed = allowed
        self.calls = []
        self.broken = False

    def __getattr__(self, name):
        if name not in self._allowed:
            raise AttributeError("not a documented API call: " + name)
        arities, result = self._allowed[name]

        def call(*args):
            if len(args) not in arities:
                raise TypeError("{} called with {} arguments".format(name, len(args)))
            self.calls.append((name, args))
            if self.broken:
                raise RuntimeError("simulated game error")
            return result
        return call


characters = Api({"SetMorale": ((2, 3), None), "ModifyHealth": ((2, 3), None), "GetVoxelObjectId": ((1,), 7)})
airplanes = Api({"GetAirplaneHealth": ((1,), 0.4), "SetAirplaneHealth": ((2,), None)})
resources = Api({"SpawnNextTo": ((3,), True)})
log = Api({"Log": ((1,), None)})
apis = (characters, airplanes, resources)

# The real API classes of the installed game must still have every call the stand-ins offer.
from Blindflug.Game.Characters import CharacterScriptApi
from Blindflug.Airplane import AirplaneScriptApi
from Blindflug.GameResources import ResourcesScriptApi
for api, real in ((characters, CharacterScriptApi), (airplanes, AirplaneScriptApi), (resources, ResourcesScriptApi)):
    for n in api._allowed:
        assert hasattr(real, n), "the game no longer has {}.{}".format(real.__name__, n)

handlers = {}


def event_handler(event_name, chance=1.0, max_occurrences=-1):
    def inner(f):
        handlers.setdefault(event_name, []).append(f)
        return f
    return inner


# 'eval' is removed by the game, so it is removed here too.
import builtins as _b
_safe = dict((k, getattr(_b, k)) for k in dir(_b) if k != "eval")

scope = {"__builtins__": _safe, "__name__": NAME[:-3], "event_handler": event_handler,
         "characters_api": characters, "airplanes_api": airplanes, "resources_api": resources, "logger": log}
exec(compile(SOURCE, NAME, "exec"), scope)

assert handlers, "the script registers no event handler"

ARGS = {
    MinorEvent.MIDNIGHT: [(1940, 7, 10)],
    MinorEvent.MIDDAY: [(1940, 7, 10)],
    MinorEvent.DAY_PHASE_CHANGE: [(DayPhase.Work, DayPhase.Leisure), (DayPhase.Leisure, DayPhase.Sleep)],
    MinorEvent.TASK_COMPLETED: [("crew_1", Task.Build), ("crew_1", Task.Eat), ("crew_2", Task.Sleep), ("crew_3", Task.Build), ("crew_4", Task.Build)],
    MinorEvent.PLANE_LANDING: [(12, "crew_1"), (12, "crew_2")],
}


def fire():
    fired = 0
    for name in (MinorEvent.MIDNIGHT, MinorEvent.MIDDAY, MinorEvent.DAY_PHASE_CHANGE, MinorEvent.TASK_COMPLETED, MinorEvent.PLANE_LANDING):
        for f in handlers.get(name, []):
            for a in ARGS[name]:
                assert f(*a) is False, f.__name__ + " must return False"
                fired += 1
    return fired


for name in handlers:
    assert name in ARGS, "unexpected event " + name

count = fire()
assert not log.calls, "the script logged an error on a normal run: " + str(log.calls)
done = sum((api.calls for api in apis), [])
assert done, "the script called no API"

# Behaviour that must hold for the shipped scripts.
for n, a in done:
    if n == "SetMorale":
        assert a[0] in (MoraleCategory.Mood, MoraleCategory.Energy, MoraleCategory.Confidence) and a[1] == 100.0
    if n == "ModifyHealth":
        assert a[2] is False and a[0] in ("crew_1", "crew_2"), "healing after the wrong task"
    if n == "SpawnNextTo":
        assert a[0] == 7 and a[2] > 0 and isinstance(a[1], ResourceType)

# Every call failing must not let an exception out of a handler.
for api in apis:
    api.broken = True
count += fire()
assert log.calls, "errors were not reported to the log"

# Even the logger failing must not.
log.broken = True
count += fire()

RESULT = "{} handlers, {} event calls, {} API calls, no exception escaped".format(sum(len(v) for v in handlers.values()), count, len(done))
