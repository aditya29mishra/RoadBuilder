# Animation brief for GPT
Unity 6 2D mobile racer for children (Hill Climb Racing feel). The player draws the road with a finger and a small car drives on it.
Look: painted sunny arcade, clear blue sky, no outlines. UI look "Clear Sky": white rounded pills, blue and yellow, painted logo and paint brush on the home screen over the live world.
Tools: DOTween only, UI Canvas (TextMeshPro), sprites, prefabs in the editor (nothing built at runtime), low-end Android 60 fps, unscaled time for UI.
Today: Unity splash -> Boot scene loads Main at once -> Home slides up (logo drops, buttons pop) -> Play: the menu fades 0.15 s, HUD appears, car is already rolling -> crash: car freezes, result panel slides up, distance counts up -> Retry.
Everything feels abrupt. Existing pieces: painted logo, brush icon, car with an animated driver (blink, wave, cheer possible), dust, stars and coin particles, camera shake, camera zoom, coin sounds, music that changes with the screen.

Design these five moments, each with 3 clearly different ideas, then pick your best one and say why:
A. Splash and loading (Boot scene; cold start must stay under 4 s; it must never wait only to show off)
B. Game intro: first arrival at Home after launch (skippable by tap)
C. Hub (Home): idle life, button feedback, coins changing, and hub -> garage/worlds
D. Start of a race: Home/Retry -> driving. Retry must have control back within 0.7 s; the first start may take up to 1.6 s
E. Game over: crash -> result, with a different feel for a normal end and for a new record; Retry must be tappable at once
Also one signature transition between screens that belongs to this game and to no other.

For each chosen idea give a timeline table: time (s), what moves, from -> to, duration, DOTween ease, sound. Real numbers. Then list the few extra pictures needed (at most 4), what may go wrong, and what to cut first on a slow phone.
