#!/usr/bin/env python3
"""Pillars of every world: uv run --with pillow --with numpy --with scipy tools/art/roads_painted/world_pillars.py
A world's own picture (Docs/incoming-art/roads-gpt/world-pillars/<world>.png) wins; until it exists the painted pillars of a fitting road set are used.
pillars_<world>.png  slim pillar and high tower; pillars.json  where cap, repeating shaft and foot meet (read by PaintedWorldFactory)"""
import json, os
from PIL import Image
from cut_kits import cut_pillars
IN, OUT = "Docs/incoming-art/roads-gpt/", "Assets/Art/Smooth/Backgrounds/Pillars/"
# world: road sets whose pillars fit, best first (the first that is painted is used)
FIT = {"summer": ["asphalt"], "rolling-hills": ["cobblestone"], "farm": ["dirt"], "spring-blossom": ["wooden-bridge"], "jungle": ["grass-trail"], "coast": ["beach"], "autumn-leaves": ["wooden-bridge"],
       "haunted-halloween": ["haunted-shadow", "gravel"], "night-city": ["metal-plates", "asphalt"], "synthwave": ["neon-grid", "glass"], "industrial": ["metal-plates", "gravel"], "cloud-kingdom": ["cloud", "salt-flat"],
       "desert": ["sand"], "winter": ["snow"], "arctic": ["ice"], "christmas": ["snow"], "canyon": ["dirt"], "wild-west": ["wooden-bridge", "mud"], "mars": ["dirt"], "moon": ["moon-dust", "gravel"],
       "volcano": ["lava-crust", "gravel"], "candy-land": ["candy"], "cave": ["gravel"], "underwater": ["coral", "beach"]}
r = []
for w, ids in FIT.items():
    src = next(p for p in [IN + "world-pillars/" + w + ".png"] + [IN + "kits/" + i + ".png" for i in ids] if os.path.exists(p))
    r.append({"id": w, **cut_pillars(Image.open(src), f"{OUT}pillars_{w}.png")}); print(w, "<-", src[len(IN):], r[-1]["slim"]["err"], r[-1]["tower"]["err"])
json.dump({"worlds": r}, open(OUT + "pillars.json", "w"), indent=1)
