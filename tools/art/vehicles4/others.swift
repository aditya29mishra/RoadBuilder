// Handcar, moon rover and shopping cart.
import AppKit

func drawHandcar() {
    let yellow = RGB(246, 190, 34), red = RGB(206, 50, 42), iron = RGB(70, 76, 92), denim = RGB(58, 96, 152)
    // frame down to both axles
    for x in [CGFloat(0.52), 1.88] { tube([(x - 0.22, 0.46), (x, 0.26), (x + 0.22, 0.46)], iron, 0.075) }
    // pivot post, braces and push rod, then the lever beam on top
    tube([(1.20, 0.56), (1.42, 1.22)], red, 0.11); tube([(1.64, 0.56), (1.42, 1.22)], red, 0.11); tube([(1.28, 0.80), (1.56, 0.80)], red.dark(0.15), 0.075)
    tube([(1.72, 1.34), (1.80, 0.60)], steel, 0.055); flat(circle(1.80, 0.62, 0.15), iron); stroke(circle(1.80, 0.62, 0.09), steel, 0.028)
    tube([(0.84, 1.14), (2.04, 1.37)], iron.light(0.1), 0.095)
    tube([(2.04, 1.37), (2.04, 1.48)], iron, 0.06, shine: false); tube([(1.92, 1.50), (2.20, 1.50)], RGB(150, 98, 54), 0.09)
    flat(circle(1.42, 1.25, 0.085), red); fill(circle(1.42, 1.25, 0.033), chrome)
    // worker pumping the near handle
    leg((0.46, 1.07), (0.62, 0.86), (0.58, 0.66), 0.165, denim.dark(0.28), RGB(80, 52, 36))
    leg((0.40, 1.07), (0.34, 0.84), (0.28, 0.66), 0.175, denim, RGB(100, 66, 42))
    torso((0.42, 1.10), (0.58, 1.50), 0.31, RGB(212, 72, 54))
    flat(P("M 0.30 1.04 L 0.58 1.02 L 0.68 1.32 L 0.46 1.42 Z"), denim, outline: false); line([(0.52, 1.34), (0.58, 1.52)], denim, 0.05)
    head(0.70, 1.72, 0.17, .rail)
    flat(box(0.12, 0.42, 2.12, 0.16, 0.045), yellow); line([(0.16, 0.50), (2.20, 0.50)], yellow.dark(0.4), 0.016)
    for x in [CGFloat(0.30), 0.80, 1.35, 2.06] { fill(circle(x, 0.50, 0.024), iron) }
    tube([(0.82, 1.14), (0.82, 1.03)], iron, 0.055, shine: false); tube([(0.70, 1.14), (0.98, 1.14)], RGB(150, 98, 54), 0.09)
    arm((0.60, 1.44), (0.56, 1.14), (0.84, 1.15), 0.12, RGB(190, 62, 48))
    flat(box(0.04, 0.40, 0.12, 0.20, 0.04), iron); flat(box(2.22, 0.40, 0.12, 0.20, 0.04), iron)
    headlight(circle(2.18, 0.68, 0.075))
}

