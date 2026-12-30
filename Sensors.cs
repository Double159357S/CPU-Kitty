using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

class Sensors {
    [DllImport("kernel32")] static extern bool GetSystemTimes(out long idle,out long kernel,out long user);
    [StructLayout(LayoutKind.Sequential)] struct Memory {
        public uint size,load;
        public ulong total,free,page,pageFree,virtualTotal,virtualFree,extended;
    }
    [DllImport("kernel32")] static extern bool GlobalMemoryStatusEx(ref Memory m);
    [DllImport("user32")] static extern uint GetClipboardSequenceNumber();
    [DllImport("shell32.dll",CharSet=CharSet.Unicode)] static extern int SHQueryRecycleBin(string root,ref Trash info);
    [StructLayout(LayoutKind.Sequential,Pack=1)] struct Trash {public int size; public long bytes,count;}
    long idle,total,items=-1;
    uint clipboard=GetClipboardSequenceNumber();
    readonly Connection connection=new Connection();
    bool? plug;
    readonly CpuUtility utility=new CpuUtility();
    public bool usingUtility;
    public int cpu,ram;
    [StructLayout(LayoutKind.Sequential)] struct Input {public uint size,time;}
    [DllImport("user32")] static extern bool GetLastInputInfo(ref Input info);
    public static uint IdleMilliseconds(){
        Input input=new Input{size=8};
        return GetLastInputInfo(ref input)?unchecked((uint)Environment.TickCount-input.time):0;
    }
    public Sample Read(){
        long i,k,u;
        if(GetSystemTimes(out i,out k,out u)){
            long delta=k+u-total;
            if(total>0 && delta>0) cpu=(int)Math.Min(100,Math.Max(0,100*(delta-i+idle)/delta));
            idle=i; total=k+u;
        }
        int? measured=utility.Read();
        usingUtility=measured.HasValue;
        cpu=measured??cpu;
        Memory m=new Memory();m.size=(uint)Marshal.SizeOf(m);
        if(GlobalMemoryStatusEx(ref m))ram=(int)m.load;
        var power=SystemInformation.PowerStatus;
        bool ac=power.PowerLineStatus==PowerLineStatus.Online;
        bool charge=plug==false && ac;
        plug=ac;
        uint seq=GetClipboardSequenceNumber();bool copied=seq!=clipboard;clipboard=seq;
        Trash t=new Trash();t.size=Marshal.SizeOf(t);
        bool empty=false;
        if(SHQueryRecycleBin(null,ref t)==0){empty=items>0 && t.count==0;items=t.count;}
        var sample=new Sample{cpu=cpu,ram=ram,quiet=IdleMilliseconds(),
            low=power.PowerLineStatus==PowerLineStatus.Offline && power.BatteryLifePercent<=.2f && power.BatteryLifePercent>=0,
            pulse=empty?12:0};
        connection.Apply(ref sample,Connection.Read());
        if(sample.pulse==0)sample.pulse=charge?10:copied?11:0;
        return sample;
    }
}



