#!/usr/bin/env python3
"""Ground pieces of every painted world, cut from its own near layer: uv run --with pillow --with numpy --with scipy tools/art/roads_painted/make_ground.py
ground_<world>_<width>x256.png  the ground below the near layer's ground line, continued downward (feathered top), repeats along x; the game stacks it under itself, so it has no plain or dark lower edge
verge_<world>_1024x64.png    a ragged strip of the same ground that covers road edges and pillar feet, repeats along x"""
import glob, os, json
import numpy as np
from PIL import Image
from scipy import ndimage as nd
OUT = "Assets/Art/Smooth/Backgrounds/Ground/"; LINE = 117        # rows from the bottom of a near layer to its ground line (the same in every world)
BLADES = {"summer", "rolling-hills", "spring-blossom", "farm", "jungle", "coast", "haunted-halloween", "night-city", "autumn-leaves", "synthwave", "industrial", "cloud-kingdom"}
for f in sorted(glob.glob("Assets/Art/Smooth/Backgrounds/Painted/*/bg_*_near.png")):
    n = os.path.basename(f)[3:-9]; rng = np.random.default_rng(5)
    a = np.asarray(Image.open(f).convert("RGBA")).astype(np.float32); h, w = a.shape[:2]
    band = a[h - LINE + 14:h - LINE + 80, :, :3]; fill = a[-1, 0, :3]                       # painted rows, below the ragged crest and above the flat end
    base = band.mean((0, 1)); flat = band - nd.gaussian_filter1d(band.mean(1, keepdims=True), 5, axis=0) + base
    if w % 2: raise SystemExit(f)
    # deep ground: the band again and again, moved sideways, each row blended into the one above, darker with depth
    H = 256; acc = np.zeros((H, w, 3), np.float32); wt = np.zeros((H, 1, 1), np.float32); bh = len(flat)
    ramp = np.minimum(np.minimum(np.arange(bh) + 1, np.arange(bh)[::-1] + 1) / 20, 1)[:, None, None]
    for i, y in enumerate(range(0, H, bh - 20)):
        e = min(bh, H - y); acc[y:y + e] += np.roll(flat, i * 731, 1)[:e] * ramp[:e]; wt[y:y + e] += ramp[:e]
    deep = acc / np.maximum(wt, 1e-3); t = np.linspace(0, 1, H)[:, None, None]; top = band[-12:].mean((0, 1))
    end = fill * .55 + top * .45; deep = deep - base + top * (1 - t) + end * t; q = np.clip((t - .55) / .43, 0, 1); q = q * q * (3 - 2 * q); deep = deep * (1 - q) + end * q; al = np.clip(np.arange(H) / 26, 0, 1)[:, None] * np.ones((1, w))
    # the slab in the game is stacked under itself, so it keeps one tone from top to bottom (no dark or plain lower edge) and only its top is feathered
    slab = acc / np.maximum(wt, 1e-3); slab = slab - nd.gaussian_filter1d(slab.mean(1, keepdims=True), 24, axis=0) + top
    Image.fromarray(np.clip(np.dstack([slab, al * 255]), 0, 255).astype(np.uint8), "RGBA").save(f"{OUT}ground_{n}_{w}x{H}.png")
    # verge: top edge ragged (blades of grass, or crumbs), bottom edge fades away
    V = 64; src = deep[24:24 + V]; x0 = int(np.argmin([np.abs(np.diff(src[:, s:s + 1100].mean(0), axis=0)).max() for s in range(0, w - 1100, 40)])) * 40
    p = src[:, x0:x0 + 1088]; k = np.linspace(0, 1, 64)[None, :, None]; v = p[:, :1024].copy(); v[:, :64] = p[:, 1024:1088] * (1 - k) + p[:, :64] * k
    def noise(sx): z = nd.gaussian_filter1d(rng.standard_normal(1024), sx, mode="wrap"); return (z - z.min()) / (z.max() - z.min())
    edge = 6 + (13 * noise(1.1) * (.45 + .55 * noise(14)) if n in BLADES else 8 * noise(6) + 3 * noise(1.5)); edge = edge.max() + 2 - edge if n in BLADES else edge
    y = np.arange(V)[:, None]; al = np.clip(y - edge[None] + .5, 0, 1) * np.clip((V - y - 14 * noise(9)[None]) / 26, 0, 1)
    lit = 1 + .16 * np.exp(-((y - edge[None]) / 7) ** 2)
    Image.fromarray(np.clip(np.dstack([v * lit[..., None], al * 255]), 0, 255).astype(np.uint8), "RGBA").save(f"{OUT}verge_{n}_1024x64.png")
print(len(glob.glob(OUT + "*.png")), "files")
