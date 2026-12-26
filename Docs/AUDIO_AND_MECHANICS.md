# Audio, robot announcer, frenzy, rings, meteors

> See `Docs/Handoff.md` for the current state and what is not tested.

## Audio
- `Core/SoundManager`: SFX by name (`PlaySfx`), engine loop, crossfading music (`PlayMusic(worldId|"menu")`), announcer (`Say(key)`).
  Clips load lazily from `Resources/RoadBuilder/Audio/{Sfx,Music,VO}`; a missing clip is skipped silently.
- `Game/Gameplay/AudioDirector`: decides what plays. Music by screen (menus = `menu`, world door + race = the world's track, game over ducks),
  sound + robot line for each `RunDirector.Cue`, low-ink warning, meteor warning and impact. No game rules inside.
- Announcer: a line is skipped while another plays unless important; per-key cooldown; variants `key_0..n` never repeat back to back. Music ducks while it talks.
- `Core/Editor/AudioImportRules` sets import: mono Vorbis, music streams, VO compressed in memory, SFX decompress on load.
- Effects are listed in `Resources/Audio/SoundBank.asset` (`SoundBankSO`): clips, important or not, pitch range, shortest gap. Swap a sound there, no code.
- **Mix (owner's choice, 2026-12-26), in the same asset:** music 0.8, announcer 0.6, important effects 0.6 (coins and rewards, hits on the player, warnings), all other effects and the engine 0.4. Calls do not carry a volume of their own; only a soft landing is quieter. Music halves while the announcer talks (`duckLevel`). Test: `SoundLevelsTests`.
- Regenerate (2026-12-26 set, 25 loops and 49 effects): `tools/audio/studio/make_music.py`, `make_sfx.py`; voices: ElevenLabs "Charlie", texts in `tools/audio/vo_lines.py` (run it to print the three texts), cut and checked with `tools/audio/cut_vo.py RECORDING PART OUT`. The present lines were made on the free plan and must be made again on a paid plan before release. Old robot voice: `make_vo.py`.
- Open: VO uses macOS TTS (see ledger); music is synth chiptune, swap in licensed tracks by dropping a file with the world id as its name.

## Mechanics (numbers in `GameplayTuning`)
- **Frenzy**: meter fills from coins (x combo), flips, air time, rings, near misses. Full = FRENZY for `frenzyDuration`: +speed, free ink, rainbow trail, music speeds up.
- **Boost rings**: appear over jump-coin arcs. Fly through: free boost burst, coins, frenzy charge.
- **Meteor storms**: after `meteorStartDistance`, a red marker warns, a rock strikes where the car will be. In blast radius = crash (shield absorbs); within `nearMissRadius` = NEAR MISS bonus + frenzy charge.
- Camera shake (`GameCameraRig.Shake`) on crash, impact, boost, ring, frenzy start.
- Not done yet: HUD frenzy meter (the toast and PowerText show it), per-world hazards, new UI animations.
