#!/usr/bin/env python3
"""Cuts the splash layers (ChatGPT, Docs/incoming-art/ui-gpt/splash) into the sprites of the boot card.
Run: uv run -q --with pillow --with numpy --with scipy tools/ui/splash_art.py"""
import sys
from pathlib import Path
from PIL import Image
sys.argv = [sys.argv[0], "none"]
ROOT = Path(__file__).resolve().parents[2]
src = (ROOT / "tools/ui/clear_sky.py").read_text().rsplit("\n{", 1)[0]
cs = {"__file__": str(ROOT / "tools/ui/clear_sky.py")}
exec(compile(src, "clear_sky", "exec"), cs)
clean, trim, fit = cs["clean"], cs["trim"], cs["fit"]
SRC, OUT = ROOT / "Docs/incoming-art/ui-gpt/splash", ROOT / "Assets/Art/UI/Splash"
OUT.mkdir(parents=True, exist_ok=True)

def even(im):          # block compression needs multiples of 4
    w, h = (im.width + 3) // 4 * 4, (im.height + 3) // 4 * 4
    o = Image.new("RGBA", (w, h), (0, 0, 0, 0)); o.paste(im, ((w - im.width) // 2, (h - im.height) // 2)); return o

Image.open(SRC / "bg.png").convert("RGB").resize((1672, 940), Image.LANCZOS).save(OUT / "Splash_Bg.png")
even(fit(trim(clean(Image.open(SRC / "car.png").convert("RGBA"))), w=860)).save(OUT / "Splash_Car.png")
even(fit(trim(clean(Image.open(SRC / "dragon.png").convert("RGBA"))), w=860)).save(OUT / "Splash_Dragon.png")
def cells(name, cols, rows, w, out):
    s = Image.open(SRC / name).convert("RGBA"); cw, ch = s.width / cols, s.height / rows
    for i in range(cols * rows):
        x, y = i % cols, i // cols
        c = s.crop((round(x * cw), round(y * ch), round((x + 1) * cw), round((y + 1) * ch)))
        even(fit(trim(clean(c, 0.003)), w=w)).save(OUT / f"{out}{i}.png")
cells("chunks.png", 3, 2, 220, "Splash_Chunk")
cells("smoke.png", 2, 2, 320, "Splash_Smoke")
print({p.name: Image.open(p).size for p in sorted(OUT.glob("*.png"))})
