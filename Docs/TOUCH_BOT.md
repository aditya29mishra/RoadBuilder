# Touch bot: a play test in one command
```bash
tools/bot/play.sh vehicle=vehicle-car seconds=25
```
Needs the project open in Unity, not playing. It enters Play, taps the real Play button, draws the road with a held finger, taps Boost and Retry, stops,
and prints a few lines: distance, speed, lives, hits, strokes, boosts, frame times, errors. Pictures go to `Temp/bot/shots.jpg`; open them only when needed.

| Option | Default | Meaning |
|---|---|---|
| `vehicle` `world` `surface` | the player's choice | catalogue ids (several vehicles: comma-separated, driven one after another), picked through the game's own select call, not by touch |
| `seconds` `runs` `shots` | 40, 1, 6 | longest time per run, runs (Retry between them), pictures |
| `hills` | 1 | 0 = flat road |
| `stopDrawing` | 0 | lift the finger for good after this many seconds, to test losing |
| `low` | 0 | metres the road lies lower than the start road (drawing over the ground) |
| `ramps` `gaps` | 0, true | slope of steep ramps, with or without a gap behind each |
| `balance` | true | false = drive without the car balance, to compare |
| `god` `ink` `boost` | false, false, true | cheats, and whether it boosts |

- Parts: `TouchBot` (RB.UI, Editor and development builds only) adds a virtual touchscreen, so input passes through the real UI and `BrushController`.
  `TouchBotRunner` (Editor) watches `Temp/bot/request.json`. The player's save is copied before a run and put back after it.
- When the Unity window is hidden, pictures come from the game camera and show no buttons.
- Not covered: a real phone's touch hardware, menus other than Play and Retry, dodging hazards on purpose. Frame times are from the Editor.

## Hazards and films (2026-12-26)
- `hazard=eater`, `hazard=boss` or an event id such as `hazard=EVT-METEOR` starts that attack after 5 s.
- `film=true` films the splash, intro, screen wipes, race start, new record, retry and game over: `Temp/bot/film-1..7-*.jpg`, with the time of each picture in the summary.
- Pictures now include the UI even when the Unity window is hidden. Taking pictures makes frames slow: measure speed with `shots=0`.
- Tests and Play mode cannot run together: wait for the tests, then start the bot.
