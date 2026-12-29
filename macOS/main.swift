import AppKit

final class Panel: NSPanel {
    override var canBecomeKey: Bool { false }
    required init?(coder: NSCoder) { fatalError("No storyboard") }
    init(_ view:NSView) {
        super.init(contentRect:view.frame,styleMask:[.borderless,.nonactivatingPanel],backing:.buffered,defer:false)
        isOpaque = false
        hasShadow = false
        backgroundColor = .clear
        level = .floating
        hidesOnDeactivate = false
        collectionBehavior = [.canJoinAllSpaces,.fullScreenAuxiliary]
        contentView = view
        isReleasedWhenClosed = false
    }
}

final class Desktop: NSObject, NSApplicationDelegate, NSMenuDelegate {
    private let cat = CatView(frame:NSRect(x:0,y:0,width:216,height:297))
    private let weather = Weather(frame:NSRect(x:0,y:0,width:1,height:1))
    private lazy var pet = Panel(cat)
    private lazy var sky = Panel(weather)
    private let sensors = Sensors()
    private let prefs = UserDefaults.standard
    private let menu = NSMenu()
    private var item: NSStatusItem?
    private var timer: Timer?
    private var brain = Behavior()
    private var epoch = 0.0, last = 0.0, nextSample = 0.0, start = 0.0
    private var jump = -2.0, pause = 0.0, closing: Double?
    private var scale = 3, roam = true, tracking = false
    private var direction = -1
    private var left: CGFloat = 0
    private var now: Double { ProcessInfo.processInfo.systemUptime-epoch }
    private var area: CGRect { (pet.screen ?? NSScreen.main ?? NSScreen.screens[0]).visibleFrame }

