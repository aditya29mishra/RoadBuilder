# Roads: in the ground, or on a bridge that builds itself

Status 2026-12-26: all 39 roads and the pillars of all 24 worlds are in the game. Direction chosen by the user; replaces the rejected grass-edged road.

## The rule
- **On the ground** the road lies in the world's own ground; ragged ground covers its lower edge.
- **Off the ground** a deck of the road's own material rises out of the ground and pillars carry it. While the player draws, the pillars shoot up out of the
  ground one after another. Low roads get slim pillars, from about 5 m wide braced towers. The shaft repeats, so any height works.
- **The road brings** only the road: lane and deck. **The world brings** the ground, the pillars, the mounds round the feet and a little of its light (user's decision, 2026-12-26). So every road works in every world.
- **Looks only.** No collider, no change to grip, ink, camera or driving. Pillars are drawn behind the road, the car and the pickups.

## Files
| What | Where |
|---|---|
| ChatGPT originals, one per road | `Docs/incoming-art/roads-gpt/kits/<id>.png`, prompt `PROMPT_ROAD_KITS.md`, record `PROVENANCE.txt` |
| Cutting the road sets | `tools/art/roads_painted/cut_kits.py` (corrections per road: `kit_fixes.json`) -> `Assets/Art/Smooth/Roads/Kits/` |
| Ground of the 24 worlds | `tools/art/roads_painted/make_ground.py` -> `Assets/Art/Smooth/Backgrounds/Ground/` |
| Pillars of the 24 worlds | `tools/art/roads_painted/world_pillars.py` -> `Assets/Art/Smooth/Backgrounds/Pillars/`; own pictures in `world-pillars/` (`PROMPT_WORLD_PILLARS.md`), else those of a fitting road set |
| Selection cards | `make_road_cards.py` -> `Assets/Art/Smooth/Roads/Cards/`, menu `Road Builder/Catalog/Link Painted World Cards` |
| Linking | Unity menu `Road Builder/Smooth/Link Painted Road Sets` and `Link Painted World Skins` |
| Code | `RoadGround` (where the ground is, the world's pillars), `RoadRenderer` (lane, deck, ground over the foot), `RoadPillars` (pillars), `BackgroundDirector` (near layer stands still in the world) |

## Second pictures that warn the player
Conveyor (belt moved on), electric rail (main strip = live and glowing, second = dead and safe), fragile paper (torn). `cut_kits.py` draws them from the painted strip
(`kit_<id>_strip_b.png`). Linking reports an error if one is missing.

## To add or change a road
Paint one picture in the kit layout, save it under its id, run `cut_kits.py <id>`, then the first menu item. Tests: `SmoothArtImportTests`.
