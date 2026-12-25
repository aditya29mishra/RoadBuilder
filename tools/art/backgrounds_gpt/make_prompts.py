#!/usr/bin/env python3
"""Writes Docs/background-art-brief/PROMPTS.md. Run from the project root:
python3 tools/art/backgrounds_gpt/make_prompts.py"""
import os

STYLE = """STYLE (same for every world in this game)
- Premium arcade racing-game background: painterly, semi-realistic digital painting. Believable plants, rock, water and clouds, with natural shapes and real materials, pushed a little brighter and richer than life.
- NO OUTLINES anywhere. No ink lines, no cel shading, no flat vector shapes. Forms are made only by light, colour and soft brush edges.
- Rich light from the upper left: warm lit sides, cool soft shadows, gentle glow in the haze.
- Strong depth from air: the farther away, the paler, cooler, softer and lower in contrast.
- Calm and readable: large clear masses first, small detail second. Most detail is low in the picture. The zone from 40% to 65% of the height (measured from the top) stays quiet and soft, because small bright cartoon cars with dark outlines drive in front of it.
- Not a photo, not a 3D render, not pixel art, not clip-art."""

RULES = """HARD RULES
- Side-on view for a side-scrolling game, camera level, horizon perfectly horizontal. No road, track, path or bridge, nothing leading into the distance.
- No vehicles, no people, no animals, no user interface.
- No text, letters, numbers, signs, logos, frames or watermark.
- An original scene. Do not copy a real place, a photo or a background from another game."""

ALPHA = """- Real transparent background (alpha channel, PNG) everywhere above and between the objects. Not white, not a drawn checkerboard, no sky painted in, no halo or glow round the edges."""
LOOP = """- It repeats left to right for ever: the left and right edges must join with no visible step. Ground height, colour and light are the same at both edges, no object is cut by an edge, and there is no single eye-catching landmark. Light is even across the whole width."""

