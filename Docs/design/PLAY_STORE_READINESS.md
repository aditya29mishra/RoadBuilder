# Play Store readiness (living checklist, owner: unity-implementer + qa-playtester + store-marketer)

> **Status 2026-11-18:** see `Docs/Handoff.md` for the current state, remaining work and test coverage (268 EditMode tests, no PlayMode, no device run). No release build or device test has been done; every row above is still open except what is marked OK. Cheats must be off for release.

## Audit of current ProjectSettings (2026-11-15)
| Item | Current | Status |
|---|---|---|
| Scripting backend (Android) | IL2CPP | OK |
| Architectures | ARM64 only | OK (Play requires 64-bit) |
| Min SDK | 25 | OK |
| Target SDK | 0 (automatic highest) | Check it meets the current Play target-API requirement at upload |
| Package id | `com.scarrfornight.roadbuilder` | Decided 2026-12-26. Permanent once uploaded; Firebase is tied to it |
| Version / code | 1.0 / 1 | OK for first upload; bump code every upload |
| Orientation | Auto (4) | Decide: lock to one orientation if the game is landscape-only |
| Managed stripping | not set | Set Medium + verify DOTween/TMP survive on device |
| Release keystore | none in repo | **User action**: create upload key, keep it out of git |
| Output format | APK? | Build an **AAB** for Play |
| Ads SDK | AdMob 11.8.0, real ids set, test ads still on | One switch before the final build: `Docs/ADS_AND_ANALYTICS.md` |
| Analytics SDK | Firebase Analytics 14.3.0, ad ids off | Check on a real phone, and declare it in Data safety: `Docs/ADS_AND_ANALYTICS.md` |
| Debug / profiler in release | unchecked | Ensure Development Build off |

## Needed before upload
1. Target audience form. The ads are set up for "everyone, children included"; the owner still has to confirm it. First launch leaves out the EEA and UK.
2. Publish the website for the privacy policy URL (built, not public: `Docs/WEBSITE_AND_LIVE_SETTINGS.md`), Data Safety form, content rating questionnaire.
3. App icon (adaptive), feature graphic 1024x500, 2+ phone screenshots.
4. Release build on a real low-end device: 60 fps, cold start < 4 s, no ANR, no per-frame GC.
5. Asset ledger complete (`AssetLedgerCoverageTests` passing), CC-BY credits screen if any CC-BY asset is used.
6. Internal testing track, then closed test, then production.

## Cheat panel (added 2026-11-16)
- `GameplayTuning.cheatsEnabled` (Resources/Gameplay/GameplayTuning.asset) shows the CHEAT button and panel (`CheatPanel`, `RoadGameManager.Cheats.cs`). Default TRUE during testing.
- **Must be FALSE (or the panel compiled out) for any Play Store build.** Check it in the release checklist; the cheat actions are inert when it is false.
