# Agreed plan (Claude + Codex, 2026-12-26)

Inputs: `01_CODEX_REPORT.md`, `02_CLAUDE_REPORT_AND_PLAN.md`, `03_CODEX_CRITIQUE.md`. Where the two disagreed, the choice is noted.

## Feel
- Camera half-height 7 -> 5.2, car at about 30 % of screen X, at least 1.2 s of forward view in portrait.
- Start speed 5.5 m/s, gain 0.03 per metre, cap 11.5.
- First gentle event at 90 m with a 2 s warning. No damage hazard in the first 150 m.
- 100 ms landing squash, 120 ms road-tip highlight, reach cue below 25 % ink, three rising coin pitches on separate voices.

## Economy (Codex's numbers, chosen because Claude's gave 5x the old income)
- Start 50 coins. **Changed while building:** a coin is worth 1 and every coin shape is kept (many small coins feel more alive than a few big ones); combo stops at x2 (every 25 coins); FRENZY gives speed and free ink but no longer doubles coins. Measured with the touch bot: see `Docs/PROGRESSION.md`.
- Upgrades 100 / 200 / 400 / 750 / 1300. Milestone 12 per 250 m. Record bonus 25. One-time 40 at 250 lifetime metres.
- One price source. Measure time to the first purchase on a clean save.

## Catalogue (Claude's direction)
- Keep all worlds and vehicles, gated by progress. Hide fake purchases in release builds.

## Correctness
- Launch bug: same rolling radius in both wheel paths, plus a speed guard. The root cause is not proven, so the guard is containment.
- Run settlement happens once. Revive must not pay distance or milestones twice. Interrupted-save recovery. One purchase path.

## Release
- Cheats off in release. Ads behind an interface with a no-op default. API 36, ARM64, 16 KB pages, AAB target under 75 MB.
