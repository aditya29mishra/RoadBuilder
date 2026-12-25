// Builds the Vehicles4 art set. Run through tools/art/vehicles4/build.sh.
// Output per vehicle: previews/<id>.png (with wheels), bodies/<id>.png (wheels removed), wheels/<id>_w<i>.png,
// plus wheels_v6.json (same schema as wheels_v4.json) and contact_sheet.png (outside the project).
import AppKit

struct Wheel { let x, y, r: CGFloat; let kind: WheelKind }
struct Vehicle { let slug: String; let width: CGFloat; let length: CGFloat; let wheels: [Wheel]; let draw: () -> Void; var id: String { "vehicle-" + slug } }
func W(_ x: CGFloat, _ r: CGFloat, _ kind: WheelKind, y: CGFloat? = nil) -> Wheel { Wheel(x: x, y: y ?? r, r: r, kind: kind) }
func pair(_ a: CGFloat, _ b: CGFloat, _ r: CGFloat, _ k: WheelKind) -> [Wheel] { [W(a, r, k), W(b, r, k)] }

let silver = RGB(176, 186, 204), gunmetal = RGB(96, 104, 122)
let vehicles: [Vehicle] = [
    Vehicle(slug: "car", width: 2.55, length: 4.2, wheels: pair(0.85, 3.45, 0.35, .alloy(5, silver, RGB(70, 190, 62))), draw: drawCar),
    Vehicle(slug: "dune-buggy", width: 2.2, length: 3.4, wheels: [W(0.65, 0.45, .offroad(RGB(80, 150, 230))), W(2.85, 0.38, .offroad(RGB(80, 150, 230)))], draw: drawDune),
    Vehicle(slug: "golf-cart", width: 2.0, length: 2.6, wheels: pair(0.50, 2.10, 0.27, .small(RGB(224, 230, 238))), draw: drawGolf),
    Vehicle(slug: "police-car", width: 2.7, length: 4.8, wheels: pair(1.0, 3.85, 0.37, .hubcap(RGB(104, 112, 132))), draw: drawPolice),
    Vehicle(slug: "race-car", width: 2.7, length: 4.8, wheels: [W(0.95, 0.39, .alloy(6, RGB(96, 104, 126), RGB(255, 204, 40))), W(3.95, 0.36, .alloy(6, RGB(96, 104, 126), RGB(255, 204, 40)))], draw: drawRace),
    Vehicle(slug: "sports-car", width: 2.65, length: 4.4, wheels: pair(0.95, 3.5, 0.36, .alloy(7, RGB(160, 168, 190), RGB(132, 62, 206))), draw: drawSports),
    Vehicle(slug: "taxi", width: 2.7, length: 4.8, wheels: pair(1.0, 3.85, 0.37, .hubcap(RGB(188, 196, 212))), draw: drawTaxi),
    Vehicle(slug: "tuk-tuk", width: 2.1, length: 2.7, wheels: [W(0.55, 0.28, .small(RGB(250, 196, 30))), W(2.30, 0.26, .small(RGB(250, 196, 30)))], draw: drawTukTuk),
    Vehicle(slug: "bus", width: 3.0, length: 7.4, wheels: pair(1.60, 5.85, 0.55, .truck(RGB(190, 198, 214))), draw: drawBus),
    Vehicle(slug: "camper", width: 2.8, length: 5.2, wheels: pair(1.20, 4.15, 0.40, .hubcap(RGB(240, 228, 198))), draw: drawCamper),
    Vehicle(slug: "fire-truck", width: 3.0, length: 6.8, wheels: pair(1.50, 5.35, 0.55, .truck(RGB(200, 50, 50))), draw: drawFireTruck),
    Vehicle(slug: "monster-truck", width: 2.86, length: 5.0, wheels: pair(1.05, 3.95, 0.82, .offroad(RGB(244, 130, 34))), draw: drawMonster),
    Vehicle(slug: "pickup", width: 2.9, length: 5.3, wheels: pair(1.15, 4.20, 0.43, .alloy(6, RGB(168, 178, 198), RGB(36, 92, 214))), draw: drawPickup),
    Vehicle(slug: "semi-truck", width: 3.0, length: 8.2, wheels: [W(1.0, 0.52, .truck(RGB(180, 188, 206))), W(2.24, 0.52, .truck(RGB(180, 188, 206))), W(6.95, 0.52, .truck(RGB(180, 188, 206)))], draw: drawSemi),
    Vehicle(slug: "tank", width: 2.8, length: 6.4, wheels: [], draw: drawTank),
    Vehicle(slug: "tractor", width: 2.3, length: 3.9, wheels: [W(1.0, 0.90, .tractor(RGB(250, 200, 36))), W(3.35, 0.50, .tractor(RGB(250, 200, 36)))], draw: drawTractor),
    Vehicle(slug: "bicycle", width: 1.7, length: 1.9, wheels: pair(0.36, 1.54, 0.36, .bicycle(RGB(222, 44, 44))), draw: drawBicycle),
    Vehicle(slug: "motorcycle", width: 2.0, length: 2.2, wheels: [W(0.38, 0.35, .moto(RGB(36, 100, 220))), W(1.80, 0.37, .moto(RGB(36, 100, 220)))], draw: drawMotorcycle),
    Vehicle(slug: "quad-atv", width: 2.1, length: 2.15, wheels: pair(0.43, 1.72, 0.36, .offroad(RGB(220, 50, 46))), draw: drawQuad),
    Vehicle(slug: "scooter", width: 1.7, length: 1.9, wheels: pair(0.34, 1.62, 0.23, .small(RGB(250, 236, 210))), draw: drawScooter),
    Vehicle(slug: "sled", width: 2.1, length: 1.75, wheels: [], draw: drawSled),
    Vehicle(slug: "snowboard", width: 2.0, length: 1.9, wheels: [], draw: drawSnowboard),
    Vehicle(slug: "snowmobile", width: 2.7, length: 3.0, wheels: [], draw: drawSnowmobile),
    Vehicle(slug: "toboggan", width: 2.4, length: 2.25, wheels: [], draw: drawToboggan),
    Vehicle(slug: "handcar", width: 2.05, length: 2.35, wheels: pair(0.52, 1.88, 0.26, .rail), draw: drawHandcar),
    Vehicle(slug: "moon-rover", width: 2.35, length: 3.1, wheels: pair(0.55, 2.57, 0.43, .mesh), draw: drawMoonRover),
    Vehicle(slug: "shopping-cart", width: 1.6, length: 1.4, wheels: pair(0.35, 1.20, 0.15, .caster), draw: drawCart),
]

