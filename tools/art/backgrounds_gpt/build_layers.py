#!/usr/bin/env python3
"""Turns the ChatGPT layer pictures of a world into clean looping layers.
uv run --with pillow --with numpy --with scipy tools/art/backgrounds_gpt/build_layers.py <world> [<world> ...]
Reads  Docs/incoming-art/backgrounds-gpt/<world>_{clouds or sky,far,mid,near}.png, <world>_scene.png (sky colours), sky_discs.png
Writes Docs/incoming-art/backgrounds-gpt/<world>_layers/"""
import json, os, sys
import numpy as np
from PIL import Image
from scipy import ndimage as nd
D = "Docs/incoming-art/backgrounds-gpt/"
ROW = {"far": 318, "mid": 416, "near": 644}              # view row (768 high) where each layer becomes fully solid
DISC = {"winter":"sun","christmas":"moon","haunted-halloween":"moon","night-city":"moon","moon":"planet","synthwave":"pink","mars":"small","volcano":None,"cave":None,"underwater":None}
OVERLAP = {"far": 160, "mid": 48, "near": 20}     # wide where the art is soft haze, narrow where objects would ghost
SKY_COLS = {"jungle": (720, 1180)}                         # scene columns with open sky, where trees hang into it
SKY_PCT = {"volcano": 90, "candy-land": 100}                                  # share of the darkest pixels per row that count as sky
TONE = {("night-city", "far"): (.62, .66, .80)}            # colour multiplier for a layer that came out too pale
WIDER = {("farm", "far"): 460, ("cloud-kingdom", "near"): 90}                            # longer blend where the two ends differ in colour
LOWEST = {"cave": -70, "candy-land": -70, "industrial": -70}      # low-edged middle layers: keep their bottom behind the front ground
HORIZON = {"night-city": slice(420, 445), "underwater": slice(330, 380)}                  # scene rows just above the skyline

def load(p):
    a = np.asarray(Image.open(p).convert("RGBA")).astype(np.float32) / 255
    al = a[..., 3]
    al = np.clip((al - 0.06) / 0.88, 0, 1)                    # drop invisible noise, make solid parts fully solid
    lab, n = nd.label(al > 0)                                 # drop loose specks
    if n > 1:
        size = nd.sum_labels(np.ones_like(al), lab, range(n + 1)); al = np.where(size[lab] < 400, 0, al)
    idx = nd.distance_transform_edt(al < 0.9, return_distances=False, return_indices=True)
    rgb = np.where((al < 0.9)[..., None], a[..., :3][idx[0], idx[1]], a[..., :3])   # edge pixels take the nearest solid colour: no halo
    return np.dstack([rgb, al])

def save(a, name): Image.fromarray((np.clip(a, 0, 1) * 255 + .5).astype(np.uint8), "RGBA").save(OUT + name)

