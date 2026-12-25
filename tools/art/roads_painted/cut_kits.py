#!/usr/bin/env python3
"""Cuts the painted roads (Docs/incoming-art/roads-gpt/kits/<id>.png) into game strips (the pillars belong to the worlds: world_pillars.py): uv run --with pillow --with numpy --with scipy tools/art/roads_painted/cut_kits.py [id ...]
kit_<id>_strip.png    road surface + deck, repeats along x, 128 px per metre
kit_<id>_strip_b.png  second picture of the three roads that warn the player: conveyor (belt moved on), electric-rail (dead rail; the main strip is the live one), fragile-paper (torn)
kits.json             the row where the lane ends (read by SmoothSkinFactory)"""
import sys, json, os, glob
import numpy as np
from PIL import Image
from scipy import ndimage as nd
SRC, OUT = "Docs/incoming-art/roads-gpt/kits/", "Assets/Art/Smooth/Roads/Kits/"; SW = 640; K = SW / 1536
FIX = json.load(open("tools/art/roads_painted/kit_fixes.json")) if os.path.exists("tools/art/roads_painted/kit_fixes.json") else {}
def pre(a): a = a.astype(np.float32) / 255; a[..., :3] *= a[..., 3:]; return a
def post(a):
    al = a[..., 3:]; idx = nd.distance_transform_edt(al[..., 0] < .02, return_distances=False, return_indices=True); c = (a[..., :3] / np.maximum(al, 1e-3))[idx[0], idx[1]]
    return Image.fromarray((np.clip(np.dstack([c, al]), 0, 1) * 255 + .5).astype(np.uint8), "RGBA")
def size(a, w, h): return np.dstack([np.asarray(Image.fromarray(a[..., i]).resize((w, h), Image.LANCZOS if h < a.shape[0] else Image.BICUBIC)) for i in range(4)])
def over(dst, rgb, m): return np.dstack([dst[..., :3] * (1 - m[..., None]) + np.array(rgb, np.float32) * m[..., None], np.maximum(dst[..., 3], m)])
def conveyor(s, lane):                                               # yellow arrows show which way the belt runs (as on the first road); the second picture moves them on by half a step
    y = np.arange(s.shape[0])[:, None]; x = np.arange(SW)[None]; mid, h = (6 + lane) / 2, (lane - 14) / 2; out = []
    for shift in (0, 40):
        d = (x - shift - 14 + np.abs(y - mid) * 1.1) % 80; m = np.clip(8.5 - np.abs(d - 30), 0, 1) * np.clip(h - np.abs(y - mid) + .5, 0, 1); out.append(over(s, (.98, .74, .14), m * .92 * s[..., 3]))
    return out[0], out[1]
def electric(s, lane):                                               # live: a glowing cyan rail with sparks on the driving edge; dead: the plain rail, darker
    h = s.shape[0]; y = np.arange(h)[:, None]; r = np.random.default_rng(7); x = np.arange(SW); t = 2 * np.pi * x / SW
    z = 7 + 2.2 * np.sin(t * 23 + 1) * np.sin(t * 7) + 2.0 * np.sign(np.sin(t * 40)) * np.sin(t * 11)
    dead = s.copy(); dead[..., :3] *= .72
    live = over(s, (.10, .75, 1.), np.exp(-((y - 8) / 9.) ** 2) * .75 * (y < lane) * np.ones(SW)); live = over(live, (.75, .97, 1.), np.exp(-((y - 8) / 2.6) ** 2) * np.ones(SW))
    live = over(live, (1., 1., 1.), np.clip(1.6 - np.abs(y - z[None]), 0, 1)); live *= np.maximum(s[..., 3:], 0); return live, dead
def paper(s, lane):                                                  # torn: ragged rips through the whole strip with light fibre edges
    h = s.shape[0]; b = s.copy(); r = np.random.default_rng(3)
    for cx in (105, 318, 530):
        e = [cx + sg * 11 + nd.gaussian_filter1d(r.normal(0, 9, h), 1.6) for sg in (-1, 1)]; x = np.arange(SW)[None]
        d = np.minimum(x - e[0][:, None], e[1][:, None] - x); b = over(b, (1., .98, .92), np.clip(1 - np.abs(d + 1.5) / 2., 0, 1) * s[..., 3]); b *= 1 - np.clip(d + .5, 0, 1)[..., None]
    return s, b
