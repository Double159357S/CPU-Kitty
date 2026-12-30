using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

sealed class CpuUtility : SafeHandleZeroOrMinusOneIsInvalid {
    [StructLayout(LayoutKind.Explicit)]
    struct Value {
        [FieldOffset(0)] public uint status;
        [FieldOffset(8)] public double percent;
    }
    [DllImport("pdh.dll")] static extern uint PdhOpenQueryW(IntPtr source,IntPtr data,out IntPtr query);
    [DllImport("pdh.dll",CharSet=CharSet.Unicode,ExactSpelling=true)]
    static extern uint PdhAddEnglishCounterW(CpuUtility query,string path,IntPtr data,out IntPtr counter);
    [DllImport("pdh.dll")] static extern uint PdhCollectQueryData(CpuUtility query);
    [DllImport("pdh.dll")] static extern uint PdhGetFormattedCounterValue(IntPtr counter,uint format,IntPtr type,out Value result);
    [DllImport("pdh.dll")] static extern uint PdhCloseQuery(IntPtr query);
    protected override bool ReleaseHandle(){return PdhCloseQuery(handle)==0;}
    IntPtr counter;
    bool primed;

    public CpuUtility():base(true){
        IntPtr query;
        if(PdhOpenQueryW(IntPtr.Zero,IntPtr.Zero,out query)!=0)return;
        SetHandle(query);
        if(PdhAddEnglishCounterW(this,@"\Processor Information(_Total)\% Processor Utility",IntPtr.Zero,out counter)!=0)
            Dispose();
    }
    internal static int? Normalize(double value){
        if(double.IsNaN(value)||double.IsInfinity(value)||value<0)return null;
        return (int)Math.Round(Math.Min(100,value),MidpointRounding.AwayFromZero);
    }
    public int? Read(){
        if(IsClosed || IsInvalid)return null;
        if(PdhCollectQueryData(this)!=0){primed=false;return null;}
        if(!primed){primed=true;return null;}
        Value v;
        const uint DoubleFormat=0x200;
        uint error=PdhGetFormattedCounterValue(counter,DoubleFormat,IntPtr.Zero,out v);
        GC.KeepAlive(this);
        return error==0 && v.status<=1?Normalize(v.percent):null;
    }
}
