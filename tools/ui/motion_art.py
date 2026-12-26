"""Cuts the two pictures of the motion pass (magenta key) into Clear Sky UI art. Run from the project folder."""
import numpy as np
from PIL import Image
SRC, OUT = 'Docs/incoming-art/ui-gpt/motion/', 'Assets/Art/UI/ClearSky/'

def cut(name, w, h, out):
    rgb = np.asarray(Image.open(SRC + name).convert('RGB')).astype(np.float32) / 255
    r, g, b = rgb[..., 0], rgb[..., 1], rgb[..., 2]
    a = 1 - np.clip((np.minimum(r, b) - g) * 1.15 - 0.06, 0, 1)                 # how much magenta shows through
    a[a < 0.06] = 0
    key = np.array([1, 0, 1], np.float32)
    col = np.clip((rgb - key * (1 - a[..., None])) / np.maximum(a[..., None], 0.05), 0, 1)
    spill = np.maximum(np.minimum(col[..., 0], col[..., 2]) - col[..., 1], 0) * (a < 0.98)
    col[..., 0] -= spill; col[..., 2] -= spill
    im = np.dstack([col * a[..., None], a])                                       # premultiplied while scaling: no dark or pink rim
    ys, xs = np.where(a > 0.05); im = im[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    ch = [Image.fromarray(im[..., i].astype(np.float32), 'F').resize((w, h), Image.LANCZOS) for i in range(4)]
    im = np.dstack([np.asarray(c) for c in ch]); al = np.clip(im[..., 3], 0, 1)
    out_rgb = np.clip(im[..., :3] / np.maximum(al[..., None], 1e-3), 0, 1)
    Image.fromarray((np.dstack([out_rgb, al]) * 255 + 0.5).astype(np.uint8), 'RGBA').save(OUT + out)

cut('stroke.png', 1536, 540, 'UI_Sky_Stroke.png')
cut('stamp.png', 384, 384, 'UI_Sky_Stamp.png')
