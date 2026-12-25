// Drawing helpers for the Vehicles4 art set. Own code, no generative AI, no third-party pixels.
// All coordinates are metres: x from the rear, y up from the ground. Vehicles face right.
import AppKit

struct RGB {
    var r: CGFloat, g: CGFloat, b: CGFloat, a: CGFloat
    init(_ r: Int, _ g: Int, _ b: Int, _ a: CGFloat = 1) { self.r = CGFloat(r)/255; self.g = CGFloat(g)/255; self.b = CGFloat(b)/255; self.a = a }
    init(f r: CGFloat, _ g: CGFloat, _ b: CGFloat, _ a: CGFloat) { self.r = r; self.g = g; self.b = b; self.a = a }
    func mix(_ o: RGB, _ t: CGFloat) -> RGB { RGB(f: r+(o.r-r)*t, g+(o.g-g)*t, b+(o.b-b)*t, a+(o.a-a)*t) }
    func light(_ t: CGFloat) -> RGB { mix(RGB(f: 1, 1, 0.94, a), t) }
    func dark(_ t: CGFloat) -> RGB { mix(RGB(f: 0.02, 0.04, 0.09, a), t) }
    func alpha(_ v: CGFloat) -> RGB { RGB(f: r, g, b, v) }
    var cg: CGColor { CGColor(srgbRed: r, green: g, blue: b, alpha: a) }
}

let ink = RGB(14, 18, 26)
let rubber = RGB(30, 32, 37)
let steel = RGB(150, 158, 172)
let darkSteel = RGB(70, 76, 90)
let chrome = RGB(206, 214, 226)
let skinTone = RGB(232, 176, 134)

var g: CGContext!          // current context (y up, metres)
var ol: CGFloat = 0.02     // outline width in metres, set per vehicle
let srgb = CGColorSpace(name: CGColorSpace.sRGB)!

// ---------------------------------------------------------------- paths
/// Mini path language: M x y | L x y | C ax ay bx by x y | Q ax ay x y | A cx cy r yb (wheel arch, travelling right to left) | Z
func P(_ s: String) -> CGMutablePath {
    let p = CGMutablePath()
    let t = s.split(whereSeparator: { $0 == " " || $0 == "," || $0 == "\n" }).map(String.init)
    var i = 0, cmd = "M"
    func n() -> CGFloat { defer { i += 1 }; return CGFloat(Double(t[i])!) }
    while i < t.count {
        if Double(t[i]) == nil { cmd = t[i]; i += 1 }
        switch cmd {
        case "M": p.move(to: CGPoint(x: n(), y: n())); cmd = "L"
        case "L": p.addLine(to: CGPoint(x: n(), y: n()))
        case "C": let a = CGPoint(x: n(), y: n()), b = CGPoint(x: n(), y: n()); p.addCurve(to: CGPoint(x: n(), y: n()), control1: a, control2: b)
        case "Q": let a = CGPoint(x: n(), y: n()); p.addQuadCurve(to: CGPoint(x: n(), y: n()), control: a)
        case "A": addArch(p, n(), n(), n(), n())
        case "Z": p.closeSubpath()
        default: fatalError("path command " + cmd)
        }
    }
    return p
}
func addArch(_ p: CGMutablePath, _ cx: CGFloat, _ cy: CGFloat, _ r: CGFloat, _ yb: CGFloat) {
    let a = asin(max(-1, min(1, (yb - cy)/r)))
    var t = a
    while t <= .pi - a + 0.001 { p.addLine(to: CGPoint(x: cx + r*cos(t), y: cy + r*sin(t))); t += 0.035 }
    p.addLine(to: CGPoint(x: cx - r*cos(a), y: yb))
}
func circle(_ x: CGFloat, _ y: CGFloat, _ r: CGFloat) -> CGMutablePath { ellipse(x, y, r, r) }
func ellipse(_ x: CGFloat, _ y: CGFloat, _ rx: CGFloat, _ ry: CGFloat) -> CGMutablePath { let p = CGMutablePath(); p.addEllipse(in: CGRect(x: x-rx, y: y-ry, width: 2*rx, height: 2*ry)); return p }
func box(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ h: CGFloat, _ r: CGFloat = 0) -> CGMutablePath {
    let p = CGMutablePath(); let rr = min(r, min(w, h)/2)
    if rr <= 0 { p.addRect(CGRect(x: x, y: y, width: w, height: h)) } else { p.addRoundedRect(in: CGRect(x: x, y: y, width: w, height: h), cornerWidth: rr, cornerHeight: rr) }
    return p
}
func poly(_ pts: [(CGFloat, CGFloat)], closed: Bool = true) -> CGMutablePath {
    let p = CGMutablePath(); p.move(to: CGPoint(x: pts[0].0, y: pts[0].1)); for q in pts.dropFirst() { p.addLine(to: CGPoint(x: q.0, y: q.1)) }
    if closed { p.closeSubpath() }; return p
}

