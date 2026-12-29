import AppKit

let captions = ["到岗啦！","喝一小口～","呼呼呼～","胡须飞啦！","灭火喵出动","箱子压喵啦","","网跑哪啦？","又连上啦","蹬蹬蹬！","来电啦！","一变二！","","下班喽～","眯一小会","沙沙…喂？","巡逻去～","","","","","","蹲好啦","咻～","呼噜呼噜…","累扁啦…","擦擦汗～","咕咚咕咚","呼…凉快啦","搞定喵！"]

final class CatView: NSView {
    override var isFlipped: Bool { true }
    override func acceptsFirstMouse(for event: NSEvent?) -> Bool { true }
    var down = CGPoint.zero, origin = CGPoint.zero
    var moved = false
    var onClick: (() -> Void)?
    var onDrop: (() -> Void)?
    var dragging = false
    var pose = 0, heat = 0, cpu = 0, direction = -1
    var elapsed = 0.0, lift = 0.0
    var angle: CGFloat = 0
    var mirror = false
    let sheets: [NSImage] = ["kitty","walk","sip","cooling","tools"].map {
        guard let url = Bundle.main.url(forResource:$0,withExtension:"png"),
              let img = NSImage(contentsOf:url), let rep = img.representations.first else {
            fatalError("Missing sprite sheet: " + $0)
        }
        img.size = NSSize(width:rep.pixelsWide,height:rep.pixelsHigh)
        return img
    }

    override func mouseDown(with event:NSEvent) {
        down = NSEvent.mouseLocation
        origin = window!.frame.origin
        dragging = true
        moved = false
    }
    override func mouseDragged(with event:NSEvent) {
        let pos = NSEvent.mouseLocation
        let dx = pos.x-down.x, dy = pos.y-down.y
        if abs(dx)+abs(dy) > 4 { moved = true }
        if moved { window?.setFrameOrigin(CGPoint(x:origin.x+dx,y:origin.y+dy)) }
    }
    override func mouseUp(with event:NSEvent) {
        dragging = false
        if moved { onDrop?() } else { onClick?() }
    }

    func sprite(_ sheet:Int,_ x:Int,_ y:Int,_ w:Int,_ h:Int,_ dest:CGRect) {
        let image = sheets[sheet]
        let src = CGRect(x:CGFloat(x),y:image.size.height-CGFloat(y+h),width:CGFloat(w),height:CGFloat(h))
        image.draw(in:dest,from:src,operation:.sourceOver,fraction:1,respectFlipped:true,hints:nil)
    }

    func tool(_ g:CGContext) {
        let fire = pose == 4
        let i = fire ? (elapsed.truncatingRemainder(dividingBy:1.2)<0.32 ? 4:5) : max(0,heat-1)
        sprite(4,[0,419,838,0,435,870][i],i<3 ? 0:400,fire ? 404:410,398,
               fire ? CGRect(x:0,y:22,width:242,height:238) : CGRect(x:-17,y:22,width:236,height:238))
        if !fire {
            g.setStrokeColor(NSColor.darkGray.cgColor)
            g.setLineWidth(9)
            g.move(to:CGPoint(x:190,y:166))
            g.addLine(to:CGPoint(x:227,y:151))
            g.strokePath()
        }
        g.translateBy(x:227,y:fire ? 136:151)
        g.rotate(by:angle)
        if fire { sprite(4,925,892,315,196,CGRect(x:-3,y:-14,width:51,height:28)); return }
        if heat == 1 { sprite(4,73,840,278,311,CGRect(x:-40,y:-39,width:73,height:78)) }
        else { sprite(4,450,805,373,382,CGRect(x:-48,y:-49,width:94,height:98)) }
        g.translateBy(x:16,y:0)
        g.scaleBy(x:0.53,y:1)
        g.rotate(by:elapsed*Double(heat+1)*3)
        g.setStrokeColor(NSColor.white.withAlphaComponent(0.6).cgColor)
        g.setLineWidth(2)
        for j in 0..<3 {
            let a = CGFloat(j)*2.094
            g.addArc(center:.zero,radius:heat == 1 ? 27:35,startAngle:a,endAngle:a+0.95,clockwise:false)
            g.strokePath()
        }
    }

    override func draw(_ dirtyRect:NSRect) {
        guard let g = NSGraphicsContext.current?.cgContext else { return }
        g.clear(bounds)
        let z = bounds.width/288
        g.scaleBy(x:z,y:z)
        g.translateBy(x:0,y:96)
        NSGraphicsContext.current?.imageInterpolation = .high
        g.saveGState()
        g.translateBy(x:0,y:CGFloat(-lift))
        let walk = pose == 16
        if (walk && direction<0) || (mirror && ((2...4).contains(pose) || pose>=25)) {
            g.translateBy(x:288,y:0)
            g.scaleBy(x:-1,y:1)
        }
        let box = CGRect(x:16,y:5+sin(elapsed*2),width:256,height:256)
        switch pose {
        case 1,14:
            let ms = Int(elapsed*1000)%5200
            let marks = [0,220,287,354,421,488,555,622,702,790,871,960,1340,1520,1590,1660,1730,1820,2060,2270]
            let k = marks.lastIndex(where:{$0<=ms}) ?? 0
            let i = pose == 14 ? 14 : [0,1,2,3,4,5,6,7,8,9,10,11,12,10,9,8,13,14,15,0][k]
            sprite(2,[174,476,778,1080][i%4]-150,[155,470,785,1101][i/4]-153,300,306,CGRect(x:19,y:4,width:251,height:256))
        case 2...4: tool(g)
        case 16:
            let i = Int(elapsed/0.215)%4
            sprite(1,[0,416,3,838][i],[0,2,415,417][i],414,414,CGRect(x:16,y:5,width:256,height:256))
        case 22...24:
            let i = pose-22
            let w = Int(sheets[1].size.width)/3, h = Int(sheets[1].size.height)/3
            sprite(1,i*w,2*h,w,h,box.offsetBy(dx:0,dy:i==2 ? 28:0))
        case 25...29:
            let i = pose-21
            let w = Int(sheets[3].size.width)/3, h = Int(sheets[3].size.height)/3
            sprite(3,i%3*w,i/3*h,w,h,box)
        default:
            let rows = [0,314,624,937,1254], r = pose/4
            let w = Int(sheets[0].size.width)/4
            sprite(0,pose%4*w,rows[r],w,rows[r+1]-rows[r],box)
        }
        g.restoreGState()
        let line = pose == 3 && heat == 3 ? "滴答滴答～" : pose == 3 && heat == 4 ? "雪落鼻尖啦" : captions[pose]
        let text = (pose == 0 ? line : "CPU \(cpu)%  "+line) as NSString
        let attrs: [NSAttributedString.Key:Any] = [.font:NSFont.boldSystemFont(ofSize:15),.foregroundColor:NSColor.white]
        NSColor(calibratedRed:0.09,green:0.15,blue:0.25,alpha:0.95).setFill()
        NSBezierPath(roundedRect:CGRect(x:52,y:264,width:184,height:30),xRadius:15,yRadius:15).fill()
        text.draw(at:CGPoint(x:144-text.size(withAttributes:attrs).width/2,y:269),withAttributes:attrs)
    }
}
