// Wheels, centred at the origin. Lighting stays radial because the sprite spins.
import AppKit

enum WheelKind { case alloy(Int, RGB, RGB), hubcap(RGB), truck(RGB), offroad(RGB), tractor(RGB), bicycle(RGB), moto(RGB), small(RGB), caster, mesh, rail }

func radial(_ p: CGPath, _ r: CGFloat, _ s: [(CGFloat, RGB)]) {
    clipped(p) { g.drawRadialGradient(gradient(s), startCenter: .zero, startRadius: 0, endCenter: .zero, endRadius: r, options: [.drawsAfterEndLocation]) }
}
func ring(_ r0: CGFloat, _ r1: CGFloat) -> CGMutablePath { let p = circle(0, 0, r1); p.addPath(circle(0, 0, r0)); return p }
func fillRing(_ r0: CGFloat, _ r1: CGFloat, _ c: RGB) { g.addPath(ring(r0, r1)); g.setFillColor(c.cg); g.fillPath(using: .evenOdd) }
func radialRing(_ r0: CGFloat, _ r1: CGFloat, _ s: [(CGFloat, RGB)]) { g.saveGState(); g.addPath(ring(r0, r1)); g.clip(using: .evenOdd); g.drawRadialGradient(gradient(s), startCenter: .zero, startRadius: 0, endCenter: .zero, endRadius: r1, options: []); g.restoreGState() }
func around(_ n: Int, _ f: (Int) -> Void) { for i in 0..<n { g.saveGState(); g.rotate(by: CGFloat(i) * 2 * .pi / CGFloat(n)); f(i); g.restoreGState() } }

func tyre(_ R: CGFloat, inner: CGFloat, treads: Int, depth: CGFloat) {
    radial(circle(0, 0, R), R, [(inner, RGB(24, 25, 30)), (inner + (1 - inner)*0.45, RGB(62, 66, 75)), (0.93, RGB(40, 43, 50)), (1, RGB(13, 14, 18))])
    around(treads) { _ in fill(box(R*(1 - depth), -R*0.013, R*depth*1.05, R*0.026), RGB(5, 6, 9)) }
    stroke(circle(0, 0, R*(inner + (1 - inner)*0.68)), RGB(104, 110, 124, 0.55), R*0.014)
    stroke(circle(0, 0, R*(inner + 0.045)), RGB(8, 9, 12, 0.8), R*0.022)
}
/// Tyre with big blocks that break the outline (off-road, tractor).
func lugTyre(_ R: CGFloat, inner: CGFloat, lugs: Int, h: CGFloat, skew: CGFloat) {
    around(lugs) { _ in
        let p = poly([(R*(1 - h - 0.03), -R*0.085), (R, -R*0.062 + R*skew), (R, R*0.062 + R*skew), (R*(1 - h - 0.03), R*0.085)])
        fill(p, RGB(34, 36, 43)); stroke(p, RGB(8, 9, 12), R*0.014)
    }
    let Q = R*(1 - h)
    radial(circle(0, 0, Q), Q, [(inner, RGB(24, 25, 30)), ((inner + 1)/2, RGB(62, 66, 75)), (1, RGB(24, 26, 31))])
    stroke(circle(0, 0, Q*0.90), RGB(104, 110, 124, 0.55), R*0.016)
    stroke(circle(0, 0, R*(inner + 0.045)), RGB(8, 9, 12, 0.85), R*0.025)
}
func rimLip(_ r: CGFloat, _ c: RGB) { radial(circle(0, 0, r), r, [(0.86, c.dark(0.2)), (0.93, c.light(0.75)), (1, c.dark(0.25))]) }
func bolts(_ n: Int, _ at: CGFloat, _ size: CGFloat, _ c: RGB) { around(n) { _ in fill(circle(at, 0, size), c) } }

