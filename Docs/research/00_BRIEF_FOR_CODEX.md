# Independent review brief: Road Builder Racer (for Codex / ChatGPT)

You are the second opinion. Another AI is doing the same research separately; the two reports will be compared.
Do not edit any file. Read the repository freely, search the web, cite URLs, and be concrete (file:line, numbers).

## The game today
- Unity 6000.3, URP 2D, Android first (Google Play), one developer plus AI. Audience: children and casual players.
- The player drags a finger to DRAW THE ROAD ahead of a side-view physics car that drives by itself. Drawing costs ink;
  ink regenerates 1/s and comes from pickups. Three hearts. Falling, flipping, head hits and hazards cost a heart.
- Boost button (coins or a free meter). Pickups: coin, ink, heart, gem, magnet, x2, shield, slow-mo, ghost, ring. Coin combo, FRENZY meter.
- Every 1000 m is a stage. 40 stage events (surfaces, mutations). Monster "Road-Eater" chases and eats the road; robot boss RO-B0
  shoots projectiles; meteors. 24 worlds, 27+ vehicles, 26 surfaces. Upgrades: engine, suspension, ink, boost, shield (5 levels, per vehicle).
- Missions, daily reward, daily challenge, mastery, gems, scrap, album, weekly. Rewarded-ad interface exists, no SDK.
- Painted arcade vehicles, worlds and roads (new, liked). Hazards, robot, alien, pickups are older code-drawn art (disliked).
- Music and effects are synthesised by Python scripts in tools/audio (disliked, "very lame").
Start with: CLAUDE.md, Docs/Handoff.md, Docs/GAMEPLAY_RULES.md, Docs/PROGRESSION.md, Docs/REDESIGN_PLAN.md,
Docs/design/GAP_LIST.md, Docs/design/PLAY_STORE_READINESS.md, Assets/Scripts/Game/RoadGameManager.cs,
Assets/Scripts/Game/Gameplay/, Assets/Resources/Gameplay/GameplayTuning.asset, Assets/Resources/Progression/, Docs/Images, Assets/Screenshots.

## What the owner says (paraphrased)
1. Game logic is good, but playing it feels dead and dull. Wants it alive. Vehicles look too small.
2. Reference: Hill Climb Racing. A child starts at once, always unlocks, earns, upgrades. Do NOT pile on features; make what exists feel great.
3. Economy was tuned for testing (cheap, everything unlocked). Needs a real one. Rewarded ads need a base; no live ops in this version.
4. Monster, robot, alien, coin, ink, magnet and other pickups need new art. Sound and music need replacing.
5. Production code: Manager -> Flow -> View -> Animation -> Event, data-driven, decoupled, no Find*, no objects built in code at runtime
   (prefabs are fine), clean folders and hierarchy, no races, no contradicting data.
6. Small download (well under 100 MB AAB). An APK for testing this Sunday.

## Report wanted (max about 1800 words, ranked, no filler)
A. The 5 real reasons the run feels dead, with evidence from the code/numbers (camera size, car size on screen, speed, event pacing, feedback, stakes).
B. The 10 best changes for feel, each with exact values or behaviour, cost (S/M/L), and risk. No new modes or meta systems.
C. Economy: what coins per run a beginner really earns by the current formulas, contradictions between data sources, and a concrete
   price/earning table for the first 60 minutes. Reference real games.
D. Code: the most serious bugs, races, contradicting data, coupling and runtime-built objects, with file:line, and a safe order to fix them.
E. Play Store production: what is missing to publish (policy for children, target API level, ads for families, data safety, size, vitals). Cite current official pages.
F. What to cut or hide for version 1.
