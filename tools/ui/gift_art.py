#!/usr/bin/env python3
"""Cuts the gift, coin, bubble and paint shop pictures (ChatGPT, brief Docs/ui-art-brief/PROMPT_GIFT_AND_BUBBLES.md) into sprites.
Run: uv run -q --with pillow --with numpy --with scipy tools/ui/gift_art.py"""
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from clear_sky import OUT, ROOT, SRC, clean, fit, trim

IN = SRC / "gift"
BUBBLES = ROOT / "Assets/Resources/RoadBuilder/Bubbles"


def load(name): return Image.open(IN / f"{name}.png").convert("RGBA")


def cells(im, nx, ny):
    w, h = im.width / nx, im.height / ny
    return [im.crop((round(x * w), round(y * h), round((x + 1) * w), round((y + 1) * h))) for y in range(ny) for x in range(nx)]


def square(im, size):
    """Centred on a square, so frames of one thing turn around the same point."""
    n = max(im.size); o = Image.new("RGBA", (n, n), (0, 0, 0, 0)); o.paste(im, ((n - im.width) // 2, (n - im.height) // 2))
    return fit(o, size, size)


def bubble(ring, size=160):
    """The drawn rim, plus a thin film and a clear highlight: on its own the inside was too faint to see on a bright sky."""
    ring = square(ring, size * 2); n = size * 2
    yy, xx = np.mgrid[-1:1:n * 1j, -1:1:n * 1j]; r = np.hypot(xx, yy) / 0.95
    film = np.zeros((n, n, 4)); film[..., :3] = (214, 240, 255); film[..., 3] = np.where(r < 0.97, 34 + 90 * np.clip(r, 0, 1) ** 4, 0)
    im = Image.fromarray(film.astype("uint8"), "RGBA")
    shine = Image.new("L", (n, n), 0); d = ImageDraw.Draw(shine); b = n * 0.17
    d.arc([b, b, n - b, n - b], 198, 252, fill=235, width=round(n * 0.075)); d.ellipse([n * 0.66, n * 0.70, n * 0.73, n * 0.77], fill=190)
    im.alpha_composite(Image.merge("RGBA", [Image.new("L", (n, n), 255)] * 3 + [shine.filter(ImageFilter.GaussianBlur(n * 0.008))]))
    im.alpha_composite(ring.resize((n, n)))
    return fit(im, size, size)


box, lid = trim(clean(load("box"))), trim(clean(load("lid")))
k = 420 / box.width
fit(box, w=420).save(OUT / "UI_Sky_Gift_Box.png"); fit(lid, w=round(lid.width * k)).save(OUT / "UI_Sky_Gift_Lid.png")
fit(trim(clean(load("burst"))), 720, 720).save(OUT / "UI_Sky_Gift_Burst.png")
for i, c in enumerate(cells(load("coins"), 3, 2)): square(trim(clean(c)), 128).save(OUT / f"UI_Sky_Coin_Turn{i}.png")
fit(trim(clean(load("paintshop"))), 200, 200).save(OUT / "UI_Sky_Icon_Shop.png")
BUBBLES.mkdir(parents=True, exist_ok=True)
parts = cells(load("bubbles"), 2, 2)
for i in range(3): bubble(trim(clean(parts[i], 0.2))).save(BUBBLES / f"bubble_{i}.png")
square(trim(clean(parts[3], 0.05)), 160).save(BUBBLES / "bubble_3.png")

sheet = Image.new("RGB", (1500, 900), (96, 170, 220)); x = y = 10; row = 0
for f in sorted(OUT.glob("UI_Sky_Gift_*.png")) + sorted(OUT.glob("UI_Sky_Coin_*.png")) + [OUT / "UI_Sky_Icon_Shop.png"] + sorted(BUBBLES.glob("*.png")):
    im = Image.open(f)
    if im.width > 500: im = im.resize((400, im.height * 400 // im.width))
    if x + im.width > 1490: x = 10; y += row + 10; row = 0
    sheet.paste(im, (x, y), im); x += im.width + 10; row = max(row, im.height)
sheet.save(ROOT / "Temp/keep/gift_art.png"); print(box.size, lid.size)
