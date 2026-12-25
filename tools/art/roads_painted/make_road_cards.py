#!/usr/bin/env python3
"""Selection cards of the painted roads: uv run --with pillow --with numpy tools/art/roads_painted/make_road_cards.py
Assets/Art/Smooth/Roads/Cards/card_<id>.png, 512x288: the road's own strip running over a gentle hill on a calm sky, large enough to recognise the surface."""
import glob, os
import numpy as np
from PIL import Image
IN, OUT, W, H, S = "Assets/Art/Smooth/Roads/Kits/", "Assets/Art/Smooth/Roads/Cards/", 512, 288, 1.7
y = np.linspace(0, 1, H)[:, None, None]; sky = np.array([150, 205, 240.]) * (1 - y) + np.array([246, 238, 218.]) * y
for f in sorted(glob.glob(IN + "kit_*_strip.png")):
    a = Image.open(f).convert("RGBA"); a = np.asarray(a.resize((round(a.width * S), round(a.height * S)), Image.BICUBIC)).astype(np.float32); h, w = a.shape[:2]
    c = np.broadcast_to(sky, (H, W, 3)).copy(); dark = a[h // 2:, :, :3][a[h // 2:, :, 3] > 200].mean(0)
    for x in range(W):
        t = 78 + 34 * np.cos((x - 250) / W * 2 * np.pi * .8 + np.pi); p = np.arange(H) - t; i = np.floor(p).astype(int); r = (p - i)[:, None]; col = a[:, x % w]
        def px(j): m = ((j >= 0) & (j < h))[:, None]; q = col[np.clip(j, 0, h - 1)]; return np.hstack([q[:, :3], q[:, 3:] / 255 * m])
        v = px(i) * (1 - r) + px(i + 1) * r; sh = np.clip(1 - (p - h) / 46, 0, 1) * (p > h - 2) * .22          # soft shade under the deck
        c[:, x] = c[:, x] * (1 - sh[:, None]) + dark * .5 * sh[:, None]; c[:, x] = c[:, x] * (1 - v[:, 3:]) + v[:, :3] * v[:, 3:]
    Image.fromarray(np.clip(c, 0, 255).astype(np.uint8)).save(OUT + "card_" + os.path.basename(f)[4:-10] + ".png")
print(len(glob.glob(OUT + "card_*.png")), "cards")
