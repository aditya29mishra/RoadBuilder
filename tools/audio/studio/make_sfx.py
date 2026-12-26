"""Renders every sound effect and the two engine loops. Usage: make_sfx.py OUTDIR"""
import sys, os; sys.path.insert(0, os.path.dirname(__file__)); from dsp import *
def mix(*p):
    n = max(int(o * SR) + len(x) for x, o, g in p); m = np.zeros(n)
    for x, o, g in p: i = int(o * SR); m[i:i + len(x)] += x * g
    return m
def sweep(a, b, d, k=1.0, shape=np.sin): t = t_(d); f = a * (b / a) ** ((t / d) ** k); return shape(TAU * np.cumsum(f) / SR)
def env(x, a, k): t = np.arange(len(x)) / SR; return fade(x * np.minimum(1, t / max(a, 1e-4)) * np.exp(-t * k), .0005, .02)
def nz(d, lo, hi, a, k): return env(band(noise(int(d * SR)), lo, hi), a, k)
def swish(d, f0, f1, w=.5):                                   # moving band of air
    n = int(d * SR); x = noise(n); o = np.zeros(n); L = 1024; win = np.hanning(L)
    for i in range(0, n - L, L // 4): c = f0 * (f1 / f0) ** (i / n); X = np.fft.rfft(x[i:i + L] * win); f = np.fft.rfftfreq(L, 1 / SR); o[i:i + L] += np.fft.irfft(X * np.exp(-(np.log2(np.maximum(f, 20) / c) / w) ** 2), L) * win
    return fade(o * np.sin(np.pi * np.linspace(0, 1, n)) ** .8 * 3, .005, .03)
def seq(ins, ms, step, d, g=1, up=0): return mix(*[(INS[ins](m, d), i * step, g * (1 + up * i)) for i, m in enumerate(ms)])
def chord(ins, ms, d, strum=.012): return mix(*[(INS[ins](m, d), i * strum, .6) for i, m in enumerate(ms)])
wet = lambda x, m=.2, s=.8: reverb(x, s, m, 8000)
def growl(d, f0, f1, rough=28, form=(420, 900)):
    t = t_(d); f = np.interp(t, [0, d * .3, d], [f0, f1, f0 * .8]); ph = TAU * np.cumsum(f * (1 + .06 * np.sin(TAU * rough * t))) / SR
    x = sum(np.sin(ph * h) / h ** .8 for h in range(1, 22)) * (1 + .5 * np.sin(TAU * rough * t)) + noise(len(t)) * .5
    x = band(x, form[0] * .5, form[0] * 1.6) + .8 * band(x, form[1] * .7, form[1] * 1.5) + .7 * band(x, 50, 200); return fade(np.tanh(x * .8), .04, .12)
S = {}
S['coin'] = wet(mix((bell(88, .5, 2.0, .5, 8), 0, .55), (bell(95, .6, 2.0, .6, 6), .055, .8), (nz(.02, 5000, 14000, .0005, 200), 0, .25)), .12, .5)
S['gem'] = wet(seq('glock', [84, 88, 91, 96, 100], .045, .7), .35, 1.2)
S['heart'] = wet(mix((seq('marimba', [72, 76, 79, 84], .07, .5), 0, 1), (pad(60, .5), 0, .25)), .2)
S['ink'] = mix(*[(env(sweep(300 + 130 * i, 760 + 210 * i, .09, .6), .004, 22), .055 * i, .8) for i in range(4)], (nz(.3, 300, 2400, .02, 12), 0, .3))
S['ring'] = wet(mix((swish(.4, 700, 4200), 0, .7), (chord('bell', [76, 83, 88], .8), .02, .7), (env(sweep(300, 900, .3), .01, 9), 0, .3)), .25, 1)
S['magnet'] = wet(mix((sweep(110, 330, .5) * np.sin(np.pi * np.linspace(0, 1, int(.5 * SR))) * (1 + .6 * np.sin(TAU * 22 * t_(.5))), 0, .7), (chord('bell', [69, 76, 81], .7), .26, .55)), .2)
S['shield'] = wet(mix((swish(.35, 400, 2600), 0, .5), (chord('bell', [67, 74, 79, 86], 1.0, .02), .08, .8), (pad(67, .7), .05, .3)), .3, 1.2)
S['ghost'] = wet(mix((harm(76, .8, [1, .1], .6, .4, vib=2.6, a=.12, r=.2), 0, .7), (harm(83, .7, [1], .8, .4, vib=2.2, a=.2, r=.2), .1, .4), (swish(.7, 900, 500), 0, .35)), .45, 1.6)
S['slowmo'] = wet(mix((env(sweep(640, 130, .75, .7), .01, 1.4), 0, .7), (swish(.7, 3000, 300), 0, .5), (kick(.8), .62, .5)), .3, 1.2)
S['x2'] = wet(mix((seq('supersaw', [72, 76, 79, 84], .06, .16), 0, .8), (seq('glock', [84, 88, 91, 96], .06, .5), 0, .5)), .2)
S['combo_up'] = wet(seq('glock', [79, 84, 88], .05, .5), .18)
S['chest'] = wet(mix((nz(.12, 200, 1800, .002, 30), 0, .7), (chord('brass', [60, 64, 67, 72], .5), .1, .8), (seq('glock', [84, 88, 91, 96, 100, 103], .05, .7), .14, .5)), .25, 1.1)
S['newbest'] = wet(mix((seq('brass', [67, 67, 67, 72], .1, .13), 0, .8), (chord('brass', [64, 67, 72, 76], .75), .4, .9), (crash(), .4, .4), (seq('glock', [84, 88, 91, 96, 100], .06, .7), .42, .45)), .25, 1.4)
S['claim'] = wet(mix((chord('marimba', [72, 76, 79], .5, .03), 0, .8), (seq('glock', [84, 91, 96], .06, .6), .06, .55)), .2)
S['upgrade'] = wet(mix((nz(.05, 1500, 7000, .0005, 70), 0, .5), (nz(.05, 1500, 7000, .0005, 70), .09, .5), (seq('supersaw', [60, 67, 72, 76, 79], .055, .15), .16, .75), (chord('bell', [84, 88, 91], .7), .42, .5)), .2, 1)
S['click'] = mix((marimba(84, .12), 0, .8), (nz(.012, 2500, 9000, .0003, 300), 0, .5))
S['open'] = mix((swish(.22, 500, 2400), 0, .6), (marimba(76, .25), .08, .6), (marimba(83, .25), .13, .6))
S['back'] = mix((swish(.2, 2200, 500), 0, .5), (marimba(79, .22), .02, .6), (marimba(72, .22), .07, .6))
S['count'] = wet(mix((marimba(76, .3), 0, 1), (harm(76, .16, sq(7), 6, 2), 0, .3)), .12)
S['go'] = wet(mix((chord('supersaw', [72, 76, 79, 84], .5, 0), 0, .8), (swish(.45, 500, 5000), 0, .6), (kick(), 0, .7)), .2)
S['secret'] = wet(seq('bell', [79, 78, 75, 69, 68, 76, 80, 84], .1, .7), .35, 1.3)
S['boost'] = mix((swish(.75, 260, 4200, .7), 0, 1.0), (np.tanh(3 * band(noise(int(.8 * SR)), 50, 900)) * np.exp(-t_(.8) * 3.2), 0, .55), (env(np.tanh(2 * sweep(90, 420, .55)), .01, 3), 0, .4), (kick(1.2), 0, .7))
S['jump_pad'] = mix((env(sweep(170, 880, .26, .7) * (1 + .3 * np.sin(TAU * 34 * t_(.26))), .003, 6), 0, .8), (swish(.35, 600, 3800), .02, .5))
S['boing'] = env((lambda t: np.sin(TAU * np.cumsum(240 + 120 * np.exp(-t * 5) * np.sin(TAU * 13 * t) + 90 * t) / SR) + .3 * np.sin(TAU * 2 * np.cumsum(240 + 120 * np.exp(-t * 5) * np.sin(TAU * 13 * t)) / SR))(t_(.5)), .003, 6)
S['flip'] = wet(mix((swish(.3, 700, 3600), 0, .7), (swish(.28, 900, 4600), .14, .7), (seq('glock', [79, 84, 91], .06, .5), .18, .5)), .15)
S['nearmiss'] = mix((swish(.36, 4200, 700, .6), 0, 1), (env(sweep(900, 420, .3), .02, 7), 0, .22), (bell(91, .35, 2, .4, 9), .05, .3))
S['whoosh'] = swish(.45, 500, 2600, .7)
S['land'] = mix((env(sweep(150, 52, .16), .001, 20), 0, 1), (nz(.14, 90, 1100, .001, 28), 0, .7), (nz(.08, 1500, 5000, .004, 40), .015, .15))
S['thud'] = mix((env(sweep(120, 38, .3), .001, 11), 0, 1), (nz(.2, 60, 700, .001, 20), 0, .7))
S['crash'] = np.tanh(1.5 * mix((env(sweep(160, 40, .3), .001, 10), 0, 1), (nz(.5, 300, 6500, .0005, 9), 0, .8), *[(bell(m, .5, 1.41 + .3 * i, 2.5, 9), .015 * i, .28) for i, m in enumerate((61, 66, 71, 77))], (nz(.25, 2500, 12000, .001, 16), .07, .4), (nz(.1, 900, 5000, .001, 40), .2, .35), (nz(.08, 900, 5000, .001, 45), .33, .25)))
S['explosion'] = wet(np.tanh(2 * mix((env(sweep(110, 26, .9), .001, 4.5), 0, 1), (nz(1.1, 40, 1700, .002, 4.2), 0, 1), (nz(.25, 1500, 9000, .0005, 18), 0, .5), *[(nz(.06, 700, 5000, .001, 60), .25 + .11 * i, .3) for i in range(5)])), .2, 1.3)
S['fireball'] = mix((swish(1.0, 2200, 260, .8), 0, 1), (band(noise(SR), 60, 700) * (1 + .7 * band(noise(SR), 0, 16) * 12) * np.exp(-t_(1.0) * 1.5), 0, .4))
S['meteor_warn'] = wet(mix(*[(harm(m, .13, sq(9), 2, .5), .17 * i, .7) for i, m in enumerate((79, 74, 79, 74))]), .15)
S['lowink'] = wet(mix((harm(69, .16, sq(5), 3, .5), 0, .7), (harm(64, .24, sq(5), 3, .5), .18, .7)), .12)
S['gameover'] = wet(mix((seq('brass', [67, 65, 63], .2, .2), 0, .8), (harm(60, .9, saw(9), 1, .2, vib=1.6, a=.03, r=.2) * .5, .6, .8), (kick(.8), .6, .5)), .25, 1.2)
S['frenzy_on'] = wet(mix((swish(.6, 300, 6000, .8), 0, .8), (seq('supersaw', [60, 64, 67, 72, 76, 79, 84], .05, .14), 0, .7), (chord('supersaw', [72, 76, 79, 84], .6, 0), .36, .7), (crash(), .36, .45), (kick(), .36, .8)), .2, 1.1)
S['frenzy_off'] = wet(mix((seq('supersaw', [79, 76, 72, 67], .07, .12), 0, .6), (swish(.5, 3500, 400), 0, .5)), .2)
S['pepper'] = mix((nz(.06, 1500, 8000, .001, 50), 0, .7), (env(sweep(500, 1500, .22), .01, 9), .05, .5), (nz(.35, 2000, 9000, .05, 9), .1, .4))
S['draw'] = nz(.12, 1800, 5200, .03, 14) * .8
S['eater_roar'] = wet(growl(1.15, 78, 128), .25, 1.4); S['eater_growl'] = growl(.7, 58, 70, 20, (300, 650)); S['eater_tired'] = growl(.9, 95, 62, 11, (380, 800))
S['eater_bite'] = np.tanh(2 * mix((nz(.09, 500, 5000, .0005, 45), 0, 1), (nz(.07, 300, 3000, .0005, 55), .045, .8), (env(sweep(140, 70, .1), .001, 25), 0, .8)))
S['eater_chomp'] = np.tanh(2 * mix((nz(.16, 300, 5000, .0005, 26), 0, 1), (env(sweep(170, 50, .2), .001, 14), 0, 1), *[(nz(.05, 800, 6000, .0005, 70), .05 + .035 * i, .6) for i in range(5)]))
S['eater_gulp'] = mix((env(sweep(210, 90, .16), .01, 9), 0, .9), (env(sweep(120, 330, .13), .01, 14), .16, .9), (nz(.1, 200, 1500, .01, 30), .15, .3))
S['robot_charge'] = mix((np.tanh(1.5 * sweep(140, 900, .7, 1.4)) * np.linspace(.2, 1, int(.7 * SR)) * (1 + .4 * np.sin(TAU * 30 * t_(.7))), 0, .5), (swish(.7, 500, 5000), 0, .4)); S['robot_charge'] = fade(S['robot_charge'], .01, .03)
S['robot_throw'] = mix((env(np.tanh(2 * sweep(900, 160, .28)), .001, 9), 0, .6), (nz(.2, 400, 5000, .001, 20), 0, .6), (swish(.35, 3000, 600), .02, .6))
def loop(d, f, rough, hi, nlev):                              # seamless: whole cycles only, circular noise
    f = round(f * d) / d; t = t_(d); n = len(t); lfo = round(rough * d) / d; x = np.zeros(n)
    for h, a in enumerate([1, .9, .62, .7, .4, .42, .25, .22, .14, .12, .08, .06], 1): x += a * np.sin(TAU * f * h * t + .6 * np.sin(TAU * lfo * t + h))
    x *= 1 + .28 * np.sin(TAU * f / 2 * 2 * t) * .5 + .12 * np.sin(TAU * lfo * t); return band(np.tanh(x * .55) + band(noise(n), 200, hi, wrap=True) * nlev, 45, hi, wrap=True)
S['engine_idle'] = loop(2.0, 46, 7, 900, .35); S['engine_drive'] = loop(2.0, 92, 11, 2600, .5)
out = sys.argv[1]; os.makedirs(out, exist_ok=True)
for k, v in S.items():
    v = np.asarray(v); e = np.where(np.abs(v) > np.abs(v).max() * .003)[0]
    if not k.startswith('engine'): v = fade(v[:e[-1] + 1], 0, .01)
    write(out + '/' + k + '.wav', v, .85)
print(len(S), 'effects')