# id, name, mood/light, sky, far, mid, near, ground colour
W = [
("summer","Summer","a bright, warm summer morning in rolling farm country","clear saturated blue sky, warm pale haze low down, a few soft, sunlit cumulus clouds","layered blue-green hills and one low mountain range in morning haze","rolling meadows in several greens with hedgerows, clumps of round leafy trees and small golden wheat fields","a grassy bank with wildflowers, low bushes, a few mossy boulders, and a few full leafy oak trees","deep grass green"),
("rolling-hills","Rolling Hills","a fresh, breezy late afternoon on open downs","light blue sky with long thin wind-swept clouds","smooth pale green downs, one behind another","open grassy hills with cloud shadows and tiny lone trees","long wind-blown grass, low stone outcrops and a few small hawthorn trees","fresh mid green"),
("farm","Farm","golden early evening on a farm","warm golden-blue sky with soft peach clouds","low hazy hills with patchwork fields","crop rows, orchards, a distant red barn and a grain silo without any writing","tall grass, wooden fence pieces, hay bales, sunflowers and one or two apple trees","warm olive green"),
("spring-blossom","Spring Blossom","a soft spring morning","gentle pale blue sky with thin pink-tinted clouds","misty lilac hills","soft green slopes with groves of pink blossom trees","fresh grass with fallen petals, small flowers and a few cherry trees in full bloom","soft spring green"),
("autumn-leaves","Autumn Leaves","a low golden autumn sun","warm cream and pale blue sky with thin clouds","hazy russet and violet hills","mixed forest in orange, red and gold with some dark pines","leaf-covered ground, ferns, fallen logs and a few maple trees with thinning leaves","dark russet brown"),
("winter","Winter","a clear, crisp winter day","pale icy blue sky with soft high clouds","snowy hills in blue haze","snow-covered pine woods and white slopes","smooth snow drifts, snowy bushes, frosted rocks and a few snow-laden pines","cool shaded snow blue"),
("christmas","Christmas","a cosy blue dusk just after snowfall","deep blue dusk sky with a faint violet band low down and small soft stars","snowy hills in blue twilight","a far-off snowy village with warm lit windows among pines","snow drifts, small pines with warm fairy lights, and a few wooden lamp posts with a soft warm glow","dusky snow blue"),
("arctic","Arctic","cold low sunlight on the ice","pale turquoise to cream sky with very faint green northern lights high up","distant white ice cliffs in blue haze","broken ice shelves and icebergs with turquoise shadows on a frozen sea","wind-shaped snow, blue ice blocks and a few tall ice spikes","pale glacier blue"),
("canyon","Canyon","late-morning desert light","strong blue sky fading to warm dust low down","hazy layered mesas in pink and lilac","red and orange banded canyon walls with deep soft shadows","red rock ledges, dry scrub and a few natural rock pillars","deep red-brown"),
("coast","Coast","a sunny sea breeze","bright blue sky with puffy white clouds along the horizon","calm turquoise sea with hazy headlands and small islands","green cliffs, sandy bays and gentle white surf","dune grass, pale sand, smooth rocks and a few leaning palms","warm sand"),
("desert","Desert","warm afternoon heat","blue sky melting into pale gold haze","soft distant dunes and faint flat hills","large wind-shaped golden dunes with cool shadow sides","rippled sand, dry grass, sun-bleached rocks and a few tall cacti","warm golden sand"),
("wild-west","Wild West","a dusty orange sunset","orange and rose sunset sky with long thin clouds","purple hazy flat-topped hills","dry prairie with a tiny weathered wooden town and a water tower, no writing","dusty ground, sagebrush, broken wooden fence, cacti and one old wagon wheel","dusty brown"),
("jungle","Jungle","sunbeams through humid jungle air","pale green-gold misty sky with soft clouds","misty rainforest hills with a thin waterfall","dense layered jungle canopy with palms and hanging vines","large leaves, ferns, mossy roots and a few tall buttressed trees with vines","dark jungle green"),
("mars","Mars","a dusty butterscotch Martian day","butterscotch to dusty pink sky with thin dust veils","faint rust-coloured crater rims","broad red plains with eroded ridges and small craters","rusty sand, scattered dark rocks and a few wind-carved stone spires","dark rust red"),
("moon","Moon","hard sunlight on a silent grey moon","near-black blue space with fine soft stars and a faint milky band","pale grey rounded lunar mountains","grey plains with craters of many sizes and soft rims","fine grey dust, crater rims, scattered boulders and a few taller rocks","mid lunar grey"),
("industrial","Industrial","an amber smoggy evening","amber to steel-blue sky with drifting soft smoke","hazy silhouettes of chimneys and cooling towers","factory halls, tanks, pipes and cranes with small warm lights","gravel, low concrete walls, pipe runs, weeds and a few steel pylons","dark grey-brown"),
("night-city","Night City","a clear blue night over a modern city","deep navy to indigo sky, lighter with city glow low down","hazy distant skyline with tiny warm window lights","nearer towers with varied roofs, soft cyan and amber lights, no signs","a dark city park edge with hedges, low walls, street lamps with soft glow and a few trees","very dark blue-grey"),
("synthwave","Synthwave","a glowing magenta and violet dream dusk","deep violet to hot pink to soft orange sky with thin glowing clouds","violet mountains with a pink rim of light","dark glassy hills and a hazy distant city with soft neon glow","dark purple ground with glowing pink grass tips, crystals and a few palms with rim light","very dark violet"),
("candy-land","Candy Land","a cheerful sweet morning, painted like real sweets with believable sugar, icing and jelly","pale mint to pink sky with candyfloss clouds","soft pastel ice-cream mountains in haze","rolling frosted cake hills with biscuit and chocolate layers","icing ground with sprinkles, gumdrop bushes, wafer rocks and a few swirled lollipop trees","strawberry pink"),
("cave","Cave","a vast cave lit by crystals and a few light shafts from above","dark blue-violet cave depth with very soft shafts of light, no open sky","faint far cave walls and giant stone columns in blue mist","rock shelves with glowing violet and teal crystals and a still pool","dark wet rock, crystal clusters, small glowing mushrooms and a few tall stalagmites","very dark blue-violet"),
("cloud-kingdom","Cloud Kingdom","sunlit morning high above the world","luminous blue to pale gold sky with very soft high clouds","huge pale cloud towers in haze","floating green islands with thin waterfalls and small white ruins among clouds","thick soft sunlit cloud banks with a few small grassy rock islets and slender trees","soft shaded white-blue"),
("haunted-halloween","Haunted Halloween","a spooky but friendly moonlit night","deep purple to teal night sky with thin glowing clouds","misty dark hills with a tiny crooked mansion","bare twisted woods, a low stone wall and drifting green-tinged mist","dark grass, carved glowing pumpkins, old fence pieces and a few gnarled bare trees","very dark purple-green"),
("underwater","Underwater","sunlight filtering down through clear tropical sea","bright aqua at the top to deep blue below, with soft sunbeams from the surface and no sky","faint blue underwater ridges","coral reefs and rock arches in soft blue haze","pale rippled sand, colourful corals, sponges and a few tall kelp groups","deep sea-blue sand"),
("volcano","Volcano","a dramatic ember-lit dusk","dark red to smoky violet sky with soft ash clouds lit from below","hazy volcano cones with one thin plume of smoke","black lava slopes with a few narrow glowing lava streams","cracked dark basalt with faint ember glow, jagged rocks and a few charred trees","near-black warm brown"),
]

