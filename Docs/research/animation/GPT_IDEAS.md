# CarArcade animation direction

Make the first launch feel like opening a painted playset. Once the child knows where to tap, get out of the way. Spend the most animation on the first welcome and a new record. Keep every retry quick.

All times below are in seconds. Each table starts at its own trigger. Positions in `px` are Canvas reference pixels. Scales are relative to the element’s resting size. Use DOTween for motion and unscaled time for UI, including the result screen after physics freezes.

## A. Splash and loading

1. **Painted title card.** Show the painted logo against the same blue sky the player will see in Main. If loading takes longer, a small painted dash beside “Loading…” moves once.
2. **Driver at the window.** Show a close crop of the parked car as a still picture. The driver blinks once if Boot is still visible.
3. **Postcard of the track.** Show a still of the first hill with the title tucked into a corner. Main picks up the same horizon and camera framing.

**Pick: Painted title card.** It gives even a very short Boot scene a clear identity. The shared sky makes the handoff feel intentional, and the whole card can disappear as soon as Main is ready.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| 0.00, first Boot frame | Blue sky and painted logo | Hidden → visible at final size. Main loading starts immediately | 0.00 | Instant | None |
| 0.80, only if still loading | Loading label and painted dash | Label alpha 0 → 1. Dash slides 12 px right | 0.16 | `OutQuad` | None |
| Main ready, at any time | Boot card | Visible → replaced by Main’s first Home frame | 0.00 | Instant | None |

Give the Unity splash, Boot, and Main together the **under-4.00 s cold-start budget**, measured from app launch to a visible Home that accepts a tap. The 0.80 s cue is optional and cancels on handoff. Animation adds zero required wait. Profile that full path on the slowest supported Android device. If it misses the budget, reduce startup work or defer nonessential loading.

## B. First arrival at Home

1. **Driver says hello.** The parked driver gives one small wave as the logo settles and the Play pill comes forward.
2. **Brush finishes the sign.** The existing brush sweeps under the painted logo and reveals the last bit of its underline. The controls fade into place below it.
3. **Sunny pullback.** Start close to the parked car and pull back to the normal Home view while the logo and controls appear.

**Pick: Driver says hello.** The car becomes a character before the first race, and the player has a steady view of the screen. It also gives the brush room to become the signature of navigation.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| 0.00 | Logo | 24 px above resting position, scale 0.97 → resting position, 1.00 | 0.30 | `OutCubic` | Home music fades in over 0.45 s |
| 0.10 | Play pill artwork | 8 px below resting position, scale 0.96 → resting position, 1.00 | 0.22 | `OutQuad` | None |
| 0.15 | Secondary control artwork | Alpha 0.75 → 1.00 in place | 0.22 | `OutQuad` | None |
| 0.20 | Driver | Rest pose → wave peak | 0.20 | `InOutSine` | None |
| 0.40 | Driver | Wave peak → rest pose | 0.30 | `InOutSine` | None |
| Any time | Tap during the intro | Current pose → finished Home state | 0.00 | Instant | Usual click if a button was tapped |

Play the welcome once per cold launch. Place hit areas in their final positions from the first Home frame. A background tap finishes the intro. A button tap finishes it and performs that button’s action on the same tap. Use the existing driver poses or sprite parts for the wave.

## C. Home hub

1. **Quiet car, lively controls.** The parked driver blinks occasionally. Pills compress under the finger, the coin counter responds to real balance changes, and Garage and Worlds open with the painted-road transition below.
2. **Driver reacts to you.** The driver glances toward a pressed pill and cheers when coins arrive. Garage and Worlds use short directional slides with soft fades.
3. **Painted dashboard.** A single painted sparkle moves across the logo every few seconds. Pills respond with a color change. A coin change gets a small `+N` or `−N`, and Garage and Worlds open like pages turning.

