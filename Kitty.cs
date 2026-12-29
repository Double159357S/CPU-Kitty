using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;

partial class Kitty : Form {
    static string[] modes={"打卡上班","咖啡时间","打开风扇","全力散热","紧急灭火","整理内存","接收快递","检查网线","网络恢复","踩车发电","接通电源","搬运副本","清运垃圾","收工下班"};
    Sensors sensors=new Sensors();
    int frame,mode,hold=30,preview=-1,scale=3;
    bool busy,closing;
    string stats="CPU Kitty";
    Point drag;
    Timer loop=new Timer{Interval=80};
    string path=Path.Combine(Application.LocalUserAppDataPath,"position");
    [DllImport("user32")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main(string[] args){
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        if(args.Length>0 && args[0]=="--check"){
            Sensors s=new Sensors();s.Read();System.Threading.Thread.Sleep(1050);
            string status=s.Read();
            using(var b=new Bitmap(960,7*216))
            using(var g=Graphics.FromImage(b)){
                g.Clear(Color.FromArgb(239,235,217));
                for(int j=0;j<modes.Length;j++){
                    g.ResetTransform();g.TranslateTransform(j%2*480+48,j/2*216+8);
                    Draw(g,j,13,4,modes[j]);
                }
                b.Save("preview.png");
            }
            File.WriteAllText("check.log",status+" CPU "+s.cpu+" RAM "+s.ram+" RX "+s.speed);
            return;
        }
        Application.Run(new Kitty());
    }
    Kitty(){
        Text="CPU Kitty"; ShowInTaskbar=false;TopMost=true;DoubleBuffered=true;
        FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
        TransparencyKey=BackColor=Color.Magenta;
        var a=Screen.PrimaryScreen.WorkingArea;
        Location=new Point(a.Right-320,a.Bottom-190);
        try{
            var p=File.ReadAllLines(path);
            var loc=new Point(int.Parse(p[0]),int.Parse(p[1]));
            if(Screen.FromPoint(loc).WorkingArea.Contains(loc))Location=loc;
            scale=Math.Max(2,Math.Min(5,int.Parse(p[2])));
        }catch(Exception){}
        ResizePet();
        MouseDown+=(o,e)=>drag=e.Location;
        MouseMove+=(o,e)=>{if(e.Button==MouseButtons.Left)Location=new Point(Left+e.X-drag.X,Top+e.Y-drag.Y);};
        MouseUp+=(o,e)=>SavePosition();
        var menu=ContextMenuStrip=new ContextMenuStrip();
        var info=menu.Items.Add("CPU Kitty");info.Enabled=false;
        menu.Opening+=(o,e)=>info.Text=stats;
        menu.Items.Add("恢复实时监测",null,(o,e)=>{preview=-1;hold=0;});
        var list=new ToolStripMenuItem("动作预览 · 循环播放");menu.Items.Add(list);
        for(int j=0;j<modes.Length;j++){
            int n=j;list.DropDownItems.Add(modes[j],null,(o,e)=>preview=n);
        }
        var sizes=new ToolStripMenuItem("大小");menu.Items.Add(sizes);
        for(int j=2;j<=5;j++){
            int n=j;sizes.DropDownItems.Add(j+"×",null,(o,e)=>{scale=n;ResizePet();SavePosition();});
        }
        menu.Items.Add("下班退出",null,(o,e)=>{closing=true;preview=13;hold=17;});
        loop.Tick+=(o,e)=>{
            frame++;if(hold>0)hold--;
            if(closing && hold==0){loop.Stop();Close();return;}
            if(!closing && !busy && frame%13==1)Poll();
            Invalidate();
        };
        loop.Start();
    }
    void SavePosition(){
        try{File.WriteAllLines(path,new[]{Left.ToString(),Top.ToString(),scale.ToString()});}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void ResizePet(){
        ClientSize=new Size(96*scale,52*scale);
        var area=Screen.FromControl(this).WorkingArea;
        Left=Math.Max(area.Left,Math.Min(Left,area.Right-Width));
        Top=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
    }
    async void Poll(){
        busy=true;
        try{
            string next=await Task.Run(()=>sensors.Read());
            stats=String.Format("CPU {0}%   RAM {1}%   ↓ {2:F1} MiB/s",sensors.cpu,sensors.ram,sensors.speed);
            int n=Array.IndexOf(modes,next);
            if(!closing && (hold==0 || n==8 || n>=10 || n==4)){
                mode=n;hold=n==8 || n>=10?31:0;
            }
        }catch(Exception ex){stats=ex.Message;}
        finally{busy=false;}
    }
    protected override void OnPaint(PaintEventArgs e){
        int m=preview<0?mode:preview;
        Draw(e.Graphics,m,frame,scale,(preview<0?"CPU "+sensors.cpu+"%  ":"预览 · ")+modes[m]);
    }
}