FRAMES = {"conveyor": conveyor, "electric-rail": electric, "fragile-paper": paper}
def cut(i):
    a = pre(np.asarray(Image.open(SRC + i + ".png").convert("RGBA"))); H, W = a.shape[:2]; fx = FIX.get(i, {})
    if (W, H) != (1536, 1024): a = size(a, 1536, 1024); H, W = 1024, 1536
    al = a[..., 3]; rows = np.where((al[:370] > .5).mean(1) > fx.get("cover", .9))[0]; t, b = rows.min(), rows.max() + 1
    s = a[max(0, t - 4):b + 3]; seam = np.abs(s[:, 0] - s[:, -1]).mean() / max(np.abs(np.diff(s, axis=1)).mean(), 1e-4)
    if fx.get("blend", seam > 3.0):                                   # the ends do not meet: cross-fade them
        o = 72; f = np.linspace(0, 1, o)[None, :, None]; n = s[:, :-o].copy(); n[:, :o] = s[:, -o:] * (1 - f) + s[:, :o] * f; s = n
    off = t - max(0, t - 4); prof = nd.gaussian_filter1d(s[..., :3].mean(1), 1.2, axis=0); g = np.abs(np.diff(prof, axis=0)).sum(1); n = b - t; lo, hi = off + int(n * .36), off + int(n * .62)
    lane = fx["lane"] - t + off if "lane" in fx else lo + int(np.argmax(g[lo:hi])) + 1
    if "even" in fx:                                                  # lines painted in perspective lean apart at the ends: repeat the straight middle instead (of the lane, or of the whole strip)
        w = s.shape[1]; r = s.shape[0] if fx.get("whole") else lane
        best = min((float(np.abs(s[2:r, c - q // 2 - 3:c - q // 2 + 4] - s[2:r, c - q // 2 + q - 3:c - q // 2 + q + 4]).mean()), q, c) for q in range(*fx["even"]) for c in range(w // 2 - 160, w // 2 + 161, 4))
        e, q, c = best; x0 = c - q // 2; o = min(16, q // 4); k = np.linspace(0, 1, o)[None, :, None]; piece = s[:r, x0:x0 + q].copy(); piece[:, :o] = s[:r, x0 + q:x0 + q + o] * (1 - k) + piece[:, :o] * k
        n = max(1, round(w / q)); s = s.copy(); s[:r] = size(np.tile(piece, (1, n, 1)), w, r); print("  even", i, "piece", q, "x", n, "err", round(e, 4))
    sh = round(s.shape[0] * K); strip = size(s, SW, sh); lr = round(lane * K); second = None
    if i in FRAMES: strip, second = FRAMES[i](strip, lr); post(second).save(f"{OUT}kit_{i}_strip_b.png")
    post(strip).save(f"{OUT}kit_{i}_strip.png")
    info = {"id": i, "h": sh, "top": round(off * K, 1), "lane": round(lane * K, 1), "seam": round(float(seam), 2)}
    return info
def cut_pillars(a, path, fx={}):                                       # slim pillar (left) and high tower (right): cap, repeating shaft, foot
    a = pre(np.asarray(a.convert("RGBA")))
    if a.shape[:2] != (1024, 1536): a = size(a, 1536, 1024)
    al = a[..., 3]; info = {}
    parts = []
    for name, x0, x1 in (("slim", 0, 740), ("tower", 740, 1536)):
        m = al[372:, x0:x1] > .4; lab, c = nd.label(m); big = np.argmax(nd.sum(m, lab, range(1, c + 1))) + 1; keep = nd.binary_dilation(lab == big, iterations=3)
        ys, xs = np.where(keep); y0, y1, xa, xb = ys.min(), ys.max() + 1, xs.min(), xs.max() + 1
        p = (a[372:, x0:x1] * keep[..., None])[y0:y1, xa:xb]; h = len(p); q = fx.get(name); best = None
        for u in range(int(h * .20), int(h * .40), 2):                   # two rows of the shaft that look alike: between them it repeats
            for v in range(int(h * .58), int(h * .82), 2):
                if v - u < h * .26: continue
                d = np.abs(p[u - 6:u + 10] - p[v - 6:v + 10]).mean() - .00002 * (v - u)
                if best is None or d < best[0]: best = (d, u, v)
        d, u, v = (0, *q) if q else best
        hh = min(250, round(h * K)); kv = hh / h                        # never taller than the texture
        parts.append((name, size(p, round(p.shape[1] * K), hh), round(u * kv, 1), round(v * kv, 1), d))
    AW, AH = 512, 256; atlas = np.zeros((AH, AW, 4), np.float32); x = 4
    for name, p, u, v, d in parts:
        atlas[2:2 + p.shape[0], x:x + p.shape[1]] = p; info[name] = {"x": x, "y": 2, "w": p.shape[1], "h": p.shape[0], "cap": u, "foot": v, "err": round(float(d), 4)}; x += p.shape[1] + 10
    post(atlas).save(path); return info
if __name__ == "__main__":
    j = OUT + "kits.json"; old = {k["id"]: k for k in json.load(open(j))["kits"]} if os.path.exists(j) else {}
    for i in sys.argv[1:] or sorted(os.path.basename(p)[:-4] for p in glob.glob(SRC + "*.png")): old[i] = cut(i); print(old[i])
    json.dump({"kits": [old[k] for k in sorted(old)]}, open(j, "w"), indent=1)
