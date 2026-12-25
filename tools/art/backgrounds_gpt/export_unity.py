#!/usr/bin/env python3
"""Exports finished world layers to the game: Assets/Art/Smooth/Backgrounds/Painted/<world>/.
uv run --with pillow --with numpy tools/art/backgrounds_gpt/export_unity.py <world> ...
720 px = one view height (14 world units). Land layers are bottom-aligned with the view and lose their empty top rows.
PaintedWorldFactory (Unity menu Road Builder > Smooth > Link Painted World Skins) sets the import values and links them."""
import json, os, sys
import numpy as np
from PIL import Image
D = "Docs/incoming-art/backgrounds-gpt/"; O = "Assets/Art/Smooth/Backgrounds/Painted/"
VIEW, OUT = 768, 720; K = OUT / VIEW; PAD = 16; FADE = 30      # build_layers works at 768 px per view
FILL_FROM = {"candy-land": 12}                                # sample the ground fill only this far up from the bottom (icing above the cake)
r4 = lambda v: max(4, int(round(v / 4)) * 4)

def land(world, k, y):
    a = np.asarray(Image.open(f"{D}{world}_layers/{k}.png").convert("RGBA")).astype(np.float32)
    c = np.zeros((VIEW, a.shape[1], 4), np.float32)
    for v in range(VIEW):
        s = v - y
        if s >= 0: c[v] = a[min(s, a.shape[0] - 1)]
    if k == "near":                                            # ends in one flat colour, the same as the game's fill below it
        flat = np.median((c[-FILL_FROM[world]:] if world in FILL_FROM else c[-60:-FADE])[..., :3].reshape(-1, 3), 0).round(); t = np.linspace(0, 1, FADE)[:, None, None]; t = t * t * (3 - 2 * t)
        c[-FADE:, :, :3] = c[-FADE:, :, :3] * (1 - t) + flat * t; c[-2:, :, :3] = flat; c[-FADE:, :, 3] = 255
    top = int(np.argmax((c[..., 3] > 2).any(1))); h = r4((VIEW - top) * K + 2); src = h / K     # source rows used, counted from the bottom
    p = np.concatenate([c[:, -PAD:], c, c[:, :PAD]], 1)         # wrap, so the ends stay matched after scaling
    p = np.concatenate([np.zeros((PAD, p.shape[1], 4), np.float32), p])
    im = Image.fromarray((p + .5).clip(0, 255).astype(np.uint8), "RGBA")
    return im.resize((r4(c.shape[1] * K), h), Image.LANCZOS, box=(PAD, PAD + VIEW - src, PAD + c.shape[1], PAD + VIEW)), top

for w in sys.argv[1:]:
    L = f"{D}{w}_layers/"; info = json.load(open(L + "layers.json")); d = O + w + "/"; os.makedirs(d, exist_ok=True); note = []
    for k in ("far", "mid", "near"):
        im, top = land(w, k, info[k]); im.save(f"{d}bg_{w}_{k}.png"); note.append(f"{k} {im.width}x{im.height}{' TOUCHES TOP' if top == 0 else ''}")
    s = Image.open(L + "sky.png").convert("RGB"); s = s.resize((4 if s.width < 10 else r4(s.width * OUT / s.height), OUT), Image.LANCZOS); s.save(f"{d}bg_{w}_sky.png"); note.append(f"sky {s.width}")
    n = 0
    for c in "abcd":
        if os.path.exists(L + f"cloud_{c}.png"): i = Image.open(L + f"cloud_{c}.png"); i.resize((r4(i.width * .62 * K), r4(i.height * .62 * K)), Image.LANCZOS).save(f"{d}bg_{w}_cloud_{c}.png"); n += 1
    if info["disc"]: Image.open(L + "sun.png").convert("RGBA").resize((256, 256), Image.LANCZOS).save(f"{d}bg_{w}_{'sun' if info['disc'] == 'sun' else 'moon'}_256.png")
    print(w, "|", ", ".join(note), "| clouds", n, "| disc", info["disc"])
