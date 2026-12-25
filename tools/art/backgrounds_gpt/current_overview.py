#!/usr/bin/env python3
"""Overview of the backgrounds now in the game, composed from each BackgroundSkin (reads Assets, writes only the output).
uv run --with pillow tools/art/backgrounds_gpt/current_overview.py <out.png>"""
import glob, re, sys
from PIL import Image, ImageDraw, ImageFont
guid = {}
for m in glob.glob("Assets/Art/**/*.png.meta", recursive=True):
    g = re.search(r"guid: (\w+)", open(m).read(400))
    if g: guid[g[1]] = m[:-5]
NAMES = {"countryside": "Rolling Hills", "desert": "Desert", "nightcity": "Night City"}
W, H = 1152, 576                        # one 2:1 screen in layer pixels
def scene(asset):
    t = open(asset).read()
    def img(k):
        m = re.search(r"^  %s: \{.*guid: (\w+)" % k, t, re.M)
        return Image.open(guid[m[1]]).convert("RGBA") if m and m[1] in guid else None
    out = Image.new("RGBA", (W, H))
    def tile(i):
        for x in range(0, W, i.width): 
            lay = Image.new("RGBA", (W, H)); lay.paste(i, (x, H - i.height)); out.alpha_composite(lay)
    for k in ("sky", "overlay"):
        if (i := img(k)): tile(i)
    if (i := img("sun")):
        lay = Image.new("RGBA", (W, H)); lay.paste(i, (int(W*.8) - i.width//2, int(H*.23) - i.height//2)); out.alpha_composite(lay)
    for k in ("far", "mid", "near"):
        if (i := img(k)): tile(i)
        else: print("missing", k, asset)
    return out.convert("RGB")
items = []
for a in glob.glob("Assets/Resources/Backgrounds/*_smooth.asset"):
    k = a.split("/")[-1][:-len("_smooth.asset")]
    items.append((NAMES.get(k) or k.replace("world_", "").replace("-", " ").title(), a))
items.sort()
cw, ch, lab, gap, cols = 560, 280, 36, 12, 4
rows = -(-len(items) // cols)
sheet = Image.new("RGB", (cols*(cw+gap)+gap, rows*(ch+lab+gap)+gap), (24, 26, 30))
d = ImageDraw.Draw(sheet); f = ImageFont.load_default(24)
for n, (name, a) in enumerate(items):
    x, y = gap + n % cols*(cw+gap), gap + n//cols*(ch+lab+gap)
    sheet.paste(scene(a).resize((cw, ch), Image.LANCZOS), (x, y+lab)); d.text((x+4, y+4), name, fill="white", font=f)
sheet.save(sys.argv[1]); print(len(items), sheet.size)
