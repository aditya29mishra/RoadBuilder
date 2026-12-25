// Trucks, bus, tank and tractor.
import AppKit

private func rivets(_ pts: [(CGFloat, CGFloat)], _ r: CGFloat = 0.018) { for p in pts { fill(circle(p.0, p.1, r), RGB(255, 255, 255, 0.55)) } }
private func arches(_ shell: CGPath, _ list: [(CGFloat, CGFloat, CGFloat, CGFloat)], _ w: CGFloat = 0.11) { clipped(shell) { for a in list { archTrim(a.0, a.1, a.2, a.3 - 0.04, w) } } }
private func lamps(_ x: CGFloat, _ colors: [RGB], _ y: CGFloat, _ w: CGFloat) { for (i, c) in colors.enumerated() { let b = box(x + CGFloat(i)*w, y, w*0.94, w*0.42, w*0.18); paint(b, c); glow(b, x + CGFloat(i)*w + w/2, y + w*0.25, w*0.6, w*0.3, RGB(255, 255, 255, 0.6)) } }

func drawBus() {
    let teal = RGB(24, 150, 156), cream = RGB(244, 232, 200), r: CGFloat = 0.55, R: CGFloat = 0.66
    let shell = P("M 0.12 0.40 C 0.04 0.48 0.04 0.70 0.05 1.0 L 0.08 2.56 C 0.10 2.82 0.24 2.92 0.55 2.93 L 6.62 2.93 C 7.02 2.92 7.18 2.76 7.24 2.46 L 7.38 1.30 C 7.42 0.98 7.42 0.66 7.38 0.48 C 7.36 0.38 7.28 0.35 7.18 0.35 L 6.56 0.35 A 5.85 0.55 0.66 0.35 L 2.31 0.35 A 1.60 0.55 0.66 0.35 L 0.24 0.35 Z")
    for x in [CGFloat(1.60), 5.85] { well(x, r, R, 0.35) }
    flat(box(1.0, 2.90, 2.0, 0.17, 0.07), chrome); flat(box(4.0, 2.90, 1.2, 0.12, 0.05), chrome.dark(0.1))
    paint(shell, teal)
    clipped(shell) { vgrad(box(0, 1.46, 8, 1.6), [(0, cream.light(0.3)), (1, cream.dark(0.08))]); fill(box(0, 1.40, 8, 0.09), RGB(236, 118, 52)); fill(box(0, 0.35, 8, 0.17), RGB(40, 46, 60)) }
    arches(shell, [(1.60, r, R, 0.35), (5.85, r, R, 0.35)])
    let shirts = [RGB(226, 80, 70), RGB(90, 120, 210), RGB(240, 180, 50), RGB(150, 100, 190)]
    for (i, x) in [CGFloat(0.28), 1.20, 2.12, 3.93, 4.85].enumerated() {
        glass(box(x, 1.66, 0.80, 0.94, 0.13)) { if i != 2 { passenger(x + (i % 2 == 0 ? 0.42 : 0.36), 2.14 - CGFloat(i % 3)*0.04, 0.17, shirts[i % 4], i == 3 ? .cap(RGB(60, 70, 100)) : .none, hair: i == 1 ? RGB(200, 150, 70) : RGB(66, 42, 28)) } }
    }
    for x in [CGFloat(3.04), 5.78] where x < 5 {
        flat(box(x, 0.45, 0.80, 2.22, 0.08), RGB(48, 56, 74))
        for d in [CGFloat(0.06), 0.43] { glass(box(x + d, 0.92, 0.31, 1.66, 0.06), frame: 0.025); line([(x + d, 0.66), (x + d + 0.31, 0.66)], steel, 0.03) }
    }
    glass(P("M 5.86 1.66 L 6.40 1.66 L 6.40 2.60 L 5.92 2.60 C 5.88 2.60 5.86 2.56 5.86 2.52 Z"))
    glass(P("M 6.52 1.50 L 7.22 1.50 L 7.12 2.38 C 7.09 2.54 7.00 2.62 6.80 2.62 L 6.52 2.62 Z")) { driver(6.62, 2.13, 0.17, .cap(RGB(30, 60, 100)), RGB(60, 90, 160), wheel: false); stroke(ellipse(7.02, 1.72, 0.07, 0.2), RGB(18, 20, 28), 0.055); arm((6.60, 1.84), (6.78, 1.62), (6.99, 1.78), 0.11, RGB(54, 80, 144)) }
    let sign = box(6.15, 2.68, 0.85, 0.18, 0.06); fill(sign, RGB(20, 24, 32)); for i in 0..<7 { fill(circle(6.27 + CGFloat(i)*0.1, 2.77, 0.028), RGB(255, 180, 40)) }
    for x in [CGFloat(0.35), 2.55, 4.3, 5.05] { line([(x, 1.22), (x + 0.5, 1.22)], teal.light(0.35), 0.03) }
    for y in [CGFloat(0.66), 0.74, 0.82, 0.90] { line([(0.14, y), (0.62, y)], teal.dark(0.55), 0.03) }
    headlight(ellipse(7.28, 0.76, 0.08, 0.13)); taillight(box(0.06, 0.98, 0.13, 0.34, 0.05)); lamps(7.24, [RGB(255, 170, 40)], 1.02, 0.13)
    flat(box(7.20, 0.35, 0.24, 0.20, 0.07), chrome.dark(0.2)); flat(box(0.0, 0.35, 0.24, 0.20, 0.07), chrome.dark(0.2))
    line([(7.20, 2.30), (7.52, 2.26), (7.52, 1.98)], RGB(30, 34, 44), 0.045); flat(box(7.45, 1.72, 0.15, 0.32, 0.06), RGB(40, 46, 60))
    stroke(shell, teal.dark(0.75), ol)
}