// ---------------------------------------------------------------- painting
func fill(_ p: CGPath, _ c: RGB) { g.addPath(p); g.setFillColor(c.cg); g.fillPath() }
func stroke(_ p: CGPath, _ c: RGB, _ w: CGFloat) { g.saveGState(); g.addPath(p); g.setStrokeColor(c.cg); g.setLineWidth(w); g.setLineCap(.round); g.setLineJoin(.round); g.strokePath(); g.restoreGState() }
func line(_ pts: [(CGFloat, CGFloat)], _ c: RGB, _ w: CGFloat) { stroke(poly(pts, closed: false), c, w) }
func clipped(_ p: CGPath, _ f: () -> Void) { g.saveGState(); g.addPath(p); g.clip(); f(); g.restoreGState() }
func gradient(_ s: [(CGFloat, RGB)]) -> CGGradient { CGGradient(colorsSpace: srgb, colors: s.map { $0.1.cg } as CFArray, locations: s.map { $0.0 })! }
/// Vertical gradient over the path's bounds; stop 0 = top.
func vgrad(_ p: CGPath, _ s: [(CGFloat, RGB)]) {
    let b = p.boundingBoxOfPath
    clipped(p) { g.drawLinearGradient(gradient(s), start: CGPoint(x: 0, y: b.maxY), end: CGPoint(x: 0, y: b.minY), options: [.drawsBeforeStartLocation, .drawsAfterEndLocation]) }
}
func glow(_ clip: CGPath, _ x: CGFloat, _ y: CGFloat, _ rx: CGFloat, _ ry: CGFloat, _ c: RGB) {
    clipped(clip) {
        g.translateBy(x: x, y: y); g.scaleBy(x: rx, y: ry)
        g.drawRadialGradient(gradient([(0, c), (1, c.alpha(0))]), startCenter: .zero, startRadius: 0, endCenter: .zero, endRadius: 1, options: [])
    }
}
/// Glossy paint: vertical shading, a highlight from the upper right and a dark outline.
func paint(_ p: CGPath, _ c: RGB, outline: Bool = true, gloss: CGFloat = 1) {
    vgrad(p, [(0, c.light(0.38*gloss)), (0.22, c.light(0.10*gloss)), (0.55, c), (1, c.dark(0.42))])
    let b = p.boundingBoxOfPath
    glow(p, b.minX + b.width*0.72, b.maxY - b.height*0.06, b.width*0.34, b.height*0.24, RGB(255, 255, 230, 0.55*gloss))
    if outline { stroke(p, c.dark(0.72), ol) }
}
func flat(_ p: CGPath, _ c: RGB, outline: Bool = true) { vgrad(p, [(0, c.light(0.14)), (1, c.dark(0.22))]); if outline { stroke(p, c.dark(0.70), ol) } }
/// A round tube or limb along points: outline, body colour and a thin highlight.
func tube(_ pts: [(CGFloat, CGFloat)], _ c: RGB, _ w: CGFloat, shine: Bool = true) {
    let p = poly(pts, closed: false)
    stroke(p, c.dark(0.72), w + ol*1.6); stroke(p, c, w)
    if shine { g.saveGState(); g.translateBy(x: w*0.10, y: w*0.20); stroke(p, c.light(0.45).alpha(0.65), w*0.24); g.restoreGState() }
}
func text(_ s: String, _ x: CGFloat, _ y: CGFloat, _ h: CGFloat, _ c: RGB, center: Bool = true) {
    let font = NSFont.systemFont(ofSize: 100, weight: .heavy)
    let a: [NSAttributedString.Key: Any] = [.font: font, .foregroundColor: NSColor(cgColor: c.cg)!]
    let w = (s as NSString).size(withAttributes: a).width
    g.saveGState(); g.translateBy(x: x, y: y); let k = h/100; g.scaleBy(x: k, y: k)
    NSGraphicsContext.saveGraphicsState(); NSGraphicsContext.current = NSGraphicsContext(cgContext: g, flipped: false)
    (s as NSString).draw(at: NSPoint(x: center ? -w/2 : 0, y: -36), withAttributes: a)
    NSGraphicsContext.restoreGraphicsState(); g.restoreGState()
}

