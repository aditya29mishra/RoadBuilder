#!/usr/bin/env python3
"""World selection pictures (512x288), composed from the exported game layers so the card shows what the game shows.
uv run --with pillow --with numpy tools/art/backgrounds_gpt/make_cards.py <world> ...
Then in Unity: Road Builder > Catalog > Link Painted World Cards."""
import os, sys
import numpy as np
from PIL import Image
O = "Assets/Art/Smooth/Backgrounds/Painted/"; W, V = 1280, 720
def put(o, i, x, y): t = Image.new("RGBA", o.size); t.paste(i, (int(x), int(y))); o.alpha_composite(t)
for w in sys.argv[1:]:
    L = f"{O}{w}/bg_{w}_"; get = lambda n: Image.open(L + n + ".png").convert("RGBA")
    sky = get("sky"); o = sky.resize((W, V)) if sky.width <= 4 else sky.crop((0, 0, W, V))
    for n, x, y in (("cloud_a", 470, 60), ("cloud_b", 40, 190)):
        if os.path.exists(L + n + ".png"): put(o, get(n), x, y)
    for n, z in (("sun_256", 281), ("moon_256", 140)):
        if os.path.exists(L + n + ".png"): put(o, get(n).resize((z, z), Image.LANCZOS), 1090 - z/2, 140 - z/2)
    for k in ("far", "mid", "near"):
        i = get(k); x = 0
        if k == "near":                                        # the tallest prop stands left of the middle
            a = np.asarray(i.getchannel("A")) > 128; top = a.argmax(0); m = np.where(top < top.min() + 60)[0]
            x = int(W * .27 - np.median(m)) % i.width - i.width
        while x < W: put(o, i, x, V - i.height); x += i.width
    o.convert("RGB").resize((512, 288), Image.LANCZOS).save(f"{O}{w}/card_{w}.png")
    print(w, "card")
