#!/usr/bin/env python3
"""Own-made hazard and secret sounds for Road Builder Racer: pure standard-library synthesis (no samples, no generative AI).
Usage: python3 tools/audio/make_hazard_sfx.py Assets/Resources/RoadBuilder/Audio/Sfx
16-bit mono 22050 Hz, like the other SFX. The seed is fixed, so the files are reproducible."""
import math, random, struct, sys, wave
SR = 22050
rnd = random.Random(26)

def env(t, a, d, total):
    return min(1, t / a) * (math.exp(-(t - a) / d) if t > a else 1) * min(1, max(0, (total - t) / 0.02))
def noise(n, lp, hp=0.0):
    """white noise through a one-pole low pass (lp 0..1) and an optional high pass"""
    out, y, z = [], 0.0, 0.0
    for _ in range(n):
        y += lp * (rnd.uniform(-1, 1) - y); z += hp * (y - z); out.append(y - z if hp else y)
    return out
def render(sec, f):
    return [f(i / SR, i) for i in range(int(sec * SR))]
def drive(x, g): return math.tanh(x * g)

def roar(sec, f0, f1, rough, vib=9):
    n = noise(int(sec * SR), 0.22); ph = [0.0]
    def f(t, i):
        k = t / sec; fr = (f0 + (f1 - f0) * k) * (1 + 0.05 * math.sin(2 * math.pi * vib * t) + 0.12 * math.sin(math.pi * k)); ph[0] += fr / SR
        saw = 2 * (ph[0] % 1) - 1; sub = math.sin(math.pi * ph[0]); gr = 0.65 + 0.35 * math.sin(2 * math.pi * 31 * t)
        return drive((0.55 * saw + 0.6 * sub + rough * n[i] * 3) * gr, 1.7) * env(t, 0.05, sec * 0.7, sec)
    return render(sec, f)
def crunch(sec, grains, low):
    n = noise(int(sec * SR), 0.6, 0.05); g = [(rnd.uniform(0, sec * 0.6), rnd.uniform(0.4, 1)) for _ in range(grains)]
    def f(t, i):
        a = sum(v * math.exp(-(t - s) / 0.012) for s, v in g if 0 <= t - s < 0.08)
        thud = math.sin(2 * math.pi * (low + 70 * math.exp(-t / 0.03)) * t) * math.exp(-t / 0.09)
        return drive(n[i] * a * 1.6 + thud * 0.9, 1.4) * env(t, 0.002, sec, sec)
    return render(sec, f)
def sweep(sec, f0, f1, wave_mix, noisy, d):
    n = noise(int(sec * SR), 0.35, 0.03); ph = [0.0]
    def f(t, i):
        k = t / sec; ph[0] += f0 * (f1 / f0) ** k / SR; s = math.sin(2 * math.pi * ph[0])
        return drive((s * (1 - wave_mix) + (1 if s > 0 else -1) * wave_mix * 0.6) * (1 - noisy) + n[i] * noisy * 2.4, 1.2) * env(t, 0.01, d, sec)
    return render(sec, f)
def notes(seq, step, d, bright=0.3):
    sec = step * (len(seq) - 1) + d * 2.2
    def f(t, i):
        v = 0
        for j, fr in enumerate(seq):
            u = t - j * step
            if u >= 0: v += (math.sin(2 * math.pi * fr * u) + bright * math.sin(4 * math.pi * fr * u) + bright * 0.5 * math.sin(6 * math.pi * fr * u)) * math.exp(-u / (d * 0.5)) * min(1, u / 0.004)
        return drive(v * 0.5, 1.1) * min(1, (sec - t) / 0.03)
    return render(sec, f)
def mix(*parts):
    out = [0.0] * max(int(o * SR) + len(p) for p, o, _ in parts)
    for p, o, g in parts:
        for i, v in enumerate(p): out[int(o * SR) + i] += v * g
    return out

SOUNDS = {
    "eater_roar": lambda: roar(0.95, 105, 62, 0.5),
    "eater_growl": lambda: roar(0.8, 58, 74, 0.35, 14),
    "eater_bite": lambda: crunch(0.16, 9, 90),
    "eater_chomp": lambda: mix((crunch(0.42, 26, 62), 0, 1.0), (roar(0.3, 90, 50, 0.4), 0.05, 0.45)),
    "eater_gulp": lambda: mix((sweep(0.16, 160, 420, 0, 0.05, 0.1), 0, 0.9), (sweep(0.14, 420, 130, 0, 0.05, 0.08), 0.13, 1.0)),
    "eater_tired": lambda: mix((roar(0.5, 90, 45, 0.3), 0, 0.8), (sweep(0.7, 330, 90, 0.1, 0.15, 0.4), 0.35, 0.6)),
    "robot_charge": lambda: list(sweep(0.75, 180, 900, 0.5, 0.05, 0.9)),
    "robot_throw": lambda: mix((sweep(0.3, 900, 160, 0.3, 0.55, 0.14), 0, 1.0), (crunch(0.1, 2, 110), 0, 0.7)),
    "fireball": lambda: mix((sweep(0.9, 420, 90, 0.05, 0.85, 0.6), 0, 1.0), (roar(0.7, 70, 40, 0.6), 0.1, 0.35)),
    "thud": lambda: crunch(0.3, 5, 48),
    "secret": lambda: notes([523.25, 659.25, 783.99, 1046.5, 1318.5], 0.075, 0.32),
    "pepper": lambda: mix((sweep(0.22, 500, 1300, 0.2, 0.1, 0.2), 0, 0.8), (sweep(0.45, 300, 120, 0, 0.9, 0.3), 0.16, 0.9)),
    "boing": lambda: render(0.4, lambda t, i: math.sin(2 * math.pi * (210 + 130 * math.sin(2 * math.pi * 15 * t) * math.exp(-t / 0.14) + 160 * t) * t) * env(t, 0.004, 0.15, 0.4)),
}
def main(out):
    for name, make in SOUNDS.items():
        s = make(); peak = max(1e-6, max(abs(v) for v in s))
        with wave.open(f"{out}/{name}.wav", "wb") as w:
            w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(b"".join(struct.pack("<h", int(v / peak * 0.89 * 32767)) for v in s))
        print(f"{name}: {len(s) / SR:.2f} s")
if __name__ == "__main__": main(sys.argv[1])
