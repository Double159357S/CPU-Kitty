struct Sample {
    var cpu = 0, ram = 0, pulse = 0
    var offline = false, low = false
}

struct Behavior {
    private(set) var sample = Sample()
    private(set) var heat = 0
    private var peak = 0, event = 0, first = 0
    private var expiry = 0.0
    private var start: Double?, recovery: Double?
    private let limits = [0,50,70,85,95]

    mutating func update(_ s: Sample, at t: Double) {
        sample = s
        while heat < 4 && s.cpu >= limits[heat+1] { heat += 1 }
        while heat > 0 && s.cpu < limits[heat]-4 { heat -= 1 }
        guard t >= 5 else { return }
        if heat > 0 {
            recovery = nil
            if start == nil { start = t }
            peak = max(peak, heat)
        } else if let began = start {
            if peak == 4 || t-began >= 2 {
                first = peak == 4 ? 25 : peak == 3 ? 26 : 28
                recovery = t
            }
            peak = 0
            start = nil
        }
        if s.offline && event == 8 { expiry = 0 }
        if s.pulse != 0 { event = s.pulse; expiry = t+3 }
    }

    func mode(_ t: Double, idle: Double = 0, roam: Bool = true) -> Int {
        if t < 5 { return 0 }
        if sample.cpu >= 99 { return 4 }
        if heat >= 3 { return 3 }
        if t < expiry { return event }
        if sample.offline { return 7 }
        if sample.low { return 9 }
        if heat > 0 { return heat == 1 ? 2 : 3 }
        if sample.ram >= 85 { return 5 }
        if let began = recovery {
            var elapsed = t-began
            for pose in first...29 {
                let duration = [1.7,1.45,1.4,1.15,1.1][pose-25]
                if elapsed < duration { return pose }
                elapsed -= duration
            }
        }
        if idle >= 120 { return 24 }
        if idle >= 60 { return 14 }
        if idle >= 20 { return roam ? 16 : 1 }
        return sample.cpu >= 25 ? 15 : 1
    }
}
