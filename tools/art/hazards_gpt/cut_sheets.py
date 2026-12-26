#!/usr/bin/env python3
"""Cuts the painted pickup, robot, alien, Road-Eater and projectile sheets (Docs/incoming-art/hazards-gpt) into sprites.
Background is flat magenta. Solid art gets a soft edge with the magenta spill removed; glass areas are un-mixed so they become see-through.
Needs Pillow and numpy. Usage: cut_sheets.py [project root]"""
import json, os, sys
import numpy as np
from PIL import Image, ImageFilter
ROOT = sys.argv[1] if len(sys.argv) > 1 else os.path.abspath(os.path.join(os.path.dirname(__file__), '../../..'))
SRC, OUT = ROOT + '/Docs/incoming-art/hazards-gpt/', ROOT + '/Assets/Art/Smooth/Painted/'

def dilate(m, n):
    return np.asarray(Image.fromarray((m * 255).astype('uint8')).filter(ImageFilter.MaxFilter(2 * n + 1))) > 0

def key(rgb, glass=None, band=4):
    """RGBA float image. glass: bool mask of areas that are see-through."""
    c = rgb.astype('f4') / 255; k = np.clip(np.minimum(c[..., 0], c[..., 2]) - c[..., 1], 0, 1)
    bg = (k > 0.86) & (c[..., 0] > 0.86) & (c[..., 2] > 0.86)
    near = dilate(bg, band)
    a = np.ones(k.shape, 'f4'); a[near] = 1 - np.clip((k[near] - 0.06) / 0.88, 0, 1); a[bg] = 0
    if glass is not None:
        g = glass & ~near; kg = np.clip((k - 0.12) / 0.86, 0, 1); a[g] = 1 - kg[g]
    m = np.array([1, 0.004, 0.99], 'f4'); aa = np.maximum(a, 0.02)[..., None]
    f = np.clip((c - (1 - aa) * m) / aa, 0, 1)
    edge = (a < 0.999)
    f = np.where(edge[..., None], f, c)
    return clean(np.dstack([f, a]))

def clean(im):
    """Removes specks: islands under 14 pixels, and pieces of a neighbour picture that touch the cut edge."""
    m = im[..., 3] > 0.08; H, W = m.shape; lab = np.zeros((H, W), 'i4'); n = 0; big = 0; info = {}
    for sy, sx in zip(*np.where(m)):
        if lab[sy, sx]: continue
        n += 1; lab[sy, sx] = n; st = [(sy, sx)]; area = 0; edge = False
        while st:
            y, x = st.pop(); area += 1; edge |= y == 0 or x == 0 or y == H - 1 or x == W - 1
            for yy, xx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                if 0 <= yy < H and 0 <= xx < W and m[yy, xx] and not lab[yy, xx]: lab[yy, xx] = n; st.append((yy, xx))
        info[n] = (area, edge); big = max(big, area)
    bad = [i for i, (a, e) in info.items() if a < 14 or (e and a < big * 0.04)]
    kill = np.isin(lab, bad) | ~dilate(np.isin(lab, [i for i in info if i not in bad]), 2); im = im.copy(); im[kill, 3] = 0; return im

def bbox(im, t=0.05):
    ys, xs = np.where(im[..., 3] > t); return xs.min(), ys.min(), xs.max() + 1, ys.max() + 1

def pil(im):
    im = im.copy(); inv = im[..., 3] < 0.01          # give clear pixels a neighbour colour, so scaling makes no dark rim
    im[inv, :3] = im[~inv, :3].mean(0) if (~inv).any() else 0
    return Image.fromarray((np.clip(im, 0, 1) * 255 + 0.5).astype('uint8'), 'RGBA')

def scale(im, w, h):
    p = np.asarray(im).astype('f4') / 255; p[..., :3] *= p[..., 3:]                     # premultiplied, so edges stay clean
    ch = [np.asarray(Image.fromarray(p[..., i]).resize((w, h), Image.LANCZOS)) for i in range(4)]
    a = np.clip(ch[3], 0, 1); o = np.dstack([np.clip(ch[i] / np.maximum(a, 1e-3), 0, 1) for i in range(3)] + [a])
    return Image.fromarray((o * 255 + 0.5).astype('uint8'), 'RGBA')