// ---------------------------------------------------------------- vehicle parts
/// Dark wheel well with a strut and axle stub, drawn behind the wheel.
func well(_ cx: CGFloat, _ cy: CGFloat, _ R: CGFloat, _ yb: CGFloat) {
    let p = CGMutablePath(); p.move(to: CGPoint(x: cx + R, y: yb)); addArch(p, cx, cy, R, yb); p.closeSubpath()
    vgrad(p, [(0, RGB(12, 14, 19)), (1, RGB(36, 39, 47))])
    line([(cx, cy), (cx - R*0.06, cy + R*0.82)], RGB(46, 50, 62), R*0.17)
    fill(circle(cx, cy, R*0.22), RGB(74, 80, 94))
}
/// Black cladding around an arch plus a light lip.
func archTrim(_ cx: CGFloat, _ cy: CGFloat, _ R: CGFloat, _ yb: CGFloat, _ w: CGFloat, _ c: RGB = RGB(38, 42, 52)) {
    let a = CGMutablePath(); a.move(to: CGPoint(x: cx + R + w*0.4, y: yb)); addArch(a, cx, cy, R + w*0.4, yb); stroke(a, c, w)
    let b = CGMutablePath(); b.move(to: CGPoint(x: cx + R + w*0.95, y: yb)); addArch(b, cx, cy, R + w*0.95, yb); stroke(b, RGB(255, 255, 255, 0.28), ol*0.6)
}
/// Window: dark frame, sky-tinted glass, whatever sits inside, then reflections.
func glass(_ p: CGPath, frame: CGFloat = -1, inside: () -> Void = {}) {
    let f = frame < 0 ? ol*3.2 : frame
    if f > 0 { stroke(p, RGB(22, 26, 36), f) }
    vgrad(p, [(0, RGB(54, 76, 100)), (1, RGB(124, 160, 186))])
    clipped(p) {
        inside()
        let b = p.boundingBoxOfPath
        for (at, w, al) in [(CGFloat(0.16), CGFloat(0.16), CGFloat(0.22)), (0.40, 0.06, 0.16), (0.72, 0.10, 0.14)] {
            let x = b.minX + b.width*at, wd = min(b.width*w, b.height*0.5), sl = b.height*0.75
            fill(poly([(x, b.minY), (x + wd, b.minY), (x + wd + sl, b.maxY), (x + sl, b.maxY)]), RGB(230, 244, 255, al))
        }
        glow(p, b.maxX - b.width*0.1, b.maxY, b.width*0.35, b.height*0.5, RGB(255, 244, 214, 0.35))
    }
    if f > 0 { stroke(p, RGB(198, 208, 220, 0.5), ol*0.6) }
}
func headlight(_ p: CGPath) {
    vgrad(p, [(0, RGB(255, 255, 255)), (0.55, RGB(206, 228, 242)), (1, RGB(118, 146, 168))])
    let b = p.boundingBoxOfPath
    fill(ellipse(b.midX + b.width*0.08, b.midY, b.width*0.16, b.height*0.24), RGB(255, 244, 192))
    fill(circle(b.midX + b.width*0.14, b.midY + b.height*0.1, min(b.width, b.height)*0.08), RGB(255, 255, 255))
    stroke(p, RGB(28, 36, 46), ol)
}
func taillight(_ p: CGPath) {
    vgrad(p, [(0, RGB(255, 112, 90)), (0.5, RGB(216, 32, 40)), (1, RGB(116, 14, 26))]); stroke(p, RGB(60, 10, 18), ol*0.8)
    let b = p.boundingBoxOfPath; fill(ellipse(b.midX, b.maxY - b.height*0.22, b.width*0.22, b.height*0.08), RGB(255, 220, 205, 0.85))
}
func handle(_ x: CGFloat, _ y: CGFloat, _ w: CGFloat, _ c: RGB) { flat(box(x, y, w, w*0.28, w*0.14), c.light(0.2)) }
func door(_ s: String, _ c: RGB) { stroke(P(s), c.dark(0.62).alpha(0.9), ol*0.85) }
func crease(_ s: String, _ c: RGB) {
    stroke(P(s), c.dark(0.45).alpha(0.65), ol*0.8)
    g.saveGState(); g.translateBy(x: 0, y: -ol); stroke(P(s), c.light(0.65).alpha(0.8), ol*0.65); g.restoreGState()
}
func mirror(_ x: CGFloat, _ y: CGFloat, _ s: CGFloat, _ c: RGB) {
    line([(x + s*0.55, y - s*0.45), (x, y - s*0.15)], RGB(24, 28, 36), s*0.22)
    paint(P("M \(x - s*0.45) \(y - s*0.15) C \(x - s*0.5) \(y + s*0.45) \(x - s*0.15) \(y + s*0.6) \(x + s*0.15) \(y + s*0.55) C \(x + s*0.45) \(y + s*0.45) \(x + s*0.5) \(y + s*0.1) \(x + s*0.45) \(y - s*0.2) Z"), c)
}
func spring(_ x0: CGFloat, _ y0: CGFloat, _ x1: CGFloat, _ y1: CGFloat, _ w: CGFloat, _ c: RGB, coils: Int = 7) {
    line([(x0, y0), (x1, y1)], darkSteel, w*0.35)
    let dx = x1 - x0, dy = y1 - y0, len = hypot(dx, dy), nx = -dy/len*w/2, ny = dx/len*w/2
    var pts: [(CGFloat, CGFloat)] = []
    for i in 0...(coils*2) { let t = 0.12 + 0.76*CGFloat(i)/CGFloat(coils*2), s: CGFloat = i % 2 == 0 ? 1 : -1; pts.append((x0 + dx*t + nx*s, y0 + dy*t + ny*s)) }
    line(pts, c.dark(0.65), w*0.30); line(pts, c, w*0.19)
}
