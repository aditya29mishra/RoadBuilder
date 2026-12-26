"""Small numpy studio: instruments, drums, effects. Everything is synthesised here (own work, no samples)."""
import numpy as np, wave
SR = 32000; TAU = 2 * np.pi
def t_(d): return np.arange(int(d * SR)) / SR
def hz(m): return 440.0 * 2 ** ((m - 69) / 12)
rng = np.random.default_rng(7)
def noise(n): return rng.uniform(-1, 1, n)
def band(x, lo=0, hi=1e9, soft=0.35, wrap=False):
    """Smooth band filter in the frequency domain."""
    n = len(x); m = n if wrap else 1 << int(np.ceil(np.log2(n * 1.05 + 64))); f = np.fft.rfftfreq(m, 1 / SR); X = np.fft.rfft(x, m); g = np.ones_like(f)
    if lo > 0: g *= 1 / (1 + (lo / np.maximum(f, 1e-3)) ** (2 / soft))
    if hi < SR / 2: g *= 1 / (1 + (f / hi) ** (2 / soft))
    return np.fft.irfft(X * g, m)[:n]
def fade(x, a=0.003, r=0.01):
    x = x.copy(); na, nr = min(len(x), int(a * SR)), min(len(x), int(r * SR))
    if na: x[:na] *= np.linspace(0, 1, na)
    if nr: x[-nr:] *= np.linspace(1, 0, nr)
    return x
def harm(m, d, amps, d0, d1, det=0.0, vib=0.0, a=0.004, r=0.03):
    """Sum of harmonics whose high ones die first, like a filter closing."""
    f = hz(m); t = t_(d + r); o = np.zeros_like(t)
    v = vib * np.sin(TAU * 5.4 * t) * np.clip(t * 4 - .6, 0, 1) if vib else 0
    for i, A in enumerate(amps):
        h = i + 1; fh = f * h
        if fh > SR * .46 or A == 0: continue
        e = np.exp(-t * (d0 + d1 * h))
        for s in ((-det, det) if det else (0,)): o += A * e * np.sin(TAU * fh * (1 + s) * t + (v * h if vib else 0) + h * 1.7 * (s != 0))
    env = np.ones_like(t); nr = int(r * SR); env[-nr:] = np.linspace(1, 0, nr) ** 1.5; env[:int(a * SR) + 1] *= np.linspace(0, 1, int(a * SR) + 1)
    return o * env
saw = lambda n: [1 / k for k in range(1, n + 1)]
sq = lambda n: [1 / k if k % 2 else 0 for k in range(1, n + 1)]
def pluck(m, d, bright=.5, damp=.996):
    """Plucked string (Karplus-Strong, block wise)."""
    f = hz(m); N = max(2, int(SR / f - .5)); ratio = f * (N + .5) / SR; want = int(d * SR); n = int(want * ratio) + 4; b = band(noise(N * 2), 0, 1200 + 9000 * bright)[:N]; b -= b.mean(); o = np.empty(n + N); p = 0
    while p < n: o[p:p + N] = b; p += N; b = damp * .5 * (b + np.roll(b, 1))
    o = np.interp(np.arange(want) * ratio, np.arange(n), o[:n]); o /= np.abs(o).max() + 1e-9      # exact pitch: a whole-sample string is up to 28 cents off
    return fade(o * np.exp(-np.arange(want) / SR * .8), .001, .04)
def bell(m, d, ratio=3.5, idx=2.2, dec=3.0):
    t = t_(d); f = hz(m); return fade(np.sin(TAU * f * t + idx * np.exp(-t * dec * 2.2) * np.sin(TAU * f * ratio * t)) * np.exp(-t * dec), .002, .05)
def marimba(m, d):
    t = t_(min(d, .9)); f = hz(m); return fade(np.sin(TAU * f * t) * np.exp(-t * 6) + .35 * np.sin(TAU * f * 3.93 * t) * np.exp(-t * 18) + .12 * np.sin(TAU * f * 9.2 * t) * np.exp(-t * 40), .001, .03)
def flute(m, d):
    x = harm(m, d, [1, .28, .12, .04], .25, .1, vib=.35, a=.05, r=.09); return x + band(noise(len(x)), hz(m), hz(m) * 2.2) * .05 * np.minimum(1, t_(len(x) / SR)[:len(x)] * 12)