func drawWheel(_ kind: WheelKind, _ R: CGFloat) {
    switch kind {
    case let .alloy(n, metal, cap):
        tyre(R, inner: 0.67, treads: 44, depth: 0.075)
        rimLip(R*0.69, metal)
        radial(circle(0, 0, R*0.615), R*0.615, [(0, RGB(20, 22, 28)), (1, RGB(36, 39, 48))])
        radial(circle(0, 0, R*0.47), R*0.47, [(0.45, RGB(74, 80, 94)), (0.8, RGB(128, 134, 148)), (1, RGB(80, 86, 98))])
        bolts(18, R*0.37, R*0.019, RGB(40, 44, 54))
        around(n) { _ in
            for s in [CGFloat(-1), 1] {
                let sp = poly([(R*0.08, s*R*0.012), (R*0.625, s*R*0.075), (R*0.625, s*R*0.175), (R*0.10, s*R*0.108)])
                radial(sp, R*0.63, [(0, metal), (0.6, metal.light(0.72)), (1, metal)]); stroke(sp, metal.dark(0.6), R*0.011)
            }
        }
        radial(circle(0, 0, R*0.19), R*0.19, [(0, metal.light(0.85)), (1, metal.dark(0.2))])
        bolts(n, R*0.132, R*0.026, RGB(50, 56, 70))
        radial(circle(0, 0, R*0.075), R*0.075, [(0, cap.light(0.5)), (1, cap.dark(0.35))])
    case let .hubcap(c):
        tyre(R, inner: 0.63, treads: 36, depth: 0.08)
        rimLip(R*0.65, chrome)
        radial(circle(0, 0, R*0.56), R*0.56, [(0, c.light(0.55)), (0.7, c), (1, c.dark(0.35))])
        around(6) { _ in let h = ellipse(R*0.38, 0, R*0.085, R*0.06); fill(h, RGB(34, 38, 48)); stroke(h, c.light(0.6), R*0.012) }
        radial(circle(0, 0, R*0.20), R*0.20, [(0, chrome.light(0.9)), (1, chrome.dark(0.25))])
    case let .truck(c):
        tyre(R, inner: 0.62, treads: 40, depth: 0.095)
        rimLip(R*0.64, chrome)
        radial(circle(0, 0, R*0.55), R*0.55, [(0, c.dark(0.3)), (0.62, c.dark(0.45)), (0.72, c.light(0.45)), (1, c.dark(0.2))])
        around(8) { _ in fill(circle(R*0.40, 0, R*0.07), RGB(24, 27, 36)) }
        radial(circle(0, 0, R*0.25), R*0.25, [(0, chrome.light(0.9)), (1, chrome.dark(0.35))])
        bolts(8, R*0.175, R*0.028, RGB(60, 66, 82))
        radial(circle(0, 0, R*0.09), R*0.09, [(0, chrome.light(0.9)), (1, chrome.dark(0.4))])
    case let .offroad(c):
        lugTyre(R, inner: 0.52, lugs: 18, h: 0.10, skew: 0.015)
        rimLip(R*0.55, c)
        radial(circle(0, 0, R*0.47), R*0.47, [(0, RGB(22, 25, 33)), (1, RGB(40, 44, 56))])
        around(6) { _ in let sp = poly([(R*0.07, -R*0.075), (R*0.47, -R*0.055), (R*0.47, R*0.055), (R*0.07, R*0.075)]); radial(sp, R*0.48, [(0, c.dark(0.1)), (0.7, c.light(0.45)), (1, c)]); stroke(sp, c.dark(0.65), R*0.012) }
        bolts(16, R*0.505, R*0.022, RGB(236, 240, 248))
        radial(circle(0, 0, R*0.17), R*0.17, [(0, chrome.light(0.8)), (1, chrome.dark(0.4))])
        bolts(6, R*0.11, R*0.025, RGB(50, 56, 70))
    case let .tractor(hub):
        lugTyre(R, inner: 0.60, lugs: 20, h: 0.12, skew: 0.045)
        rimLip(R*0.62, hub)
        radial(circle(0, 0, R*0.54), R*0.54, [(0, hub.light(0.3)), (0.55, hub), (0.75, hub.dark(0.3)), (0.85, hub.light(0.2)), (1, hub.dark(0.2))])
        around(5) { _ in fill(ellipse(R*0.33, 0, R*0.075, R*0.10), hub.dark(0.55)) }
        radial(circle(0, 0, R*0.18), R*0.18, [(0, hub.light(0.7)), (1, hub.dark(0.25))])
        bolts(8, R*0.12, R*0.024, darkSteel)
    case let .bicycle(accent):
        around(24) { i in line([(R*0.10, i % 2 == 0 ? R*0.05 : -R*0.05), (R*0.83, 0)], RGB(196, 204, 218), R*0.014) }
        fillRing(R*0.76, R*0.85, RGB(54, 60, 74)); stroke(circle(0, 0, R*0.80), RGB(214, 222, 234), R*0.026)
        fillRing(R*0.845, R, RGB(32, 34, 41)); stroke(circle(0, 0, R*0.915), RGB(96, 102, 116, 0.65), R*0.018)
        around(40) { _ in fill(box(R*0.955, -R*0.016, R*0.05, R*0.032), RGB(8, 9, 12)) }
        stroke(circle(0, 0, R*0.865), accent.alpha(0.9), R*0.016)
        radial(circle(0, 0, R*0.13), R*0.13, [(0, chrome.light(0.8)), (1, chrome.dark(0.45))])
    case let .moto(rim):
        around(18) { i in line([(R*0.15, i % 2 == 0 ? R*0.09 : -R*0.09), (R*0.66, 0)], RGB(196, 204, 218), R*0.022) }
        around(26) { _ in let q = poly([(R*0.885, -R*0.07), (R, -R*0.05 + R*0.02), (R, R*0.05 + R*0.02), (R*0.885, R*0.07)]); fill(q, RGB(30, 32, 39)); stroke(q, RGB(8, 9, 12), R*0.012) }
        fillRing(R*0.67, R*0.915, RGB(32, 34, 41)); stroke(circle(0, 0, R*0.81), RGB(96, 102, 116, 0.65), R*0.02)
        fillRing(R*0.60, R*0.69, rim.dark(0.15)); stroke(circle(0, 0, R*0.65), rim.light(0.55), R*0.025)
        radialRing(R*0.20, R*0.33, [(0.6, steel), (1, steel.dark(0.35))])
        radial(circle(0, 0, R*0.20), R*0.20, [(0, chrome.light(0.8)), (1, chrome.dark(0.45))])
        bolts(6, R*0.13, R*0.03, darkSteel)
    case let .small(c):
        tyre(R, inner: 0.60, treads: 24, depth: 0.07)
        rimLip(R*0.62, chrome)
        radial(circle(0, 0, R*0.53), R*0.53, [(0, c.light(0.5)), (0.75, c), (1, c.dark(0.35))])
        around(5) { _ in fill(ellipse(R*0.34, 0, R*0.11, R*0.075), c.dark(0.6)) }
        radial(circle(0, 0, R*0.19), R*0.19, [(0, chrome.light(0.9)), (1, chrome.dark(0.35))])
    case .caster:
        tyre(R, inner: 0.58, treads: 16, depth: 0.07)
        radial(circle(0, 0, R*0.6), R*0.6, [(0, chrome.light(0.5)), (1, chrome.dark(0.35))])
        around(3) { _ in fill(circle(R*0.34, 0, R*0.13), RGB(70, 76, 92)) }
        fill(circle(0, 0, R*0.14), RGB(214, 40, 46))
    case .mesh:
        lugTyre(R, inner: 0.74, lugs: 22, h: 0.09, skew: 0.025)
        do { g.saveGState(); defer { g.restoreGState() }; g.addPath(ring(R*0.55, R*0.83)); g.clip(using: .evenOdd)
            fill(circle(0, 0, R*0.83), RGB(96, 104, 122))
            around(28) { _ in line([(R*0.5, -R*0.12), (R*0.86, R*0.12)], RGB(214, 222, 236), R*0.018); line([(R*0.5, R*0.12), (R*0.86, -R*0.12)], RGB(190, 198, 214), R*0.018) }
        }
        rimLip(R*0.57, chrome)
        radial(circle(0, 0, R*0.49), R*0.49, [(0, RGB(40, 46, 62)), (1, RGB(70, 78, 98))])
        around(6) { _ in line([(R*0.1, 0), (R*0.50, 0)], chrome, R*0.065) }
        radial(circle(0, 0, R*0.19), R*0.19, [(0, RGB(255, 224, 130)), (1, RGB(170, 120, 30))])
        fill(circle(0, 0, R*0.07), RGB(80, 230, 245))
    case .rail:
        radial(circle(0, 0, R), R, [(0.8, darkSteel), (0.92, chrome), (1, darkSteel.dark(0.3))])
        radial(circle(0, 0, R*0.84), R*0.84, [(0, steel.dark(0.15)), (1, steel.dark(0.45))])
        around(8) { _ in line([(R*0.12, 0), (R*0.74, 0)], RGB(60, 66, 80), R*0.13); line([(R*0.16, R*0.03), (R*0.7, R*0.025)], RGB(196, 204, 218), R*0.025) }
        fillRing(R*0.70, R*0.80, RGB(104, 112, 128))
        radial(circle(0, 0, R*0.22), R*0.22, [(0, chrome.light(0.7)), (1, chrome.dark(0.5))])
        bolts(4, R*0.13, R*0.035, RGB(40, 44, 56))
    }
    switch kind { case .offroad, .tractor, .mesh: break      // lug tyres have their own broken outline
    case .bicycle, .moto: if case .bicycle = kind { stroke(circle(0, 0, R*0.992), RGB(6, 7, 10), R*0.012) }
    default: stroke(circle(0, 0, R*0.975), RGB(6, 7, 10, 0.7), R*0.012) }
}
