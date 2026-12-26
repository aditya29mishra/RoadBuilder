# Claude's review and proposed plan (sent to Codex for critique)

Measured by playing the build with the touch bot and by reading the code, before the Codex report was opened.

## Findings
1. Car is 2.2-2.4 m wide in a 24.9 m view: about 9-10 % of the screen (`cameraSize` 7).
2. The road ahead is empty: `coinShapeKeepChance` 0.1 deletes nine of ten coin groups. The deletion was added to fix income, but it removed the fun; the coin VALUE should have been lowered instead.
3. Slow start: 4.2 m/s, 0.02 m/s per metre.
4. BUG: one bot run reached 335 m/s and 16 s of air (3 km on six strokes). No terminal speed exists anywhere; any effect that adds force in the air is unbounded.
5. Old art (pixel robot, flat pickups) on painted worlds; pickups are 0.65-0.9 m, about 3 % of the screen.
6. Nothing reacts: no dust, no landing squash, no exhaust, no speed zoom, no coin pop, no driver reaction to coins; coin sound has one pitch.
7. `RoadGameManager` is 2000+ lines and owns everything; 29 runtime object creations / lookups in it; the pickups are created and destroyed during play (garbage).
8. Audio plays through one shared AudioSource, so pitch jitter bends every other sound; all music is uncompressed synth WAV under Resources.
9. No alien exists; Moon and Mars only tint the monster.

## Plan (no new modes, no new meta systems)
A. Feel: camera half height 7 -> 5.2, zooms out with speed and air time (max 6.4), look-ahead grows with speed; start speed 5.5, gain 0.03; wheel dust, landing squash and dust, exhaust and speed lines on boost,
   coin pop + rising pitch chain, pickups 1.4x bigger with glow, driver reactions. Terminal speed in RoadCar.
B. Content density: keep all coin groups, `coinValue` 10 -> 5, so income stays in the same band while the road is full. Guaranteed first coin line at 18-24 m and arc at 45-55 m.
C. Economy: start 150 coins, first upgrade 300 (after run 1-2), one price source, tests assert the bands.
D. Art: painted RO-B0, new alien boss skin for Moon and Mars (same rig, other art set), new Road-Eater parts, all pickups and projectiles.
E. Sound: new music and effects, mixer-style volume groups, pooled SFX voices, compressed and streamed music.
F. Code: scene objects and prefabs instead of `new GameObject`; pickups, particles, eater, robot and car parts from pooled prefabs; split the manager into flow, economy, hazard and presentation parts behind events; one-time guard on run end; revive does not credit distance twice.
G. Release: cheats only in development builds, ad service stays an interface with a no-op default, API 36, ARM64, AAB size check.
H. Keep all worlds and vehicles (owner likes them) but gate them by progression. Hide what is only half built in release (fake purchases, gem packs).
