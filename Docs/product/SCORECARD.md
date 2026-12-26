# Scorecard
Updated by the product manager agent. "Not measured" means exactly that. Bot = `tools/bot/play.sh` in the Unity Editor on a Mac, never a phone.

| Line | Value | How measured | Date |
|---|---|---|---|
| Launch to Home | about 2.3 s | film run, Editor (not a cold start on a phone) | 2026-12-26 |
| Tap Play to car moving | about 1.5 s | film run, Editor | 2026-12-26 |
| Retry to car moving | about 0.4 s | film run, Editor | 2026-12-26 |
| First run teaches drawing | no hint found | search of the C# code; a clean save was not played | 2026-12-26 |
| Player stops drawing at 6 s | 3 hearts gone, game over at 16 s, 78 m | bot, `stopDrawing=6`, taxi, underwater | 2026-12-26 |
| Distance in 40 s, moon | car 444 m, race car 500 m, bicycle 413 m | bot, `shots=0`, one run each | 2026-12-26 |
| Coins in 40 s, moon | car 168, race car 252, bicycle 113 | same runs; the bot rarely misses | 2026-12-26 |
| First upgrade | costs 100, start with 50 | tuning docs; time to it on a clean save not measured | 2026-12-26 |
| Frame time | avg 16.7 ms, p99 20.1 to 20.6, worst 115 | same runs, Editor | 2026-12-26 |
| Errors in play | 0 in every finished run read | bot summary | 2026-12-26 |
| Warning tint clears after 1.1 s | FAILS on the moon: still on screen in 3 of 3 runs | bot, pictures at 143 to 167 m | 2026-12-26 |
| App size | APK 76.4 MB, AAB 73.5 MB (MiB) | builder result, builds of 08:10 and 08:11 | 2026-12-26 |
| App icon | none set (all 18 slots empty) | `ProjectSettings.asset` | 2026-12-26 |
| Name under the icon | "Road Builder", logo says "Road Builder Racer" | `aapt2` on the APK | 2026-12-26 |
| Permissions | INTERNET, VIBRATE | `aapt2` on the APK | 2026-12-26 |
| Target API, CPU | 36, ARM64 | `aapt2` and APK contents | 2026-12-26 |
| Tests | 331 passed, 0 failed, 2 ignored | reported by the lead, not run here | 2026-12-26 |
| Phone: fps, cold start, heat, touch | not measured | needs a phone | |
| Sound quality | not measured | needs ears | |
| Day 1 / day 7 retention, crashes, ANR | not measured | exists only after release | |
