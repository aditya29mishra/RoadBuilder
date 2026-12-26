"""Renders the menu and the 24 world loops: 16 bars each (A 8, B 8), seamless. Usage: make_music.py OUTDIR [id ...]"""
import sys, os, numpy as np
from concurrent.futures import ProcessPoolExecutor
sys.path.insert(0, os.path.dirname(__file__)); import dsp; from dsp import *
MAJ, MIN, DOR, MIX, LYD, PHR, HAR = [0, 2, 4, 5, 7, 9, 11], [0, 2, 3, 5, 7, 8, 10], [0, 2, 3, 5, 7, 9, 10], [0, 2, 4, 5, 7, 9, 10], [0, 2, 4, 6, 7, 9, 11], [0, 1, 3, 5, 7, 8, 10], [0, 2, 3, 5, 7, 8, 11]
P1, P2, P3, P4, P5, P6 = [0, 4, 5, 3], [0, 5, 3, 4], [0, 3, 4, 3], [0, 6, 5, 4], [0, 2, 3, 4], [5, 3, 0, 4]
BEAT = dict(pop=('k...s...k.k.s...', 'h.h.h.h.h.h.h.o.', '....c.......c...'), four=('k...k...k...k...', '..o...o...o...o.', '....c.......c...'), bounce=('k..k..s...k.s...', 'x.xxx.xxx.xxx.xx', '......r..r......'),
            train=('k.s.k.s.k.s.k.ss', 'xxxxxxxxxxxxxxxx', '................'), half=('k.........k.....', 'h...h...h...h.h.', '........s.......'), shuffle=('k.....s..k....s.', 'h..hh..hh..hh..h', '................'),
            tribal=('k..t..T.k.t..T..', 'x.x.x.x.x.x.x.x.', '....r..r....r..r'), soft=('k.......k.......', 'x...x...x...x...', '....r.......r...'), drive=('k.k.s...k.k.s.k.', 'hhhhhhhhhhhhhhoh', '....c.......c...'), mech=('k..k..k.k..k..k.', '..h...h...h...h.', '....s..r....s.r.'))
