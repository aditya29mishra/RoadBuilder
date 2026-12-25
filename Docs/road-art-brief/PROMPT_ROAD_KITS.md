# Road sets: one picture per road type

The owner approved `idea_types.png` and `mix_types.png`: every road type brings its own surface, deck and pillars, in any world. Now paint the real game pieces.
The game cuts the pieces out of each picture and repeats them, so the layout must be exact.

## One picture per road type: `Docs/incoming-art/roads-gpt/kits/<id>.png`, landscape 1536x1024, REAL transparent background
**A. Road strip**, across the full width, touching the left AND the right edge, between y = 60 and y = 330:
- Perfectly level and straight, the same thickness everywhere. Straight side view, camera a little above the road.
- Upper 45 percent: the road surface seen slightly from above, with a thin light far edge. Lower 55 percent: the front side of the deck or beam that carries it.
- An even pattern that can repeat: the left edge must continue into the right edge. No single special detail, no end piece, no pillar, nothing hanging below the deck.
- Asphalt: a dark grey lane with four evenly spaced white dashes.
**B. Slim pillar**, centred at x = 420, between y = 400 and y = 990, about 290 px wide at the cap and foot, shaft about 200 px wide:
- Top 110 px: the cap that holds the deck (flat top). Then a perfectly straight, vertical shaft of about 340 px made of equal repeating parts (all rows of the shaft the same width). Bottom 140 px: the foot.
**C. High tower**, centred at x = 1090, between y = 400 and y = 990, about 480 px wide, shaft about 400 px wide:
- The same material and style, but clearly made for very high roads: two legs with strong cross bracing or arches between them. Same three zones as the slim pillar: cap, straight repeating shaft, foot.
- The gaps between the legs are transparent.

Rules for all pictures: painted semi-realistic arcade style of `idea_types.png` (attach it as the reference), warm light from the upper left, no outline, no ground, no grass, no plants or snow
piles around the feet (the game adds the ground of the world), no shadow on the background, no text, no car. Colours a little calmer than the cars. A, B and C never touch each other.

Check each picture yourself: strip level and touching both side edges, shaft straight and repeating, background really transparent. Repaint once if not.
Add each file to `Docs/incoming-art/roads-gpt/PROVENANCE.txt`.

## Group 1

| id (file name) | Road surface | Deck (strip, lower part) | Pillar and tower (cap, repeating middle, foot) |
|---|---|---|---|
| asphalt | Asphalt | Thin segmented dark box girder | Concrete saddle on stone-block courses; wide stone footing |
| candy | Candy | Wafer beam beneath frosting or candy tiles | Wafer cap, striped candy-stick sections, gumdrop foot |

## Group 2

| id (file name) | Road surface | Deck (strip, lower part) | Pillar and tower (cap, repeating middle, foot) |
|---|---|---|---|
| cobblestone | Cobblestone | Shallow cobbled stone arch-rib beam | Carved impost cap, stacked masonry blocks, plinth |
| dirt | Dirt | Weathered timber trough with restrained edging | Bolted saddle, upright timber X-brace modules, stone pads |
| gravel | Gravel | Perforated dark steel ballast tray | Steel cap, square lattice stack, concrete foot |
| mud | Mud | Shallow timber-and-steel mud trough | Broad timber crosshead, bundled upright stakes, wide sunk raft foot |
| grass-trail | Grass trail | Slatted timber tray carrying a thin turf surface; no dangling turf | Forked wooden saddle, modular straight bark shaft, rooted base |
| sand | Sand | Sandstone-edged shallow slab | Stone cap, tapered sandstone block courses, buried broad footing |
| beach | Beach | Driftwood plank trough with rope-bound edge | Driftwood saddle, stacked timber post sleeves, wide sunken base |
| salt-flat | Salt flat | Pale salt-crust tray over a thin bleached beam | Crystal-white cap, layered salt-block stack, squat pale plinth |
| snow | Snow | Frosted wooden deck | Ice-capped stone saddle, blue ice-masonry courses, broad snowy base |
| ice | Ice | Clear blue glassy ice slab with dark underside | Flat frosted cap, repeating translucent ice blocks, wide ice foot |

## Group 3

