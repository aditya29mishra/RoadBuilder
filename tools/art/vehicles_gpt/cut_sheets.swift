// Cuts the approved ChatGPT sheets into game sprites (Vehicles5). Only crops, cleans, keys and scales: no drawing except the car's window backdrop.
// Run from the project root: swiftc -O tools/art/vehicles_gpt/cut_sheets.swift -o <tmp>/cut && <tmp>/cut
import AppKit
let IN = "Docs/incoming-art/vehicles-gpt/", OUT = "Assets/Art/Smooth/Vehicles5/"
let cs = CGColorSpace(name: CGColorSpace.sRGB)!
func ctx(_ w: Int, _ h: Int) -> CGContext {
    let c = CGContext(data: nil, width: w, height: h, bitsPerComponent: 8, bytesPerRow: w * 4, space: cs, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)!
    c.interpolationQuality = .high; return c
}
/// Loads a sheet and removes the faint glow around the pieces: keeps solid pieces plus a 2 px soft edge.
func load(_ name: String) -> CGContext {
    let img = NSBitmapImageRep(data: try! Data(contentsOf: URL(fileURLWithPath: IN + name)))!.cgImage!
    let w = img.width, h = img.height, c = ctx(w, h); c.draw(img, in: CGRect(x: 0, y: 0, width: w, height: h))
    let p = c.data!.bindMemory(to: UInt8.self, capacity: w * h * 4)
    var keep = [Bool](repeating: false, count: w * h)
    for y in 0..<h { for x in 0..<w where p[(y * w + x) * 4 + 3] >= 128 {
        for dy in -2...2 { for dx in -2...2 { let nx = x + dx, ny = y + dy; if nx >= 0 && ny >= 0 && nx < w && ny < h { keep[ny * w + nx] = true } } } } }
    for i in 0..<w * h where !keep[i] || p[i * 4 + 3] < 10 { for k in 0..<4 { p[i * 4 + k] = 0 } }
    // the sheets are a few percent see-through inside the paint: make everything but the outer edge solid
    let al = (0..<w * h).map { p[$0 * 4 + 3] }
    for y in 2..<h - 2 { for x in 2..<w - 2 {
        let i = y * w + x, v = Int(al[i]); if v == 255 || v < 180 { continue }
        if al[i - 2] < 180 || al[i + 2] < 180 || al[i - 2 * w] < 180 || al[i + 2 * w] < 180 { continue }
        for k in 0..<3 { p[i * 4 + k] = UInt8(min(255, Int(p[i * 4 + k]) * 255 / v)) }; p[i * 4 + 3] = 255
    } }
    return c
}
/// Magenta to transparent inside the given rect, with the pink taken out of the soft edges.
func key(_ c: CGContext, _ r: CGRect) {
    let w = c.width, p = c.data!.bindMemory(to: UInt8.self, capacity: w * c.height * 4)
    for y in Int(r.minY)..<Int(r.maxY) { for x in Int(r.minX)..<Int(r.maxX) {
        let i = (y * w + x) * 4, m = max(0, min(Int(p[i]), Int(p[i + 2])) - Int(p[i + 1]))
        if m < 12 { continue }
        if m > 225 { for k in 0..<4 { p[i + k] = 0 }; continue }
        p[i] = UInt8(max(0, Int(p[i]) - m)); p[i + 2] = UInt8(max(0, Int(p[i + 2]) - m)); p[i + 3] = UInt8(max(0, Int(p[i + 3]) - m))
    } }
}
/// Copies a rect (sheet pixels, top-left origin) to a new picture of the given size.
func cut(_ c: CGContext, _ r: CGRect, _ w: Int, _ h: Int) -> CGContext {
    let o = ctx(w, h), sx = CGFloat(w) / r.width, sy = CGFloat(h) / r.height, H = CGFloat(c.height)
    o.draw(c.makeImage()!, in: CGRect(x: -r.minX * sx, y: -(H - r.maxY) * sy, width: CGFloat(c.width) * sx, height: H * sy)); return o
}
func save(_ c: CGContext, _ path: String) {
    let u = URL(fileURLWithPath: OUT + path); try! FileManager.default.createDirectory(at: u.deletingLastPathComponent(), withIntermediateDirectories: true)
    try! NSBitmapImageRep(cgImage: c.makeImage()!).representation(using: .png, properties: [:])!.write(to: u); print(path, c.width, c.height)
}