func drawMoonRover() {
    let white = RGB(226, 232, 242), gold = RGB(232, 180, 52), cyan = RGB(70, 224, 240), suit = RGB(238, 240, 246)
    let rear = (CGFloat(0.55), CGFloat(0.43)), front = (CGFloat(2.57), CGFloat(0.43))
    for (h, d) in [(rear, CGFloat(1)), (front, -1)] { tube([(h.0 + d*0.62, 0.78), h], steel, 0.085); tube([(h.0 + d*0.40, 0.66), h], darkSteel, 0.065); spring(h.0 + d*0.18, 1.06, h.0, h.1, 0.16, gold) }
    // mast and dish
    tube([(2.46, 0.96), (2.52, 1.98)], chrome, 0.065); tube([(2.50, 1.50), (2.30, 1.0)], steel, 0.035, shine: false)
    g.saveGState(); g.translateBy(x: 2.56, y: 2.08); g.rotate(by: -0.55)
    paint(P("M -0.34 0.10 C -0.28 -0.18 0.28 -0.18 0.34 0.10 C 0.16 0.18 -0.16 0.18 -0.34 0.10 Z"), white); fill(ellipse(0, 0.10, 0.31, 0.062), RGB(150, 164, 190))
    line([(0, 0.09), (0, 0.30)], darkSteel, 0.025); fill(circle(0, 0.31, 0.045), cyan); g.restoreGState()
    // seat, backpack and astronaut
    flat(box(0.96, 0.90, 0.17, 0.74, 0.07), RGB(70, 78, 100)); flat(box(1.00, 0.86, 0.66, 0.15, 0.06), RGB(88, 96, 118))
    flat(box(0.90, 1.18, 0.34, 0.60, 0.12), white.dark(0.14))
    leg((1.34, 1.07), (1.82, 1.18), (1.94, 0.88), 0.20, suit.dark(0.06), RGB(120, 130, 152))
    torso((1.32, 1.10), (1.38, 1.54), 0.38, suit)
    line([(1.24, 1.30), (1.54, 1.28)], RGB(230, 110, 40), 0.07); flat(box(1.40, 1.34, 0.16, 0.14, 0.03), RGB(110, 122, 148)); fill(circle(1.45, 1.41, 0.024), cyan)
    head(1.52, 1.86, 0.19, .astronaut)
    tube([(2.12, 0.98), (1.96, 1.30)], darkSteel, 0.05, shine: false); fill(circle(1.95, 1.33, 0.06), RGB(220, 52, 56))
    arm((1.42, 1.48), (1.62, 1.22), (1.93, 1.31), 0.15, suit, glove: RGB(130, 142, 166))
    let deck = P("M 0.20 0.74 L 0.28 1.00 L 1.00 1.04 L 1.12 0.92 L 1.98 0.92 C 2.10 1.12 2.30 1.14 2.62 1.08 L 2.94 0.92 L 2.98 0.76 L 2.74 0.68 L 0.36 0.66 Z")
    paint(deck, white)
    let foil = box(0.26, 1.0, 0.62, 0.42, 0.05); vgrad(foil, [(0, gold.light(0.5)), (0.5, gold), (1, gold.dark(0.35))]); clipped(foil) { for i in 0..<9 { let x = CGFloat(0.2) + CGFloat(i)*0.1; line([(x, 1.0), (x + 0.12, 1.2), (x + 0.02, 1.44)], gold.light(0.55).alpha(0.8), 0.014); line([(x + 0.05, 1.0), (x + 0.09, 1.43)], gold.dark(0.4).alpha(0.7), 0.012) } }; stroke(foil, gold.dark(0.65), ol)
    flat(box(0.24, 1.42, 0.66, 0.07, 0.02), RGB(52, 78, 140))
    clipped(deck) { fill(box(0, 0.76, 4, 0.055), RGB(230, 110, 40)) }
    for x in [CGFloat(0.62), 1.30, 1.58, 1.86] { let l = circle(x, 0.87, 0.036); fill(l, cyan); glow(box(x - 0.1, 0.77, 0.2, 0.2), x, 0.87, 0.09, 0.09, cyan.alpha(0.7)) }
    for (h, d) in [(rear, CGFloat(0)), (front, 0)] { let a = CGMutablePath(); a.addArc(center: CGPoint(x: h.0 + d, y: h.1), radius: 0.535, startAngle: 2.30, endAngle: 0.84, clockwise: true); stroke(a, ink, 0.12); stroke(a, white.dark(0.08), 0.085) }
    headlight(ellipse(2.96, 0.84, 0.07, 0.08)); flat(box(2.64, 1.12, 0.24, 0.15, 0.05), RGB(74, 84, 108)); fill(circle(2.85, 1.19, 0.045), cyan)
}

func drawCart() {
    let wire = RGB(190, 200, 216), red = RGB(220, 44, 48), shirt = RGB(70, 170, 96)
    // lower frame to the casters
    for x in [CGFloat(0.35), 1.20] { tube([(x, 0.40), (x, 0.27)], wire.dark(0.2), 0.055); tube([(x - 0.06, 0.28), (x + 0.01, 0.16)], steel, 0.05, shine: false) }
    tube([(0.35, 0.38), (1.22, 0.38)], wire, 0.045); tube([(0.35, 0.38), (0.20, 1.06)], wire, 0.055); tube([(1.20, 0.38), (1.10, 0.58)], wire, 0.045)
    // far rim, then the rider sitting inside
    tube([(0.26, 1.12), (1.40, 1.15)], wire.dark(0.3), 0.04, shine: false)
    leg((0.62, 0.72), (1.00, 1.00), (1.34, 1.08), 0.145, RGB(66, 98, 160), RGB(240, 240, 246), bootAngle: 0.35)
    arm((0.66, 1.17), (0.52, 1.30), (0.40, 1.54), 0.09, shirt.dark(0.25))
    torso((0.60, 0.72), (0.70, 1.18), 0.29, shirt)
    head(0.76, 1.41, 0.165, .helmet(RGB(250, 188, 30)), laugh: true)
    let basket = P("M 0.20 1.08 L 1.38 1.11 L 1.22 0.56 L 0.34 0.56 Z")
    fill(basket, RGB(210, 220, 236, 0.20))
    clipped(basket) { var x: CGFloat = 0.26; while x < 1.4 { line([(x, 0.54), (x + (x - 0.78)*0.18, 1.12)], wire, 0.019); x += 0.105 }
        for y in [CGFloat(0.70), 0.83, 0.96] { line([(0.18, y), (1.40, y + 0.012)], wire.light(0.25), 0.019) } }
    stroke(basket, wire.dark(0.6), 0.052); stroke(basket, wire, 0.030)
    tube([(0.19, 1.085), (1.39, 1.115)], chrome, 0.056); tube([(0.33, 0.56), (1.23, 0.56)], wire, 0.052)
    tube([(0.20, 1.09), (0.07, 1.19)], wire, 0.048); tube([(0.03, 1.19), (0.16, 1.22)], red, 0.085)
    flat(box(0.52, 0.80, 0.26, 0.16, 0.04), red); text("★", 0.65, 0.885, 0.15, RGB(255, 255, 255))
    arm((0.76, 1.14), (0.94, 0.96), (1.12, 1.12), 0.10, shirt)
}
