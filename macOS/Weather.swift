import AppKit

final class Weather: NSView {
    var level = 0, fire = false
    var outlet = CGPoint.zero
    var time = 0.0
    override func draw(_ rect:NSRect) {
        guard let g = NSGraphicsContext.current?.cgContext else { return }
        g.clear(bounds)
        let cx = Double(bounds.midX), cy = Double(bounds.midY)
        let dx = cx-Double(outlet.x), dy = cy-Double(outlet.y)
        let distance = hypot(dx,dy)
        g.saveGState()
        g.translateBy(x:outlet.x,y:outlet.y)
        g.rotate(by:atan2(dy,dx))
        if fire {
            for i in 0..<94 {
                let t = (time*1.25+Double(i)*0.618).truncatingRemainder(dividingBy:1)
                let y = sin(Double(i)*13.7)*t*26
                let d = 3+17*t
                g.setFillColor(NSColor.white.withAlphaComponent(0.85-0.55*t).cgColor)
                g.fillEllipse(in:CGRect(x:distance*t-d/2,y:y-d/2,width:d,height:d))
            }
        } else {
            g.setLineWidth(1.5+Double(level)*0.55)
            for i in 0..<(4*level+4) {
                let t = (time/(2.4-Double(level)*0.43)+Double(i)*0.317).truncatingRemainder(dividingBy:1)
                let len = min(68,distance*0.15)
                let x = t*(distance-len), y = Double(i%5-2)*(6+13*t)
                g.setStrokeColor(NSColor.cyan.withAlphaComponent(0.75*sin(t*Double.pi)).cgColor)
                g.move(to:CGPoint(x:x,y:y))
                g.addCurve(to:CGPoint(x:x+len,y:y),control1:CGPoint(x:x+len*0.4,y:y-9),control2:CGPoint(x:x+len*0.6,y:y+8))
                g.strokePath()
            }
        }
        g.restoreGState()
        guard level>=3 else { return }
        let r = min(300,min(cx,cy)*0.72)
        let rain = level == 3
        g.setStrokeColor((rain ? NSColor.systemBlue:NSColor.white).withAlphaComponent(0.82).cgColor)
        g.setLineWidth(2)
        for i in 0..<90 {
            let t = (time/(rain ? 1.1:3.8)+Double(i)*0.359).truncatingRemainder(dividingBy:1)
            let x = cx + r*Double(i*73%97-48)/55 + (rain ? -24*t:18*sin(Double(i)+6*t))
            let y = cy+r*(1-2*t)
            if rain {
                g.move(to:CGPoint(x:x,y:y))
                g.addLine(to:CGPoint(x:x-3,y:y-15))
            } else {
                for j in 0..<3 {
                    let a = Double(j)*Double.pi/3+t
                    let u = 5*cos(a), v = 5*sin(a)
                    g.move(to:CGPoint(x:x-u,y:y-v))
                    g.addLine(to:CGPoint(x:x+u,y:y+v))
                }
            }
            g.strokePath()
        }
    }
}