func drawCamper() {
    let cream = RGB(246, 234, 204), orange = RGB(232, 112, 40), r: CGFloat = 0.40, R: CGFloat = 0.49
    let shell = P("M 0.12 0.36 C 0.04 0.44 0.03 0.70 0.05 1.00 L 0.09 1.80 C 0.14 2.14 0.40 2.26 0.85 2.27 L 4.10 2.27 C 4.60 2.25 4.86 2.05 4.96 1.70 C 5.05 1.42 5.14 1.15 5.17 0.90 C 5.20 0.62 5.20 0.44 5.10 0.33 L 4.72 0.28 A 4.15 0.40 0.49 0.28 L 1.74 0.28 A 1.20 0.40 0.49 0.28 L 0.24 0.29 Z")
    for x in [CGFloat(1.20), 4.15] { well(x, r, R, 0.28) }
    // roof rack, surfboard and bags
    for x in [CGFloat(0.9), 1.8, 2.8, 3.7] { line([(x, 2.25), (x, 2.40)], darkSteel, 0.05) }
    line([(0.8, 2.40), (3.8, 2.40)], steel, 0.055)
    paint(box(0.95, 2.41, 0.55, 0.30, 0.09), RGB(120, 84, 56)); paint(box(1.55, 2.41, 0.48, 0.23, 0.08), RGB(66, 128, 120)); line([(1.22, 2.41), (1.22, 2.71)], RGB(230, 200, 150), 0.035)
    paint(P("M 2.15 2.46 C 2.5 2.62 3.5 2.63 3.98 2.52 C 3.6 2.43 2.7 2.40 2.15 2.46 Z"), RGB(240, 244, 250)); line([(2.4, 2.50), (3.75, 2.52)], RGB(230, 70, 60), 0.03)
    paint(shell, cream)
    clipped(shell) {
        let low = P("M -0.2 1.22 L 3.9 1.22 C 4.35 1.20 4.70 0.85 5.05 0.72 C 5.12 0.80 5.20 1.2 5.3 1.3 L 5.4 -0.2 L -0.2 -0.2 Z")
        vgrad(low, [(0, orange.light(0.3)), (0.35, orange), (1, orange.dark(0.35))]); stroke(low, RGB(255, 250, 235), 0.06)
        fill(box(0, 0, 6, 0.38), RGB(52, 46, 52))
    }
    arches(shell, [(1.20, r, R, 0.28), (4.15, r, R, 0.28)], 0.08)
    for (x, w) in [(CGFloat(0.35), CGFloat(0.82)), (1.30, 0.82)] {
        glass(box(x, 1.38, w, 0.64, 0.16)) { for s in [CGFloat(0), w - 0.17] { flat(P("M \(x + s) 2.05 L \(x + s + 0.17) 2.05 Q \(x + s + 0.08) 1.7 \(x + s + (s == 0 ? 0.05 : 0.12)) 1.38 L \(x + s) 1.38 Z"), RGB(214, 70, 60), outline: false) } }
    }
    flat(box(2.30, 0.42, 0.80, 1.66, 0.12), cream.dark(0.04)); clipped(box(2.30, 0.42, 0.80, 0.80, 0)) { vgrad(box(2.30, 0.42, 0.80, 0.80), [(0, orange), (1, orange.dark(0.35))]) }
    stroke(box(2.30, 0.42, 0.80, 1.66, 0.12), RGB(120, 76, 40), ol); glass(box(2.42, 1.38, 0.56, 0.58, 0.12), frame: 0.04); handle(2.38, 1.10, 0.18, chrome)
    glass(P("M 3.30 1.38 L 4.02 1.38 L 4.02 2.05 L 3.46 2.05 C 3.36 2.05 3.30 1.98 3.30 1.9 Z"))
    glass(P("M 4.14 1.38 L 4.90 1.36 C 4.82 1.72 4.66 1.98 4.36 2.05 L 4.14 2.05 Z")) { driver(4.30, 1.76, 0.135, .beanie(RGB(70, 130, 120)), RGB(110, 90, 150), wheel: false); stroke(ellipse(4.68, 1.44, 0.055, 0.15), RGB(18, 20, 28), 0.045); arm((4.28, 1.52), (4.44, 1.34), (4.66, 1.48), 0.09, RGB(100, 82, 138)) }
    headlight(circle(5.04, 0.86, 0.115)); stroke(circle(5.04, 0.86, 0.13), chrome, 0.035)
    taillight(box(0.055, 0.84, 0.11, 0.27, 0.05))
    flat(box(4.98, 0.32, 0.26, 0.15, 0.06), chrome); flat(box(0.0, 0.32, 0.24, 0.15, 0.06), chrome)
    stroke(shell, RGB(110, 66, 36), ol); mirror(4.98, 1.46, 0.20, chrome)
}

