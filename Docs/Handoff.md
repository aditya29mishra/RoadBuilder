# Handoff
Updated: 2026-11-18   Branch: main   Base commit: f1f4042 (this handoff commit sits on top)

## Goal
Road Builder Racer: mobile (Android) draw-the-road physics racer, Unity 6 URP 2D. Base game + mode packs,
endless stage-event ladder, 24 worlds, 32 vehicles, 28+ surfaces. Target: Google Play.

## State now
- Done (committed, last verified in Editor/Play by QA11-QA13 passes on 2026-11-17):
  stage ladder (40 events + endless planner), Road-Eater dragon + RO-B0 boss tiers, 22 surface modules,
  progression/economy/save v3, TMP UI on a ScreenStack (portrait + landscape), pause, cheat panel, smooth art
  in all worlds/26 of 28 vehicles, road collider continuity, wheel layout v5, global 1.5 s hit i-frames.
- Tests: 268 EditMode `[Test]/[TestCase]` in `Assets/Tests/EditMode` (25 files). No PlayMode tests exist.
- Not verified this session: the Unity Editor was closed, so the 268 tests were NOT re-run and the console
  was not read. Last known state: green after QA13. Run them first.
- Uncommitted changes folded into this commit: LilitaOne SDF atlas regenerated (13k-line asset diff),
  `runInBackground` 0 -> 1 in ProjectSettings, ~100 QA screenshots in `Assets/Screenshots`, regenerated `Docs/ASSET_STATUS.md`.

## Not tested / gaps (honest list)
- No real-device run at all (low-end Android: 60 fps, cold start < 4 s, GC, thermal). Biggest release risk.
- Touch drawing, Play, Boost and Retry are tested in the Editor with a virtual touchscreen (`tools/bot/play.sh`, `Docs/TOUCH_BOT.md`); a real phone and Android Back are not.
- Glass Bridge break behaviour, per-event real voice audio (placeholder cue ids), event icon art.
- 2026-12-03: all 27 release vehicles redrawn (`Assets/Art/Smooth/Vehicles4`, uncommitted); needs a phone check and an asset-inspector pass.
- 2026-12-25: all 27 release vehicles and the skateboard use arcade art from ChatGPT with a moving driver (`Assets/Art/Smooth/Vehicles5`, uncommitted; `Docs/CATALOG_AND_COLLECTION.md`); new backgrounds are being made in another session (`Docs/background-art-brief/`). Needs a phone check and an inspector pass.
- Some pickups still pixel; Hovercraft/Jet Ski/Speedboat/Rocket Sled previews pixel.
- 21 generic worlds are quality-3 placeholders, not inspector-reviewed.
- Daily row shows raw event ids; median earnings profile is invented (needs telemetry).
- Surface tuning numbers (piece length, tint, sway cost) unverified on device.

## Next steps (in order)
1. Open Unity, read console, run EditMode tests (Window > General > Test Runner). Fix any red before more work.
2. Play-test a full run in each of the 3 slice worlds + one generic world on a phone build (`unity-perf-lowend`).
3. Release blockers from `Docs/design/PLAY_STORE_READINESS.md`: package id `com.amgames.roadbuilder`,
   `GameplayTuning.cheatsEnabled = false`, AAB + keystore, target audience / privacy, managed stripping check.
4. Remove `Assets/Screenshots` from the repo if size matters (29 MB, QA evidence only) - ask user first.
5. Close art gaps listed above via the asset agents (`rb-asset-agents`).

## Decisions made (and why)
- Two scenes only (Boot, Main) - world must persist for instant Retry (`Docs/PHASE1_PROGRESS.md`).
- Vehicles always use smooth art in every world - pixel worlds made vehicles mismatch.
- Global 1.5 s hit i-frames - fairness (multi-hit chains felt unfair in QA13).

## Open risks / questions for the user
- Cheats are ON by default for testing: must be off for any store build.
- Final Android package id is permanent after first upload.

## Don't touch / watch out
- Re-running "Build Screen Prefabs" overwrites hand edits to screen prefabs.
- Never hand-edit .unity/.prefab YAML; use Unity MCP or editor scripts.

## Useful commands
- `graphify update .` after code edits; `python3 tools/assets/report.py` regenerates `Docs/ASSET_STATUS.md`.
- Menu builders: Road Builder > UI > Build Screen Prefabs / Build Portrait Screens Only / Build HUD Prefab Only.

## Read first
- `CLAUDE.md`, `Docs/REDESIGN_PLAN.md`, `Docs/design/GAP_LIST.md`, `Docs/design/PLAY_STORE_READINESS.md`, `Docs/GAMEPLAY_RULES.md`