    func applicationDidFinishLaunching(_ notification: Notification) {
        prefs.register(defaults:["roam":true,"scale":3])
        roam = prefs.bool(forKey:"roam")
        scale = max(2,min(5,prefs.integer(forKey:"scale")))
        let screen = NSScreen.main!.visibleFrame
        var pos = CGPoint(x:screen.maxX-300,y:screen.minY)
        if prefs.object(forKey:"x") != nil {
            let saved = CGPoint(x:prefs.double(forKey:"x"),y:prefs.double(forKey:"y"))
            if NSScreen.screens.contains(where:{$0.visibleFrame.contains(saved)}) { pos = saved }
        }
        pet.setFrame(CGRect(origin:pos,size:CGSize(width:72*scale,height:99*scale)),display:false)
        constrain()
        sky.ignoresMouseEvents = true
        menu.delegate = self
        cat.menu = menu
        item = NSStatusBar.system.statusItem(withLength:NSStatusItem.variableLength)
        item?.button?.title = "🐾"
        item?.menu = menu
        cat.onDrop = { [weak self] in self?.constrain(); self?.save() }
        cat.onClick = { [weak self] in
            guard let s = self, s.cat.pose == 1 else { return }
            s.jump = s.now
        }
        epoch = ProcessInfo.processInfo.systemUptime
        pet.orderFrontRegardless()
        tick()
        let clock = Timer(timeInterval:1/60.0,repeats:true) { [weak self] _ in self?.tick() }
        timer = clock
        RunLoop.main.add(clock,forMode:.common)
    }
    func constrain() {
        let a = area, f = pet.frame
        left = max(a.minX,min(a.maxX-f.width,f.minX))
        pet.setFrameOrigin(CGPoint(x:left,y:max(a.minY,min(a.maxY-f.height,f.minY))))
    }
    func save() {
        prefs.set(pet.frame.minX,forKey:"x")
        prefs.set(pet.frame.minY,forKey:"y")
        prefs.set(scale,forKey:"scale")
        prefs.set(roam,forKey:"roam")
    }
    func menuWillOpen(_ menu:NSMenu) { tracking = true }
    func menuDidClose(_ menu:NSMenu) { tracking = false }
    func menuNeedsUpdate(_ menu:NSMenu) {
        menu.removeAllItems()
        let s = brain.sample
        menu.addItem(withTitle:"CPU \(s.cpu)%   RAM \(s.ram)%   网络 "+sensors.network,action:nil,keyEquivalent:"")
        menu.addItem(.separator())
        func add(_ title:String,_ tag:Int,_ checked:Bool=false) {
            let option = menu.addItem(withTitle:title,action:#selector(Desktop.choose(_:)),keyEquivalent:"")
            option.target = self
            option.tag = tag
            option.state = checked ? .on:.off
        }
        add("沿屏幕底边散步",1,roam)
        for n in 2...5 { add("大小 \(n)×",n,scale==n) }
        menu.addItem(.separator())
        add("下班退出",0)
    }
    @objc func choose(_ option:NSMenuItem) {
        switch option.tag {
        case 0: closing = now
        case 1: roam.toggle()
        default:
            scale = option.tag
            pet.setContentSize(CGSize(width:72*scale,height:99*scale))
            constrain()
        }
        save()
    }
    func tick() {
        let t = now
        if t >= nextSample {
            brain.update(sensors.read(),at:t)
            nextSample = t+1
        }
        let inputs: [CGEventType] = [.keyDown,.flagsChanged,.mouseMoved,.leftMouseDown,.rightMouseDown,.otherMouseDown,.scrollWheel,.leftMouseDragged,.rightMouseDragged]
        let idle = inputs.map { CGEventSource.secondsSinceLastEventType(.combinedSessionState,eventType:$0) }.min() ?? 0
        var m = brain.mode(t,idle:idle,roam:roam)
        cat.lift = 0
        if let quit = closing {
            if t-quit>1.36 { NSApp.terminate(nil); return }
            m = 13
        } else if m == 1 && t-jump<0.96 {
            let u = (t-jump)/0.96
            m = u<0.15 || u>0.85 ? 22:23
            cat.lift = max(0,92*(1-pow((u-0.5)/0.35,2)))
        }
        let changed = cat.pose != m
        if !changed && !cat.dragging && t-last < (m==16 ? 0.014:0.032) { return }
        if changed { start = t; left = pet.frame.minX }
        let a = area
        if m == 16 && !tracking && !cat.dragging && t>=pause {
            left += CGFloat(direction*(32+scale*8))*CGFloat(min(0.045,t-last))
            if left<=a.minX || left+pet.frame.width>=a.maxX {
                left = min(a.maxX-pet.frame.width,max(a.minX,left))
                direction = left<=a.minX ? 1:-1
                pause = t+0.45
            }
            pet.setFrameOrigin(CGPoint(x:left.rounded(),y:a.minY))
        }
        last = t
        cat.direction = direction
        cat.pose = m
        cat.cpu = brain.sample.cpu
        cat.heat = brain.heat
        cat.elapsed = t-start
        cat.mirror = pet.frame.midX>a.midX
        if (2...4).contains(m) {
            let z = CGFloat(scale)/4
            let sign: CGFloat = cat.mirror ? -1.0:1.0
            let x = pet.frame.midX+sign*83*z
            let y = pet.frame.maxY-(96+(m==4 ? 136.0:151.0))*z
            let dx: CGFloat = a.midX-x, dy: CGFloat = a.midY-y
            cat.angle = atan2(-dy,sign*dx)
            let reach = min(hypot(dx,dy),CGFloat(m==4 ? 47:m==2 ? 31:43)*z)
            weather.outlet = CGPoint(x:x-a.minX+sign*reach*cos(cat.angle),y:y-a.minY-reach*sin(cat.angle))
            weather.fire = m==4
            weather.level = brain.heat
            weather.time = t
            if sky.frame != a { sky.setFrame(a,display:false) }
            if !sky.isVisible { sky.orderFrontRegardless() }
            weather.needsDisplay = true
        } else if sky.isVisible { sky.orderOut(nil) }
        cat.needsDisplay = true
    }
}
let app = NSApplication.shared
let desktop = Desktop()
app.setActivationPolicy(.accessory)
app.delegate = desktop
app.run()