// ---------------------------------------------------------------- rendering
func bitmap(_ w: Int, _ h: Int) -> CGContext { CGContext(data: nil, width: w, height: h, bitsPerComponent: 8, bytesPerRow: w*4, space: srgb, bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue)! }
func save(_ c: CGContext, _ path: String) { try! NSBitmapImageRep(cgImage: c.makeImage()!).representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: path)) }
func scene(_ c: CGContext, _ v: Vehicle, _ ppm: CGFloat, _ ox: CGFloat, _ oy: CGFloat, wheels: Bool) {
    g = c; ol = v.length * 0.0062
    c.saveGState(); c.translateBy(x: ox, y: oy); c.scaleBy(x: ppm, y: ppm); c.interpolationQuality = .high
    v.draw()
    if wheels { for w in v.wheels { c.saveGState(); c.translateBy(x: w.x, y: w.y); drawWheel(w.kind, w.r); c.restoreGState() } }
    c.restoreGState()
}
/// Horizontal extent and top of the art in metres. The bottom of the canvas is always the ground (y = 0).
func extent(_ v: Vehicle) -> (minX: CGFloat, maxX: CGFloat, top: CGFloat) {
    let ppm: CGFloat = 160, ox: CGFloat = 1.0, oy: CGFloat = 0.5
    let w = Int((v.length + 2.5)*ppm), h = Int(5.5*ppm), c = bitmap(w, h)
    scene(c, v, ppm, ox*ppm, oy*ppm, wheels: true)
    let d = c.data!.assumingMemoryBound(to: UInt8.self)
    var x0 = w, x1 = 0, top = h
    for row in 0..<h { for col in 0..<w where d[(row*w + col)*4 + 3] > 24 { x0 = min(x0, col); x1 = max(x1, col); top = min(top, row) } }
    precondition(x0 > 0 && x1 < w - 1 && top > 0, v.slug + " touches the measuring canvas")
    return (CGFloat(x0)/ppm - ox, CGFloat(x1 + 1)/ppm - ox, CGFloat(h - top)/ppm - oy)
}