func drawFireTruck() {
    let red = RGB(214, 36, 38), r: CGFloat = 0.55, R: CGFloat = 0.66
    let rear = P("M 0.10 0.48 L 0.10 1.90 C 0.10 1.98 0.16 2.02 0.24 2.02 L 4.35 2.02 L 4.35 0.48 L 2.16 0.48 A 1.50 0.55 0.66 0.48 L 0.10 0.48 Z")
    let cab = P("M 4.40 0.48 L 4.40 2.46 C 4.42 2.56 4.50 2.60 4.62 2.60 L 6.02 2.60 C 6.30 2.58 6.44 2.42 6.50 2.16 L 6.66 1.45 C 6.74 1.24 6.76 0.90 6.74 0.56 C 6.72 0.50 6.68 0.48 6.60 0.48 L 6.01 0.48 A 5.35 0.55 0.66 0.48 L 4.40 0.48 Z")
    flat(box(0.3, 0.52, 6.2, 0.20, 0.05), RGB(46, 52, 66))
    for x in [CGFloat(1.50), 5.35] { well(x, r, R, 0.48) }
    // ladder on its mounts
    for x in [CGFloat(0.55), 2.3] { flat(box(x, 1.98, 0.22, 0.36, 0.04), darkSteel) }
    flat(P("M 3.75 2.0 L 3.85 2.40 L 4.25 2.40 L 4.35 2.0 Z"), darkSteel)
    for y in [CGFloat(2.36), 2.68] { tube([(0.12, y), (5.35, y + 0.14)], chrome, 0.075) }
    for i in 0..<15 { let x = CGFloat(0.28) + CGFloat(i)*0.35; tube([(x, 2.36 + (x - 0.12)*0.0268), (x, 2.68 + (x - 0.12)*0.0268)], chrome.dark(0.1), 0.045, shine: false) }
    paint(rear, red); paint(cab, red)
    for (x, w) in [(CGFloat(0.22), CGFloat(0.58)), (2.28, 0.62), (2.98, 0.62), (3.68, 0.55)] {
        let y: CGFloat = x < 1 ? 1.30 : 0.82, h: CGFloat = x < 1 ? 0.58 : 1.06
        flat(box(x, y, w, h, 0.05), steel.light(0.25)); var yy = y + 0.09; while yy < y + h - 0.05 { line([(x + 0.04, yy), (x + w - 0.04, yy)], darkSteel.light(0.2), 0.018); yy += 0.095 }
        line([(x + w*0.35, y + 0.055), (x + w*0.65, y + 0.055)], ink, 0.035)
    }
    // hose reel above the rear wheel
    flat(box(0.95, 1.30, 1.18, 0.60, 0.09), RGB(70, 28, 32)); for i in 0..<5 { stroke(circle(1.54, 1.60, 0.05 + CGFloat(i)*0.055), i % 2 == 0 ? RGB(232, 190, 110) : RGB(196, 152, 82), 0.04) }
    clipped(rear) { fill(box(0, 0.96, 8, 0.10), RGB(250, 248, 240)) }; clipped(cab) { fill(box(0, 0.96, 8, 0.10), RGB(250, 248, 240)); fill(box(0, 0.84, 8, 0.06), RGB(252, 196, 40)) }
    arches(rear, [(1.50, r, R, 0.48)]); arches(cab, [(5.35, r, R, 0.48)])
    glass(P("M 4.56 1.54 L 5.30 1.54 L 5.30 2.40 L 4.62 2.40 C 4.58 2.40 4.56 2.36 4.56 2.32 Z")) { passenger(4.9, 2.02, 0.16, RGB(70, 70, 82), .fire) }
    glass(P("M 5.44 1.54 L 6.48 1.52 L 6.32 2.14 C 6.27 2.32 6.16 2.40 5.98 2.40 L 5.44 2.40 Z")) { driver(5.76, 2.03, 0.165, .fire, RGB(196, 160, 70)) }
    door("M 5.36 2.44 L 5.36 1.34 L 6.30 1.32 L 6.36 0.62", red); handle(5.50, 1.34, 0.24, chrome)
    text("FIRE", 5.02, 1.28, 0.27, RGB(255, 222, 90))
    flat(box(4.62, 2.58, 1.36, 0.08, 0.03), darkSteel); lamps(4.68, [RGB(240, 40, 40), RGB(250, 250, 255), RGB(240, 40, 40), RGB(60, 120, 250)], 2.65, 0.31)
    headlight(ellipse(6.64, 0.80, 0.075, 0.12)); lamps(6.55, [RGB(255, 170, 40)], 1.08, 0.16); taillight(box(0.08, 0.58, 0.12, 0.26, 0.04))
    flat(box(6.48, 0.38, 0.34, 0.24, 0.06), chrome); flat(box(0.0, 0.40, 0.30, 0.17, 0.05), chrome)
    line([(6.42, 2.20), (6.78, 2.14), (6.78, 1.86)], ink, 0.05); flat(box(6.70, 1.55, 0.16, 0.36, 0.06), RGB(40, 46, 60))
    rivets([(0.2, 1.12), (2.2, 1.12), (3.0, 1.12), (3.65, 1.12), (4.3, 1.12)])
    stroke(rear, red.dark(0.75), ol); stroke(cab, red.dark(0.75), ol)
}