# id: bpm, root, scale, chords A, chords B, beat, lead A, lead B, comp, comp style, bass, bass style, pad level, reverb, swing
W = {
 'menu': (112, 60, MAJ, P1, P6, 'pop', 'marimba', 'supersaw', 'nylon', 'off', 'bass', 'bounce', .5, .22, 0), 'world-rolling-hills': (118, 62, MAJ, P2, P1, 'pop', 'pluck', 'flute', 'nylon', 'arp', 'bass', 'bounce', .4, .2, 0),
 'world-summer': (122, 57, MAJ, P1, P2, 'bounce', 'marimba', 'brass', 'pluck', 'off', 'bass', 'syn', .4, .18, 0), 'world-spring-blossom': (108, 64, MAJ, P2, P5, 'soft', 'flute', 'glock', 'pluck', 'arp', 'upright', 'root', .55, .32, 0),
 'world-autumn-leaves': (100, 57, DOR, P3, P2, 'shuffle', 'epiano', 'flute', 'nylon', 'arp', 'upright', 'walk', .45, .26, .12), 'world-winter': (96, 62, MAJ, P6, P1, 'soft', 'glock', 'flute', 'epiano', 'arp', 'sub', 'root', .7, .42, 0),
 'world-christmas': (124, 60, MAJ, P2, P1, 'train', 'glock', 'brass', 'bell', 'off', 'upright', 'walk', .4, .3, .08), 'world-arctic': (92, 59, LYD, P5, P2, 'half', 'bell', 'flute', 'epiano', 'arp', 'sub', 'root', .85, .5, 0),
 'world-canyon': (112, 57, MIX, P4, P3, 'tribal', 'nylon', 'brass', 'nylon', 'arp', 'bass', 'syn', .4, .3, 0), 'world-coast': (116, 65, MAJ, P1, P3, 'bounce', 'marimba', 'nylon', 'nylon', 'off', 'upright', 'syn', .4, .2, .08),
 'world-desert': (110, 62, PHR, P3, P4, 'tribal', 'nylon', 'flute', 'pluck', 'arp', 'bass', 'root', .5, .3, 0), 'world-farm': (126, 67, MAJ, P3, P1, 'train', 'banjo', 'flute', 'banjo', 'off', 'upright', 'bounce', .25, .14, .1),
 'world-jungle': (114, 60, DOR, P3, P4, 'tribal', 'kalimba', 'flute', 'marimba', 'arp', 'bass', 'syn', .4, .26, 0), 'world-wild-west': (120, 64, MIX, P3, P4, 'train', 'banjo', 'brass', 'nylon', 'off', 'upright', 'bounce', .3, .2, 0),
 'world-mars': (108, 57, MIN, P4, P2, 'mech', 'lead', 'supersaw', 'pluck', 'arp', 'bass', 'eight', .6, .3, 0), 'world-moon': (88, 61, LYD, P5, P2, 'half', 'bell', 'epiano', 'epiano', 'arp', 'sub', 'root', .9, .55, 0),
 'world-industrial': (124, 52, MIN, P4, P3, 'mech', 'lead', 'brass', 'organ', 'stab', 'bass', 'eight', .35, .2, 0), 'world-night-city': (106, 58, DOR, P2, P4, 'pop', 'epiano', 'supersaw', 'epiano', 'stab', 'bass', 'syn', .55, .26, .06),
 'world-synthwave': (112, 57, MIN, P4, P6, 'four', 'supersaw', 'lead', 'pluck', 'arp', 'bass', 'eight', .7, .3, 0), 'world-candy-land': (132, 65, MAJ, P1, P2, 'pop', 'glock', 'lead', 'marimba', 'off', 'bass', 'bounce', .35, .18, 0),
 'world-cave': (94, 55, MIN, P3, P4, 'half', 'kalimba', 'bell', 'marimba', 'arp', 'sub', 'root', .7, .55, 0), 'world-cloud-kingdom': (104, 64, LYD, P5, P1, 'soft', 'bell', 'flute', 'pluck', 'arp', 'sub', 'root', .85, .42, 0),
 'world-haunted-halloween': (116, 57, HAR, P3, P4, 'bounce', 'organ', 'glock', 'pluck', 'off', 'upright', 'walk', .5, .34, .1), 'world-underwater': (90, 60, MAJ, P5, P6, 'soft', 'epiano', 'marimba', 'kalimba', 'arp', 'sub', 'root', .85, .5, 0),
 'world-volcano': (132, 52, PHR, P4, P3, 'drive', 'brass', 'lead', 'organ', 'stab', 'bass', 'eight', .4, .22, 0)}