let out = CommandLine.arguments[1], sheetPath = CommandLine.arguments[2]
let only = CommandLine.arguments.count > 3 ? Set(CommandLine.arguments[3].split(separator: ",").map(String.init)) : []
for d in ["previews", "bodies", "wheels"] { try! FileManager.default.createDirectory(atPath: out + "/" + d, withIntermediateDirectories: true) }

let margin: CGFloat = 4
var json: [String] = []
var cards: [(Vehicle, CGImage, CGFloat)] = []
for v in vehicles {
    let e = extent(v)
    let cw = Int((v.width*300).rounded())
    let ppm = (CGFloat(cw) - 2*margin)/(e.maxX - e.minX)
    let ch = Int((e.top*ppm + 2*margin).rounded(.up))
    let ox = margin - e.minX*ppm, oy = margin
    let full = bitmap(cw, ch); scene(full, v, ppm, ox, oy, wheels: true)
    cards.append((v, full.makeImage()!, CGFloat(cw)))
    if !only.isEmpty && !only.contains(v.slug) { continue }
    save(full, "\(out)/previews/\(v.id).png")
    let body = bitmap(cw, ch); scene(body, v, ppm, ox, oy, wheels: false); save(body, "\(out)/bodies/\(v.id).png")
    var rows: [String] = []
    let k = v.width/CGFloat(cw)
    for (i, w) in v.wheels.enumerated() {
        let rp = w.r*ppm, size = Int(rp.rounded(.up))*2 + 4
        let c = bitmap(size, size); g = c; c.translateBy(x: CGFloat(size)/2, y: CGFloat(size)/2); c.scaleBy(x: ppm, y: ppm); drawWheel(w.kind, w.r)
        save(c, "\(out)/wheels/\(v.id)_w\(i).png")
        let cx = ox + w.x*ppm, cy = CGFloat(ch) - (oy + w.y*ppm)
        rows.append(String(format: "   {\"cx\": %0.2f, \"cy\": %0.2f, \"r\": %0.2f, \"size\": %d, \"worldX\": %0.4f, \"worldY\": %0.4f, \"worldR\": %0.4f}",
                           Double(cx), Double(cy), Double(rp), size, Double((cx - CGFloat(cw)/2)*k), Double((CGFloat(ch)/2 - cy)*k), Double(rp*k)))
    }
    json.append(String(format: " \"%@\": {\n  \"canvasW\": %d, \"canvasH\": %d, \"S\": 1, \"widthUnits\": %0.4f, \"changed\": true,\n  \"wheels\": [\n%@\n  ]\n }",
                       v.id, cw, ch, Double(v.width), rows.joined(separator: ",\n")))
    print(String(format: "%-16@ canvas %4dx%-4d world %0.2f x %0.2f  wheel r %@", v.slug as NSString, cw, ch, Double(v.width), Double(v.width*CGFloat(ch)/CGFloat(cw)),
                 v.wheels.map { String(format: "%0.3f", Double($0.r*ppm*k)) }.joined(separator: " ") as NSString))
}
if only.isEmpty { try! ("{\n" + json.joined(separator: ",\n") + "\n}\n").write(toFile: out + "/wheels_v6.json", atomically: true, encoding: .utf8) }

// contact sheet: every vehicle at the same pixels per world unit on a game-like backdrop
let cols = 4, cellW = 960, cellH = 620, rows = (vehicles.count + cols - 1)/cols
let sheet = bitmap(cols*cellW, rows*cellH)
for (i, (v, img, _)) in cards.filter({ only.isEmpty || only.contains($0.0.slug) }).enumerated() {
    let x = CGFloat((i % cols)*cellW), y = CGFloat((rows - 1 - i/cols)*cellH)
    g = sheet
    vgrad(box(x, y, CGFloat(cellW), CGFloat(cellH)), [(0, RGB(168, 212, 248)), (1, RGB(228, 242, 252))])
    fill(box(x, y, CGFloat(cellW), 80), RGB(150, 100, 58)); fill(box(x, y + 68, CGFloat(cellW), 12), RGB(204, 150, 90))
    stroke(box(x, y, CGFloat(cellW), CGFloat(cellH)), RGB(40, 50, 70), 3)
    let s: CGFloat = 1.0, w = CGFloat(img.width)*s, h = CGFloat(img.height)*s
    sheet.draw(img, in: CGRect(x: x + (CGFloat(cellW) - w)/2, y: y + 76, width: w, height: h))
    text(v.slug, x + 24, y + CGFloat(cellH) - 34, 32, RGB(24, 34, 56), center: false)
}
save(sheet, sheetPath)
