#!/usr/bin/env python3
"""Builds the listening page (index.html) from the files beside it."""
import json, pathlib, html, sys
D = pathlib.Path(__file__).parent
sys.path.insert(0, str(D / "../../tools/audio")); sys.dont_write_bytecode = True
from vo_lines import chunks
SAYS = dict(x for c in chunks() for x in c)
V = {"Laura": "Sunny and a bit quirky. American, young woman.", "Jessica": "Playful, bright and warm. American, young woman.", "Charlie": "Confident, lots of energy. Australian, young man.",
     "Harry": "A fierce warrior, big and dramatic. American, young man.", "Callum": "A husky little trickster. American, man.", "Liam": "Energetic, like a video host. American, young man.", "George": "A warm storyteller. British, man."}
PICK = {"Jessica": "My first pick: happy and clear for children", "Charlie": "My second pick: sounds like a race announcer", "Callum": "My pick for a cheeky robot"}
NAMES = {"interface-sounds": "Buttons and menus", "impact-sounds": "Bumps, landings, crashes", "digital-audio": "Arcade beeps, power-ups", "music-jingles": "Short winning tunes", "casino-audio": "Coins and chips", "rpg-audio": "Doors, chests, cloth", "sci-fi-sounds": "Engines, lasers, robots"}
def row(name, note, path, tag=""):
    t = f'<span class="tag">{html.escape(tag)}</span>' if tag else ""
    return f'<li><div class="who"><b>{html.escape(name)}</b>{t}<p>{html.escape(note)}</p></div><audio controls preload="none" src="{path}"></audio></li>'
voices = "".join(row(f"{i}. {n}", V[n], f"voices/{i}_{n}.mp3", PICK.get(n, "")) for i, n in enumerate(V, 1))
packs = "".join(row(NAMES[p], "Free pack by Kenney, " + p.replace("-", " ") + (" (CC0)" if cc else ""), f) for p, f, cc in json.loads((D / "web/kenney/list.json").read_text()))
nowvo = "".join(row(SAYS[f.stem], "Played for: " + f.stem.rsplit("_", 1)[0], f"current/vo/{f.name}") for f in sorted((D / "current/vo").glob("*.wav")))
nowfx = "".join(row(f.stem.replace("_", " "), "Sound in the game today", f"current/sfx/{f.name}") for f in sorted((D / "current/sfx").glob("*.wav")))
(D / "index.html").write_text(f"""<!doctype html><html lang="en"><meta charset="utf-8"><meta name="viewport" content="width=device-width"><title>Pick the voice and sounds</title>
<style>body{{font:17px/1.5 system-ui;margin:0;background:#eaf5fc;color:#14284b}}main{{max-width:820px;margin:auto;padding:32px 20px 80px}}h1{{font-size:32px;margin:0 0 6px}}h2{{font-size:23px;margin:40px 0 4px}}
p{{margin:4px 0;color:#4f5c75}}ul{{list-style:none;padding:0;margin:14px 0}}li{{display:flex;gap:18px;align-items:center;justify-content:space-between;background:#fffbf2;border-radius:16px;padding:12px 18px;margin:8px 0}}
.who{{flex:1}}.who p{{font-size:15px}}audio{{width:300px;max-width:45vw}}.tag{{background:#ffd23f;border-radius:20px;padding:2px 12px;font-size:14px;margin-left:10px}}</style>
<main><h1>Pick the voice and sounds</h1><p>Charlie is in the game. Tell me which lines or sounds you want changed.</p>
<h2>Voices from ElevenLabs</h2><p>These are ElevenLabs' own free previews, so they say a general sentence, not our lines. No credits were used.</p><ul>{voices}</ul>
<h2>Free sound packs</h2><p>Each preview plays several sounds from one pack. They are free for commercial games.</p><ul>{packs}</ul>
<h2>Charlie, the voice in the game now</h2><ul>{nowvo}</ul><h2>The sounds in the game today</h2><ul>{nowfx}</ul></main></html>""")
