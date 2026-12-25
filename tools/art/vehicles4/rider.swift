// People. Profile view facing right; limbs are thick round strokes with an outline.
import AppKit

enum Headgear { case none, cap(RGB), helmet(RGB), halfHelmet(RGB), police, fire, straw, beanie(RGB), rail, astronaut }

/// Head of radius r centred at (x, y).
func head(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat, _ gear: Headgear, hair: RGB = RGB(74, 48, 32), laugh: Bool = false) {
    func X(_ v: CGFloat) -> CGFloat { x + v*r }
    func Y(_ v: CGFloat) -> CGFloat { y + v*r }
    func Q(_ s: [CGFloat], _ fmt: String) -> CGMutablePath {
        var i = 0; var out = ""
        for t in fmt.split(separator: " ") { if t == "x" { out += " \(X(s[i]))"; i += 1 } else if t == "y" { out += " \(Y(s[i]))"; i += 1 } else { out += " " + t } }
        return P(out)
    }
    if case .astronaut = gear {
        let shell = circle(x, y + r*0.1, r*1.38); paint(shell, RGB(232, 236, 244))
        let visor = ellipse(x + r*0.36, y + r*0.08, r*0.88, r*0.92)
        vgrad(visor, [(0, RGB(40, 70, 110)), (0.5, RGB(70, 160, 200)), (1, RGB(250, 190, 90))]); stroke(visor, RGB(232, 190, 80), r*0.13)
        glow(visor, x + r*0.65, y + r*0.55, r*0.6, r*0.4, RGB(255, 255, 255, 0.85))
        fill(circle(x - r*0.75, y - r*0.05, r*0.24), RGB(200, 50, 54))
        return
    }
    // face
    let face = P("M \(X(-0.95)) \(Y(0.05)) C \(X(-0.95)) \(Y(0.75)) \(X(-0.35)) \(Y(1.0)) \(X(0.2)) \(Y(0.92)) C \(X(0.72)) \(Y(0.84)) \(X(0.92)) \(Y(0.48)) \(X(0.88)) \(Y(0.18)) L \(X(1.16)) \(Y(-0.16)) L \(X(0.86)) \(Y(-0.27)) C \(X(0.9)) \(Y(-0.7)) \(X(0.66)) \(Y(-0.95)) \(X(0.2)) \(Y(-0.95)) C \(X(-0.55)) \(Y(-0.95)) \(X(-0.95)) \(Y(-0.55)) \(X(-0.95)) \(Y(0.05)) Z")
    flat(face, skinTone)
    fill(ellipse(X(0.5), Y(0.12), r*0.085, r*0.13), RGB(34, 24, 22)); fill(circle(X(0.53), Y(0.17), r*0.032), RGB(255, 255, 255))
    line([(X(0.32), Y(0.36)), (X(0.68), Y(0.39))], hair.dark(0.2), r*0.09)
    if laugh { fill(P("M \(X(0.38)) \(Y(-0.42)) Q \(X(0.62)) \(Y(-0.88)) \(X(0.88)) \(Y(-0.40)) Z"), RGB(110, 30, 36)); line([(X(0.45), Y(-0.45)), (X(0.84), Y(-0.43))], RGB(255, 255, 255), r*0.08) }
    else { stroke(P("M \(X(0.46)) \(Y(-0.52)) Q \(X(0.64)) \(Y(-0.63)) \(X(0.83)) \(Y(-0.48))"), RGB(130, 62, 52), r*0.075) }
    fill(ellipse(X(0.25), Y(-0.28), r*0.16, r*0.10), RGB(240, 120, 100, 0.35))
    let ear = ellipse(X(-0.2), Y(-0.05), r*0.17, r*0.24); fill(ear, RGB(216, 154, 114)); stroke(ear, RGB(150, 92, 66), r*0.05)
    func hairShape() { flat(P("M \(X(-0.88)) \(Y(-0.35)) C \(X(-1.25)) \(Y(0.5)) \(X(-0.75)) \(Y(1.28)) \(X(0.15)) \(Y(1.14)) C \(X(0.78)) \(Y(1.06)) \(X(1.04)) \(Y(0.70)) \(X(0.88)) \(Y(0.48)) C \(X(0.48)) \(Y(0.72)) \(X(0.12)) \(Y(0.66)) \(X(-0.12)) \(Y(0.38)) C \(X(-0.2)) \(Y(0.05)) \(X(-0.5)) \(Y(-0.25)) \(X(-0.88)) \(Y(-0.35)) Z"), hair) }
    func dome(_ c: RGB, _ low: CGFloat, _ grow: CGFloat) -> CGMutablePath {
        P("M \(X(-1.04*grow)) \(Y(low)) C \(X(-1.12*grow)) \(Y(0.85*grow)) \(X(-0.55)) \(Y(1.30*grow)) \(X(0.1)) \(Y(1.28*grow)) C \(X(0.75)) \(Y(1.22*grow)) \(X(1.10*grow)) \(Y(0.82)) \(X(1.04*grow)) \(Y(0.38)) L \(X(0.2)) \(Y(0.40)) C \(X(-0.15)) \(Y(0.30)) \(X(-0.3)) \(Y(low + 0.1)) \(X(-1.04*grow)) \(Y(low)) Z")
    }
    switch gear {
    case .none: hairShape()
    case let .cap(c):
        hairShape()
        paint(P("M \(X(-0.98)) \(Y(0.42)) C \(X(-0.95)) \(Y(1.42)) \(X(0.9)) \(Y(1.46)) \(X(0.96)) \(Y(0.52)) Z"), c)
        tube([(X(0.75), Y(0.56)), (X(1.55), Y(0.46))], c.dark(0.15), r*0.17)
    case let .helmet(c):
        let h = dome(c, -0.62, 1.08); paint(h, c)
        clipped(h) { fill(box(X(-1.4), Y(0.74), r*2.8, r*0.18), RGB(255, 255, 255, 0.85)) }
        let visor = P("M \(X(0.22)) \(Y(0.46)) L \(X(1.14)) \(Y(0.42)) C \(X(1.2)) \(Y(0.15)) \(X(1.1)) \(Y(-0.04)) \(X(0.82)) \(Y(-0.08)) L \(X(0.3)) \(Y(0.0)) Z")
        fill(visor, RGB(90, 190, 230, 0.55)); stroke(visor, RGB(24, 30, 44), r*0.09)
        paint(P("M \(X(-0.55)) \(Y(-0.55)) C \(X(0.1)) \(Y(-0.55)) \(X(0.6)) \(Y(-0.62)) \(X(1.12)) \(Y(-0.52)) C \(X(1.1)) \(Y(-1.0)) \(X(0.6)) \(Y(-1.16)) \(X(0.05)) \(Y(-1.1)) C \(X(-0.3)) \(Y(-1.0)) \(X(-0.5)) \(Y(-0.8)) \(X(-0.55)) \(Y(-0.55)) Z"), c)
    case let .halfHelmet(c):
        hairShape(); paint(dome(c, 0.0, 1.07), c); line([(X(-0.72), Y(0.05)), (X(0.12), Y(-0.9))], RGB(40, 44, 56), r*0.1)
    case .police:
        hairShape(); paint(P("M \(X(-0.95)) \(Y(0.55)) C \(X(-1.1)) \(Y(1.5)) \(X(1.0)) \(Y(1.5)) \(X(0.98)) \(Y(0.62)) Z"), RGB(30, 42, 82))
        tube([(X(0.55), Y(0.58)), (X(1.38), Y(0.5))], RGB(18, 22, 40), r*0.16); fill(circle(X(0.38), Y(0.9), r*0.15), RGB(244, 200, 60))
    case .fire:
        hairShape(); let h = dome(RGB(240, 190, 36), 0.05, 1.12); paint(h, RGB(240, 190, 36)); tube([(X(-1.45), Y(0.08)), (X(1.35), Y(0.42))], RGB(222, 168, 28), r*0.16); fill(circle(X(0.5), Y(0.82), r*0.2), RGB(210, 40, 40))
    case .straw:
        hairShape(); let c = RGB(232, 196, 108)
        paint(P("M \(X(-0.72)) \(Y(0.62)) C \(X(-0.68)) \(Y(1.52)) \(X(0.72)) \(Y(1.55)) \(X(0.78)) \(Y(0.64)) Z"), c)
        tube([(X(-0.7), Y(0.78)), (X(0.76), Y(0.8))], RGB(178, 60, 46), r*0.14, shine: false)
        tube([(X(-1.55), Y(0.6)), (X(1.62), Y(0.62))], c, r*0.17)
    case let .beanie(c):
        hairShape(); paint(P("M \(X(-1.04)) \(Y(0.3)) C \(X(-1.1)) \(Y(1.55)) \(X(0.95)) \(Y(1.55)) \(X(0.99)) \(Y(0.56)) Z"), c); tube([(X(-1.0), Y(0.36)), (X(0.95), Y(0.60))], c.light(0.35), r*0.25); fill(circle(X(-0.2), Y(1.45), r*0.27), RGB(246, 248, 252))
    case .rail:
        hairShape(); paint(P("M \(X(-0.95)) \(Y(0.48)) C \(X(-0.95)) \(Y(1.45)) \(X(0.9)) \(Y(1.48)) \(X(0.94)) \(Y(0.56)) Z"), RGB(58, 92, 150)); tube([(X(0.7), Y(0.58)), (X(1.45), Y(0.47))], RGB(40, 66, 110), r*0.16)
    case .astronaut: break
    }
}