def best_cut(a, o, reach=420):
    """Trim the ends to the pair of cuts whose strips (o wide) look most alike. Prefers to keep the full width."""
    p = a.copy(); p[..., :3] *= p[..., 3:]; s = nd.uniform_filter(p, (5, 5, 0))[::4, ::4]; q = max(o // 4, 6); w = s.shape[1]; n = reach // 4
    def cost(l, r): return float(np.abs(s[:, l:l + q] - s[:, r - q:r]).mean() * 255 * 4)
    raw = cost(0, w); best = min(((cost(l, r) + .004 * (l + w - r), l, r) for l in range(0, n, 3) for r in range(w - n, w + 1, 3)))
    if raw < 38 or best[0] > raw * .75: return a, raw, raw
    return a[:, best[1] * 4:min(best[2] * 4, a.shape[1])], raw, cost(best[1], best[2])

def loop(a, o):
    """Blend the right end over the left start; the result is o pixels narrower and wraps exactly."""
    p = a.copy(); p[..., :3] *= p[..., 3:]
    w = p.shape[1]; t = np.linspace(0, 1, o, dtype=np.float32); t = (t * t * (3 - 2 * t))[None, :, None]
    out = p[:, :w - o].copy(); out[:, :o] = p[:, w - o:] * (1 - t) + p[:, :o] * t
    al = out[..., 3:]; out[..., :3] = np.where(al > 1e-3, out[..., :3] / np.maximum(al, 1e-3), a[:, :w - o, :3])
    return out

def disc(kind):
    if kind == "sun": return None
    a = load(D + "sky_discs.png"); h, w = a.shape[0] // 2, a.shape[1] // 2
    q = {"moon": a[:h, :w], "planet": a[:h, w:], "pink": a[h:, :w], "small": a[h:, w:]}[kind]
    ys, xs = np.where(q[..., 3] > .5); return q[max(ys.min() - 2, 0):ys.max() + 3, max(xs.min() - 2, 0):xs.max() + 3]

def build(world):
    global OUT
    OUT = D + world + "_layers/"; os.makedirs(OUT, exist_ok=True); info = {}
    for k, o in OVERLAP.items():
        o = WIDER.get((world, k), o)
        src = f"{D}{world}_{k}_v2.png"; a = load(src if os.path.exists(src) else f"{D}{world}_{k}.png"); a[..., :3] *= np.array(TONE.get((world, k), (1, 1, 1)), np.float32)
        solid = np.argmax((a[..., 3] > .97).mean(1) > .995); a[solid:, :, 3] = np.maximum(a[solid:, :, 3], (np.arange(solid, a.shape[0]) > solid + 8)[:, None])
        a, raw, now = best_cut(a, o); r = loop(a, o); save(r, k + ".png"); info[k] = int(max(ROW[k] - solid, LOWEST.get(world, -999) if k == "mid" else -999))
        step = np.abs(r[:, 0] - r[:, -1])[r[:, 0, 3] > .5].mean() * 255; inner = np.abs(np.diff(r, axis=1))[r[:, 1:, 3] > .5].mean() * 255
        print(f"{world} {k}: solid from {solid}, clear {(a[..., 3] < .03).mean():.0%}, {r.shape[1]}x{r.shape[0]}  join step {step:.1f}, normal neighbour step {inner:.1f}, edge mismatch {raw:.1f} -> {now:.1f}{chr(32)*2+chr(67)+chr(72)+chr(69)+chr(67)+chr(75) if now > 38 else str()}")

    if os.path.exists(f"{D}{world}_sky.png"):
        k = loop(np.dstack([np.asarray(Image.open(f"{D}{world}_sky.png").convert("RGB")).astype(np.float32) / 255, np.ones(Image.open(f"{D}{world}_sky.png").size[::-1], np.float32)]), 300)
        if world in HORIZON:                               # fade the painted sky into the scene's own horizon colour
            m = np.asarray(Image.open(f"{D}{world}_scene.png").convert("RGB")).astype(np.float32)[HORIZON[world], 700:850].reshape(-1, 3) / 255
            t = np.clip((np.linspace(0, 1, k.shape[0]) - .16) / .26, 0, 1)[:, None, None]; t = t * t * (3 - 2 * t)
            k[..., :3] = k[..., :3] * (1 - t) + np.median(m, 0) * t
        Image.fromarray((k[..., :3] * 255 + .5).astype(np.uint8)).save(OUT + "sky.png")
    else:
        c = load(f"{D}{world}_clouds.png"); lab, n = nd.label(nd.binary_dilation(c[..., 3] > .02, iterations=14)); i = 0
        for s, l in sorted(((s, l) for l, s in enumerate(nd.find_objects(lab), 1)), key=lambda x: -(x[0][1].stop - x[0][1].start)):
            if (s[1].stop - s[1].start) < 150: continue
            b = c[s].copy(); b[..., 3] *= lab[s] == l; save(b, f"cloud_{'abcdefgh'[i]}.png"); i += 1
        print("clouds:", i)

        m = np.asarray(Image.open(D + ("00_style_master.png" if world == "summer" else world + "_scene.png")).convert("RGB")).astype(np.float32)[0:400, slice(*SKY_COLS.get(world, (300, 1250)))]
        lum = m @ np.array([.3, .59, .11]) if world != "summer" else m[..., 0]
        g = np.stack([np.median(row[l <= np.percentile(l, SKY_PCT.get(world, 30))], axis=0) for row, l in zip(m, lum)])
        g = nd.gaussian_filter1d(g, 18, axis=0, mode="nearest")
        y = np.clip(np.linspace(0, 2.4, 1152), 0, 1) * 399         # full colour range in the upper part, the palest tone behind the land
        sky = np.stack([np.interp(y, np.arange(400), g[:, ch]) for ch in range(3)], 1)
        Image.fromarray(np.repeat(sky[:, None], 4, 1).round().astype(np.uint8)).save(OUT + "sky.png")
    kind = DISC.get(world, "sun"); info["disc"] = kind
    if kind == "sun":
        yy, xx = np.mgrid[:512, :512]; r = np.hypot(yy - 255.5, xx - 255.5)
        core = np.clip((74 - r) / 3, 0, 1); glow = np.clip(1 - (r - 60) / 195, 0, 1) ** 2.6 * .75
        sun = np.zeros((512, 512, 4)); sun[..., :3] = np.array([1, .97, .84]) * (1 - core[..., None]) + np.array([1, .995, .93]) * core[..., None]
        sun[..., 3] = np.maximum(core, glow); save(sun, "sun.png")
    elif kind: save(disc(kind), "sun.png")
    json.dump(info, open(OUT + "layers.json", "w"))

for w in sys.argv[1:]: build(w)