func drawMonster() {
    let c = RGB(244, 118, 22), r: CGFloat = 0.82
    // chassis, axles, links and springs that join the wheels to the body
    flat(box(0.75, 1.30, 3.6, 0.22, 0.06), RGB(60, 66, 82))
    for x in [CGFloat(1.05), 3.95] {
        let toward: CGFloat = x < 2.5 ? 1 : -1
        tube([(x + toward*1.15, 1.34), (x, r)], steel, 0.10); tube([(x + toward*0.85, 1.20), (x, r - 0.08)], darkSteel, 0.08)
        spring(x - 0.26, 1.62, x - 0.05, r, 0.23, RGB(60, 200, 90)); spring(x + 0.26, 1.62, x + 0.05, r, 0.23, RGB(60, 200, 90))
        flat(circle(x, r, 0.22), darkSteel)
    }
    tube([(1.9, 1.32), (3.1, 1.32)], RGB(170, 176, 190), 0.12)
    for x in [CGFloat(1.72), 1.92] { tube([(x, 2.2), (x, 3.10)], chrome, 0.12); fill(ellipse(x, 3.10, 0.06, 0.03), ink) }
    tube([(1.05, 2.42), (1.38, 2.96), (2.0, 2.98)], darkSteel.light(0.2), 0.09)
    for i in 0..<3 { headlight(circle(1.52 + CGFloat(i)*0.2 + 0.72, 3.19, 0.085)) }
    let shell = P("M 0.16 1.62 L 0.14 2.34 C 0.14 2.42 0.2 2.46 0.3 2.46 L 2.02 2.46 L 2.10 2.98 C 2.14 3.08 2.24 3.12 2.36 3.12 L 3.20 3.10 C 3.40 3.08 3.52 2.96 3.64 2.76 L 3.90 2.36 C 4.40 2.30 4.80 2.18 4.92 2.02 C 5.02 1.88 5.02 1.70 4.96 1.58 L 4.80 1.52 L 4.68 1.48 C 4.62 1.78 4.35 1.90 3.95 1.90 C 3.50 1.90 3.22 1.74 3.18 1.46 L 1.82 1.46 C 1.78 1.74 1.50 1.90 1.05 1.90 C 0.62 1.90 0.38 1.76 0.30 1.50 Z")
    paint(shell, c)
    clipped(shell) {
        let flame = P("M 5.1 1.62 C 4.4 1.55 4.0 1.98 3.35 2.02 C 3.75 2.04 3.75 2.12 3.45 2.18 C 2.95 2.22 2.6 1.90 1.7 2.04 C 2.35 2.10 2.4 2.20 2.05 2.28 C 1.65 2.32 1.2 2.20 0.55 2.24 C 1.5 2.44 2.4 2.46 3.1 2.34 C 2.9 2.42 3.2 2.46 3.6 2.40 C 4.3 2.30 4.5 2.12 5.1 2.14 Z")
        vgrad(flame, [(0, RGB(255, 236, 90)), (1, RGB(214, 40, 30))]); stroke(flame, RGB(120, 28, 20), ol*0.8)
    }
    for x in [CGFloat(1.05), 3.95] { let a = CGMutablePath(); a.addArc(center: CGPoint(x: x, y: r), radius: 1.02, startAngle: 2.38, endAngle: 0.76, clockwise: true); stroke(a, ink, 0.15); stroke(a, RGB(52, 58, 74), 0.11) }
    glass(P("M 2.24 2.44 L 2.30 2.94 C 2.31 2.98 2.34 3.00 2.40 3.00 L 3.18 2.98 C 3.34 2.96 3.44 2.86 3.52 2.72 L 3.70 2.44 Z")) { driver(2.75, 2.76, 0.165, .helmet(RGB(40, 100, 220)), RGB(48, 54, 70)) }
    door("M 2.12 2.44 L 2.14 1.58 L 3.30 1.58 C 3.5 1.9 3.7 2.1 3.82 2.36", c); handle(2.24, 2.26, 0.24, c)
    headlight(P("M 4.66 2.20 C 4.80 2.16 4.90 2.08 4.94 1.98 L 4.70 1.99 Z")); taillight(box(0.14, 2.06, 0.13, 0.27, 0.04))
    flat(box(4.78, 1.40, 0.30, 0.22, 0.07), chrome); flat(box(0.06, 1.48, 0.28, 0.18, 0.06), chrome)
    stroke(shell, c.dark(0.75), ol)
}

