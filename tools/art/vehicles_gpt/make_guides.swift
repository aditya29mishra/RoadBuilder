// Draws the layout guide PNGs from layout.json. Run from the project root after make_prompts.py.
import AppKit
struct Item: Decodable { let file: String; let name: String; let box: [CGFloat]; let ground: CGFloat; let wheels: [[CGFloat]]; let cells: [[CGFloat]]; let parts: [Part]? }
struct Part: Decodable { let r: [CGFloat]; let label: String
    init(from d: Decoder) throws { var c = try d.unkeyedContainer(); var v: [CGFloat] = []; for _ in 0..<4 { v.append(try c.decode(CGFloat.self)) }; r = v; label = try c.decode(String.self) } }
let dir = "Docs/vehicle-art-brief/gpt-sheets/"
let items = try JSONDecoder().decode([Item].self, from: Data(contentsOf: URL(fileURLWithPath: dir + "layout.json")))
for it in items {
    let rep = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: 1536, pixelsHigh: 1024, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true, isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
    NSGraphicsContext.saveGraphicsState()
    NSGraphicsContext.current = NSGraphicsContext(bitmapImageRep: rep)
    NSColor(white: 0.98, alpha: 1).setFill(); NSRect(x: 0, y: 0, width: 1536, height: 1024).fill()
    func circle(_ c: [CGFloat]) -> NSBezierPath { NSBezierPath(ovalIn: NSRect(x: c[0] - c[2], y: 1024 - c[1] - c[2], width: 2 * c[2], height: 2 * c[2])) }
    func text(_ s: String, _ x: CGFloat, _ y: CGFloat, _ size: CGFloat) {
        let a = NSAttributedString(string: s, attributes: [.font: NSFont.boldSystemFont(ofSize: size), .foregroundColor: NSColor.darkGray])
        a.draw(at: NSPoint(x: x - a.size().width / 2, y: 1024 - y - a.size().height / 2))
    }
    for q in it.parts ?? [] {
        let p = NSBezierPath(rect: NSRect(x: q.r[0], y: 1024 - q.r[1] - q.r[3], width: q.r[2], height: q.r[3]))
        NSColor(red: 0.86, green: 0.92, blue: 1, alpha: 1).setFill(); p.fill(); NSColor.systemBlue.setStroke(); p.lineWidth = 4; p.stroke()
        text(q.label, q.r[0] + q.r[2] / 2, q.r[1] + q.r[3] / 2, min(40, q.r[2] / 7))
    }
    if it.parts == nil {
    let b = NSBezierPath(rect: NSRect(x: it.box[0], y: 1024 - it.box[1] - it.box[3], width: it.box[2], height: it.box[3]))
    NSColor(red: 0.86, green: 0.92, blue: 1, alpha: 1).setFill(); b.fill()
    NSColor.systemBlue.setStroke(); b.lineWidth = 4; b.stroke()
    for w in it.wheels {
        let p = circle(w); NSColor.white.setFill(); p.fill()
        NSColor.systemRed.setStroke(); p.lineWidth = 4; p.setLineDash([14, 10], count: 2, phase: 0); p.stroke()
        text("EMPTY", w[0], w[1], max(16, w[2] * 0.36))
    }
    for (i, c) in it.cells.enumerated() {
        let p = circle(c); NSColor(white: 0.75, alpha: 1).setFill(); p.fill(); NSColor.black.setStroke(); p.lineWidth = 4; p.stroke()
        text(it.cells.count == 1 ? "WHEEL" : (i == 0 ? "REAR" : "FRONT"), c[0], c[1], 44)
    }
    text((it.wheels.isEmpty ? "WHOLE VEHICLE, NO DRIVER" : "BODY, NO WHEELS, NO DRIVER") + "  FACES RIGHT \u{2192}", it.box[0] + it.box[2] / 2, it.box[1] + it.box[3] * 0.3, min(44, it.box[2] / 24))
    }
    NSGraphicsContext.restoreGraphicsState()
    try rep.representation(using: .png, properties: [:])!.write(to: URL(fileURLWithPath: dir + "guides/" + it.file + ".png"))
}
print(items.count, "guides")