**Pick: Quiet car, lively controls.** Each action has a clear response close to where the child looked or tapped. At rest, the screen stays calm enough that Play still stands out.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| 3.60 after Home settles, then 4–7 s apart | Driver | Open eyes → closed pose → open eyes at +0.09 s | 0.09 | Instant sprite swaps | None |
| 0.00 on pointer down | Pressed pill artwork | Scale 1.00 → 0.94 around its center | 0.07 | `OutQuad` | Existing click once through `PressFeedback` |
| 0.00 on release or pointer exit | Pressed pill artwork | Current scale → 1.00 | 0.12 | `OutCubic` | None |
| 0.00 on coin gain | Coin number | Displayed balance → confirmed balance | 0.24 | `OutQuad` | One soft coin sound if the gain cue hasn’t already played |
| 0.00 on coin gain | Coin icon | Scale 1.00 → 1.12 | 0.09 | `OutQuad` | None |
| 0.09 on coin gain | Coin icon | Scale 1.12 → 1.00 | 0.15 | `OutCubic` | None |
| 0.00 on spend | Coin number | Displayed balance → confirmed lower balance | 0.00 | Instant | None beyond the purchase feedback |
| 0.00 on Garage or Worlds tap | Painted road and destination screen | Tap position → road draws → destination settles | 0.32 total | See signature timeline | Existing click |

If several gains arrive together, retarget the count from the number already on screen and play one cue for the group. Open either destination with its controls in stable positions. Back uses the same road drawing in reverse and returns to Home without replaying the welcome.

## D. Start of a race

1. **Hands to the road.** The scene is ready and the car is held at its starting pose. Reveal the HUD and drawing area, then enable drawing and release the car together.
2. **Ready lamp.** A single yellow lamp turns green to mark the moment control starts. The first race gets a longer beat, and Retry uses a quick green flash.
3. **Driver’s-eye handoff.** The camera moves from the menu framing to the driving framing. The driver leans forward. A short dust puff marks the launch.

**Pick: Hands to the road.** It fixes the biggest timing problem in the current flow. The player gets a usable drawing area before the car has travelled anywhere. Keep the camera settled at the moment control starts so the road lands under the finger.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| First 0.00 / Retry 0.00 | Outgoing controls | Active → input disabled, alpha 1.00 → 0.00 | 0.18 first / 0.10 retry | `OutQuad` | Existing click |
| First 0.12 / Retry 0.05 | HUD artwork | Alpha 0.00 and 10 px high → alpha 1.00 at rest | 0.20 first / 0.13 retry | `OutCubic` | Begin existing race music crossfade |
| First 0.24 / Retry 0.12 | Car artwork | Rest → subtle lean, 2° on the visual body only | 0.10 first / 0.06 retry | `OutQuad` | None |
| First 0.45 / Retry 0.22 | Road input and car simulation | Held → drawing active and drive released on the same frame | 0.00 | Instant | Quiet engine lift if available |
| First 0.45 / Retry 0.22 | Car artwork and dust | Visual lean → rest, one small dust puff at rear wheel | 0.16 | `OutCubic` for lean | None |

Target control at **0.45 s** from Home and **0.22 s** from Retry. The hard limits are **1.60 s** for a first start and **0.70 s** for Retry, including reset and UI setup. Prepare the playable state during the handoff and cut the visual beats short if setup uses their time. Measure control by the first frame a fresh touch can draw a real road. Require a fresh touch after Play or Retry so the button gesture can’t leave a stray line.

## E. Crash and result

1. **Quick settle, bright record.** The result appears immediately. A normal end gets a small settling motion. A new record gets a yellow badge, a few stars, and a short rising sound.
2. **Driver reaction.** After the freeze, the driver gives a quick “oops” look on a normal end or a cheer on a record. The result is already visible while the driver reacts.
3. **Distance marker.** A small flag travels along a strip on the result card. It stops at the run distance on a normal end and passes a previous-best marker on a record.

**Pick: Quick settle, bright record.** The child can read the outcome and try again immediately. The record earns a distinct beat without making the crash itself bigger or louder.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| 0.00, both | Car, result card, Retry | Car freezes. Card, crash reason, final coin award, and Retry appear. Retry is live at its final position | 0.00 | Instant | Soft crash cue once |
| 0.00, both | Result heading and stat artwork | 12 px below resting position → rest | 0.18 | `OutCubic` | None |
| 0.04, both | Distance number | Last visible HUD metres → final metres. Show the final value immediately if equal or the HUD value is unavailable | 0.22 max | `OutQuad` | None |
| 0.08, record only | Yellow new-best badge | Scale 0.90 → 1.07, alpha 0.00 → 1.00 | 0.14 | `OutCubic` | Short rising record cue |
| 0.12, record only | Existing stars | Badge edge → up to 6 stars out by 36 px and faded | 0.28 | `OutQuad` | None |
| 0.22, record only | New-best badge | Scale 1.07 → 1.00 | 0.12 | `OutCubic` | None |

