# Road Builder Racer — Menus round 2
26 December 2026 · Clear Sky · Landscape · Ages 6+

## Splash choice: D — the canyon rescue
All four concepts demonstrate the game, but D communicates the cause and effect in one glance: the car is at the cliff, the magic brush is making the missing road, and the fresh golden road gives the wheels somewhere to go. It has a single warm, friendly hero rather than competing with a monster, four biomes or a giant coin shower. A is the strongest alternative for showing the Road-Eater; B is the best world-variety showcase; C makes a striking store/marketing image but is less clear about the direction of drawing. D is my recommendation for the first-time six-year-old player, pending a real comprehension test.

The four splash images are concept art. They visually reproduce the supplied logo, but generated artwork is not a pixel-identical logo asset. In the implemented animation, use the original c_logo.png unchanged as the title layer (uniform scale/rotation only), positioned so its curved road underline meets the visual motion of the painted road.

### 2.5-second flat-layer animation (D)
Use only independently translated, uniformly/non-uniformly scaled, and rotated flat images. Prepare a clean canyon background, foreground cliff, car body with driver, two separate wheels, brush, road broken into 8–12 overlapping short prepainted segments (pivot at previous seam), golden lead-tip glow, individual sparkles/paint flecks, and the existing logo. No mesh deformation, animated texture, 3D camera or procedural vector drawing. Keep the final car pitch playful and its wheels aligned to the road. The timing is independent of load duration.

| Time | Beat and transforms |
|---|---|
| 0.00–0.30 s | Canyon background starts at 1.06 scale and eases toward 1.00; foreground cliff slides 4% left. Car enters from left with rolling wheels. Logo starts small above negative space. |
| 0.30–0.65 s | Oversized cream/gold brush sweeps in from upper right, pivots tip onto the cliff's road end. Tip glow scales up from 0 to 1; driver/car bobs slightly. |
| 0.65–1.20 s | Brush moves along a banked S-curve. Reveal prepainted road segments sequentially by scaling each from 0.01 to 1 along its local length, anchored at its join; align tip to the newest segment. Golden sparks scale up, rotate and scatter. |
| 1.20–1.75 s | Car follows the freshly painted segments with a small delay, translates right and upward, rotates to match tangent, wheels spin. Background and foreground shift at different speeds. |
| 1.75–2.15 s | Hero car scales gently up as the turn crests; the brush makes one final flick, scattering a few flecks. Logo scales up into the sky, easing from 1.05 to 1.00; underline aligns with the road's sweeping crest. |
| 2.15–2.50 s | Settle on the concept pose: one car, one brush, one continuous road, logo legible. No button or loading indicator. Transition to Home when ready; for reduced motion, hold the settled composition rather than speeding up. |

## Research: eight patterns for pre-readers
Research performed after generating the four splash ideas, before the six screen concepts. The game examples below are observations from official product/support descriptions and historical feature announcements, not screenshots replicated from another game. They're examples of successful commercial casual games, not proof of child usability. The recommended patterns translate those ideas for our audience; validate with children in a supervised five-second recognition / first-tap test. In particular, an abstract icon alone may still need a one-time visual demonstration or optional spoken cue.

1. **One next step, one visual reward (Home).** Subway Surfers Season Hunt communicates progress toward a reward tier through the home-screen counter; Hill Climb Racing rewards longer runs. Use a short yellow fill between two numbered star badges and a small gift visibly attached to the next star. Animate the fill after a run and the gift when reached; don't demand XP arithmetic. [1,2,7]
2. **Calendar with three unmistakable states.** Subway Surfers documents daily login rewards and a catch-up option; Candy Crush's historical Daily Treat Machine offered a daily bonus. Use a familiar 7-by-4 wall calendar, tick for completed, enlarged glowing open gift for today, grey closed gift for future. Shape and contrast communicate the state even without color. [3,5]
3. **Streak as a celebration, not a punishment.** Subway Surfers Word Hunt and the historical Candy Crush treat meter award consecutive activity. Show a flame and one number, but avoid threatening loss messages, countdown pressure or paid streak recovery for kids. A missed day must never remove already collected items; consider forgiving gaps. [4,5]
4. **Show the challenge, not a sentence.** Subway Surfers has daily score targets and quests with prizes. Unlike its letter-based Word Hunt, use recognizable car + world pictures and a coin amount, alongside one play triangle; give a short optional spoken instruction on first use. [4,6]
5. **Reward reveal with tangible contents and one collection action.** Subway Surfers supports claiming tier rewards on the race-finished screen; reward boxes and currency are familiar conventions. An open red gift emits light; show exact contents as three separate bubbles (coins +40, gem +1, sticker), never mystery-price buttons. One coral COLLECT confirms them. [2,3,6]
6. **World cards with real previews and explicit ownership.** Hill Climb Racing's premise is diverse terrain, vehicles and coin earnings; HCR2 also documents an unlock currency for adventure maps. Adapt it with small actual-world thumbnails over the live background, tick for owned, lock plus in-game coin price for locked. Avoid real-money offers or ambiguous coin prices. Three small road-stat icons and dots replace stat prose; offer a short optional audio explanation. [1,8]
7. **Distance is a physical journey.** Hill Climb Racing explicitly encourages beating your personal best distance. Show a car on the landscape and a reachable flag, the current distance in large numerals, plus a simple road line from start to current marker and best flag. Use three stars and the actual coin gain; give a single PLAY AGAIN action, with a small Home exit. [1,9]
8. **Stable, tactile visual vocabulary.** Use the same round cream controls and recognizable pictures across all screens, one coral primary action, ample empty landscape, no text menu walls. Icons should be readily recognizable, not intricate or decorative; an enlarged invisible hit region can preserve the small visual design (aim at least 48dp and generous separation). Immediate press animation, short optional sound/voice guidance and a non-color state cue reduce guessing. The preschool literature warns that symbolic bars and instructions are not automatically understood; test our six-year-old audience rather than assuming success. [7,10]

