# Animation spec: splash, intro, hub, start, game over, transitions (2026-12-26)

Chosen from GPT's ideas (`Docs/research/animation/GPT_IDEAS.md`) and our own. Principle: **the road you draw is the motion language of the game**, the player never waits, every animation can be cut short by a tap.
Rules: DOTween, unscaled time and `SetLink` for UI; no object built at runtime (prefabs placed by editor builders); no per-frame allocation; hit areas never move; all numbers in a ScriptableObject.

| Moment | What the player sees | Limits |
|---|---|---|
| Splash (Boot scene) | A piece of the game (`BootCard`): the car skids in, the Road-Eater bites the road behind it and the pieces fly, the brush races ahead, the logo slams down; it keeps moving while the game loads, then the car races off. Art: `Assets/Art/UI/Splash`. Unity's own logo screen is off | Shows at least `bootMinShow` 2.4 s, loading runs underneath |
| Intro (first Home after launch) | The car drives in from the left and brakes with a small nod and dust, the driver waves, the logo drops, Play lands last and biggest | 1.4 s, any tap finishes it, buttons work from frame 1. Later visits: the short entrance only |
| Hub life | Play button breathes; logo sparkle every 5 s; dots wiggle when something can be claimed; coins count up with an icon pop; settings gear turns on press | Calm: one thing moves at a time |
| Transition | A wide painted road stroke sweeps across with the brush at its tip, covers the screen, the screen changes behind it, the stroke leaves on the other side | 0.22 s cover + 0.26 s reveal. Home, Garage, Worlds, Calendar, Shop, first start, result to Home. **Never on Retry** |
| Race start | Camera starts close on the car and pulls back; READY, then GO!; engine revs, car squats and launches with dust. Drawing works from the first frame | From Home: car held 0.9 s. Retry: held 0.25 s, no READY |
| Game over, normal | No boxes: stars pop, the distance counts up, the car runs along the way to the best-distance flag, coins and gems count up | Retry visible and tappable at frame 1 |
| Game over, new record | Same, then a NEW BEST stamp slams in with a panel shake, stars and confetti burst, driver cheers, rising sound | Starts at 0.45 s, Retry cuts it |

## Contract between the two layers
`GameModel` (Game layer) raises, UI listens:
- `event Action<float> RunReady` : a held start of this many seconds began (not raised for a retry)
- `event Action RunGo` : the car was released (raised every run)
- `bool FirstHome` : true until the first Home entrance has been shown; UI calls `GameServices.Actions.HomeIntroSeen()` when it ended or was skipped; the game then puts the car in its place at once
UI never holds the car, the game never knows the UI.

## Built (2026-12-26)
- Numbers: `Assets/Resources/UI/UIMotion.asset` (UI) and `GameplayTuning` (hold, camera, car, driver). Parts are added to the prefabs by Road Builder > UI > Build Motion Prefabs (safe to repeat).
- `IGameActions.HomeVisible()` is called when the splash starts to open; the car waits for it (2.5 s at most). `HomeIntroSeen()` follows 1.75 s later or on a tap.
- A run is held in `RunIntro`; during the hold only drawing, ink, pickups and the HUD run. A surface never bounces the car on the entry platform.
- Watch it: `tools/bot/play.sh film=true seconds=60`.
- Seen in the Editor, landscape. Not yet on a phone. The game over camera cannot show the driver when the car fell into a gap.

**Start picture (2026-12-26).** While the engine loads (about 3 s on a Galaxy S21 FE) Android shows `Splash_Bg.png`, scaled to fill, instead of a dark screen; `BootCard` then starts its scene in the same landscape. Set by `ReleaseBuilder.ApplyStartPicture` on every build.

## Gift, result car and tap bubbles (2026-12-26, evening)
- **Gift** (`RewardPopup`, times in `UIMotionSO` gift*): the box drops in, shakes, the lid flies off with one ring of confetti, up to 12 turning coins jump out and fly to the coin counter, which counts up. No COLLECT button, no light behind the box. It closes by itself 0.8 s after the last coin, or after 4 s while the 2x button is on offer; a tap beside it closes it once the coins are in.
- **2x**: after the film the bubble shows the new sum and a second wave of coins flies.
- **Result car** (`ResultScreen.BringCar`): the played car is taken out of the world (`IGameActions.PickUpCar`) and flies in an arc (0.6 s) onto the start of the way, then drives. Only one car is ever on screen.
- **Tap effects** on Home (`TapBurst`, table `TapEffects`): every world has its own three painted things and one of seven ways to move: Fountain (thrown up, falls: shells at the coast, sweets, baubles), Flutter (leaves, petals, snow), Drift (butterflies, clouds, ghosts, fish), Moon (slow, low gravity: moon, Mars), Spark (volcano, factory), Beat (pulses: night city, synthwave), Bubble (soap bubbles, only under water, between the fish). 9 from the car, 5 anywhere else. A new world needs a row and `Resources/RoadBuilder/Taps/<world>_0..2`; `TapEffectsTests` checks it.