MASTER = f"""Create one image that sets the art style for all backgrounds of a mobile side-scrolling hill-racing game. Landscape, 1536 x 1024, fully opaque.

SCENE: summer countryside. A bright, warm summer morning in rolling farm country, seen from the side as one complete background with clear depth.
From back to front:
1. Sky, top 40%: clear saturated blue, paler and warmer near the horizon, a few soft sunlit cumulus clouds. A small bright sun, upper right.
2. Far land: layered blue-green hills and one low mountain range in morning haze. Pale and soft.
3. Middle ground: rolling meadows in several greens with hedgerows, clumps of round leafy trees and small golden wheat fields. Medium contrast.
4. Near ground, bottom 25%: a grassy bank with wildflowers, low bushes and a few mossy boulders. Two or three full leafy oaks stand in it, towards the left and right, with a wide open view in the middle.
The four depths are clearly separate, because later each one becomes its own moving layer.

{STYLE}

{RULES}
"""

MASTER2 = f"""Create a new version of image 1 for a mobile game where the player draws a road through the AIR, high above the land. Landscape, 1536 x 1024, fully opaque.

REFERENCE: image 1 = the first version. Keep its painting style, colours, light, sky, clouds, sun and hazy blue mountains.

THE CHANGE: there must be NO ground surface near the viewer, nothing that looks as if a car could stand or drive on it.
- Remove the whole foreground: the grass bank, flowers, boulders, bushes and the big trees.
- We look out level from high in the air, over a wide, deep valley. All land is far away and far below.
- From back to front: sky (top 40%); pale mountains; layered hazy hills; then small, distant meadows, wheat fields and tiny round woods on the valley sides, far below us.
- In the bottom 25% the land drops away into a deep valley filled with soft, sunlit morning mist, pale blue-green, with only a few faint treetops showing through. The bottom edge is plain soft mist, almost one even colour.
- Everything looks small and distant, so it feels high and open, and falling feels dangerous.
- No cliff edge, ledge, floor, plateau or flat top in the foreground.

{STYLE}

{RULES}
"""