| id (file name) | Road surface | Deck (strip, lower part) | Pillar and tower (cap, repeating middle, foot) |
|---|---|---|---|
| ice-crystals | Ice crystals | Faceted pale-blue crystalline rib | Crystal saddle, repeating hexagonal crystal shaft, clustered grounded crystal base |
| ice-bridge | Ice bridge | Reinforced frozen slab with subtle icy ridges | Wide ice head, translucent frozen-column segments, chunky frozen foot |
| glass | Glass | Transparent tinted glass slab in a thin steel rim | Metal saddle, clear laminated-glass column modules, steel base plate |
| wooden-bridge | Wooden bridge | Continuous timber beams and plank ends | Timber cap, stacked X-braced trestle modules, wide wood-and-stone feet |
| rope-bridge | Rope bridge | Tensioned rope-supported planks; shallow segmented rope underside | Rope-wrapped crosshead, upright paired timber modules, anchored timber feet; each pier stands alone |
| rail-track | Rail track | Ties and twin rails on a slim truss girder | Rail saddle, repeated riveted steel lattice, stone footing |
| metal-plates | Metal plates | Bolted steel plate girder | Rectangular steel cap, riveted stacked box columns, bolted concrete foot |
| conveyor | Conveyor | Dark roller cassette and continuous belt | Roller-bed saddle, industrial frame modules, broad anchored foot |
| electric-rail | Electric rail | Insulated dark rail beam with warm indicator strips | Insulated saddle, repeatable ceramic-ring metal column, grounded concrete pedestal |
| magnetic-rail | Magnetic rail | Sleek dark maglev guideway with subtle blue accents | Magnet housing cap, telescoping hexagonal tower modules, heavy footing |

## Group 4

| id (file name) | Road surface | Deck (strip, lower part) | Pillar and tower (cap, repeating middle, foot) |
|---|---|---|---|
| neon-grid | Neon grid | Thin dark metal grid carrier with restrained cyan accents | Lit cap, vertical metallic column segments, concrete plinth |
| spring-road | Spring road | Slim flexible deck with small spring cartridges | Broad spring saddle, stacked telescoping damper sleeves, weighted base |
| sticky-candy | Sticky candy | Thin hardened toffee lattice beneath the sticky surface | Candy collar, stacked amber toffee-column segments, broad caramel base |
| honey | Honey | Amber glass trough containing a shallow honey surface | Honeycomb cap, repeated hexagonal wax-like column blocks, solid honeycomb foot |
| cloud | Cloud | Pale solid cloud-cradle rib with a discreet lower edge | Compact cloud saddle, upright condensed-cloud modules with a visible soft core, broad grounded cloud foot |
| floating-islands | Floating islands | Thin weathered rock beam or timber cradle between surfaces | Stone cradle, modular basalt-rock column, broad foot anchored to actual terrain |
| coral | Coral | Muted coral-limestone tray | Rounded coral saddle, stacked porous limestone columns, broad reef base |
| sea-water | Sea water | Transparent blue trough with slight water highlights | Steel/stone crosshead, stacked marine pier sections, broad seabed footing |
| river | River | Narrow timber or stone flume carrying shallow flowing water | Flume saddle, upright timber/stone pile modules, rock foot embedded in the riverbank or bed |
| moon-dust | Moon dust | Dust-filled shallow alloy tray on a lightweight truss | Lander saddle, repeating gray telescoping lattice struts, broad landing foot |

## Group 5

| id (file name) | Road surface | Deck (strip, lower part) | Pillar and tower (cap, repeating middle, foot) |
|---|---|---|---|
| haunted-shadow | Haunted shadow | Dark translucent surface over subdued wrought-iron rib | Gothic stone cap, dark carved stone shaft modules, rooted stone base |
| fragile-paper | Fragile paper | Folded corrugated-paper beam with kraft edge | Folded cap, repeatable triangular honeycomb-paper column, origami-style broad base |
| oil | Oil | Dark shallow metal channel with an oil sheen | Industrial saddle, layered steel column modules, heavy containment footing |
| acid | Acid | Corrosion-resistant dark ceramic trough with a subtle green surface | Ceramic saddle, shielded alloy column segments, wide sealed base |
| lava-crust | Lava crust | Basalt slab deck with sparse glowing cracks above | Dark basalt cap, stacked hexagonal basalt shaft modules, solid volcanic-rock footing |
| lava-river | Lava river | Heat-resistant dark basalt flume holding a thin molten surface | Refractory saddle, layered basalt columns, massive cooled-rock base |
| magma-bridge | Magma bridge | Dark obsidian rib with a restrained warm underside | Broad obsidian cap, repeatable cooled-magma column blocks, buttressed volcanic foot |

