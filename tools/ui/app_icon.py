"""Builds the Android app icon from the two pictures in Docs/incoming-art/ui-gpt/icon: adaptive layers (432 px), full square icon (512 px, also for the store) and a round one."""
import numpy as np
from PIL import Image, ImageDraw
ZOOM = 1.36
SRC, OUT = 'Docs/incoming-art/ui-gpt/icon/', 'Assets/Art/Icon/'
rgb = np.asarray(Image.open(SRC + 'icon_fg.png').convert('RGB')).astype(np.float32) / 255
a = 1 - np.clip((np.minimum(rgb[..., 0], rgb[..., 2]) - rgb[..., 1]) * 1.15 - 0.06, 0, 1); a[a < 0.06] = 0
col = np.clip((rgb - np.array([1, 0, 1], np.float32) * (1 - a[..., None])) / np.maximum(a[..., None], 0.05), 0, 1)
spill = np.maximum(np.minimum(col[..., 0], col[..., 2]) - col[..., 1], 0) * (a < 0.98); col[..., 0] -= spill; col[..., 2] -= spill
pm = np.dstack([col * a[..., None], a])                                       # premultiplied: no pink rim after scaling
ys, xs = np.where(a > 0.1); cy, cx = (ys.min() + ys.max()) / 2, (xs.min() + xs.max()) / 2; half = 1024 / ZOOM / 2
y0, x0 = int(cy - half), int(cx - half); side = int(2 * half); pad = 600                                  # centred and enlarged: it must read at 48 px
pm = np.pad(pm, ((pad, pad), (pad, pad), (0, 0)))[y0 + pad:y0 + pad + side, x0 + pad:x0 + pad + side]
def fit(n):
    c = np.dstack([np.asarray(Image.fromarray(pm[..., i].astype(np.float32), 'F').resize((n, n), Image.LANCZOS)) for i in range(4)])
    al = np.clip(c[..., 3], 0, 1); return Image.fromarray((np.dstack([np.clip(c[..., :3] / np.maximum(al[..., None], 1e-3), 0, 1), al]) * 255 + 0.5).astype(np.uint8), 'RGBA')
bg = Image.open(SRC + 'icon_bg.png').convert('RGBA').crop((140, 280, 884, 1024))                        # lower part, so the hills stay inside the visible circle
fit(432).save(OUT + 'icon_foreground.png'); bg.resize((432, 432), Image.LANCZOS).save(OUT + 'icon_background.png')
big = bg.resize((768, 768), Image.LANCZOS); big.alpha_composite(fit(768)); full = big.crop((128, 128, 640, 640))      # launchers show the middle two thirds of an adaptive icon
full.convert('RGB').save(OUT + 'icon_full.png')
m = Image.new('L', (2048, 2048), 0); ImageDraw.Draw(m).ellipse((8, 8, 2040, 2040), fill=255); rnd = full.copy(); rnd.putalpha(m.resize((512, 512), Image.LANCZOS)); rnd.save(OUT + 'icon_round.png')
