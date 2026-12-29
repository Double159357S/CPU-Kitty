@main struct Checks {
    static func main() {
        var b = Behavior()
        precondition(b.mode(4.999) == 0 && b.mode(5) == 1)
        for (cpu, level) in [(49,0),(50,1),(70,2),(85,3),(95,4),(91,4),(90,3),(80,2),(65,1),(45,0)] {
            b.update(Sample(cpu: cpu), at: 6)
            precondition(b.heat == level)
        }
        precondition(b.mode(6) == 25 && b.mode(13) == 1)
        b.update(Sample(cpu: 100), at: 14)
        precondition(b.mode(14) == 4)
        b = Behavior()
        for (s,m) in [(Sample(cpu:25),15),(Sample(ram:85),5),(Sample(low:true),9),(Sample(offline:true),7)] {
            b.update(s, at: 20)
            precondition(b.mode(20) == m)
        }
        for p in [8,10,11] {
            b.update(Sample(pulse:p), at: 30)
            precondition(b.mode(32) == p && b.mode(33) == 1)
        }
        precondition(b.mode(34,idle:20) == 16 && b.mode(34,idle:20,roam:false) == 1)
        precondition(b.mode(34,idle:60) == 14 && b.mode(34,idle:120) == 24)
        print("Behavior checks passed")
    }
}
