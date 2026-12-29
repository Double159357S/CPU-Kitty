using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

partial class Kitty {
    class Weather : Form {
        public Weather(){
            FormBorderStyle=FormBorderStyle.None;
            ShowInTaskbar=false;
            StartPosition=FormStartPosition.Manual;
            TopMost=true;
        }
        protected override bool ShowWithoutActivation{get{return true;}}
        protected override CreateParams CreateParams{
            get{
                var p=base.CreateParams;
                // Layered, click-through, no activation.
                p.ExStyle|=0x80000|0x20|0x08000000;
                return p;
            }
        }
        long last=-100;
        public void PaintEffect(Kitty cat,int level,long ms){
            if(level==0){if(Visible)Hide();return;}
            if(ms-last<65)return;
            last=ms;
            var a=Screen.FromControl(cat).WorkingArea;
            Point center=new Point(a.Left+a.Width/2,a.Top+a.Height/2);
            bool fire=cat.lastPose==4;
            Point fan=Target(a,cat.Location,cat.scale,fire?4:level==1?2:3).outlet;
            int radius=level>=3?Math.Min(300,a.Width/4):55;
            var region=Rectangle.FromLTRB(Math.Min(fan.X-44,center.X-radius),Math.Min(fan.Y-44,center.Y-radius),
                Math.Max(fan.X+44,center.X+radius),Math.Max(fan.Y+44,center.Y+radius));
            region.Intersect(a);
            Bounds=region;
            using(var b=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb)){
                using(var g=Graphics.FromImage(b)){
                    g.TranslateTransform(-Left,-Top);
                    DrawWeather(g,fan,center,radius,level,ms,fire);
                }
                Present(this,b);
            }
            if(!Visible)Show(cat);
        }
    }
    static void DrawWeather(Graphics g,Point fan,Point center,int radius,int level,long ms,bool fire=false){
        g.SmoothingMode=SmoothingMode.AntiAlias;
        float dx=center.X-fan.X,dy=center.Y-fan.Y;
        float distance=(float)Math.Sqrt(dx*dx+dy*dy);
        var state=g.Save();
        g.TranslateTransform(fan.X,fan.Y);
        g.RotateTransform((float)(Math.Atan2(dy,dx)*180/Math.PI));
        if(fire){
            for(int i=0;i<125;i++){
                float t=((ms+i*197+i*i*37)%810)/810f;
                float y=(float)Math.Sin(i*13.7)*t*26;
                float size=3+17*t;
                using(var foam=new SolidBrush(Color.FromArgb((int)(220-138*t),222,244,255)))
                    g.FillEllipse(foam,distance*t-size/2,y-size/2,size,size);
            }
        }
        int period=2400-level*430;
        for(int i=0;!fire && i<level*4+4;i++){
            float t=((ms+i*317)%period)/(float)period;
            float x=t*distance,y=(i%5-2)*(6+13*t);
            using(var p=new Pen(Color.FromArgb((int)(200*Math.Sin(t*Math.PI)),106,210,255),1.5f+level*.55f)){
                float len=Math.Min(68,distance*.15f);
                x=t*(distance-len);
                g.DrawBezier(p,x,y,x+len*.4f,y-9,x+len*.6f,y+8,x+len,y);
            }
        }
        g.Restore(state);
        if(level<3)return;
        bool rain=level==3;
        using(var p=new Pen(rain?Color.FromArgb(185,56,162,245):Color.FromArgb(220,211,242,255),2)){
            for(int i=0;i<95;i++){
                int cycle=rain?800+i%7*65:3400+i%5*230;
                float t=((ms+i*359)%cycle)/(float)cycle;
                float x=center.X+radius*((i*73%97)/55f-.88f)+(rain?-24*t:18*(float)Math.Sin(i+t*6));
                float y=center.Y+(radius-20)*(2*t-1);
                if(rain)g.DrawLine(p,x,y,x-3,y+15);
                else for(int j=0;j<3;j++){
                    double angle=j*Math.PI/3+t;
                    float u=5*(float)Math.Cos(angle),v=5*(float)Math.Sin(angle);
                    g.DrawLine(p,x-u,y-v,x+u,y+v);
                }
            }
        }
    }
}