/// Leg: hip -> knee -> ankle, plus a boot pointing right.
func leg(_ hip: (CGFloat, CGFloat), _ knee: (CGFloat, CGFloat), _ ankle: (CGFloat, CGFloat), _ w: CGFloat, _ trouser: RGB, _ boot: RGB, bootAngle: CGFloat = 0) {
    tube([hip, knee, ankle], trouser, w)
    g.saveGState(); g.translateBy(x: ankle.0, y: ankle.1); g.rotate(by: bootAngle)
    paint(P("M \(-w*0.55) \(w*0.45) L \(w*0.35) \(w*0.42) C \(w*0.55) \(w*0.1) \(w*1.25) \(w*0.1) \(w*1.28) \(-w*0.32) C \(w*1.28) \(-w*0.62) \(w*1.0) \(-w*0.62) \(w*0.8) \(-w*0.62) L \(-w*0.6) \(-w*0.62) Z"), boot)
    g.restoreGState()
}
/// Torso from hip to shoulder.
func torso(_ hip: (CGFloat, CGFloat), _ shoulder: (CGFloat, CGFloat), _ w: CGFloat, _ shirt: RGB) {
    let mid = ((hip.0 + shoulder.0)/2 - w*0.06, (hip.1 + shoulder.1)/2 + w*0.02)
    tube([hip, mid, shoulder], shirt, w)
}
func arm(_ shoulder: (CGFloat, CGFloat), _ elbow: (CGFloat, CGFloat), _ hand: (CGFloat, CGFloat), _ w: CGFloat, _ sleeve: RGB, glove: RGB = skinTone) {
    tube([shoulder, elbow, hand], sleeve.light(0.08), w)
    let h = circle(hand.0, hand.1, w*0.52); flat(h, glove)
}
/// Driver seen through a side window: head, shoulders, an arm and the steering wheel. (x, y) = head centre.
func driver(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat, _ gear: Headgear, _ shirt: RGB, wheel: Bool = true) {
    // seat back
    flat(box(x - r*2.1, y - r*3.8, r*1.5, r*3.4, r*0.55), RGB(46, 54, 70))
    torso((x - r*0.35, y - r*3.3), (x - r*0.1, y - r*1.55), r*1.65, shirt)
    line([(x + r*0.05, y - r*1.0), (x + r*0.05, y - r*0.5)], RGB(204, 146, 108), r*0.75)
    head(x, y, r, gear)
    if wheel {
        stroke(ellipse(x + r*2.35, y - r*1.75, r*0.32, r*0.95), RGB(18, 20, 28), r*0.30)
        arm((x - r*0.05, y - r*1.7), (x + r*1.0, y - r*2.45), (x + r*2.2, y - r*1.55), r*0.62, shirt.dark(0.12))
    }
}
/// A passenger bust for bus windows.
func passenger(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat, _ shirt: RGB, _ gear: Headgear = .none, hair: RGB = RGB(70, 46, 30)) {
    torso((x - r*0.1, y - r*3.0), (x, y - r*1.5), r*1.7, shirt)
    head(x, y, r, gear, hair: hair)
}