func drawPickup() {
    let c = RGB(36, 92, 214), r: CGFloat = 0.43, R: CGFloat = 0.53
    let shell = P("M 0.10 0.46 L 0.08 1.30 C 0.08 1.36 0.13 1.40 0.20 1.40 L 1.98 1.40 L 2.08 1.95 C 2.12 2.04 2.20 2.08 2.32 2.08 L 3.38 2.07 C 3.58 2.05 3.70 1.96 3.84 1.78 L 4.14 1.40 C 4.60 1.36 5.04 1.28 5.16 1.14 C 5.26 1.00 5.28 0.66 5.22 0.50 L 5.12 0.40 L 4.80 0.36 A 4.20 0.43 0.53 0.36 L 1.69 0.36 A 1.15 0.43 0.53 0.36 L 0.20 0.40 Z")
    for x in [CGFloat(1.15), 4.20] { well(x, r, R, 0.36) }
    // cargo in the bed and the sport bar
    paint(box(0.45, 1.34, 0.55, 0.36, 0.05), RGB(176, 122, 70)); line([(0.45, 1.52), (1.0, 1.52)], RGB(110, 72, 40), 0.03); paint(box(1.07, 1.34, 0.34, 0.25, 0.08), RGB(200, 60, 50))
    tube([(1.42, 1.38), (1.66, 1.90), (2.02, 1.90)], RGB(44, 50, 66), 0.09)
    paint(shell, c)
    clipped(shell) { fill(box(0, 0, 6, 0.58), RGB(40, 46, 60)); fill(box(0, 0.86, 6, 0.05), chrome.alpha(0.85)) }
    arches(shell, [(1.15, r, R, 0.36), (4.20, r, R, 0.36)], 0.12)
    flat(box(0.08, 1.34, 1.90, 0.09, 0.03), RGB(40, 46, 60))
    glass(P("M 2.20 1.40 L 2.27 1.90 C 2.28 1.95 2.32 1.97 2.38 1.97 L 2.88 1.97 L 2.88 1.40 Z")) { passenger(2.55, 1.68, 0.13, RGB(90, 160, 110), .none, hair: RGB(190, 130, 60)) }
    glass(P("M 3.00 1.40 L 3.00 1.97 L 3.36 1.96 C 3.52 1.95 3.62 1.88 3.74 1.72 L 3.98 1.40 Z")) { driver(3.28, 1.72, 0.125, .cap(RGB(226, 70, 52)), RGB(70, 76, 94)) }
    door("M 2.94 1.40 L 2.94 0.62 L 3.66 0.62 C 3.8 0.9 3.95 1.12 4.04 1.38", c); door("M 2.12 1.40 L 2.14 0.62 L 2.94 0.62", c); door("M 0.22 1.30 L 0.22 0.96 L 1.9 0.96 L 1.9 1.34", c)
    handle(3.06, 1.19, 0.21, chrome); handle(2.22, 1.19, 0.21, chrome)
    crease("M 0.14 1.12 C 1.8 1.09 3.6 1.12 5.12 1.04", c)
    headlight(P("M 4.84 1.27 C 5.00 1.25 5.12 1.18 5.17 1.08 L 4.92 1.07 C 4.86 1.12 4.84 1.2 4.84 1.27 Z")); taillight(box(0.08, 0.95, 0.11, 0.35, 0.04))
    fill(box(5.02, 0.66, 0.22, 0.30, 0.05), RGB(20, 24, 34)); for i in 0..<4 { line([(5.04, 0.71 + CGFloat(i)*0.065), (5.22, 0.71 + CGFloat(i)*0.065)], chrome, 0.022) }
    flat(box(4.98, 0.38, 0.32, 0.20, 0.07), chrome); flat(box(0.0, 0.40, 0.30, 0.18, 0.06), chrome)
    stroke(shell, c.dark(0.78), ol); mirror(3.86, 1.50, 0.23, c)
}