def brass(m, d): return harm(m, d, [1, .9, .75, .55, .4, .28, .2, .14, .1], .5, .16, det=.0016, vib=.12, a=.03, r=.07) * .5
def lead(m, d): return harm(m, d, sq(15), .7, .25, det=.0025, vib=.18, a=.006, r=.06) * .6
def supersaw(m, d): return harm(m, d, saw(18), .35, .12, det=.0045, a=.01, r=.08) * .5
def epiano(m, d): return .9 * bell(m, max(d, .5), 1.0, 1.1, 1.8) + .25 * bell(m, max(d, .5), 14.0, .5, 9)
def organ(m, d): return harm(m, d, [1, .7, .45, .3, 0, .2, 0, .18], .05, 0, vib=.1, a=.01, r=.05) * .5
def pad(m, d): return harm(m, d, saw(9), .02, .03, det=.004, a=min(.5, d * .3), r=.5) * .45
def bass(m, d): return np.tanh(1.6 * harm(m, d, [1, .55, .35, .22, .14, .08, .05], 1.2, .9, a=.003, r=.03)) * .8
def subbass(m, d): return harm(m, d, [1, .25, .05], .8, .4, a=.006, r=.05)
def add(a, b): n = max(len(a), len(b)); o = np.zeros(n); o[:len(a)] += a; o[:len(b)] += b; return o
def upright(m, d): return add(pluck(m, d, .25, .992) * .7, harm(m, d, [1, .3], 3, 1) * .6)
INS = dict(pluck=lambda m, d: pluck(m, max(d, .7), .6), nylon=lambda m, d: pluck(m, max(d, .8), .3), banjo=lambda m, d: pluck(m, max(d, .4), 1.0, .985), bell=lambda m, d: bell(m, max(d, 1.1)), marimba=marimba, flute=flute, brass=brass, lead=lead,
           supersaw=supersaw, epiano=epiano, organ=organ, pad=pad, bass=bass, sub=subbass, upright=upright, glock=lambda m, d: bell(m, .9, 5.1, .8, 5), kalimba=lambda m, d: add(bell(m, .8, 2.76, .7, 5), .2 * pluck(m, .5, .9)))
# ---- drums
def kick(p=1): t = t_(.32); return fade(np.tanh(2.2 * np.sin(TAU * (48 * p * t + 30 * p * (1 - np.exp(-t * 32)) / 8)) * np.exp(-t * 11)) + .25 * band(noise(len(t)), 1500, 6000) * np.exp(-t * 180), .0005, .03)
def snare(): t = t_(.24); return fade(.75 * band(noise(len(t)), 900, 9000) * np.exp(-t * 20) + .6 * np.sin(TAU * 190 * t + 1.2 * np.exp(-t * 40)) * np.exp(-t * 26), .0005, .02)
def clap(): t = t_(.26); e = sum(np.where(t >= s, np.exp(-(t - s) * k), 0) for s, k in ((0, 130), (.011, 130), (.022, 130), (.032, 24))); return fade(band(noise(len(t)), 900, 6500) * e * .8, .0005, .02)
def hat(d=.05): t = t_(d + .02); return fade(band(noise(len(t)), 6500, 15500) * np.exp(-t * 3.2 / d), .0005, .01) * .6
def shaker(): t = t_(.09); return band(noise(len(t)), 4500, 12000) * np.sin(np.pi * np.clip(t / .09, 0, 1)) ** 2 * .5
def rim(): t = t_(.06); return fade(np.sin(TAU * 1650 * t) * np.exp(-t * 90) + .4 * np.sin(TAU * 820 * t) * np.exp(-t * 60), .0005, .01)
def tom(m): t = t_(.35); f = hz(m); return fade(np.sin(TAU * (f * t + f * .5 * (1 - np.exp(-t * 20)) / 20)) * np.exp(-t * 9), .001, .03)
def crash(): t = t_(1.4); return fade(band(noise(len(t)), 3500, 15000) * np.exp(-t * 3.2), .001, .2) * .5
DR = dict(k=kick, s=snare, c=clap, h=hat, o=lambda: hat(.2), x=shaker, r=rim, t=lambda: tom(45), T=lambda: tom(52), z=crash)
# ---- effects
_ir = {}
def reverb(x, secs=1.4, mix=.25, bright=6000, wrap=False):
    k = (secs, bright)
    if k not in _ir: n = int(secs * SR); h = band(noise(n), 180, bright) * np.exp(-np.arange(n) / SR * 6.5 / secs); h[:int(.012 * SR)] *= .2; _ir[k] = h / np.sqrt((h ** 2).sum())
    h = _ir[k]; n = len(x)
    if wrap: H = np.zeros(n); H[:min(n, len(h))] = h[:n]; w = np.fft.irfft(np.fft.rfft(x) * np.fft.rfft(H), n); return x * (1 - mix * .4) + w * mix
    m = n + len(h); w = np.fft.irfft(np.fft.rfft(x, m) * np.fft.rfft(h, m), m); o = np.zeros(m); o[:n] = x * (1 - mix * .4); return o + w * mix
def write(path, x, peak=.92, sr=SR):
    x = np.asarray(x); x = x - x.mean(); x = x / (np.abs(x).max() + 1e-9) * peak
    with wave.open(path, 'wb') as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(sr); w.writeframes((x * 32767).astype('<i2').tobytes())
