import AppKit
import Network
import IOKit.ps

final class Sensors {
    private let monitor = NWPathMonitor()
    private var connected: Bool?
    private var restored = false
    private var clipboard = NSPasteboard.general.changeCount
    private var plugged: Bool?
    private var previous: [UInt32]?
    private var cpu = 0

    init() {
        monitor.pathUpdateHandler = { [weak self] path in
            guard let self = self else { return }
            let up = path.status == .satisfied
            if self.connected == false && up { self.restored = true }
            if !up { self.restored = false }
            self.connected = up
        }
        monitor.start(queue: .main)
    }

    var network: String {
        guard let up = connected else { return "检测中" }
        return up ? "在线" : "离线"
    }

    private func readCPU() {
        var info = host_cpu_load_info_data_t()
        var count = mach_msg_type_number_t(MemoryLayout.size(ofValue: info)/MemoryLayout<integer_t>.stride)
        let capacity = Int(count)
        let result = withUnsafeMutablePointer(to: &info) {
            $0.withMemoryRebound(to: integer_t.self, capacity: capacity) {
                host_statistics(mach_host_self(), HOST_CPU_LOAD_INFO, $0, &count)
            }
        }
        guard result == KERN_SUCCESS else { return }
        let t = info.cpu_ticks
        let ticks: [UInt32] = [t.0,t.1,t.2,t.3]
        defer { previous = ticks }
        guard let old = previous else { return }
        let delta = ticks.indices.map { UInt64(ticks[$0] &- old[$0]) }
        let total = delta.reduce(0,+)
        if total > 0 { cpu = Int((total-delta[2])*100/total) }
    }

    private func memory() -> Int {
        var info = vm_statistics64_data_t()
        var count = mach_msg_type_number_t(MemoryLayout.size(ofValue: info)/MemoryLayout<integer_t>.stride)
        let capacity = Int(count)
        let result = withUnsafeMutablePointer(to: &info) {
            $0.withMemoryRebound(to: integer_t.self, capacity: capacity) {
                host_statistics64(mach_host_self(), HOST_VM_INFO64, $0, &count)
            }
        }
        guard result == KERN_SUCCESS else { return 0 }
        let pages = UInt64(info.active_count) + UInt64(info.wire_count) + UInt64(info.compressor_page_count)
        return min(100,Int(pages * UInt64(vm_page_size) * 100 / ProcessInfo.processInfo.physicalMemory))
    }

    func read() -> Sample {
        readCPU()
        var s = Sample(cpu:cpu, ram:memory(), offline:connected == false)
        let seq = NSPasteboard.general.changeCount
        if seq != clipboard { s.pulse = 11 }
        clipboard = seq
        if let blob = IOPSCopyPowerSourcesInfo()?.takeRetainedValue(),
           let sources = IOPSCopyPowerSourcesList(blob)?.takeRetainedValue() as? [CFTypeRef] {
            for source in sources {
                guard let details = IOPSGetPowerSourceDescription(blob,source)?.takeUnretainedValue() as? [String:Any],
                      let state = details[kIOPSPowerSourceStateKey] as? String,
                      let now = details[kIOPSCurrentCapacityKey] as? Int,
                      let maxValue = details[kIOPSMaxCapacityKey] as? Int, maxValue > 0 else { continue }
                let ac = state == kIOPSACPowerValue
                s.low = !ac && now * 5 <= maxValue
                if plugged == false && ac { s.pulse = 10 }
                plugged = ac
                break
            }
        }
        if restored { s.pulse = 8; restored = false }
        return s
    }
}