RH = ['x..x..x.x...x...', 'x.x.x...x..x..x.', 'x...x.x.x.x.....', 'x..x.x..x.x.x...', 'x.xx..x.x...x.x.', 'x.....x.x.x.x...']
def deg(root, sc, d): return root + 12 * (d // 7) + sc[d % 7]
def render(name):
    bpm, root, sc, A, B, beat, la, lb, comp, cst, bs, bst, padl, rv, sw = W[name]
    import zlib; r = np.random.default_rng(zlib.crc32(name.encode())); dsp.rng = np.random.default_rng(5)
    st = 60 / bpm / 4; N = int(16 * 16 * st * SR); cache = {}
    bus = {k: np.zeros(N) for k in ('drum', 'bass', 'comp', 'lead', 'pad', 'kick')}
    def put(b, x, step, g):
        off = sw * st if step % 2 else 0; i = int((step * st + off) * SR); j = np.arange(i, i + len(x)) % N; np.add.at(bus[b], j, x * g) if len(x) > N else bus[b].__setitem__(j, bus[b][j] + x * g)
    def note(ins, m, d):
        k = (ins, m, round(d, 3))
        if k not in cache: cache[k] = INS[ins](m, d)
        return cache[k]
    chords = A + A + B + B
    # ---- melody: one motif per section, repeated with a changed ending, strong beats on chord notes
    def section(prog, ins, bar0, octv, seed):
        rr = np.random.default_rng(seed); r1, r2 = RH[rr.integers(6)], RH[rr.integers(6)]; steps = rr.choice([-2, -1, -1, 0, 1, 1, 2, 3], 40); cur = 7 + int(rr.choice([0, 2, 4]))
        first = {}
        for b in range(8):
            ch = prog[b % 4]; rhy = r1 if b % 2 == 0 else r2; pos = [i for i, c in enumerate(rhy) if c == 'x']
            if b in (3, 7): pos = [p for p in pos if p < 9] or [0]
            for k, p in enumerate(pos):
                if b in (4, 5) and (b - 4, k) in first: d = first[(b - 4, k)] + (0 if prog[b % 4] == prog[(b - 4) % 4] else 0)
                else:
                    d = cur + int(steps[(b * 5 + k) % 40])
                    if p % 8 == 0:                                       # land on a chord note
                        tones = [ch + o for o in (0, 2, 4, 7, 9, 11, -3, -5)]; d = min(tones, key=lambda q: abs(q - d))
                    d = max(3, min(13, d)); cur = d; first[(b, k)] = d
                if b in (3, 7) and k == len(pos) - 1: d = 7 if b == 7 else min((ch + 7, ch + 9, ch + 4), key=lambda q: abs(q - d)); cur = d
                nx = pos[k + 1] if k + 1 < len(pos) else min(16, p + (6 if b in (3, 7) else 3)); L = (nx - p) * st * .92
                put('lead', note(ins, deg(root, sc, d) + octv, L), (bar0 + b) * 16 + p, .9 if p % 4 == 0 else .72)
                if ins in ('glock', 'bell', 'marimba', 'kalimba', 'pluck') and p % 8 == 0: put('lead', note(ins, deg(root, sc, d - 2) + octv, L), (bar0 + b) * 16 + p, .32)      # a third below
    s0 = int(r.integers(1 << 30)); hi = {'glock': 12, 'bell': 0, 'flute': 0, 'banjo': 0}
    section(A, la, 0, hi.get(la, 0) - (12 if root > 63 and la not in ('glock',) else 0), s0); section(B, lb, 8, hi.get(lb, 0) - (12 if root > 63 and lb not in ('glock',) else 0), s0 + 1)
    # ---- harmony, bass, drums
    pats = BEAT[beat]
    for b, ch in enumerate(chords):
        z = b * 16; tri = [deg(root, sc, ch + k) for k in (0, 2, 4)]; tri = [m - 12 if m > root + 9 else m for m in tri]
        for m in tri: put('pad', note('pad', m, 16 * st), z, .33)
        put('pad', note('pad', deg(root, sc, ch) - 12, 16 * st), z, .3)
        if cst == 'arp':
            seq = [tri[0], tri[1], tri[2], tri[0] + 12, tri[2], tri[1], tri[2], tri[0] + 12]
            for i in range(8): put('comp', note(comp, seq[i], 2 * st * 1.4), z + i * 2, .5 if i % 4 else .65)
        elif cst == 'off':
            for i in (2, 6, 10, 14): [put('comp', note(comp, m, st * 1.5), z + i, .5) for m in tri]
        else:
            for i in (0, 3, 6, 10, 12): [put('comp', note(comp, m, st * 1.6), z + i, .42) for m in tri]
        rt = deg(root, sc, ch) - 24; rt += 12 if rt < 31 else 0; f5, up = deg(root, sc, ch + 4) - 24, rt + 12; f5 += 12 if f5 < 31 else 0
        nxt = deg(root, sc, chords[(b + 1) % 16]) - 24; nxt += 12 if nxt < 31 else 0
        line = {'root': [(0, rt, 10), (10, f5, 5)], 'bounce': [(0, rt, 3), (4, up, 2), (6, f5, 2), (8, rt, 3), (12, up, 2), (14, f5, 2)], 'syn': [(0, rt, 3), (3, rt, 2), (6, up, 2), (8, rt, 2), (11, f5, 2), (14, up, 2)],
                'walk': [(0, rt, 4), (4, deg(root, sc, ch + 2) - 24 + (12 if deg(root, sc, ch + 2) - 24 < 31 else 0), 4), (8, f5, 4), (12, (nxt + f5) // 2 if (nxt + f5) // 2 != nxt else nxt + 2, 4)], 'eight': [(i, rt if i % 8 != 6 else up, 1.7) for i in range(0, 16, 2)]}[bst]
        for p, m, L in line: put('bass', note(bs, m, L * st * .95), z + p, 1)
        for pat in pats:
            for i, c in enumerate(pat):
                if c == '.' or (b in (0,) and False): continue
                g = dict(k=1, s=.75, c=.6, h=.32, o=.36, x=.3, r=.4, t=.6, T=.55, z=.5)[c] * (1 if i % 4 == 0 else .82) * float(r.uniform(.92, 1.05))
                if c not in cache: cache[c] = DR[c]()
                if b in (7, 15) and i >= 12 and c in 'hxo': continue
                put('kick' if c == 'k' else 'drum', cache[c], z + i, g)
        if b in (7, 15):                                                 # fill into the next section
            for i, q in ((12, 'T'), (13, 'T'), (14, 't'), (15, 's')): cache.setdefault(q, DR[q]()); put('drum', cache[q], z + i, .55)
        if b in (0, 8): cache.setdefault('z', crash()); put('drum', cache['z'], z, .4)
    def lvl(x, target): e = np.sqrt((x ** 2).mean()); return x * (target / e) if e > 1e-6 else x
    env = np.ones(N); ki = [b * 16 + i for b in range(16) for i, c in enumerate(pats[0]) if c == 'k']; duck = 1 - .45 * np.exp(-np.arange(int(.3 * SR)) / SR * 11)
    for s in ki: j = np.arange(int(s * st * SR), int(s * st * SR) + len(duck)) % N; env[j] = np.minimum(env[j], duck)
    fb = lambda x, lo, hi: band(x, lo, hi, wrap=True)                       # bus filters wrap, or the loop point clicks
    soft = beat in ('soft', 'half')
    mix = lvl(bus['kick'], .055 if soft else .085) + lvl(fb(bus['drum'], 120, 14500), .045 if soft else .062) + lvl(bus['bass'], .1) * env
    mel = reverb(lvl(fb(bus['lead'], 160, 12500), .095), 1.6, rv + .06, 7000, True) + reverb(lvl(fb(bus['comp'], 170, 9000), .05), 1.3, rv, 6000, True)
    st3 = int(3 * st * SR); mel += .22 * np.roll(lvl(fb(bus['lead'], 400, 5000), .095), st3)      # dotted echo of the melody
    mix = mix + mel * (.55 + .45 * env) + reverb(lvl(fb(bus['pad'], 140, 4200), .05 * padl * 1.6), 2.2, rv + .1, 5000, True) * env
    mix = fb(mix, 38, 15500); mix = np.tanh((mix + .5 * fb(mix, 3200, 15500)) * 1.25)
    return name, mix
def job(a): n, x = render(a[0]); write(a[1] + '/' + n + '.wav', x, .9); return n, round(len(x) / SR, 1)
if __name__ == '__main__':
    out = sys.argv[1]; os.makedirs(out, exist_ok=True); ids = sys.argv[2:] or list(W)
    with ProcessPoolExecutor(8) as ex:
        for r in ex.map(job, [(i, out) for i in ids]): print(*r, flush=True)
