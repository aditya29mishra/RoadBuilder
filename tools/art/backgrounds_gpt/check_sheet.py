#!/usr/bin/env python3
"""Still of each world: scene as painted | layers stacked with the car | the joins in the middle of the view.
uv run --with pillow tools/art/backgrounds_gpt/check_sheet.py <out.png> <world> ..."""
import json, os, sys
from PIL import Image, ImageDraw
D = "Docs/incoming-art/backgrounds-gpt/"; W, V = 1536, 768
car = Image.open("Assets/Art/Smooth/Vehicles5/previews/vehicle-car.png").convert("RGBA")
car = car.crop(car.getchannel("A").point(lambda v: 255 if v > 127 else 0).getbbox()); car = car.resize((172, round(car.height*172/car.width)), Image.LANCZOS)
def put(o, i, x, y): t = Image.new("RGBA", o.size); t.paste(i, (int(x), int(y))); o.alpha_composite(t)
def stack(w, seam):
    L = D + w + "_layers/"; info = json.load(open(L + "layers.json")); sky = Image.open(L + "sky.png").convert("RGBA")
    o = sky.resize((W, V)) if sky.width < 10 else sky.resize((round(sky.width*V/sky.height), V)).crop((0, 0, W, V))
    if info["disc"]:
        s = Image.open(L + "sun.png").convert("RGBA"); z = 300 if info["disc"] == "sun" else 150; put(o, s.resize((z, z), Image.LANCZOS), W*.8 - z/2, V*.2 - z/2)
    for n, (x, y, k) in zip("abcd", [(150,40,.62),(900,150,.6),(1300,60,.6),(500,200,.5)]):
        if os.path.exists(L + f"cloud_{n}.png") and n != "d": c = Image.open(L + f"cloud_{n}.png"); put(o, c.resize((round(c.width*k), round(c.height*k)), Image.LANCZOS), x, y)
    for k in ("far", "mid", "near"):
        i = Image.open(L + k + ".png"); y = info[k]; x0 = W//2 - i.width if seam else -int(i.width*.12)
        for x in (x0, x0 + i.width):
            put(o, i, x, y)
            if y + i.height < V: put(o, i.crop((0, i.height-1, i.width, i.height)).resize((i.width, V - y - i.height + 1)), x, y + i.height - 1)
    if not seam:
        d = ImageDraw.Draw(o); d.rectangle((0, 471, W, 547), fill=(70,75,87,255)); d.rectangle((0, 471, W, 479), fill=(116,123,136,255)); put(o, car, 560, 473 - car.height)
    return o.convert("RGB")
ws = sys.argv[2:]; cw, ch = 700, 350
sheet = Image.new("RGB", (cw*3 + 40, len(ws)*(ch + 10)), (20, 22, 26))
for n, w in enumerate(ws):
    sc = Image.open(D + ("00_style_master.png" if w == "summer" else w + "_scene.png")).convert("RGB"); sc = sc.resize((525, 350), Image.LANCZOS)
    sheet.paste(sc, (0, n*(ch+10))); sheet.paste(stack(w, False).resize((cw, ch), Image.LANCZOS), (545, n*(ch+10))); sheet.paste(stack(w, True).resize((cw, ch), Image.LANCZOS), (545+cw+10, n*(ch+10)))
sheet.crop((0, 0, 545+cw*2+10, sheet.height)).save(sys.argv[1])
