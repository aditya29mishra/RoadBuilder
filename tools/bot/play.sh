#!/bin/bash
# Plays the game in the open Unity Editor with a touch bot and prints a short summary. Your save is put back afterwards.
# Usage: tools/bot/play.sh [vehicle=vehicle-car,vehicle-taxi] [world=world-summer] [surface=surface-asphalt] [seconds=40] [runs=1] [shots=6] [hills=1] [low=2] [ramps=1] [gaps=false] [balance=false] [stopDrawing=8] [hazard=eater|boss|EVT-METEOR] [film=true] [god=true] [ink=true] [boost=false]
cd "$(dirname "$0")/../.." || exit 1
mkdir -p Temp/bot; rm -f Temp/bot/result.txt Temp/bot/shots.jpg
LIMIT=$(python3 - "$@" <<'PY'
import json, os, sys
kinds = dict(vehicle=str, world=str, surface=str, hazard=str, seconds=float, runs=int, shots=int, hills=float, stopDrawing=float, low=float, ramps=float, gaps=bool, balance=bool, god=bool, film=bool, ink=bool, boost=bool)
plan = {}
for a in sys.argv[1:]:
    k, _, v = a.partition("=")
    if k not in kinds: sys.exit("unknown option: " + a)
    plan[k] = v.lower() in ("1", "true", "yes") if kinds[k] is bool else kinds[k](v)
open("Temp/bot/request.tmp", "w").write(json.dumps(plan)); os.replace("Temp/bot/request.tmp", "Temp/bot/request.json")
print(int(90 + (plan.get("vehicle", "").count(",") + 1) * plan.get("runs", 1) * (plan.get("seconds", 40) + 20)))
PY
) || exit 1
for ((i = 0; i < LIMIT * 2; i++)); do [ -f Temp/bot/result.txt ] && { sleep 0.2; cat Temp/bot/result.txt; exit 0; }; sleep 0.5; done
rm -f Temp/bot/request.json; echo "FAILED: no answer from Unity after $LIMIT s (is the project open?)"; exit 1