func drawSemi() {
    let blue = RGB(30, 96, 200), white = RGB(232, 236, 244), r: CGFloat = 0.52, R: CGFloat = 0.62
    flat(box(0.15, 0.72, 7.2, 0.32, 0.06), RGB(50, 56, 72))
    for x in [CGFloat(1.0), 2.24] { well(x, r, R, 0.62) }
    // landing leg and fuel tank under the trailer
    tube([(4.35, 1.0), (4.35, 0.24)], darkSteel.light(0.2), 0.12); flat(box(4.14, 0.14, 0.44, 0.13, 0.04), darkSteel)
    flat(box(4.75, 0.50, 1.05, 0.48, 0.22), chrome); for x in [CGFloat(5.0), 5.5] { line([(x, 0.52), (x, 0.96)], darkSteel, 0.05) }
    let trailer = P("M 0.08 1.04 L 0.08 3.22 C 0.08 3.30 0.14 3.34 0.22 3.34 L 5.45 3.34 C 5.53 3.34 5.58 3.30 5.58 3.22 L 5.58 1.04 L 2.90 1.04 L 2.86 0.96 C 2.82 1.10 2.60 1.18 2.24 1.18 C 1.94 1.18 1.72 1.10 1.62 0.98 C 1.52 1.10 1.30 1.18 1.0 1.18 C 0.70 1.18 0.46 1.10 0.36 0.96 L 0.34 1.04 Z")
    paint(trailer, white, gloss: 0.7)
    clipped(trailer) {
        fill(P("M 0 1.62 C 1.8 1.62 3.0 2.24 5.7 2.24 L 5.7 1.86 C 3.2 1.86 2.0 1.36 0 1.36 Z"), blue); fill(P("M 0 1.80 C 1.8 1.80 3.0 2.40 5.7 2.40 L 5.7 2.31 C 3.1 2.31 1.9 1.72 0 1.72 Z"), RGB(250, 160, 40))
        var x: CGFloat = 0.55; while x < 5.5 { line([(x, 1.1), (x, 3.28)], RGB(120, 132, 156, 0.35), 0.022); x += 0.48 }
    }
    flat(box(0.08, 3.24, 5.5, 0.10, 0.04), steel.light(0.2)); flat(box(0.08, 1.02, 5.5, 0.10, 0.03), steel)
    for i in 0..<6 { fill(box(0.3 + CGFloat(i)*0.95, 1.05, 0.17, 0.05, 0.02), RGB(255, 168, 40)) }
    taillight(box(0.06, 1.14, 0.11, 0.34, 0.04))
    // tractor cab
    tube([(5.82, 1.0), (5.82, 3.30)], chrome, 0.14); fill(ellipse(5.82, 3.31, 0.07, 0.035), ink)
    well(6.95, r, R, 0.62)
    let cab = P("M 5.92 0.72 L 5.92 2.86 C 5.94 3.00 6.04 3.06 6.18 3.08 L 6.86 3.08 C 7.14 3.04 7.28 2.88 7.38 2.62 L 7.60 1.96 C 7.86 1.92 8.04 1.82 8.10 1.66 L 8.16 0.90 C 8.18 0.74 8.14 0.66 8.04 0.64 L 7.62 0.62 A 6.95 0.52 0.63 0.62 L 6.05 0.62 C 5.96 0.63 5.92 0.66 5.92 0.72 Z")
    paint(cab, blue)
    arches(cab, [(6.95, r, R, 0.62)], 0.12)
    paint(P("M 5.95 3.05 C 6.02 3.32 6.5 3.36 6.92 3.08 Z"), blue)
    glass(P("M 6.52 2.06 L 7.46 2.04 L 7.24 2.64 C 7.16 2.82 7.04 2.90 6.86 2.90 L 6.52 2.90 Z")) { driver(6.79, 2.52, 0.165, .cap(RGB(238, 190, 40)), RGB(170, 60, 56)) }
    glass(box(6.06, 2.30, 0.32, 0.56, 0.09))
    door("M 6.46 2.96 L 6.46 1.34 L 7.52 1.34 L 7.52 1.96", blue); handle(6.56, 1.82, 0.22, chrome)
    clipped(cab) { fill(box(5.9, 1.52, 2.4, 0.09), white); fill(box(5.9, 1.38, 2.4, 0.05), RGB(250, 160, 40)) }
    fill(box(7.88, 0.98, 0.27, 0.62, 0.05), RGB(20, 24, 34)); for i in 0..<6 { line([(7.91, 1.05 + CGFloat(i)*0.095), (8.13, 1.05 + CGFloat(i)*0.095)], chrome, 0.028) }
    headlight(ellipse(7.72, 1.20, 0.09, 0.13)); lamps(6.35, [RGB(255, 170, 40), RGB(255, 170, 40)], 3.07, 0.19)
    flat(box(7.92, 0.56, 0.30, 0.32, 0.07), chrome); flat(box(6.10, 0.66, 0.22, 0.08, 0.02), chrome)
    stroke(trailer, RGB(60, 74, 104), ol); stroke(cab, blue.dark(0.75), ol); mirror(7.62, 2.30, 0.26, chrome)
}

