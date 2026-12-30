using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;

partial class Kitty : Form {
    static readonly string[] modes={
        "到岗啦！","喝一小口～","呼呼呼～","胡须飞啦！","灭火喵出动",
        "箱子压喵啦","","网跑哪啦？","又连上啦","蹬蹬蹬！",
        "来电啦！","一变二！","垃圾车嘟嘟","下班喽～","眯一小会",
        "沙沙…喂？","巡逻去～","","","","","","蹲好啦","咻～","呼噜呼噜…",
        "累扁啦…","擦擦汗～","咕咚咕咚","呼…凉快啦","搞定喵！"
    };
    Sensors sensors=new Sensors();
    int frame,hold,scale=3;
    readonly Behavior brain=new Behavior();
    readonly System.Diagnostics.Stopwatch time=new System.Diagnostics.Stopwatch();
    bool busy,closing;
    long nextPoll;
    string stats="CPU Kitty";
    Point drag;
    Timer loop=new Timer{Interval=80};
    string path=Path.Combine(Application.LocalUserAppDataPath,"position");
    [DllImport("user32")] static extern bool SetProcessDPIAware();
    [DllImport("user32")] static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [STAThread] static void Main(string[] args){
        try{if(!SetProcessDpiAwarenessContext(new IntPtr(-4)))SetProcessDPIAware();}
        catch(EntryPointNotFoundException){SetProcessDPIAware();}
        Application.EnableVisualStyles();
        if(args.Length>0 && args[0]=="--check"){
            try{CheckRules();}catch(Exception ex){File.WriteAllText("check.log",ex.ToString());Environment.ExitCode=1;return;}
            Sensors s=new Sensors();s.Read();System.Threading.Thread.Sleep(1050);
            Sample status=s.Read();
            using(var b=new Bitmap(1152,7*304))
            using(var g=Graphics.FromImage(b)){
                g.Clear(Color.FromArgb(239,235,217));
                for(int j=0;j<modes.Length;j++){
                    if(modes[j]=="")continue; int slot=j>21?j-6:j>6?j-1:j;g.ResetTransform();g.TranslateTransform(slot%4*288,slot/4*304);
                    Draw(g,j,13,4,modes[j],false,0,j==2?1:j==3?2:0);
                }
                for(int k=3;k<=4;k++){
                    g.ResetTransform();g.TranslateTransform((k-3)*288,6*304);
                    Draw(g,3,13,4,Caption(3,k),false,0,k);
                }
                b.Save("preview.png");
            }
            File.WriteAllText("check.log",passed+" checks OK. CPU "+status.cpu+" RAM "+s.ram+" Network "+status.network+" Source "+(s.usingUtility?"Processor Utility":"GetSystemTimes"));
            return;
        }
        trace=args.Length>0 && args[0]=="--trace";
        Application.Run(new Kitty());
    }
    Kitty(){
        Text="CPU Kitty"; ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;
        FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
        
        var a=Screen.PrimaryScreen.WorkingArea;
        Location=new Point(a.Right-320,a.Bottom-99*scale);
        try{
            var p=File.ReadAllLines(path);
            var loc=new Point(int.Parse(p[0]),int.Parse(p[1]));
            if(Screen.FromPoint(loc).WorkingArea.Contains(loc))Location=loc;
            if(p.Length>3)roam.Checked=p[3]=="True";scale=Math.Max(2,Math.Min(5,int.Parse(p[2])));
        }catch(Exception){}
        ResizePet();
        BindMouse();
        var menu=ContextMenuStrip=new ContextMenuStrip();
        var info=menu.Items.Add("CPU Kitty");info.Enabled=false;
        menu.Opening+=(o,e)=>info.Text=stats;
        menu.Items.Add(roam);var sizes=new ToolStripMenuItem("大小");menu.Items.Add(sizes);
        for(int j=2;j<=5;j++){
            int n=j;sizes.DropDownItems.Add(j+"×",null,(o,e)=>{scale=n;ResizePet();SavePosition();});
        }
        menu.Items.Add("下班退出",null,(o,e)=>{closing=true;hold=17;});
        loop.Tick+=(o,e)=>{
            long now=time.ElapsedMilliseconds;
            int nextFrame=(int)(now/80);
            if(hold>0)hold=Math.Max(0,hold-(nextFrame-frame));
            frame=nextFrame;
            if(closing && hold==0){loop.Stop();Close();return;}
            if(!closing && !busy && now>=nextPoll){nextPoll=now+1000;Poll();}
            Animate();
        };
        Shown+=(o,e)=>{time.Start();Animate();};loop.Start();
    }
    void SavePosition(){
        try{File.WriteAllLines(path,new[]{Left.ToString(),Top.ToString(),scale.ToString(),roam.Checked.ToString()});}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void ResizePet(){
        ClientSize=new Size(72*scale,99*scale);
        var area=Screen.FromControl(this).WorkingArea;
        Left=Math.Max(area.Left,Math.Min(Left,area.Right-Width));
        Top=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
    }
    async void Poll(){
        busy=true;
        try{
            Sample next=await Task.Run(()=>sensors.Read());
            stats=String.Format("CPU {0}%   RAM {1}%   网络 {2}",next.cpu,next.ram,next.network);
            brain.Update(next,time.ElapsedMilliseconds);
        }catch(Exception ex){stats=ex.Message;}
        finally{
            busy=false;
            if(!IsDisposed && ContextMenuStrip.Visible)ContextMenuStrip.Items[0].Text=stats;
        }
    }
}
