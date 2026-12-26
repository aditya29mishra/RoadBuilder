#!/usr/bin/env python3
"""Cuts the tap effect sheets (ChatGPT, brief Docs/ui-art-brief/PROMPT_TAP_EFFECTS.md) into three small sprites per world.
Run: uv run -q --with pillow --with numpy --with scipy tools/ui/tap_art.py"""
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as nd
from clear_sky import ROOT, SRC, clean, fit, trim

OUT = ROOT / "Assets/Resources/RoadBuilder/Taps"
SHEETS = [
    ["coast", "rolling-hills", "summer", "farm", "spring-blossom", "autumn-leaves"],
    ["winter", "arctic", "christmas", "desert", "canyon", "wild-west"],
    ["moon", "mars", "volcano", "industrial", "candy-land", "cloud-kingdom"],
    ["haunted-halloween", "cave", "night-city", "synthwave", "jungle", "underwater"]]
SIZE = 160


def things(im):
    """One picture per cell. Every piece goes to the cell its middle lies in, so an object that leans over a cell line stays whole."""
    a = np.array(im); h, w = a.shape[:2]
    lab, n = nd.label(nd.binary_dilation(a[..., 3] > 60, iterations=2)); mid = nd.center_of_mass(a[..., 3] > 60, lab, range(1, n + 1)); size = nd.sum(a[..., 3] > 60, lab, range(1, n + 1))
    cell = {}
    for i, (m, s) in enumerate(zip(mid, size)):
        if s < 60: continue
        cell.setdefault((min(5, int(m[0] / h * 6)), min(2, int(m[1] / w * 3))), []).append(i + 1)
    for y in range(6):
        for x in range(3):
            ids = cell.get((y, x), [])
            if not ids: raise SystemExit(f"empty cell row {y + 1} column {x + 1}")
            c = a.copy(); c[..., 3] = np.where(np.isin(lab, ids), c[..., 3], 0); yield y, x, Image.fromarray(c, "RGBA")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    show = Image.new("RGB", (4 * 480, 6 * 150), (126, 190, 226)); d = ImageDraw.Draw(show)
    for s, worlds in enumerate(SHEETS):
        if not (SRC / f"taps/taps{s + 1}.png").exists(): print("missing sheet", s + 1); continue
        im = Image.open(SRC / f"taps/taps{s + 1}.png").convert("RGBA"); print(s + 1, im.size, "see-through share", round(float((np.array(im)[..., 3] < 10).mean()), 2))
        for y, x, c in things(im):
            p = fit(trim(clean(c, 0.01), 0), SIZE, SIZE); p.save(OUT / f"{worlds[y]}_{x}.png")
            q = p.resize((round(p.width * 0.8), round(p.height * 0.8))); show.paste(q, (s * 480 + 8 + x * 156, y * 150 + 16), q); d.text((s * 480 + 8, y * 150 + 2), worlds[y], fill=(10, 30, 70))
    show.save(ROOT / "Temp/keep/taps.png")
