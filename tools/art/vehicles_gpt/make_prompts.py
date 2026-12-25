#!/usr/bin/env python3
"""Writes the ChatGPT vehicle-sheet prompt pack and the layout data for its guide images.
Run from the project root:  python3 tools/art/vehicles_gpt/make_prompts.py && swift tools/art/vehicles_gpt/make_guides.swift
All proportions are fractions of vehicle LENGTH. Wheels: list of (centre x, diameter), rear to front."""
import json, os
OUT = "Docs/vehicle-art-brief/gpt-sheets/"
W, H = 1536, 1024
# 'driver' is only a costume idea for later: the sheets are drawn empty, see seat_text().
# slug, name, height, wheels, wheel designs, paint, design, driver, wheel look
V = [
("car","Car",.45,[(.20,.23),(.80,.23)],1,"bright lime green, black lower cladding, two white bonnet-to-roof stripes","a cheeky rally hatchback: short bonnet, wide flared arches, roof scoop, small roof spoiler, front skid plate, mud flaps, one round auxiliary lamp on the bumper","a grinning driver in an open-face helmet, seen through the side window","chunky all-terrain tyre, white 6-spoke rally rim"),
("dune-buggy","Dune Buggy",.54,[(.18,.30),(.83,.27)],2,"electric blue panels, light grey roll cage, orange springs","an open tube-frame desert buggy: exposed rear engine with twin upswept exhausts, long-travel suspension arms, whip flag, roof light bar, fuel can strapped on the back","a driver in a full helmet and goggles, visible from the waist up, both hands on the wheel","deep-lug paddle tyre at the rear, narrower ribbed tyre at the front, orange beadlock rims"),
("golf-cart","Golf Cart",.76,[(.19,.22),(.82,.22)],1,"white body, racing-green roof and stripe","a hot-rodded golf cart: four roof posts, lowered nose with a tiny chrome grille, side exhaust pipe, golf bag with clubs strapped on the back","a relaxed driver in a red cap and polo shirt, whole upper body visible","small fat turf tyre, polished chrome dish rim"),
("police-car","Police Car",.42,[(.21,.21),(.80,.21)],1,"black and white, blue stripe, red and blue roof light bar","a muscular pursuit sedan: push bar on the nose, wide arches, side spotlight, long antenna, boot spoiler. The only lettering is the word \"POLICE\" once on the door","an officer in a cap and sunglasses, seen through the side window","road tyre, black steel rim with a chrome centre cap"),
("race-car","Race Car",0.28,[(.17,.23),(.82,.21)],2,"deep royal blue with yellow accents","an open-wheel racer: needle nose, big rear wing on two solid pylons, front wing, side pods with intakes, exposed suspension arms, airbox behind the cockpit","a driver's full helmet and shoulders showing above the cockpit","wide slick tyre with a yellow sidewall ring, black multi-spoke centre-lock rim"),
("sports-car","Sports Car",.36,[(.20,.23),(.80,.23)],1,"metallic purple with a cyan pinstripe","a low wedge-shaped supercar: huge side intake, tall rear wing, diffuser, sharp LED headlight, visible rear engine louvres","a driver in sunglasses, seen through the side window","low-profile road tyre, gold 5-spoke rim with a red brake caliper hint"),
("taxi","Taxi",.44,[(.20,.21),(.80,.21)],1,"taxi yellow with a black-and-white checker band","a rounded, slightly battered city cab: chrome bumpers, blank glowing roof sign, dented door, luggage tied on the roof","a cheerful driver in a flat cap, elbow resting on the window sill","road tyre with a thin white wall, chrome hubcap"),
("tuk-tuk","Tuk Tuk",.70,[(.20,.21),(.86,.21)],1,"green lower body, yellow canopy, painted floral trim","a decorated auto rickshaw: narrow pointed nose with one round headlight, open sides, fringed canopy, chrome horns, rear luggage rack","a smiling driver gripping handlebars, whole upper body visible","small road tyre, yellow pressed-steel rim"),
("bus","Bus",.46,[(.23,.16),(.80,.16)],1,"teal below, cream above, orange dividing stripe","a chubby retro city bus: rounded corners, big windows, two folding doors, roof luggage rack, round headlight, oversized chrome bumper","a driver in a cap plus three passengers with different faces in the windows","heavy bus tyre, silver rim with a ring of lug nuts"),
("camper","Camper",.54,[(.21,.19),(.82,.19)],1,"cream above, sunset orange below","a retro camper van: curved windscreen, striped curtains, pop-up roof, surfboard and suitcases on the rack, side awning rolled up","a relaxed driver in a beanie, seen through the cab window","road tyre with a white wall, cream dog-dish hubcap"),
("fire-truck","Fire Truck",.48,[(.22,.18),(.81,.18)],1,"fire red, white stripe, chrome and gold trim","a heroic compact fire engine: ladder bolted to a roof turntable, roll-up lockers, coiled hose, water cannon, red and blue light bar, chrome bell","a firefighter in a yellow helmet, seen through the cab window","heavy truck tyre, red rim with a chrome hub"),
("monster-truck","Monster Truck",.68,[(.20,.38),(.80,.38)],1,"orange fading to yellow flames, chrome trim","a pickup shell lifted sky-high on a tube chassis: four big coil-over shocks, axle housings that reach each wheel centre, twin chrome stacks behind the cab, roof lights, toothy grille","a driver in a full racing helmet, seen through the side window","enormous paddle-lug tyre, thick sidewall, orange 6-spoke rim"),
("pickup","Pickup",.46,[(.20,.23),(.81,.23)],1,"royal blue with a white side stripe","a lifted trail pickup: snorkel, bull bar with winch, roll bar with lamps in the open bed, crates and a fuel can tied down in the bed","a driver in a trucker cap, seen through the side window","chunky mud tyre, black rim with a silver lip"),
("semi-truck","Semi Truck",.46,[(.11,.135),(.255,.135),(.87,.135)],1,"cobalt blue cab with chrome, white trailer with a blue swoosh","a cartoon big rig drawn as ONE joined piece: long-nose cab, twin chrome stacks, sleeper roof fairing, short box trailer, chrome fuel tank, row of amber marker lights","a driver with a big moustache and cap, seen through the cab window","heavy truck tyre, polished chrome rim with ten lug nuts"),
("tank","Tank",0.44,[],0,"olive green with tan camouflage patches","a chubby friendly toy-like tank: rounded turret, short fat barrel, riveted plates, side skirts, tool box, antenna. Track links and six road wheels are painted as part of the vehicle","a commander with goggles pushed up, head and shoulders out of the hatch",""),
("tractor","Tractor",0.72,[(.25,.45),(.84,.28)],2,"leaf green with yellow hubs","a proud farm tractor: big rear fender, tall chrome exhaust stack, exposed engine side, round headlights, hay bale on the rear hitch","a farmer in a straw hat and dungarees sitting on the spring seat, whole body visible","rear: huge chevron-lug tyre; front: smaller ribbed tyre; both with yellow dished rims"),
("bicycle","Bicycle",0.62,[(.19,.38),(.81,.38)],1,"red frame, black parts, yellow jersey","a trail mountain bike: thick frame, front suspension fork, rear stays, chainring, chain and pedals, small saddle bag","a cyclist in a helmet, leaning forward, hands on the grips, feet on the pedals, whole body visible","knobbly bike tyre, 16 clearly visible spokes, no brake disc text"),
("motorcycle","Motorcycle",0.56,[(.17,.33),(.83,.33)],1,"blue and white plastics, orange fork guards","a motocross bike: tall front fender, long seat, upswept exhaust, visible engine, swingarm reaching the rear wheel centre, fork reaching the front wheel centre","a rider in full motocross gear standing slightly on the pegs, whole body visible","knobbly dirt tyre, thin black spokes, blue hub"),
("quad-atv","Quad ATV",0.56,[(.19,.34),(.81,.34)],1,"red plastics, black frame","a sport quad: sharp fenders above both wheels, front bumper bar, rear rack with a rope coil, visible shocks","a rider in a helmet and goggles gripping the handlebar, whole body visible","fat balloon off-road tyre, black rim with a red ring"),
("scooter","Scooter",0.66,[(.16,.26),(.84,.26)],1,"coral pink and cream","a classic step-through scooter: rounded rear cowl, leg shield, round headlight, chrome mirrors, top box with a pizza-style delivery bag without text","a rider in a half helmet, scarf flying back, whole body visible","small road tyre with a white wall, cream pressed rim"),
("sled","Sled",0.42,[],0,"warm varnished wood, red metal runners","a wooden snow sled with curled runners, rope reins, a lantern on a hook and a blanket on the seat","a laughing rider in a bobble hat, scarf and mittens, whole body visible",""),
("snowboard","Snowboard",0.12,[],0,"teal board with a yellow lightning shape, red jacket","a snowboard seen edge-on from the side with upturned nose and tail and two solid bindings","a snowboarder crouched low with arms out for balance, goggles and helmet, both boots strapped to the board",""),
("snowmobile","Snowmobile",0.5,[],0,"red and black with white flashes","a sporty snowmobile: pointed nose, tinted windshield, front ski on a coil spring, rear rubber track with its rollers painted as part of the vehicle, small rear rack","a rider in a full helmet and padded suit, seated, whole body visible",""),
("toboggan","Toboggan",0.36,[],0,"honey-coloured wood, red cushion","a long wooden toboggan with a big curled front, rope side rails and wooden cross slats","a rider sitting with legs forward, wide smile, bobble hat, whole body visible",""),
("handcar","Handcar",0.62,[(.20,.24),(.80,.24)],1,"yellow deck, red pivot frame, dark steel","a railway pump trolley: plank deck, sturdy A-frame, seesaw pump lever fixed to its pivot, gear and push rod, brass lantern, tool box","a railway worker in dungarees and a cap standing on the deck, both hands on the pump handle, whole body visible","flanged steel rail wheel with eight thick spokes, no rubber tyre"),
("moon-rover","Moon Rover",.76,[(.18,.30),(.82,.30)],1,"white and silver, crinkled gold foil, cyan lights","an open lunar rover: tube chassis, dish antenna on a solid mast, solar panel, sample crates, fenders, camera arm","an astronaut with a gold visor, seated, whole body visible","woven metal mesh wheel with chevron treads and a gold hub"),
("shopping-cart","Shopping Cart",1.0,[(.20,.23),(.80,.23)],1,"chrome wire basket, red handle","a runaway supermarket trolley: solid wire basket, small rocket-shaped fire extinguisher strapped to the back, groceries spilling at the front","a laughing kid-like cartoon hero in a bike helmet and swim goggles sitting inside, one arm raised","small rubber caster wheel with a red hub, five-hole rim"),
# not in the 27 release vehicles yet
("hovercraft","Hovercraft",.52,[],0,"orange and white, black rubber skirt","a compact hovercraft: puffed rubber skirt, bubble cockpit, big rear propeller inside a round guard on solid struts, twin rudders","a pilot in goggles and a headset, visible in the cockpit",""),
("jet-ski","Jet Ski",0.5,[],0,"aqua and hot pink","a sporty jet ski: sharp bow, stepped seat, handlebar, rear jet nozzle. No water and no spray","a rider in a life vest and sunglasses, seated, whole body visible",""),
("speedboat","Speedboat",0.36,[],0,"white hull, red stripe, varnished wood deck","a stubby retro speedboat: raised bow, curved windscreen, big outboard engine bolted to the stern. No water and no spray","a captain in a white cap, visible from the waist up",""),
("rocket-sled","Rocket Sled",0.44,[],0,"red and white with chrome","a mad-inventor rocket sled: one large rocket strapped to steel skids, fins, fuel gauges, warning stripes. Nozzle is dark, NO flame and no smoke","a test pilot in a leather helmet and goggles in an open seat, visible from the waist up",""),
("mine-cart","Mine Cart",0.62,[(.23,.27),(.77,.27)],1,"rusty dark iron, weathered planks, gold nuggets on top","a riveted mine cart: tapered iron tub with wood bracing, brake lever, lantern on a hook, pile of gold ore","a bearded miner with a headlamp helmet, visible from the chest up","flanged iron rail wheel with six thick spokes, no rubber tyre"),
("skateboard","Skateboard",0.22,[(.21,.14),(.79,.14)],1,"maple deck, neon green wheels, purple hoodie","a skateboard seen from the side with kicked-up nose and tail and two metal trucks reaching the wheel centres","a skater in a helmet and knee pads, knees bent, arms out, both feet on the deck, whole body visible","small solid urethane wheel with a visible five-spoke core"),
]
# How the shared animated driver (DriverRig) fits in: seen through a window, sitting down inside a cockpit, or riding on top.
WINDOW = {"car","police-car","sports-car","taxi","bus","camper","fire-truck","monster-truck","pickup","semi-truck","hovercraft"}
COCKPIT = {"dune-buggy","race-car","tank","shopping-cart","speedboat","rocket-sled","mine-cart"}
def seat_text(slug):
    who = "NO DRIVER. Draw no person at all, because the game adds its own moving driver"
    if slug in WINDOW:
        hole = "bubble canopy" if slug == "hovercraft" else "front cab window" if slug in ("bus","camper","fire-truck","semi-truck") else "front side window next to the steering wheel"
        extra = " The passengers in the rear windows stay." if slug == "bus" else ""
        return f"{who}. Fill the whole {hole} opening with flat solid magenta #FF00FF: no glass, no reflection, no seat, only the top of a black steering wheel rising from its lower front corner. Make this opening large. Use magenta nowhere else.{extra}"
    if slug in COCKPIT:
        return f"{who}. The cockpit is empty and open, with free space above it for a head and shoulders. The near side panel is high enough to hide a sitting driver below the chest. The steering wheel or controls are visible."
    return f"{who}. The seat, saddle or standing place is empty and clearly visible, and so are the handlebar or steering wheel and the place for the feet."
