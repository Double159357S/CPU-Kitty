using System;
using System.Drawing;
using System.Windows.Forms;

partial class Kitty {
    readonly Random random=new Random();
    ToolStripMenuItem roam=new ToolStripMenuItem("沿屏幕底边散步"){Checked=true,CheckOnClick=true};
    int direction=-1,jump,activity=1,until=85;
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
            moved=true;roam.Checked=false;
            Location=new Point(Left+dx,Top+dy);
        };
        MouseUp+=(o,e)=>{
            if(e.Button!=MouseButtons.Left)return;
            dragging=false;
            if(moved){ResizePet();SavePosition();}
            else jump=12;
        };
        roam.CheckedChanged+=(o,e)=>{until=frame;SavePosition();};
    }
    void Animate(){
        int m=preview<0?mode:preview,lift=0;
        string label=modes[m];
        if(preview==23 && frame%30==0)jump=12;
        if(m!=1 || preview>=0 || dragging){activity=1;until=frame+55;}
        else{

            if(frame>=until && !ContextMenuStrip.Visible){
                activity=roam.Checked && activity!=16 && random.Next(3)!=0?16:
                    new[]{14,15,24,1}[random.Next(4)];
                until=frame+random.Next(50,115);
                if(activity==16)direction=Left<Screen.FromControl(this).WorkingArea.Left+Width?1:direction;
            }
            m=activity;label=modes[m];
        }
        if(jump>0 && !closing){
            int t=12-jump--;
            m=t<2||t>9?22:23;
            lift=m==23?(int)(scale*23*(t-1)*(10-t)/20.25):0;
            label="跳一跳";
        }else if(m==16){
            if(roam.Checked && preview<0 && !dragging && !ContextMenuStrip.Visible){
                var a=Screen.FromControl(this).WorkingArea;
                Top=a.Bottom-Height;
                if(Left<=a.Left)direction=1;
                if(Right>=a.Right)direction=-1;
                Left=Math.Max(a.Left,Math.Min(a.Right-Width,Left+direction*scale*3));
            }
            m=16+steps[frame%steps.Length];
        }
        Render(m,(preview<0?"CPU "+sensors.cpu+"%  ":"预览 · ")+label,lift);
    }
}