SPLIT = {
"clouds": ("CLOUDS ONLY: exactly 4 separate clouds from image 1, with clear empty space between them, in a 2 x 2 arrangement: one large, two medium, one long and thin. Each is complete, not cut by an edge.\n- Same soft sunlit cumulus look as image 1, warm white with pale lilac-blue shadows, soft edges.\n- No sky, no sun, no land.", False),
"far": ("FAR LAND ONLY: the hazy blue mountains and the layered blue hills of image 1, and nothing nearer.\n- One continuous band across the full width. The skyline lies between 25% and 45% of the image height from the top, with no single tall peak. Below it the band is solid down to the bottom edge, fading into pale blue-green haze.\n- No sky, clouds, sun, meadows, wheat fields or near trees.", True),
"mid": ("MIDDLE GROUND ONLY: the rolling green meadows, golden wheat fields, hedgerows and clumps of round trees of image 1.\n- One continuous band across the full width. Its skyline (hilltops and tree clumps) lies between 25% and 45% of the image height from the top. Below it the band is solid meadow down to the bottom edge, with no holes.\n- Slightly hazy, softer and cooler than the front ground.\n- No sky, clouds, mountains, big front trees, boulders or flowers.", True),
"near": ("FRONT GROUND ONLY: the grass bank of image 1 with its mossy boulders, bushes, wildflowers and big oak trees.\n- The grass bank fills the bottom 30% across the full width and is fully solid, with a gently rolling grassy top edge.\n- Three oaks of different sizes stand on it, unevenly spaced, with wide empty gaps between them. Every tree is complete: not cut at the top, the left or the right. The tallest reaches 8% from the top.\n- Paint the leaves a little deeper and calmer green than in image 1, because a bright lime-green car drives in front of them.\n- The lowest 6% of the image is plain, even, dark grass green with no flowers or stones.\n- Between and behind the trees, and in the gaps between the leaves: fully transparent. No meadows, hills or sky.", True),
}

def split_prompt(key):
    what, loop = SPLIT[key]
    size = "As wide as possible: 3:1 landscape if you can, otherwise 1536 x 1024" if loop else "Landscape, 1536 x 1024"
    return f"""Create one game-asset image: a single parallax layer cut out of an approved scene. {size}, transparent background.

REFERENCE: image 1 = the approved full scene. Copy its painting style, colours, light and level of detail exactly, so this layer can stand in for that part of the scene.

LAYER: {what}
{ALPHA}
""" + (LOOP if loop else "") + f"""

{STYLE}

{RULES}"""

# worlds whose sky is more than a smooth colour get a painted sky; the others get loose clouds on a sky made by script
PAINTED_SKY = {"arctic","christmas","moon","night-city","synthwave","cave","underwater"}
GROUPS = [["desert","winter","night-city","autumn-leaves","jungle","volcano"],
          ["canyon","coast","farm","rolling-hills","spring-blossom","arctic"],
          ["christmas","haunted-halloween","wild-west","mars","moon","industrial"],
          ["synthwave","candy-land","cave","cloud-kingdom","underwater"]]

def layers_of(wid): return (["sky"] if wid in PAINTED_SKY else ["clouds"]) + ["far", "mid", "near"]

def layer_prompt(w, key):
    _id,name,mood,sky,far,mid,near,ground = w
    what = {
    "sky": f"""SKY / BACKDROP ONLY, fully opaque, fills the whole image: {sky}.
- A smooth, calm picture without strong objects. Palest or haziest in the lower half, where land covers it.
- No land, no sun, no moon, no planet: the game adds those itself.""",
    "clouds": f"""CLOUDS ONLY: exactly 4 separate clouds (or smoke or dust veils, if that is what image 1 shows) in the style and colours of image 1, with clear empty space between them, in a 2 x 2 arrangement: one large, two medium, one long and thin. Each is complete, not cut by an edge, with soft edges.
- No sky, no sun, no moon, no land.""",
    "far": f"""FAR LAND ONLY, as in image 1, and nothing nearer: {far}.
- One continuous band across the full width. The skyline lies between 25% and 45% of the image height from the top, with no single tall peak. Below it the band is solid down to the bottom edge, fading into plain haze.
- Pale, soft and low in contrast. No sky, clouds, sun, moon, middle ground or front objects.""",
    "mid": f"""MIDDLE GROUND ONLY, as in image 1: {mid}.
- One continuous band across the full width. Its skyline lies between 25% and 45% of the image height from the top. Below it the band is solid down to the bottom edge, with no holes.
- Slightly hazy, softer than the front ground. No sky, clouds, far land or front objects.""",
    "near": f"""FRONT GROUND ONLY, as in image 1: {near}.
- The ground fills the bottom 30% across the full width and is fully solid, with a gently rolling top edge.
- Three tall objects of different sizes and shapes stand on it, unevenly spaced, with wide empty gaps between them. Each is complete: not cut at the top, the left or the right. The tallest reaches 8% from the top.
- Keep them a little deeper and calmer in colour than in image 1, because a bright cartoon car drives in front of them.
- The lowest 6% of the image is one plain, even colour ({ground}) with no objects.
- Between, behind and through the objects: fully transparent. No middle ground, far land or sky.""",
    }[key]
    size = "Landscape, 1536 x 1024" if key == "clouds" else "As wide as possible: 3:1 landscape if you can, otherwise 1536 x 1024"
    bg = "fully opaque" if key == "sky" else "transparent background"
    return f"""Create one game-asset image: a single parallax layer of the world "{name}", cut out of an approved scene. {size}, {bg}.

REFERENCE: image 1 = the full scene of this world. Copy its painting style, colours, light and level of detail exactly, so this layer can stand in for that part of the scene.

LAYER: {what}
""" + ("" if key == "sky" else ALPHA + "\n") + ("" if key == "clouds" else LOOP) + f"""

{STYLE}
- The light and mood of this world: {mood}. This wins over the general light rule.

{RULES}"""