func drawTank() {
    let olive = RGB(110, 130, 58)
    let track = box(0.18, 0.0, 6.0, 1.02, 0.50)
    vgrad(track, [(0, RGB(54, 58, 66)), (1, RGB(26, 28, 34))]); stroke(track, ink, ol*1.4)
    var x: CGFloat = 0.62; while x < 5.8 { for y in [CGFloat(0.0), 0.93] { flat(box(x, y, 0.15, 0.095, 0.02), RGB(70, 74, 84)) }; x += 0.23 }
    for i in 0..<12 { let a = CGFloat.pi/2 + CGFloat(i)*CGFloat.pi/11; for (cx, s) in [(CGFloat(0.69), CGFloat(1)), (5.67, -1)] { fill(circle(cx + cos(a)*0.455*s, 0.51 + sin(a)*0.455, 0.047), RGB(80, 84, 96)) } }
    for cx in [CGFloat(0.70), 1.54, 2.36, 3.18, 4.00, 4.82, 5.66] {
        let big = cx < 1 || cx > 5.4, wr: CGFloat = big ? 0.35 : 0.37, cy: CGFloat = big ? 0.52 : 0.47
        g.saveGState(); g.translateBy(x: cx, y: cy); radial(circle(0, 0, wr), wr, [(0, olive.light(0.25)), (0.62, olive), (0.66, RGB(34, 38, 40)), (0.84, RGB(58, 62, 72)), (1, RGB(24, 26, 32))]); stroke(circle(0, 0, wr), ink, ol); bolts(6, wr*0.38, wr*0.07, olive.dark(0.55)); fill(circle(0, 0, wr*0.17), olive.light(0.4)); g.restoreGState()
    }
    let hull = P("M 0.22 0.96 L 0.10 1.18 C 0.08 1.30 0.16 1.40 0.34 1.44 L 1.0 1.52 L 5.15 1.52 L 6.12 1.16 C 6.22 1.08 6.20 0.98 6.08 0.95 Z")
    paint(hull, olive, gloss: 0.7); flat(box(0.28, 0.90, 5.82, 0.13, 0.05), olive.dark(0.28))
    line([(4.55, 1.92), (6.30, 1.95)], ink, 0.22); line([(4.55, 1.92), (6.28, 1.95)], olive, 0.16); paint(box(6.08, 1.82, 0.34, 0.27, 0.05), olive.dark(0.12)); line([(4.6, 1.97), (6.05, 1.99)], olive.light(0.4), 0.035)
    head(2.78, 2.50, 0.22, .helmet(olive.light(0.1)))
    tube([(2.68, 2.04), (2.72, 2.30)], RGB(86, 104, 50), 0.38)
    let turret = P("M 1.76 1.50 L 1.98 1.98 C 2.04 2.10 2.14 2.16 2.30 2.16 L 3.90 2.16 C 4.18 2.14 4.36 2.04 4.52 1.88 L 4.80 1.50 Z")
    paint(turret, olive)
    flat(box(2.38, 2.13, 0.82, 0.12, 0.05), olive.dark(0.15)); g.saveGState(); g.translateBy(x: 2.36, y: 2.22); g.rotate(by: 1.95); flat(box(0, -0.05, 0.56, 0.11, 0.05), olive.light(0.05)); g.restoreGState()
    arm((2.74, 2.28), (3.02, 2.20), (3.18, 2.30), 0.13, olive.dark(0.1))
    fill(circle(3.45, 1.80, 0.23), RGB(244, 246, 236)); text("★", 3.45, 1.815, 0.34, olive.dark(0.35))
    line([(2.02, 2.1), (1.74, 2.82)], ink, 0.028); fill(circle(1.74, 2.82, 0.045), RGB(230, 60, 50))
    paint(box(0.46, 1.50, 0.95, 0.22, 0.07), RGB(150, 122, 78)); for bx in [CGFloat(0.66), 1.14] { line([(bx, 1.50), (bx, 1.72)], RGB(80, 60, 36), 0.045) }
    headlight(circle(5.40, 1.50, 0.10))
    rivets([(0.5, 1.24), (1.2, 1.28), (1.9, 1.30), (2.6, 1.31), (3.3, 1.31), (4.0, 1.30), (4.7, 1.28), (5.4, 1.20)], 0.03)
}