### Sources
1. Fingersoft, Hill Climb Racing, official [Google Play description](https://play.google.com/store/apps/details?id=com.fingersoft.hillclimb) — distance, stage terrain, coins, vehicles.
2. SYBO, [Season Hunt](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/133-season-hunt/?p=ios) — tier progress and claiming rewards from race-finished screen.
3. SYBO, [Main Screen](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/212-main-screen/) — calendar, reward boxes, high score and progress.
4. SYBO, [Word Hunt](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/134-word-hunt/) — daily streak mechanic (not the recommended reading task).
5. King Community, [Daily Treat Machine announcement, 2021](https://community.king.com/en/candy-crush-saga/discussion/341581/%EF%B8%8F-daily-treat-machine-new-bonus-feature-in-candy-crush-saga) — historical feature, not a guarantee of present availability.
6. SYBO, [Daily High Score](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/156-daily-high-score/) and [Quests](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/141-quests/?p=all) — daily goals and tangible reward tiers.
7. Hiniker et al. (2016), [Hidden symbols: How informal symbolism in digital interfaces disrupts usability for preschoolers](https://doi.org/10.1016/j.ijhcs.2016.03.006) — 34 children aged 2–5, interpreting symbolic UI elements. Do not extrapolate as direct evidence about age 6.
8. Fingersoft, [HCR2 v1.54.0 release notes](https://fingersoft.com/news/2022/12/07/patch-notes-hcr2-v1-54-0/) — adventure level unlock currency.
9. SYBO, [Missions](https://sybo.helpshift.com/hc/en/5-subway-surfers/faq/143-missions/) — mission sets and score progress.
10. McManis & McManis (2016), [Using a touch-based computer-assisted learning system to promote literacy and math skills](https://www.jite.org/documents/Vol15/JITEV15ResearchP409-429McManis2518.pdf) — child-friendly touch targets and audio/visual tutorial support.

## UI design decisions
Keep all menus in the original Clear Sky art family: full-color world, small cream overlays, round cream secondary buttons, one coral primary button where specified, no dark overlays or tab navigation. Icon cells are deliberately unlabelled; actual accessibility labels are metadata in Unity, not baked artwork. Coin prices, streak count and progress data in concepts are illustrative, not balancing decisions. Preserve the supplied icon and logo assets; these are concept pictures, not shipped UI prefabs.

## Concept QA
- All nine landscape pictures: 1672 × 941 PNG (effectively 16:9). All requested title/button text is spelled correctly.
- The result uses a separate progress flag and actual scene flag. The calendar displays 28 slots, with six green ticks, one open gift and 21 closed grey gifts.
- Reward popup partially occludes the background car in the generated concept; move the popup or camera slightly when implementing if keeping the whole car visible is desired.
- Icon sheet: 1254 × 1254 RGBA PNG, 12 recognizable subjects in the correct 4 × 3 order, no text or plates. 63.82% of its pixels have alpha=0; no pixel with alpha >128 appears in the 16-pixel gutters along the cell dividers. Inspect subtle low-alpha fringes during slicing, particularly the pale star.
- The splash logo was visually redrawn by image generation; the original c_logo.png is unchanged and should be composited as-is into the real animation.
