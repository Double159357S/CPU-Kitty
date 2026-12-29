using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using System.Collections.Generic;
using System.Diagnostics;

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
    Dictionary<string,long> last=new Dictionary<string,long>();
    Stopwatch clock=Stopwatch.StartNew();
    bool? online,plug;
    public int cpu,ram;
    public double speed;
    public string Read(){
        long i,k,u;
        if(GetSystemTimes(out i,out k,out u)){
            long delta=k+u-total;
            if(total>0 && delta>0) cpu=(int)Math.Min(100,Math.Max(0,100-100*(i-idle)/delta));
            idle=i; total=k+u;
        }
        Memory m=new Memory();m.size=(uint)Marshal.SizeOf(m);
        if(GlobalMemoryStatusEx(ref m))ram=(int)m.load;
        long bytes=0;
        bool net=NetworkInterface.GetIsNetworkAvailable();
        try{
            foreach(var n in NetworkInterface.GetAllNetworkInterfaces()){
                if(n.OperationalStatus!=OperationalStatus.Up || n.NetworkInterfaceType==NetworkInterfaceType.Loopback)continue;
                long b=n.GetIPStatistics().BytesReceived,prev;
                if(last.TryGetValue(n.Id,out prev))bytes+=Math.Max(0,b-prev);
                last[n.Id]=b;
            }
        }catch(NetworkInformationException){}
        speed=bytes/Math.Max(.01,clock.Elapsed.TotalSeconds)/1048576;
        clock.Restart();
        var power=SystemInformation.PowerStatus;
        bool ac=power.PowerLineStatus==PowerLineStatus.Online;
        bool back=online==false && net, charge=plug==false && ac;
        online=net;plug=ac;
        uint seq=GetClipboardSequenceNumber();bool copied=seq!=clipboard;clipboard=seq;
        Trash t=new Trash();t.size=Marshal.SizeOf(t);
        bool empty=false;
        if(SHQueryRecycleBin(null,ref t)==0){empty=items>0 && t.count==0;items=t.count;}
        if(empty)return "清运垃圾";
        if(back)return "网络恢复";
        if(charge)return "接通电源";
        if(cpu>=98)return "紧急灭火";
        if(copied)return "搬运副本";
        if(!net)return "检查网线";
        if(!ac && power.BatteryLifePercent<=.2f && power.BatteryLifePercent>=0)return "踩车发电";
        if(cpu>=80)return "全力散热";
        if(ram>=85)return "整理内存";
        if(speed>=1)return "接收快递";
        return cpu>=50?"打开风扇":"咖啡时间";
    }
}