ORBS = f"""Create one game-asset image: 4 separate discs for the skies of a mobile racing game, in a 2 x 2 arrangement with clear empty space between them. Landscape, 1536 x 1024, transparent background.
1. Top left: a pale full moon with soft, believable grey seas and craters.
2. Top right: an original blue and green planet with white cloud swirls, lit from the upper left, seen from space.
3. Bottom left: a setting sun, glowing hot pink at the bottom to soft yellow at the top, smooth and plain.
4. Bottom right: a small, dusty, pale peach sun, smooth and plain.
Each is a complete perfect circle about 420 pixels wide with a clean soft edge.
{ALPHA}
- No glow or rays, no stars, no sky. No outlines, no text, no logos. Painterly and semi-realistic, matching image 1."""

def scene_prompt(w):
    _id,name,mood,sky,far,mid,near,ground = w
    return f"""Create one complete background scene for a mobile side-scrolling hill-racing game: {name}. Landscape, 1536 x 1024, fully opaque.

REFERENCE: image 1 = approved style master. Copy its painting style, light direction, softness and depth. Do not copy its scene.

WORLD: {mood}.
From back to front, four clearly separate depths:
1. Sky: {sky}.
2. Far land, pale and soft: {far}.
3. Middle ground, medium contrast: {mid}.
4. Near ground, bottom 25%: {near}. Tall objects stand towards the left and right, with a wide open view in the middle.

{STYLE}
- The light and mood of this world wins over the general light rule.

{RULES}"""