STYLE = """STYLE (same for every vehicle in this game)
- Premium 2D arcade hill-racing game art: hand-inked and digitally painted, clean and crisp at the edges.
- Chunky, punchy proportions: compressed body length, oversized wheels, muscular arches, strong attitude. Fun first, but mechanically believable.
- Dark charcoal outline, thicker around the outside silhouette, thinner on the inner panel lines.
- Three clear paint tones (light, mid, dark) with short soft blends, one crisp glossy highlight along the upper edges, darker underside.
- Rich real parts: panel gaps, bolts, vents, lamps, springs, exhausts, glass with a diagonal reflection and a visible interior. Light wear and scratches on the lower edges.
- Bold two-colour racing livery made of simple shapes. Saturated colours that stand out from a blue sky, green hills and a grey road.
- Light from the upper left.
- It is shown only about 200 pixels wide on a phone: big readable shapes first, small detail second.
- Not flat clip-art, not pixel art, not a photo, not a 3D render."""
RULES = """HARD RULES
- Strict orthographic side view, facing RIGHT, perfectly level. No perspective, no three-quarter angle, no front or top faces visible.
- Real transparent background (alpha channel, PNG). Not white, not a drawn checkerboard.
- No ground, no shadow under anything, no reflection, no glow, no smoke, no dust, no motion lines.
- No labels, arrows, frames, grid lines, watermark or captions. {text}
- An original design. Do not copy any real car model, brand, or a vehicle from another game.
- Nothing floats: every part is visibly attached. Nothing is cut off by the image edge."""