Keep normal ends quiet after the crash cue. Put the record badge next to the distance, clear of the buttons. Retry must work on the first rendered result frame, including when the run ended with a finger still drawing. End that drawing gesture and accept a fresh tap. An early Retry ends the count and celebration immediately.

## Signature transition — The road you draw

Use it for **Home ↔ Garage** and **Home ↔ Worlds**. The Home brush draws a short road from the selected pill toward the destination. Its curve and surface colors match the road the child draws in play. The road’s tip becomes the edge of the reveal. Give Garage a shallow uphill curve and Worlds a small crest. The action echoes the game’s main gesture every time the child moves around the hub.

| Time | What moves | From → to | Duration | DOTween ease | Sound |
|---|---|---|---:|---|---|
| 0.00 | Brush artwork | Home resting pose → start of the road beside the selected pill | 0.08 | `OutQuad` | Existing click |
| 0.08 | Brush and road reveal | Brush follows the authored curve. Road fill 0% → 100% | 0.16 | `InOutSine` | One soft brush swish if available |
| 0.16 | Destination card artwork | 8 px below rest and alpha 0.00 → rest and alpha 1.00 | 0.16 | `OutCubic` | None |
| 0.24 | Brush and road overlay | Alpha 1.00 → 0.00 | 0.08 | `OutQuad` | None |
| 0.32 | Destination controls | Ready to receive input in final positions | 0.00 | Instant | None |

Build both routes in the editor with an authored brush path and a timed sprite reveal. Keep the transition overlay on a persistent Canvas so it can survive `UIFlow` resetting the screen stack. Start the destination swap under the reveal. If the destination is still preparing, keep the outgoing screen visible until the swap can happen. On Back, run the reveal in reverse. Keep this transition off the race and Retry paths.

## Extra pictures

Only **two new sprites** are needed.

1. A shallow uphill road stroke for Garage.
2. A short crest road stroke for Worlds.

Reuse the road palette, existing brush and logo, driver art, coin icon, stars, dust, and result badge. Use the same road sprite for the Boot dash with an editor-authored crop. Author all animation targets and overlays in editor prefabs.

## What could go wrong

- **The race starts behind the reveal.** In `UIFlow`, Playing already switches to the HUD. Hold the actual car simulation and road input at the race-start boundary, then release them together when the HUD and road are ready.
- **Retry looks ready but eats the first tap.** Check `AnimatedScreen` and the screen stack for entrance-time input gates. Keep Retry hittable and in place from the first result frame. Animate its neighboring artwork. Replace the result’s current zero-to-distance count with the short finish described above.
- **Quick taps leave a half-painted screen or a squashed pill.** Give each transition one owner. Finish or cancel its tween when the screen changes, restore its final visual state, and cancel stale callbacks. Lock in only one navigation or race action per tap.
- **The target moves under the finger.** Tween the artwork inside buttons and keep their hit areas fixed. Check safe areas and verify the opening draw on tall and short phones.
- **The timings look right in the editor but miss on the phone.** On the slowest supported Android device, measure cold launch, first draw after Play, first draw after Retry, and first-frame Retry after a crash. Check frame time against the **16.7 ms** budget for 60 fps, especially during the screen swap and record burst.

## What to cut first on a slow phone

1. Cut cosmetic particles and any camera shake or zoom used during these moments. Keep the yellow record badge and the short record cue.
2. Drop the background blink and the Boot dash animation. Keep the static logo and sky.
3. Simplify the signature transition to a single road sprite reveal and an instant destination swap. Remove overlapping fades.
4. Update coin and distance numbers once with their final values to reduce TextMeshPro rebuilds.

Protect press feedback, the immediate result and Retry button, and the timing of the first usable draw. Those are the beats the player feels on every run.