using System;
using System.Drawing;
using System.Windows.Forms;

partial class Kitty {

    ToolStripMenuItem roam=new ToolStripMenuItem("沿屏幕底边散步"){Checked=true,CheckOnClick=true};
    int direction=-1,jump;
    long lastStep=-1,turnUntil,walkTime;
    double travel;
    void Patrol(long ms){
        var a=Screen.FromControl(this).WorkingArea;
        Top=a.Bottom-Height;
        if(lastStep<0){lastStep=ms;walkTime=0;travel=0;turnUntil=0;}
        long dt=Math.Max(0,Math.Min(45,ms-lastStep));
        lastStep=ms;
        if(ms<turnUntil)return;
        if((Left<=a.Left && direction<0) || (Right>=a.Right && direction>0)){
            direction=-direction;
            turnUntil=ms+450;
            travel=0;
            return;
        }
        walkTime+=dt;
        travel+=dt*(32+scale*8)/1000.0;
        int pixels=(int)travel;
        travel-=pixels;
        if(pixels>0)Left=Math.Max(a.Left,Math.Min(a.Right-Width,Left+direction*pixels));
    }
    bool dragging,moved;
    void BindMouse(){
        MouseDown+=(o,e)=>{
            if(e.Button!=MouseButtons.Left)return;
            dragging=true;moved=false;drag=e.Location;jump=0;
        };
        MouseMove+=(o,e)=>{
            if(!dragging || e.Button!=MouseButtons.Left)return;
            int dx=e.X-drag.X,dy=e.Y-drag.Y;
            if(!moved && Math.Abs(dx)+Math.Abs(dy)<5)return;
            moved=true;
            Location=new Point(Left+dx,Top+dy);
        };
        MouseUp+=(o,e)=>{
            if(e.Button!=MouseButtons.Left)return;
            dragging=false;
            if(moved){ResizePet();SavePosition();}
            else if(brain.Mode(time.ElapsedMilliseconds,false)==1)jump=12;
        };
        roam.CheckedChanged+=(o,e)=>{SavePosition();};
    }
    readonly Weather weather=new Weather();
    protected override void OnFormClosed(FormClosedEventArgs e){
        weather.Dispose();
        base.OnFormClosed(e);
    }
    static string Caption(int m,int heat){
        if(m==3 && heat==3)return "滴答滴答～";
        if(m==3 && heat==4)return "雪落鼻尖啦";
        return modes[m];
    }
    void Animate(){
        Animate(time.ElapsedMilliseconds,Sensors.IdleMilliseconds());
    }
    void Animate(long ms,uint quiet){
        brain.current.quiet=quiet;
        int m=closing?13:brain.Mode(ms,roam.Checked),lift=0;
        int heat=(m==2 || m==3 || m==4)?brain.heat:0;
        string label=Caption(m,heat);
        if(m!=16 || dragging || ContextMenuStrip.Visible)lastStep=-1;
        if(m!=1)jump=0;
        if(jump>0){
            int t=12-jump--;
            m=t<2||t>9?22:23;
            lift=m==23?(int)(scale*23*(t-1)*(10-t)/20.25):0;
            label=modes[m];
        }else if(m==16){
            if(!dragging && !ContextMenuStrip.Visible)Patrol(ms);
            m=16+steps[(walkTime/215)%steps.Length];
        }
        loop.Interval=m>=16 && m<=21?15:m==1?20:80;
        Render(m,m==0?label:"CPU "+brain.current.cpu+"%  "+label,lift,ms);
        weather.PaintEffect(this,heat,ms);
        TraceState(ms,m>=16 && m<=21?16:m,heat);
    }
}


