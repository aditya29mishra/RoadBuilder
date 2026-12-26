#!/usr/bin/env python3
"""Cuts one ElevenLabs recording (lines of vo_lines.py joined by [long pause]) into the game's voice files, and checks every cut with speech recognition.
uv run --with numpy --with faster-whisper tools/audio/cut_vo.py <recording.mp3> <part 1..3> <out folder>"""
import difflib, os, re, subprocess, sys, tempfile, wave
import numpy as np
from vo_lines import chunks

SR = 44100
src, part, out = sys.argv[1], int(sys.argv[2]), sys.argv[3]
lines = chunks()[part - 1]; os.makedirs(out, exist_ok=True)
tmp = os.path.join(tempfile.mkdtemp(), "a.wav")
subprocess.run(["afconvert", "-f", "WAVE", "-d", f"LEI16@{SR}", "-c", "1", src, tmp], check=True)
with wave.open(tmp) as w: a = np.frombuffer(w.readframes(w.getnframes()), np.int16).astype(np.float32) / 32768
hop = SR // 100
rms = np.sqrt(np.array([np.mean(a[i:i + hop] ** 2) for i in range(0, len(a) - hop, hop)]))
loud = np.flatnonzero(rms > np.percentile(rms, 98) * 0.03)
gaps = [(loud[i + 1] - loud[i], loud[i], loud[i + 1]) for i in range(len(loud) - 1) if loud[i + 1] - loud[i] > 12]
gaps.sort(reverse=True); cut = sorted(gaps[:len(lines) - 1], key=lambda g: g[1])
print("shortest pause between lines %.2f s, longest pause inside a line %.2f s" % (cut and min(g[0] for g in cut) / 100, gaps[len(lines) - 1][0] / 100 if len(gaps) >= len(lines) else 0))
starts = [loud[0]] + [g[2] for g in cut]; ends = [g[1] for g in cut] + [loud[-1]]

from faster_whisper import WhisperModel
model = WhisperModel("small", device="cpu", compute_type="int8")
clean = lambda t: re.sub(r"[^a-z ]", "", t.lower().replace("-", " ")).split()
bad = 0
for (key, text), s, e in zip(lines, starts, ends):
    c = a[max(0, (s - 3) * hop):(e + 9) * hop].copy()
    v = c[np.abs(c) > 0.02]; c *= 0.13 / max(1e-4, float(np.sqrt(np.mean(v ** 2)))); peak = np.abs(c).max()
    if peak > 0.94: c = np.tanh(c / 0.94 * 1.0) * 0.94 if peak < 1.4 else c * 0.94 / peak
    f = min(len(c) // 4, SR // 100); c[:f] *= np.linspace(0, 1, f); f2 = min(len(c) // 4, SR // 20); c[-f2:] *= np.linspace(1, 0, f2)
    p = os.path.join(out, key + ".wav")
    with wave.open(p, "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((c * 32767).astype(np.int16).tobytes())
    ear = np.interp(np.arange(0, len(c), SR / 16000), np.arange(len(c)), np.convolve(c, np.ones(3) / 3, 'same')).astype(np.float32); ear = np.pad(ear, 4800)
    heard = " ".join(x.text for x in model.transcribe(ear, language="en", beam_size=5)[0]).strip()
    r = difflib.SequenceMatcher(None, " ".join(clean(text)), " ".join(clean(heard))).ratio()
    if r < 0.75: bad += 1
    print(f"{'  ' if r >= 0.75 else '??'} {key:11s} {len(c)/SR:4.1f}s  {text}  ->  {heard}")
print("to check:", bad)