func drawTractor() {
    let green = RGB(52, 150, 56), yellow = RGB(250, 200, 36)
    // exhaust, steering and driver
    tube([(2.62, 1.55), (2.62, 2.62)], RGB(82, 88, 102), 0.13); tube([(2.62, 2.55), (2.62, 2.84)], RGB(46, 50, 62), 0.17, shine: false)
    flat(box(0.62, 1.62, 0.16, 0.62, 0.07), RGB(52, 46, 52)); flat(box(0.66, 1.56, 0.58, 0.15, 0.06), RGB(66, 58, 62))
    flat(box(1.0, 1.0, 1.1, 0.62, 0.08), RGB(58, 64, 80))
    leg((1.04, 1.78), (1.60, 1.86), (1.82, 1.36), 0.20, RGB(66, 96, 160), RGB(92, 62, 38))
    torso((1.00, 1.80), (1.10, 2.28), 0.34, RGB(214, 64, 52))
    flat(P("M 0.94 1.76 L 1.26 1.80 L 1.24 2.14 L 1.02 2.16 Z"), RGB(66, 96, 160), outline: false)
    head(1.20, 2.52, 0.18, .straw)
    tube([(2.06, 1.52), (1.76, 2.00)], darkSteel, 0.06, shine: false); stroke(ellipse(1.74, 2.02, 0.065, 0.19), ink, 0.065)
    arm((1.12, 2.20), (1.36, 1.90), (1.71, 2.04), 0.13, RGB(196, 56, 46))
    flat(box(1.2, 0.62, 2.4, 0.36, 0.08), RGB(56, 62, 78)); flat(circle(1.55, 0.82, 0.30), RGB(84, 92, 108))
    let hood = P("M 1.86 0.90 L 1.90 1.66 C 1.92 1.74 1.98 1.78 2.08 1.78 L 3.52 1.68 C 3.74 1.65 3.84 1.54 3.86 1.36 L 3.86 0.98 C 3.84 0.92 3.78 0.90 3.70 0.90 Z")
    paint(hood, green)
    clipped(hood) { fill(box(1.8, 1.36, 2.2, 0.08), yellow); fill(box(3.60, 0.96, 0.22, 0.38), RGB(24, 30, 30)); for i in 0..<5 { line([(3.62, 1.0 + CGFloat(i)*0.07), (3.80, 1.0 + CGFloat(i)*0.07)], chrome, 0.022) } }
    for x in [CGFloat(2.2), 2.36, 2.52] { line([(x, 1.02), (x + 0.05, 1.24)], green.dark(0.55), 0.035) }
    headlight(ellipse(3.74, 1.52, 0.09, 0.08)); flat(box(3.80, 0.74, 0.16, 0.26, 0.05), darkSteel)
    // front axle bracket and rear fender above the big wheel
    tube([(3.30, 0.86), (3.35, 0.50)], darkSteel.light(0.15), 0.15)
    let fender = CGMutablePath(); fender.addArc(center: CGPoint(x: 1.0, y: 0.90), radius: 1.03, startAngle: 2.62, endAngle: 0.50, clockwise: true)
    stroke(fender, green.dark(0.7), 0.23); stroke(fender, green, 0.18); g.saveGState(); g.translateBy(x: 0, y: 0.045); stroke(fender, green.light(0.45).alpha(0.6), 0.035); g.restoreGState()
    taillight(box(0.06, 1.38, 0.13, 0.20, 0.04))
}
