#!/usr/bin/env python3
"""Clear Sky UI art (look C). Two jobs:
  plates : draws the cream, coral and yellow button shapes (9-slice, own procedural art)
  pieces : cuts the ChatGPT pictures (logo, icon sheet, brush) from Docs/incoming-art/ui-gpt into sprites
Run: uv run -q --with pillow --with numpy --with scipy tools/ui/clear_sky.py plates|pieces|icons2|icons3|sheet <out>
"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Assets/Art/UI/ClearSky"
SRC = ROOT / "Docs/incoming-art/ui-gpt"
SS = 4
PAD = 16                       # room for the soft shadow on every side

CREAM = dict(top=(255, 253, 246), bottom=(250, 240, 222), lip=(214, 198, 172))
CORAL = dict(top=(247, 106, 52), bottom=(226, 78, 28), lip=(166, 48, 14))
YELLOW = dict(top=(255, 213, 74), bottom=(250, 186, 34), lip=(204, 138, 14))
RED = dict(top=(240, 74, 66), bottom=(214, 44, 44), lip=(214, 44, 44))
GREY = dict(top=(206, 208, 210), bottom=(188, 191, 194), lip=(150, 154, 158))


def plate(name, w, h, r, lip, c, shadow=0.30, ring=0):
    W, H = (w + PAD * 2) * SS, (h + PAD * 2) * SS
    box = lambda dy0=0, dy1=0, g=0: [(PAD + g) * SS, (PAD + dy0 + g) * SS, (PAD + w - g) * SS - 1, (PAD + h + dy1 - g) * SS - 1]
    rr = r * SS
    sh = Image.new("L", (W, H), 0)
    ImageDraw.Draw(sh).rounded_rectangle([a + (6 * SS if i % 2 else 0) for i, a in enumerate(box())], rr, fill=int(255 * shadow))
    sh = sh.filter(ImageFilter.GaussianBlur(4.5 * SS))
    img = Image.merge("RGBA", [Image.new("L", (W, H), v) for v in (16, 38, 58)] + [sh])

    def layer(b, radius, fill):
        m = Image.new("L", (W, H), 0)
        ImageDraw.Draw(m).rounded_rectangle(b, radius, fill=255)
        img.paste(fill, (0, 0), m) if isinstance(fill, Image.Image) else img.paste(fill + (255,), (0, 0), m)

    layer(box(), rr, c["lip"])
    if ring:
        layer(box(), rr, (255, 255, 255))
    ys = np.linspace(0, 1, H)[:, None, None]
    g = np.repeat(np.array(c["top"])[None, None] * (1 - ys) + np.array(c["bottom"])[None, None] * ys, W, 1)
    grad = Image.fromarray(np.concatenate([g, np.full((H, W, 1), 255.0)], 2).round().astype("uint8"), "RGBA")
    layer(box(0, -lip, ring), max(1, rr - ring * SS), grad)
    img = img.resize((w + PAD * 2, h + PAD * 2), Image.LANCZOS)
    img.save(OUT / f"{name}.png")


def plates():
    OUT.mkdir(parents=True, exist_ok=True)
    plate("UI_Sky_Button_Cream", 160, 152, 70, 9, CREAM)
    plate("UI_Sky_Button_Coral", 200, 212, 88, 14, CORAL, 0.36)
    # Same geometry as the coral button, so a screen can swap one for another without a jump.
    plate("UI_Sky_Button_Off", 200, 212, 88, 14, GREY, 0.24)
    plate("UI_Sky_Button_Calm", 200, 212, 88, 14, CREAM, 0.30)
    plate("UI_Sky_Round_Cream", 164, 164, 82, 7, CREAM)
    plate("UI_Sky_Round_Coral", 164, 164, 82, 7, CORAL)
    plate("UI_Sky_Pill_Cream", 90, 68, 34, 5, CREAM)
    plate("UI_Sky_Pill_Yellow", 70, 52, 26, 4, YELLOW, 0.22)
    plate("UI_Sky_Dot", 44, 44, 22, 0, RED, 0.25, ring=5)
    more_plates()
    # play arrow with round corners
    s = 100 * SS
    m = Image.new("L", (s, s), 0)
    d = ImageDraw.Draw(m)
    pts = [(26 * SS, 20 * SS), (26 * SS, 80 * SS), (78 * SS, 50 * SS)]
    d.polygon(pts, fill=255)
    d.line(pts + pts[:2], fill=255, width=16 * SS, joint="curve")
    for x, y in pts:
        d.ellipse([x - 8 * SS, y - 8 * SS, x + 8 * SS, y + 8 * SS], fill=255)
    a = Image.new("RGBA", (s, s), (255, 255, 255, 0))
    a.putalpha(m)
    a.resize((100, 100), Image.LANCZOS).save(OUT / "UI_Sky_Icon_Play.png")
    # soft line and round glow for the line of light the brush draws (world art)
    y = np.linspace(-1, 1, 64)
    al = np.clip(1 - np.abs(y), 0, 1) ** 1.6
    core = np.clip((0.30 - np.abs(y)) / 0.10, 0, 1)
    al = np.maximum(al * 0.75, core)
    px = np.full((64, 8, 4), 255, "uint8")
    px[..., 3] = (al * 255).astype("uint8")[:, None]
    Image.fromarray(px, "RGBA").save(OUT / "UI_Sky_Light_Line.png")
    yy, xx = np.mgrid[-1:1:128j, -1:1:128j]
    rad = np.clip(1 - np.hypot(xx, yy), 0, 1) ** 2
    px = np.full((128, 128, 4), 255, "uint8")
    px[..., 3] = (rad * 255).astype("uint8")
    Image.fromarray(px, "RGBA").save(OUT / "UI_Sky_Glow.png")


def flat(name, w, h, r, fill, edge=None, hole=None):
    """Flat round rectangle without a shadow. edge = (colour, width); hole = (inset, radius) cut out of the middle."""
    W, H = w * SS, h * SS
    im = Image.new("RGBA", (W, H), (0, 0, 0, 0))

    def rr(inset, radius):
        m = Image.new("L", (W, H), 0)
        ImageDraw.Draw(m).rounded_rectangle([inset * SS, inset * SS, W - inset * SS - 1, H - inset * SS - 1], max(0, radius) * SS, fill=255)
        return m
    base = np.zeros((H, W, 4), "uint8"); base[..., :3] = fill[:3]
    if edge:
        base[..., :3] = edge[0]
        inner = np.asarray(rr(edge[1], r - edge[1])) > 127
        base[inner, :3] = fill[:3]
    a = np.asarray(rr(0, r), float) * ((fill[3] if len(fill) > 3 else 255) / 255)
    if hole:
        a = a * (1 - np.asarray(rr(*hole), float) / 255)
    base[..., 3] = a.round().astype("uint8")
    im = Image.fromarray(base, "RGBA")
    fit(im, w, h).save(OUT / f"{name}.png")


CARD = (255, 251, 242)


def more_plates():
    plate("UI_Sky_Panel", 160, 160, 46, 8, CREAM, 0.34)
    plate("UI_Sky_Card", 120, 120, 30, 6, dict(top=CARD, bottom=CARD, lip=(214, 198, 172)), 0.30)
    flat("UI_Sky_Row", 72, 72, 26, (244, 232, 210))
    flat("UI_Sky_Card_Frame", 128, 128, 36, (238, 90, 36), hole=(8, 28))
    flat("UI_Sky_Card_Window", 64, 64, 0, CARD, hole=(0, 20))
    flat("UI_Sky_Track", 60, 40, 20, (226, 212, 186), edge=((200, 182, 150), 3))
    flat("UI_Sky_Bar_Blue", 60, 40, 20, (72, 158, 246), edge=((38, 112, 206), 3))
    flat("UI_Sky_Bar_Yellow", 60, 40, 20, (255, 204, 62), edge=((214, 146, 18), 3))
    flat("UI_Sky_Pip_On", 40, 20, 10, (255, 196, 48), edge=((214, 146, 18), 2))
    flat("UI_Sky_Pip_Off", 40, 20, 10, (214, 200, 174), edge=((190, 173, 142), 2))
    for name, track, dark, x in (("On", (40, 150, 92), (24, 112, 66), 158), ("Off", (196, 198, 202), (150, 154, 158), 52)):
        im = Image.new("RGBA", (210 * SS, 104 * SS), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        d.rounded_rectangle([0, 4 * SS, 210 * SS - 1, 100 * SS - 1], 48 * SS, fill=dark + (255,))
        d.rounded_rectangle([4 * SS, 10 * SS, 206 * SS - 1, 96 * SS - 1], 43 * SS, fill=track + (255,))
        for rad, col, dy in ((38, (214, 198, 172), 3), (37, (255, 253, 246), 0)):
            d.ellipse([(x - rad) * SS, (53 - rad + dy) * SS, (x + rad) * SS, (53 + rad + dy) * SS], fill=col + (255,))
        fit(im, 210, 104).save(OUT / f"UI_Sky_Toggle_{name}.png")
    # speed dial: cream plate, colour arc and ticks over 240 degrees
    n = 240 + 2 * PAD
    plate("UI_Sky_Speedo", 240, 240, 120, 9, CREAM, 0.34)
    im = Image.open(OUT / "UI_Sky_Speedo.png").convert("RGBA").resize((n * SS, n * SS), Image.LANCZOS)
    d = ImageDraw.Draw(im); c = n / 2 * SS; cy = c - 4 * SS
    stops = [(60, 178, 110), (255, 200, 60), (238, 90, 36)]
    for i in range(240):
        t = i / 239 * 2; k = min(1, int(t)); f = t - k
        col = tuple(round(stops[k][j] * (1 - f) + stops[k + 1][j] * f) for j in range(3))
        R = 102 * SS
        d.arc([c - R, cy - R, c + R, cy + R], 150 + i - 0.6, 150 + i + 1.6, fill=col + (255,), width=16 * SS)
    for i in range(9):
        an = np.radians(150 + i * 30); r0, r1 = 72 * SS, 81 * SS
        d.line([c + r0 * np.cos(an), cy + r0 * np.sin(an), c + r1 * np.cos(an), cy + r1 * np.sin(an)], fill=(20, 40, 75, 255), width=4 * SS)
    im.resize((n, n), Image.LANCZOS).save(OUT / "UI_Sky_Speedo.png")
    im = Image.new("RGBA", (20 * SS, 92 * SS), (0, 0, 0, 0))
    ImageDraw.Draw(im).polygon([(10 * SS, 2 * SS), (17 * SS, 84 * SS), (10 * SS, 90 * SS), (3 * SS, 84 * SS)], fill=(20, 40, 75, 255))
    fit(im, 20, 92).save(OUT / "UI_Sky_Needle.png")
    flat("UI_Sky_Hub", 40, 40, 20, (238, 90, 36), edge=((20, 40, 75), 6))


def icons2():
    """Second ChatGPT sheet: 4 x 4 icons."""
    sheet = Image.open(SRC / "c_icons2.png").convert("RGBA")
    names = ["Heart", "Heart_Empty", "Lock", "Gem", "Boost", "Engine", "Spring", "Ink", "Shield", "Sound", "Again", "House", "Pause", "Back", "Scrap", "Film"]
    cw, ch = sheet.width / 4, sheet.height / 4
    for i, n in enumerate(names):
        x, y = i % 4, i // 4
        c = sheet.crop((round(x * cw), round(y * ch), round((x + 1) * cw), round((y + 1) * ch)))
        a = np.array(c.getchannel("A"))
        edge = max(a[0].max(), a[-1].max(), a[:, 0].max(), a[:, -1].max())
        if edge > 20:
            print("WARNING", n, "touches its cell edge", edge)
        fit(trim(clean(c)), 160, 160).save(OUT / f"UI_Sky_Icon_{n}.png")
    print("ok")


def icons3():
    """Third ChatGPT sheet (menus round 2): 4 x 3 icons. Also draws the coral round plate for the tab in use."""
    plate("UI_Sky_Round_Coral", 164, 164, 82, 7, CORAL)
    sheet = Image.open(SRC / "r2_icons.png").convert("RGBA")
    names = ["Planet", "Road", "Streak", "Shop", "GiftOpen", "GiftClosed", "Flame", "Tick", "Flag", "Star", "StarOff", "Paint"]
    cw, ch = sheet.width / 4, sheet.height / 3
    for i, n in enumerate(names):
        x, y = i % 4, i // 4
        c = sheet.crop((round(x * cw), round(y * ch), round((x + 1) * cw), round((y + 1) * ch)))
        a = np.array(c.getchannel("A"))
        edge = max(a[0].max(), a[-1].max(), a[:, 0].max(), a[:, -1].max())
        if edge > 20:
            print("WARNING", n, "touches its cell edge", edge)
        size = 320 if n == "GiftOpen" else 200
        fit(trim(clean(c)), size, size).save(OUT / f"UI_Sky_Icon_{n}.png")
    print("ok")


def clean(im, keep=0.004):
    """Remove the faint coloured specks the generator leaves around the edges: weak alpha and small islands."""
    from scipy import ndimage as nd
    a = np.array(im)
    m = a[..., 3] > 90
    lab, n = nd.label(m)
    size = nd.sum(m, lab, range(1, n + 1))
    big = np.isin(lab, 1 + np.flatnonzero(size > keep * size.max()))
    near = nd.binary_dilation(big, iterations=1)
    a[..., 3] = np.where(near, a[..., 3], 0)
    # edge pixels take their colour from solid pixels further in, so no green or pale rim is left
    solid = nd.binary_erosion(a[..., 3] > 235, iterations=2)
    idx = nd.distance_transform_edt(~solid, return_distances=False, return_indices=True)
    rim = (a[..., 3] > 0) & ~solid
    a[rim, :3] = a[idx[0][rim], idx[1][rim], :3]
    return Image.fromarray(a, "RGBA")


def trim(im, pad=4, thr=10):
    a = np.array(im.getchannel("A"))
    ys, xs = np.where(a > thr)
    c = im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))
    o = Image.new("RGBA", (c.width + 2 * pad, c.height + 2 * pad), (0, 0, 0, 0))
    o.paste(c, (pad, pad))
    return o


def fit(im, w=None, h=None):
    """Scale with premultiplied alpha so no pale fringe appears."""
    k = min((w or 1e9) / im.width, (h or 1e9) / im.height)
    a = np.asarray(im, float)
    a[..., :3] *= a[..., 3:] / 255
    pm = [Image.fromarray(a[..., i].astype("float32"), "F").resize((round(im.width * k), round(im.height * k)), Image.LANCZOS) for i in range(4)]
    p = np.stack([np.asarray(x) for x in pm], -1)
    al = np.clip(p[..., 3:], 0, 255)
    rgb = np.where(al > 0.5, p[..., :3] / np.maximum(al, 0.5) * 255, 0)
    return Image.fromarray(np.concatenate([np.clip(rgb, 0, 255), al], -1).round().astype("uint8"), "RGBA")


def pieces():
    fit(trim(clean(Image.open(SRC / "c_logo.png").convert("RGBA"))), w=1100).save(OUT / "UI_Sky_Logo.png")
    fit(trim(Image.open(SRC / "c_brush.png").convert("RGBA")), h=420).save(OUT / "UI_Sky_Brush.png")
    sheet = Image.open(SRC / "c_icons.png").convert("RGBA")
    names = ["Calendar", "Gift", "Medal", "Pin", "Gear", "Wrench", "Globe", "Coin", "Sparkle"]
    cw, ch = sheet.width / 3, sheet.height / 3
    for i, n in enumerate(names):
        x, y = i % 3, i // 3
        c = sheet.crop((round(x * cw), round(y * ch), round((x + 1) * cw), round((y + 1) * ch)))
        a = np.array(c.getchannel("A"))
        edge = max(a[0].max(), a[-1].max(), a[:, 0].max(), a[:, -1].max())
        if edge > 20:
            print("WARNING", n, "touches its cell edge", edge)
        fit(trim(clean(c)), 160, 160).save(OUT / f"UI_Sky_Icon_{n}.png")
    print("ok")


def sheet():
    fs = sorted(OUT.glob("*.png"))
    s = Image.new("RGB", (1900, 1500), (96, 150, 90))
    x = y = 10; row = 0
    for f in fs:
        im = Image.open(f).convert("RGBA")
        if im.width > 700: im = im.resize((700, im.height * 700 // im.width))
        if x + im.width > 1890: x = 10; y += row + 10; row = 0
        s.paste(im, (x, y), im); x += im.width + 10; row = max(row, im.height)
    s.save(sys.argv[2])


if __name__ == "__main__":
    {"plates": plates, "pieces": pieces, "icons2": icons2, "icons3": icons3, "sheet": sheet}[sys.argv[1]]()