def layout(h, wheels, designs):
    """Pixel layout on a 1536x1024 sheet. Returns body box, guide wheel circles, wheel cells."""
    if not wheels:
        L = min(1400, 900 / h); bx = (W - L) / 2; g = (H + L * h) / 2; cells = []
    elif h <= .56:
        L = min(1360, 640 / h); bx = (W - L) / 2; g = 690
        cells = [(W / 2, 868, 130)] if designs == 1 else [(W * .33, 868, 130), (W * .67, 868, 130)]
    else:
        L = min(1000, 930 / h); bx = 40 + (1000 - L) / 2; g = (H + L * h) / 2
        cells = [(1300, 512, 200)] if designs == 1 else [(1300, 270, 200), (1300, 754, 200)]
    return dict(box=[bx, g - L * h, L, L * h], ground=g,
                wheels=[[bx + x * L, g - d * L / 2, d * L / 2] for x, d in wheels], cells=[list(c) for c in cells])

def prompt(v):
    slug, name, h, wheels, designs, paint, design, driver, wlook = v
    text = 'No letters or numbers anywhere, except the word "POLICE" once on the door.' if slug == "police-car" else "No letters, numbers, badges or logos anywhere."
    head = f"""Create one game-asset image: {name}. Landscape, 1536 x 1024, transparent background.

REFERENCES
- Image 1 = approved style master. Copy its drawing style, outline weight, shading and light. Do NOT copy its shape, its colours or its driver.
- Image 2 = layout guide. Copy its sizes and positions only. Never draw its lines, boxes, colours or words.

VEHICLE: {name}
- Design: {design}.
- Paint: {paint}.
- Driver: {seat_text(slug)}
- Overall height of the empty vehicle is about {round(h*100)}% of the length."""
    if not wheels:
        lay = """LAYOUT
- One single complete vehicle, centred, filling the box in the guide. Tracks, runners or hull are part of the drawing. No separate parts."""
    else:
        where = "below the body" if h <= .56 else "to the right of the body"
        cx = " / ".join(f"{round(x*100)}%" for x, _ in wheels); d = " / ".join(f"{round(q*100)}%" for _, q in wheels)
        cells = "ONE wheel" if designs == 1 else "TWO wheels, first the rear wheel, then the front wheel, drawn at the same size"
        order = "" if designs == 1 else (" (rear on the left, front on the right)" if h <= .56 else " (rear on top, front underneath)")
        lay = f"""LAYOUT: exactly {1+designs} separate objects, with clear empty space between them
1. BODY WITHOUT WHEELS: the complete empty vehicle, but every wheel, tyre and rim is missing. Wheel arches are open cut-outs with a dark inner well; axles, forks or suspension arms end at the empty wheel centres. The empty wheel positions, rear to front, are at {cx} of the length, sized for wheels of {d} of the length.
2. {cells} {where}{order}: {wlook}. Seen exactly face-on, a perfect circle, evenly lit with no light side and no dark side, because it spins in the game. Spokes or bolts clearly visible."""
        lay += "\nDo not attach any wheel to the body. Do not draw a second copy of the vehicle."
    return f"{head}\n\n{lay}\n\n{STYLE}\n\n{RULES.format(text=text)}"

