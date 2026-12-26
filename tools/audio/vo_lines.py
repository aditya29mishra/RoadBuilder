"""Spoken lines of the announcer (voice: Charlie, ElevenLabs). Key + number = file name in Audio/VO."""
LINES = {
    "start":    ["Engines on. Let's roll!", "All set. Draw me a road!", "Here we go! Time to race!"],
    "boost":    ["Boost!", "Nitro!", "Hold on tight!"],
    "shield":   ["Shield on!", "You're protected!"],
    "magnet":   ["Coin magnet!", "Here come the coins!"],
    "double":   ["Double coins!", "Cha-ching! Times two!"],
    "slowmo":   ["Slow motion!", "Everything slows down."],
    "ghost":    ["Ghost road! Draw for free!", "Free ink! Go wild!"],
    "lowink":   ["Careful, ink is low!", "Nearly out of ink!"],
    "noink":    ["Out of ink!", "Empty! Find some ink!"],
    "flip":     ["What a flip!", "Nice flip!", "Woohoo! All the way round!"],
    "bigair":   ["Massive air!", "We have lift off!", "Look at that jump!"],
    "combo":    ["Combo!", "Coin storm!", "Keep it going!"],
    "frenzy":   ["Frenzy! Go, go, go!", "Everything is double!"],
    "nearmiss": ["Close call!", "Phew, that was close!"],
    "meteor":   ["Watch the sky!", "Meteors incoming!"],
    "chest":    ["Treasure!", "You found a chest!"],
    "newbest":  ["New record! You're a legend!", "Your best run ever!", "You smashed your record!"],
    "crash":    ["Oops!", "Ouch! That's got to hurt.", "Oh no!"],
    "gameover": ["Great run! Go again?", "So close! One more try?", "Good driving! Ready for another?"],
    "welcome":  ["Welcome back, driver!", "Ready when you are!"],
    "daily":    ["Your daily gift is here!", "Look, a present!"],
    "mission":  ["Mission complete!", "You did it!"],
    "unlock":   ["You got a new ride!", "Something new is unlocked!"],
}
CHUNK = 18


def chunks():
    flat = [(f"{k}_{i}", t) for k, v in LINES.items() for i, t in enumerate(v)]
    return [flat[i:i + CHUNK] for i in range(0, len(flat), CHUNK)]


def text(chunk):
    return " [long pause] ".join(t for _, t in chunk)


if __name__ == "__main__":
    for c in chunks():
        print(len(c), len(text(c))); print(text(c)); print()
