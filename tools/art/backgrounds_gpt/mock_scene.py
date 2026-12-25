#!/usr/bin/env python3
"""Rough in-game mock: full scene + simple road + green car at game size. For judging readability only.
uv run --with pillow tools/art/backgrounds_gpt/mock_scene.py <scene.png> <out.png>"""
import sys
from PIL import Image, ImageDraw
W, H = 2160, 1080                       # 2:1 phone, as in the QA screenshots
bg = Image.open(sys.argv[1]).convert("RGB")
h = round(bg.height * W / bg.width)
bg = bg.resize((W, h), Image.LANCZOS).crop((0, h - H - (h - H) // 4, W, h - (h - H) // 4)).convert("RGBA")
top = 663                               # road top and thickness measured on vehicles4_ingame_run.png
d = ImageDraw.Draw(bg)
d.rectangle((0, top, W, top + 110), fill=(70, 75, 88, 255))
d.rectangle((0, top, W, top + 12), fill=(112, 118, 130, 255))
for x in range(20, W, 154):
    d.rounded_rectangle((x, top + 30, x + 62, top + 37), 3, fill=(225, 218, 200, 255))
car = Image.open("Assets/Art/Smooth/Vehicles5/previews/vehicle-car.png").convert("RGBA")
car = car.crop(car.getchannel("A").point(lambda v: 255 if v > 127 else 0).getbbox())
car = car.resize((206, round(car.height * 206 / car.width)), Image.LANCZOS)
bg.alpha_composite(car, (780, top - car.height + 2))
bg.convert("RGB").save(sys.argv[2])