o = []
a = o.append
a(f"""# ChatGPT backgrounds: prompt pack

Generated by `tools/art/backgrounds_gpt/make_prompts.py`. Edit the script, not this file. {len(W)} worlds, 4 layers each.
Status: style master version 1 approved by the user on 2026-12-25, with its ground surface. The user approved the moving Summer preview the same day and asked for all backgrounds.

The user asked for this on 2026-12-25: arcade backgrounds made in ChatGPT like the vehicles, but **more real and with no outlines**.
AI-made art needs an exception in the asset ledger. The user gave it for backgrounds with this request; it is written into the ledger at import.

## What the game needs
Read from `BackgroundDirector`, `BackgroundSkin` and `SmoothArt`.

| Layer | Now in the game | Moves with the camera (scroll) | Notes |
|---|---|---|---|
| Sky | 4 x 576, opaque | 0 (fixed) | may become a full painted sky |
| Sun or moon | 256 to 320 square | 0 | separate sprite, so never painted into the sky layer |
| Clouds | 420 x 200, up to 4 | 0.08 to 0.1 | optional separate sprites |
| Far | 2048 x 576, alpha | 0.2 | bottom-anchored |
| Mid | 2048 x 576, alpha | 0.4 | bottom-anchored |
| Near | 2048 x 864, alpha | 0.8 | bottom-anchored, 1.5 screens tall; the plain ground colour continues below it |

- 576 px of layer fills the screen height. On a phone 1080 px high that is stretched almost 2 times, so painted detail will look soft. Keep the masters large; whether to import at double size is a memory decision for the import step.
- The road and car sit around 40% to 65% of the screen height, in front of every layer. That zone must stay calm.
- On a 2:1 phone the view is about 1150 layer pixels wide, so a layer must be about 2048 wide or the repeat is seen.

## Plan for wide, seamless layers
1. Ask for each layer 3:1. If ChatGPT only gives 1536 x 1024, use the band that holds the art.
2. If one picture is too narrow, ask for a second one that continues the first, and join the two.
3. Close the loop in our own script by blending an overlap. Then view the layer twice side by side at the join.
This is a plan: test it on Summer before running the other worlds.

## Step 1. Style master (Summer, full scene)
No attachments. Save as `Docs/incoming-art/backgrounds-gpt/00_style_master.png`
```text
{MASTER.strip()}
```
Show it to the user and wait for approval.
Working the ChatGPT app from Claude: type into the box by its element index, then send with the Return key (background clicks on Send do nothing), and check that the message really went.

## Step 1b. Style master version 2 (no ground)
User feedback, 2026-12-25: this is a road builder, the player draws the road in the air, so a ground surface at the bottom contradicts the game.
Attach version 1. Save as `Docs/incoming-art/backgrounds-gpt/00_style_master_v2.png`
```text
{MASTER2.strip()}
```
**Not used.** The user then chose version 1 with its ground ("let the surface there") and asked for real parallax layers. Version 2 is kept as a record only.

## Step 1c. Summer layers, cut from version 1
Attach only `Docs/incoming-art/backgrounds-gpt/00_style_master.png` for each. Sky colour and sun are made from version 1 by script, so they have no join.
{chr(10).join(f"**{k}**, save as `Docs/incoming-art/backgrounds-gpt/summer_{k}.png`{chr(10)}```text{chr(10)}{split_prompt(k)}{chr(10)}```" for k in SPLIT)}

## Step 2. Per world (approved method, used for Summer)
1. Full scene, with only the style master (version 1) as reference: `<world>_scene.png`.
2. Its four layers, each with only **that world's scene** as reference: `<world>_clouds.png` or `<world>_sky.png`, then `_far`, `_mid`, `_near`.
3. All files go in `Docs/incoming-art/backgrounds-gpt/`. Then run `tools/art/backgrounds_gpt/build_layers.py <world>`.

## Step 3. Check every layer
- No outlines, text, road, vehicles or people.
- Sky opaque; the others have a real alpha channel, without a halo.
- Twice side by side: no visible step or repeated landmark.
- All layers stacked with the green car in front: the car stands out at once, and each layer looks nearer than the one behind it.

### Fix lines (paste in the same chat)
```text
Remove every outline and dark contour line. Shape everything only with light, colour and soft edges. Change nothing else.
```
```text
Make the background truly transparent with an alpha channel. Remove the sky, checkerboard and any halo. Change nothing else.
```
```text
Make this layer paler, softer and lower in contrast, as if seen through more air. Keep the same shapes.
```
```text
Continue this exact layer to the right as a second image: the left edge of the new image must join the right edge of this one. Same ground height, scale, colours and light, with different objects.
```
If transparency keeps failing, ask for a flat solid magenta #FF00FF background and cut it out afterwards.

## Step 4. The worlds
""")
BY = {w[0]: w for w in W}
for gi, group in enumerate(GROUPS, 1):
    a(f"## Group {gi}\n")
    if gi == 1: a(f"### Sky discs\nReference: `00_style_master.png`. Save as `sky_discs.png`\n```text\n{ORBS}\n```\n")
    for wid in group:
        w = BY[wid]
        a(f"### World: {w[1]}\n**Scene.** Reference: `00_style_master.png`. Save as `{wid}_scene.png`\n```text\n{scene_prompt(w)}\n```\n")
        for k in layers_of(wid):
            a(f"**Layer {k}.** Reference: `{wid}_scene.png`. Save as `{wid}_{k}.png`\n```text\n{layer_prompt(w,k)}\n```\n")
assert sorted(sum(GROUPS, [])) == sorted(w[0] for w in W if w[0] != "summer")
os.makedirs("Docs/background-art-brief", exist_ok=True)
open("Docs/background-art-brief/PROMPTS.md","w").write("\n".join(o))
print(len(W), "worlds")