// ---- driver: half size, one scale for every piece
let d = load("00_driver_sheet.png")
for (n, x, y, w, h) in [("head", 66, 70, 396, 376), ("head_scared", 562, 70, 396, 376), ("head_happy", 1057, 70, 396, 376), ("torso", 46, 546, 266, 392),
                        ("upper_arm", 352, 618, 152, 298), ("forearm", 522, 682, 344, 160), ("thigh", 899, 671, 322, 174), ("shin", 1268, 586, 222, 350)] {
    save(cut(d, CGRect(x: x, y: y, width: w, height: h), w / 2, h / 2), "driver/\(n).png")
}

// ---- car: canvas 765 x 376 = sheet x 54..1489, y from 66; the finished picture (style master) is the same drawing 131 px lower
let K = 765.0 / 1435.0, W = 765, H = 376
let car = load("01_car_sheet.png")
key(car, CGRect(x: 590, y: 155, width: 400, height: 185))
let wheel = cut(car, CGRect(x: 766.5 - 149, y: 857.5 - 149, width: 298, height: 298), 164, 164)
let p = car.data!.bindMemory(to: UInt8.self, capacity: 0)
for i in (1536 * 700 * 4)..<(1536 * 1024 * 4) { p[i] = 0 }                 // the loose wheel is not part of the body
save(cut(car, CGRect(x: 54, y: 66, width: 1435, height: Double(H) / K), W, H), "bodies/vehicle-car.png")
save(wheel, "wheels/vehicle-car_w0.png"); save(wheel, "wheels/vehicle-car_w1.png")
let dy = CommandLine.arguments.count > 1 ? Double(CommandLine.arguments[1])! : 131.0
save(cut(load("00_style_master.png"), CGRect(x: 54, y: 66 + dy, width: 1435, height: Double(H) / K), W, H), "previews/vehicle-car.png")

// ---- glass and seat seen behind the driver (our own drawing), sheet rect 585..1000 x 150..345
let R = CGRect(x: 585, y: 150, width: 415, height: 195), b = ctx(Int(R.width * K), Int(R.height * K))
b.scaleBy(x: K, y: K); b.translateBy(x: -R.minX, y: R.maxY); b.scaleBy(x: 1, y: -1)
func col(_ r: CGFloat, _ g: CGFloat, _ bl: CGFloat, _ a: CGFloat = 1) -> CGColor { CGColor(srgbRed: r / 255, green: g / 255, blue: bl / 255, alpha: a) }
func poly(_ pts: [(CGFloat, CGFloat)], _ c: CGColor) { b.setFillColor(c); b.beginPath(); b.addLines(between: pts.map { CGPoint(x: $0.0, y: $0.1) }); b.closePath(); b.fillPath() }
b.beginPath(); b.addLines(between: [CGPoint(x: 593, y: 158), CGPoint(x: 885, y: 158), CGPoint(x: 985, y: 285), CGPoint(x: 985, y: 338), CGPoint(x: 593, y: 338)]); b.closePath(); b.clip()      // stays under the window frame
poly([(585, 150), (1000, 150), (1000, 345), (585, 345)], col(92, 134, 172))
poly([(585, 280), (1000, 280), (1000, 345), (585, 345)], col(62, 92, 122))
poly([(850, 150), (885, 150), (770, 345), (735, 345)], col(190, 214, 234, 0.75)); poly([(900, 150), (912, 150), (797, 345), (785, 345)], col(190, 214, 234, 0.75))
func round(_ r: CGRect, _ rad: CGFloat, _ c: CGColor) { b.addPath(CGPath(roundedRect: r, cornerWidth: rad, cornerHeight: rad, transform: nil)); b.setFillColor(c); b.fillPath() }
round(CGRect(x: 590, y: 200, width: 52, height: 70), 20, col(16, 14, 16)); round(CGRect(x: 595, y: 205, width: 42, height: 60), 16, col(52, 48, 52))
round(CGRect(x: 580, y: 256, width: 90, height: 130), 26, col(16, 14, 16)); round(CGRect(x: 585, y: 261, width: 80, height: 130), 22, col(214, 36, 32)); round(CGRect(x: 580, y: 268, width: 74, height: 130), 20, col(44, 40, 44))
save(b, "backdrops/vehicle-car.png")