def square(im, size, pad=4):
    x0, y0, x1, y1 = bbox(im); p = pil(im[y0:y1, x0:x1]); s = (size - 2 * pad) / max(p.size)
    q = scale(p, max(1, round(p.width * s)), max(1, round(p.height * s))); o = Image.new('RGBA', (size, size), (255, 255, 255, 0))
    o.paste(q, ((size - q.width) // 2, (size - q.height) // 2)); return o

def save(im, rel):
    p = OUT + rel; os.makedirs(os.path.dirname(p), exist_ok=True); im.save(p)

def load(n): return np.asarray(Image.open(SRC + n + '.png').convert('RGB'))

meta = {}
# ---- pickups 4 x 3
s = load('pickups'); H, W = s.shape[:2]; cw, ch = W / 4, H / 3
names = ['Coin', 'Heart', 'InkCanister', 'Pickup_Gem', 'Pickup_Shield', 'Pickup_Magnet', 'Pickup_Double', 'Pickup_SlowMo', 'Pickup_Ghost', 'Pickup_Ring', 'Pickup_Ring_Overload', 'Star']
for i, n in enumerate(names):
    r, c = divmod(i, 4); cell = s[int(r * ch):int((r + 1) * ch), int(c * cw):int((c + 1) * cw)]; glass = None
    if n == 'InkCanister':
        glass = np.zeros(cell.shape[:2], bool); im0 = key(cell); x0, y0, x1, y1 = bbox(im0); glass[y0 + int((y1 - y0) * .2):y0 + int((y1 - y0) * .5)] = True
    save(square(key(cell, glass), 128 if n == 'Coin' else 256 if 'Ring' in n else 192), 'Pickups/%s.png' % n)
st = np.asarray(Image.open(OUT + 'Pickups/Star.png')).astype('f4') / 255                 # the tintable star: same shape, light grey
l = st[..., :3].max(2); st[..., :3] = np.clip(0.72 + 0.34 * (l - 0.6) / 0.4, 0.6, 1)[..., None]; save(Image.fromarray((st * 255).astype('uint8'), 'RGBA').resize((96, 96), Image.LANCZOS), 'Pickups/Star_White.png')

# ---- projectiles 5 x 4
s = load('shots'); H, W = s.shape[:2]; cw, ch = W / 5, H / 4
names = ['prj_acidglob', 'prj_boulder', 'prj_bubble', 'prj_crystal', 'prj_drone', 'prj_gravityorb', 'prj_gumdrop', 'prj_iceshard', 'prj_lavabomb', 'prj_meteorcore', 'prj_neonbolt', 'prj_sandspike', 'prj_shadoworb',
         'prj_stormpearl', 'prj_thornball', 'rob0_rock', 'rob0_bolt', 'rob0_bubble', 'prj_bomb', 'prj_saw']
for i, n in enumerate(names):
    r, c = divmod(i, 5); cell = s[int(r * ch):int((r + 1) * ch), int(c * cw):int((c + 1) * cw)]
    glass = np.ones(cell.shape[:2], bool) if n in ('prj_bubble', 'prj_neonbolt', 'prj_stormpearl', 'rob0_bolt', 'prj_meteorcore', 'prj_lavabomb') else None
    save(square(key(cell, glass), 192), 'Projectiles/%s.png' % n)

# ---- six poses that must share one pivot: aligned on the lower half (hull), which does not change between poses
def poses(sheet, names, folder, dome):
    s = load(sheet); H, W = s.shape[:2]; cw, ch = W // 3, H // 2; ims = []
    for i in range(6):
        r, c = divmod(i, 3); cell = s[r * ch:(r + 1) * ch, c * cw:(c + 1) * cw]; g = None
        if dome:
            x0, y0, x1, y1 = bbox(key(cell)); g = np.zeros(cell.shape[:2], bool); g[:y0 + int((y1 - y0) * .56)] = True
        ims.append(key(cell, g))
    def lum(im): x = im[..., :3].mean(2) * im[..., 3]; x = x.copy(); x[:int(ch * .55)] = 0; return x
    ref = np.fft.rfft2(lum(ims[0])); shifts = []
    for im in ims:
        cc = np.fft.irfft2(ref * np.conj(np.fft.rfft2(lum(im))), s=(ch, cw)); y, x = np.unravel_index(cc.argmax(), cc.shape)
        shifts.append((x - cw if x > cw // 2 else x, y - ch if y > ch // 2 else y))
    big = [np.zeros((ch + 160, cw + 160, 4), 'f4') for _ in ims]
    for b, im, (dx, dy) in zip(big, ims, shifts): b[80 + dy:80 + dy + ch, 80 + dx:80 + dx + cw] = im
    bb = np.array([bbox(b) for b in big]); x0, y0, x1, y1 = bb[:, 0].min() - 4, bb[:, 1].min() - 4, bb[:, 2].max() + 4, bb[:, 3].max() + 4
    for b, n in zip(big, names): save(pil(b[y0:y1, x0:x1]), '%s/%s.png' % (folder, n))
    meta[folder] = dict(size=[int(x1 - x0), int(y1 - y0)], shifts=[list(map(int, q)) for q in shifts], boxes=[[int(v) for v in (q[0] - x0, q[1] - y0, q[2] - x0, q[3] - y0)] for q in bb])
N = ['idle', 'eye_open', 'eye_angry', 'hurt', 'firing', 'damaged']
poses('robot', ['rob0_' + n for n in N], 'RoB0', False)
poses('alien', ['alien_' + n for n in N], 'Alien', True)

# ---- Road-Eater parts
s = load('eater'); H, W = s.shape[:2]; k = key(s)
def part(x0, y0, x1, y1, n, tw):
    im = k[y0:y1, x0:x1]; a, b, c, d = bbox(im); p = pil(im[b:d, a:c]); f = tw / p.width; q = scale(p, tw, round(p.height * f)); save(q, 'RoadEater/%s.png' % n)
    meta[n] = dict(src=[int(x0 + a), int(y0 + b), int(x0 + c), int(y0 + d)], size=list(q.size), f=f)
part(0, 0, 780, 560, 'eater_upper_head', 512); part(0, 580, 780, H, 'eater_lower_jaw', 470); part(790, 0, W, 540, 'eater_body_segment', 256); part(790, 560, W, H, 'eater_tail', 360)
json.dump(meta, open('tools/art/hazards_gpt/cut_info.json', 'w'), indent=1); print(json.dumps(meta))