data, md = [], []
for i, v in enumerate(V, 1):
    f = f"{i:02d}_{v[0]}"
    data.append(dict(file=f, name=v[1], **layout(v[2], v[3], v[4])))
    assert (v[0] in WINDOW) + (v[0] in COCKPIT) < 2
    if i == 28: md.append("## Extra vehicles (not part of the 27 release vehicles, do these last)\n")
    md.append(f"### {i}. {v[1]}\nAttach: style master, then [guides/{f}.png](guides/{f}.png). Save as `{f}_sheet.png`\n```text\n{prompt(v)}\n```\n")
# Driver sheet cells: x, y, w, h, label (one shared scale for every part)
data.append(dict(file="00_driver", name="Driver", box=[0,0,0,0], ground=0, wheels=[], cells=[], parts=[
 [70,50,350,350,"HEAD 1"],[593,50,350,350,"HEAD 2"],[1116,50,350,350,"HEAD 3"],
 [60,520,260,400,"BODY"],[400,600,130,240,"UPPER ARM"],[610,650,280,140,"FOREARM"],[970,640,280,160,"THIGH"],[1320,560,180,320,"SHIN"]]))
json.dump(data, open(OUT + "layout.json", "w"), indent=1)

car = V[0]
master = f"""Create one game-asset image that will set the art style for a whole mobile racing game. Landscape, 1536 x 1024, transparent background.

VEHICLE: one complete car with both wheels attached and a driver
- Design: {car[6]}.
- Paint: {car[5]}.
- Driver: {car[7]}.
- Wheels: {car[8]}. Two wheels visible, each about 23% of the car's length, centred at 20% and 80% of the length.
- Overall height is about 45% of the length. The car fills about 85% of the image width.

{STYLE}

{RULES.format(text="No letters, numbers, badges or logos anywhere.")}"""
driver = f"""Create one game-asset image: a cut-out puppet sheet of ONE cartoon rally driver. Landscape, 1536 x 1024, transparent background.
These pieces are joined and animated by a game, like a paper puppet.

REFERENCES
- Image 1 = approved style master. Use exactly the driver from this car: same face, brown hair, cream open-face helmet with a red stripe, red racing suit, yellow harness, dark gloves. Same drawing style and outline.
- Image 2 = layout guide. Copy the positions and sizes only. Never draw its boxes or words.

Exactly 8 separate pieces, all in strict side view facing RIGHT, all at the SAME scale, with clear empty space between them. Nothing touches.
Top row: the same head three times, with identical helmet, size, angle and neck position. Only the face changes.
1. Head with a confident grin.
2. Head scared: eyes wide, mouth open, teeth clenched.
3. Head cheering: big open laughing mouth, happy eyes.
Each head ends in a short neck.
Bottom row:
4. Upper body from neck to hips, upright, red suit and yellow harness. No head, no arms, no legs. The shoulder is a smooth rounded shape.
5. Upper arm only, hanging straight down, from the shoulder to the elbow. Both ends rounded.
6. Forearm with gloved hand, horizontal, elbow on the left, fist on the right, closed as if gripping a steering wheel. No wheel drawn.
7. Thigh only, horizontal, hip on the left, knee on the right. Both ends rounded.
8. Lower leg with a racing boot, upright, knee at the top, toe pointing right.
Every joint end is a full rounded shape with suit colour and outline all round, so the pieces can overlap when they turn. No cut flesh, no holes, no sticks or pins.

{STYLE}

HARD RULES
- Chunky cartoon proportions: large head, short strong limbs. It must read clearly when the head is only 25 pixels tall.
- Real transparent background (alpha channel, PNG). Not white, not a drawn checkerboard.
- No complete character anywhere, no vehicle, no seat, no steering wheel.
- No shadow, glow, labels, frames, letters, numbers or logos.
- An original character. Do not copy a character from another game."""
skins = f"""Image 1 is an approved vehicle body from my game. Repaint it. Change ONLY the paint colours and the livery graphics.

New skin: [SKIN]

Keep pixel-for-pixel the same: outline, shape, size, position on the canvas, wheel arches, glass, magenta window, lamps, suspension, shading direction and image size (same aspect ratio). Do not add wheels. Do not add or remove parts.
Real transparent background, no shadow, no text, no numbers, no logos."""
intro = f"""# ChatGPT vehicle sheets: prompt pack

Generated by `tools/art/vehicles_gpt/make_prompts.py`. Edit the script, not this file. {len(V)} vehicles: 27 release, {len(V)-27} extra.
Status: style master approved by the user on 2026-12-25 (`Docs/incoming-art/vehicles-gpt/00_style_master.png`). The driver sheet and the vehicle sheets have not been run yet.

## How to use it
1. Step 1 is done: the approved car is the style master. Run **Step 1b** (the driver) next.
2. For each vehicle open a **new chat**, attach the style master first and the guide second, then paste that vehicle's prompt. A new chat each time stops the style drifting.
3. Check it with the list below. If one thing is wrong, use a fix line in the same chat. If several are wrong, run the prompt again.
4. Use **Download** on the image (a screenshot loses the transparency). Put the files in `Docs/incoming-art/vehicles-gpt/`.
5. Do vehicles 1, 2, 12 and 18 first (car, buggy, monster truck, motorcycle). If those four look like one game, continue with the rest.
6. Skins come last, from approved bodies only.

Do not upload screenshots of other games as a reference. The style is described in words so the result is your own design.

## Why sheets of parts
Wheels spin and bounce in the game, so each one must be its own picture. A finished car, or a sheet of finished cars, cannot be rigged.
One vehicle per image also gives far more pixels per car than six cars in one image.

## Step 1. Style master
No attachments.
```text
{master}
```

## Step 1b. The moving driver (one sheet, used in every vehicle)
Attach: style master, then [guides/00_driver.png](guides/00_driver.png). Save as `00_driver_sheet.png`
```text
{driver}
```
The game code (`DriverRig`) joins the pieces: he leans back on boost, floats up in the air, squashes on landing, keeps his hands on the wheel and changes face.
So **every vehicle is drawn without a driver**. In closed cars the driver's window is painted magenta; it is cut out at import and the driver sits behind it.

## Step 2. Check every sheet
- **No person** in the vehicle. In closed cars the driver's window is flat magenta.
- Pure side view, facing right, no perspective.
- Body has **no wheels**, and its arches are open and dark inside.
- Wheel is a true circle, face-on, evenly lit, not touching the body.
- Background is really transparent, with no shadow.
- No stray text or logos, and it does not look like a real car model.
- Shrink it to 200 pixels wide: can you still tell what it is?

### Fix lines (paste in the same chat)
```text
Remove the driver completely. Fill the front side window opening with flat solid magenta #FF00FF. Keep everything else exactly the same.
```
```text
Remove every wheel and tyre from the body only. Leave the arches open with a dark inner well. Keep everything else exactly the same.
```
```text
Redraw it as a strict flat side view. No front, rear or top faces visible. Keep the same design, colours and layout.
```
```text
Redraw only the separate wheel: exactly face-on, a perfect circle, evenly lit all round. Keep the body exactly the same.
```
```text
Make the background truly transparent with an alpha channel. Remove the checkerboard, shadow and any halo. Change nothing else.
```
```text
Match image 1 more closely: same outline thickness, same three-tone shading, same glossy highlight. Keep this vehicle's design and layout.
```
If transparency keeps failing, ask for a flat solid magenta #FF00FF background. It can be cut out afterwards.

## Step 3. Skins (optional, after a body is approved)
Attach the approved body sheet and replace `[SKIN]` with one line from the list.
```text
{skins}
```
- **Canyon:** warm white and burnt orange, angular desert stripes
- **Midnight Gold:** matt black with gold chevrons and gold trim
- **Hornet:** yellow with thick black diagonal slashes
- **Old Mine:** weathered brown iron with glowing amber cracks
- **Crimson:** deep red fading to black, geometric triangles
- **Arctic:** ice white and pale blue with sharp shard shapes

A skin may shift the drawing slightly. Compare it over the original before use.

## Step 4. One prompt per vehicle
"""
open(OUT + "PROMPTS.md", "w").write(intro + "\n" + "\n".join(md))
print(len(V), "prompts, longest", max(len(prompt(v)) for v in V), "chars")