// ---- every other vehicle, from vehicles.json (all points in sheet pixels, "torso" and w/h in body-picture pixels, w x h = canvas of the older art, so physics size stays)
struct Seat: Decodable { var behind: Bool?; var hip, grip: [Double]; var foot, farFoot: [Double]?; var torso: Double; var arm: Double?; var leg: Bool? }
struct Veh: Decodable { let id, sheet: String; let w, h: Int; let units: Double; let wheels: [[Double]]; var window: Bool?; var seat: Seat?; var open: [[CGFloat]]? }
struct Blob { var n = 0, x0 = Int.max, x1 = 0, y0 = Int.max, y1 = 0, px: [Int] = [] }
func blobs(_ c: CGContext) -> [Blob] {
    let w = c.width, h = c.height, p = c.data!.bindMemory(to: UInt8.self, capacity: w * h * 4); var seen = [Bool](repeating: false, count: w * h), out: [Blob] = []
    for s in 0..<w * h where !seen[s] && p[s * 4 + 3] > 0 {
        var b = Blob(), st = [s]; seen[s] = true
        while let q = st.popLast() { b.px.append(q); let x = q % w, y = q / w
            if p[q * 4 + 3] > 128 { b.n += 1; b.x0 = min(b.x0, x); b.x1 = max(b.x1, x); b.y0 = min(b.y0, y); b.y1 = max(b.y1, y) }
            for (a, d) in [(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)] where a >= 0 && d >= 0 && a < w && d < h && !seen[d * w + a] && p[(d * w + a) * 4 + 3] > 0 { seen[d * w + a] = true; st.append(d * w + a) } }
        out.append(b) }
    return out.sorted { $0.n > $1.n }
}
/// Cuts the flat magenta window (also a stained one: everything bright inside its dark frame). Returns the hole.
func window(_ c: CGContext) -> (mask: [Bool], box: CGRect) {
    let w = c.width, h = c.height, p = c.data!.bindMemory(to: UInt8.self, capacity: w * h * 4); var m = [Bool](repeating: false, count: w * h), st: [Int] = []
    for i in 0..<w * h where p[i * 4] > 225 && p[i * 4 + 1] < 45 && p[i * 4 + 2] > 225 { m[i] = true; st.append(i) }
    while let q = st.popLast() { for d in [q + 1, q - 1, q + w, q - w] where d >= 0 && d < w * h && !m[d] {
        let a = max(1, Int(p[d * 4 + 3])), r = Int(p[d * 4]) * 255 / a, g = Int(p[d * 4 + 1]) * 255 / a, b = Int(p[d * 4 + 2]) * 255 / a; if a < 8 || min(r, b) > 175 && min(r, b) - g > 8 || (min(r, g, b) > 150 && b > r - 10 && b >= g) { m[d] = true; st.append(d) } } }
    // the outer 2 px are mixed with the dark frame: key them, clear the rest
    var x0 = w, x1 = 0, y0 = h, y1 = 0
    for y in 0..<h { for x in 0..<w where m[y * w + x] { x0 = min(x0, x); x1 = max(x1, x); y0 = min(y0, y); y1 = max(y1, y) } }
    for y in max(3, y0 - 5)..<min(h - 3, y1 + 6) { for x in max(3, x0 - 5)..<min(w - 3, x1 + 6) { let i = y * w + x
        let al = max(1, Int(p[i * 4 + 3])); if min(Int(p[i * 4]), Int(p[i * 4 + 2])) * 255 / al - Int(p[i * 4 + 1]) * 255 / al > 90 { for k in 0..<4 { p[i * 4 + k] = 0 }; continue }      // also between the wheel spokes
        if m[i] { for k in 0..<4 { p[i * 4 + k] = 0 }; continue }
        var near = false; for dy in -3...3 { for dx in -3...3 where m[i + dy * w + dx] { near = true } }
        if near { let v = max(0, min(Int(p[i * 4]), Int(p[i * 4 + 2])) - Int(p[i * 4 + 1])); if v > 11 { p[i * 4] = UInt8(max(0, Int(p[i * 4]) - v)); p[i * 4 + 2] = UInt8(max(0, Int(p[i * 4 + 2]) - v)); p[i * 4 + 3] = UInt8(max(0, 255 - v)) } } } }
    return (m, CGRect(x: x0, y: y0, width: x1 - x0 + 1, height: y1 - y0 + 1))
}
/// Glass and headrest behind the driver, cut to the hole plus 4 px so it ends under the window frame.
func glass(_ m: [Bool], _ w: Int, _ h: Int, _ box: CGRect, _ hipX: Double) -> CGContext {
    let c = ctx(w, h); c.translateBy(x: 0, y: CGFloat(h)); c.scaleBy(x: 1, y: -1); let H = box.height
    func fill(_ q: [(CGFloat, CGFloat)], _ k: CGColor) { c.setFillColor(k); c.beginPath(); c.addLines(between: q.map { CGPoint(x: $0.0, y: $0.1) }); c.closePath(); c.fillPath() }
    c.setFillColor(col(92, 134, 172)); c.fill(box.insetBy(dx: -8, dy: -8)); c.setFillColor(col(62, 92, 122)); c.fill(CGRect(x: box.minX - 8, y: box.minY + H * 0.68, width: box.width + 16, height: H * 0.4))
    let gx = box.minX + box.width * 0.72; fill([(gx, box.minY - 8), (gx + H * 0.18, box.minY - 8), (gx - H * 0.45, box.maxY + 8), (gx - H * 0.63, box.maxY + 8)], col(190, 214, 234, 0.75))
    func rr(_ r: CGRect, _ q: CGFloat, _ k: CGColor) { c.addPath(CGPath(roundedRect: r, cornerWidth: q, cornerHeight: q, transform: nil)); c.setFillColor(k); c.fillPath() }
    let u = H / 183, sx = CGFloat(hipX) - 141 * u, sy = box.minY - 155 * u + 0
    rr(CGRect(x: sx, y: sy + 200 * u, width: 52 * u, height: 70 * u), 20 * u, col(16, 14, 16)); rr(CGRect(x: sx + 5 * u, y: sy + 205 * u, width: 42 * u, height: 60 * u), 16 * u, col(52, 48, 52))
    rr(CGRect(x: sx - 10 * u, y: sy + 256 * u, width: 90 * u, height: 130 * u), 26 * u, col(16, 14, 16)); rr(CGRect(x: sx - 10 * u, y: sy + 268 * u, width: 74 * u, height: 130 * u), 20 * u, col(44, 40, 44))
    let p = c.data!.bindMemory(to: UInt8.self, capacity: w * h * 4); var keep = [Bool](repeating: false, count: w * h)
    for y in 4..<h - 4 { for x in 4..<w - 4 where m[y * w + x] { for dy in -4...4 { for dx in -4...4 { keep[(y + dy) * w + x + dx] = true } } } }
    // the steering wheel hides part of the hole: close it so no sky shows between its spokes and the frame
    for i in 0..<w * h where !keep[i] { for k in 0..<4 { p[i * 4 + k] = 0 } }
    return c
}
let jsonPath = OUT + "wheels_v7.json"
var layout = try! JSONSerialization.jsonObject(with: Data(contentsOf: URL(fileURLWithPath: jsonPath))) as! [String: Any]
func rd(_ v: Double, _ n: Double = 100) -> NSDecimalNumber { NSDecimalNumber(string: String((v * n).rounded() / n)) }
let list = try! JSONDecoder().decode([Veh].self, from: Data(contentsOf: URL(fileURLWithPath: "tools/art/vehicles_gpt/vehicles.json")))
for v in list {
    let id = "vehicle-" + v.id, c = load(v.sheet + "_sheet.png"), w = c.width, h = c.height, parts = blobs(c), body = parts[0]
    let discs = parts.dropFirst().filter { let a = Double($0.x1 - $0.x0 + 1), b = Double($0.y1 - $0.y0 + 1); return a > 200 && abs(a / b - 1) < 0.12 }.sorted { abs($0.x0 - $1.x0) > 150 ? $0.x0 < $1.x0 : $0.y0 < $1.y0 }
    precondition(v.wheels.isEmpty == discs.isEmpty, id + " wheel pieces")
    var x0 = Double(body.x0), x1 = Double(body.x1 + 1), y0 = Double(body.y0), y1 = Double(body.y1 + 1)
    for q in v.wheels { x0 = min(x0, q[0] - q[2] - 3); x1 = max(x1, q[0] + q[2] + 3); y1 = max(y1, q[1] + q[2]) }
    let K = Double(v.w) / (x1 - x0)
    var wj: [[String: Any]] = [], wheelPics: [CGContext] = [], sizes: [Int] = []
    for (i, q) in v.wheels.enumerated() {
        let d = discs[min(i, discs.count - 1)], R = Double(max(d.x1 - d.x0, d.y1 - d.y0) + 1) / 2, r = q[2] * K, size = 2 * Int((r + 3).rounded(.up)), side = 2 * R * Double(size) / (2 * r)
        wheelPics.append(cut(c, CGRect(x: Double(d.x0 + d.x1 + 1) / 2 - side / 2, y: Double(d.y0 + d.y1 + 1) / 2 - side / 2, width: side, height: side), size, size)); sizes.append(size)
    }
    let p = c.data!.bindMemory(to: UInt8.self, capacity: w * h * 4)
    for b in parts.dropFirst() { for i in b.px { for k in 0..<4 { p[i * 4 + k] = 0 } } }      // wheels and anything floating
    var seat = v.seat, back: CGContext? = nil
    if v.window == true {
        let hole = window(c), B = hole.box, tor = min(88 / K, Double(B.height) * 0.84), u = tor / 153
        if seat == nil { seat = Seat(behind: true, hip: [Double(B.minX) + max(Double(B.width) * 0.36, 95 * u), Double(B.maxY) + 129 * u], grip: [Double(B.minX) + Double(B.width) * 0.74, Double(B.maxY) - 40 * u], torso: tor * K, arm: 1.2) }
        back = glass(hole.mask, w, h, B, seat!.hip[0]); print(id, "window", B)
    }
    if let q = v.open {      // open hatch: everything inside this outline moves behind the driver, pixel for pixel
        let b = ctx(w, h), path = CGMutablePath(); path.addLines(between: q.map { CGPoint(x: $0[0], y: CGFloat(h) - $0[1]) }); path.closeSubpath()
        b.addPath(path); b.clip(); b.draw(c.makeImage()!, in: CGRect(x: 0, y: 0, width: w, height: h))
        c.saveGState(); c.addPath(path); c.clip(); c.clear(CGRect(x: 0, y: 0, width: w, height: h)); c.restoreGState(); back = b
    }
    let headTop = seat.map { ($0.behind ?? false) && v.window == true ? y0 : $0.hip[1] - $0.torso * 2.0 / K } ?? y0
    y0 = min(y0, headTop); let H = max(v.h, Int(((y1 - y0) * K).rounded(.up))); y0 = y1 - Double(H) / K
    let R = CGRect(x: x0, y: y0, width: x1 - x0, height: Double(H) / K)
    save(cut(c, R, v.w, H), "bodies/" + id + ".png")
    for (i, q) in v.wheels.enumerated() {
        save(wheelPics[i], "wheels/\(id)_w\(i).png")
        let cx = (q[0] - x0) * K, cy = (q[1] - y0) * K, r = q[2] * K, s = v.units / Double(v.w)
        wj.append(["cx": rd(cx), "cy": rd(cy), "r": rd(r), "size": sizes[i], "worldX": rd((cx - Double(v.w) / 2) * s, 10000), "worldY": rd((Double(H) / 2 - cy) * s, 10000), "worldR": rd(r * s, 10000)])
    }
    var e: [String: Any] = ["canvasW": v.w, "canvasH": H, "S": 1, "widthUnits": NSDecimalNumber(string: String(v.units)), "changed": true, "wheels": wj, "hasSeat": seat != nil]
    func pt(_ q: [Double]?) -> [String: Any] { q == nil ? ["x": 0, "y": 0] : ["x": rd((q![0] - x0) * K), "y": rd((q![1] - y0) * K)] }
    if let s = seat {
        var bc: [String: Any] = ["x": 0, "y": 0]
        if let b = back { let g = blobs(b)[0]; let r = CGRect(x: g.x0 - 2, y: g.y0 - 2, width: g.x1 - g.x0 + 5, height: g.y1 - g.y0 + 5), bw = Int((r.width * K).rounded()), bh = Int((r.height * K).rounded())
            save(cut(b, r, bw, bh), "backdrops/" + id + ".png"); bc = pt([Double(r.midX), Double(r.midY)]) }
        e["seat"] = ["behindBody": s.behind ?? false, "hip": pt(s.hip), "grip": pt(s.grip), "foot": pt(s.foot), "farFoot": pt(s.farFoot), "torsoLength": rd(s.torso), "armScale": rd(s.arm ?? 1.1), "showLeg": s.foot != nil, "backdropCenter": bc] as [String: Any]
    }
    layout[id] = e; print(id, "canvas \(v.w)x\(H) old \(v.h) K \(rd(K, 1000))")
}
try! JSONSerialization.data(withJSONObject: layout, options: [.prettyPrinted, .sortedKeys]).write(to: URL(fileURLWithPath: jsonPath))
