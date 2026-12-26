# Handoff
Updated: 2026-12-26   Branch: feat/arcade-art-and-touch-bot   Everything since `daf8a3e` is uncommitted (the owner commits).

## Goal
Road Builder Racer: mobile (Android) draw-the-road physics racer for children, Unity 6 URP 2D. Target: Google Play.

## State now
- **Gameplay:** closer camera, vehicles 1.3x, painted pickups, rings and gentle events in the first kilometre, dust, landing squash, hit-stop. `Docs/GAMEPLAY_RULES.md` ("Alive pass").
- **Hazards:** new Road-Eater, robot, alien (Moon and Mars), 20 projectiles. Art builder: Road Builder > Art > Build Painted Art.
- **Sound:** 25 music loops and 49 effects made in-house (`tools/audio/studio`), through `SoundBank.asset`. Optional ElevenLabs prompts: `Docs/AUDIO_ELEVENLABS_PROMPTS.md`.
- **Economy:** coins buy everything, only Autumn Leaves is open at the start, no scrap; `Docs/PROGRESSION.md`.
- **Latest round (2026-12-26 evening):** self-opening gift with 2x film, 10-day calendar, result car flight, car balance and flip bonus, roads over the ground, tap effects of its own for every world (`TapEffects`), one volume level per sound group (`SoundBank`). Announcer is now ElevenLabs "Charlie" (free plan: make again on a paid plan before release). Choice of sound effects is still open: `Docs/audio-review/index.html`. No ad provider yet, so film buttons are hidden in store builds.
- **Menus (2026-12-26 rebuild):** round picture buttons, calendar, gem shop, one reward popup, picture result screen. Concepts: `Docs/incoming-art/ui-gpt/r2_*.png`.
- **Structure:** gameplay objects are prefabs (`RuntimeParts`), Main scene is grouped, builders under Road Builder > Setup.
- **Motion:** splash, intro, hub, start, results, road wipe: `Docs/ANIMATION_SPEC.md`.
- **First run:** a brush at the end of the road shows the drawing move until 8 m are drawn (`RoadTipMarker.Lesson`, profile counter `drew-road`).
- **App icon:** `Assets/Art/Icon`, made by `tools/ui/app_icon.py`, set by every build.
- **Tests:** 356 EditMode passed, 0 failed, 2 ignored (2026-12-26).
- **Release:** Road Builder > Build: test APK, cheat APK, store AAB. API 36, ARM64, IL2CPP, 16 KB pages. Every build compresses art.
- **Product:** agent `.claude/agents/product-manager.md`; scorecard, backlog and reports in `Docs/product/`.

## Not tested (honest list)
- No real phone: 60 fps, cold start, heat, touch feel, sound on a phone speaker.
- Nobody has listened to the new sounds; only loudness and loop seams were measured.
- The economy is a model plus bot runs, not real players.
- Vehicle pictures have no mipmaps (they block compression): look for shimmer on a small phone.

## Only the owner can do
- Final package id: `com.scarrfornight.roadbuilder` (decided 2026-12-26). It can never change after the first upload.
- Upload key (keystore), Play Console account, privacy policy (website built, not public: `Docs/WEBSITE_AND_LIVE_SETTINGS.md`), target age, data safety form.
- Commercial terms of the ChatGPT account for the generated art. AdMob and Firebase accounts: steps in `Docs/ADS_AND_ANALYTICS.md`.

## Watch out
- "Build Screen Prefabs" overwrites hand edits to screen prefabs; run "Build Motion Prefabs" after it.
- A picture with mipmaps whose size is not a power of two is never compressed. Vehicle parts must not be scaled (wheels are placed from the picture size).
- Never hand-edit .unity or .prefab YAML.

## Useful commands
- `tools/bot/play.sh seconds=60 vehicle=vehicle-car world=world-moon hazard=boss god=true` (`Docs/TOUCH_BOT.md`)
- `graphify update .` after code edits; `python3 tools/assets/report.py` for `Docs/ASSET_STATUS.md`.
