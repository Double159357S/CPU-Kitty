using System;
using System.Runtime.InteropServices;

class Connection {
    static readonly Guid Manager=new Guid("DCB00C01-570F-4A9B-8D69-199FDBA5723B");
    bool? last;
    public static bool? Read(){
        object manager=null;
        try{
            manager=Activator.CreateInstance(Type.GetTypeFromCLSID(Manager));
            return (bool)((dynamic)manager).IsConnectedToInternet;
        }catch(COMException){return null;}
        catch(Microsoft.CSharp.RuntimeBinder.RuntimeBinderException){return null;}
        finally{if(manager!=null)Marshal.ReleaseComObject(manager);}
    }
    public void Apply(ref Sample sample,bool? connected){
        if(connected.HasValue){
            if(last==false && connected==true && sample.pulse==0)sample.pulse=8;
            last=connected;
        }
        sample.offline=last==false;
        sample.network=connected==null?"未知":sample.offline?"离线":"在线";
    }
}
