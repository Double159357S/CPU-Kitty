using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Kitty {
    static readonly Bitmap equipment=LoadSheet("tools.png");
    struct Aim {
        public bool mirror;
        public float angle;
        public Point outlet;
    }
    static int Reach(int m){return m==4?47:m==2?31:43;}
    static Aim Target(Rectangle screen,Point location,int scale,int m){
        double unit=scale/4.0;
        int cx=screen.Left+screen.Width/2,cy=screen.Top+screen.Height/2;
        bool mirror=location.X+144*unit>cx;
        double x=location.X+(mirror?61:227)*unit;
        double y=location.Y+(96+(m==4?136:151))*unit;
        double dx=cx-x,dy=cy-y,d=Math.Sqrt(dx*dx+dy*dy);
        double reach=Math.Min(Reach(m)*unit,d);
        double a=Math.Atan2(dy,mirror?-dx:dx);
        return new Aim{mirror=mirror,angle=(float)(a*180/Math.PI),
            outlet=Point.Round(new PointF((float)(x+(mirror?-1:1)*reach*Math.Cos(a)),(float)(y+reach*Math.Sin(a))))};
    }
    static void ToolPose(Graphics g,int m,int heat,int tick,float angle){
        bool fire=m==4;
        int pose=fire?4+(tick%15<4?0:1):m==2?0:Math.Max(1,heat-1);
        int[] starts={0,419,838,0,435,870};
        int row=pose<3?0:400;
        var body=new Rectangle(starts[pose],row,fire?404:410,398);
        g.DrawImage(equipment,fire?new Rectangle(0,22,242,238):new Rectangle(-17,22,236,238),body,GraphicsUnit.Pixel);
        if(!fire){
            using(var mount=new Pen(Color.FromArgb(72,72,75),10)){
                g.DrawLine(mount,190,166,227,151);
                g.DrawLine(Pens.Silver,190,162,227,147);
            }
        }
        var rotor=g.Save();
        g.TranslateTransform(227,fire?136:151);
        g.RotateTransform(angle);
        if(fire){
            g.FillEllipse(Brushes.Black,-8,-8,16,16);
            g.DrawImage(equipment,new Rectangle(-3,-14,51,28),new Rectangle(925,892,315,196),GraphicsUnit.Pixel);
        }else{
            bool small=m==2;
            var crop=small?new Rectangle(73,840,278,311):new Rectangle(450,805,373,382);
            var box=small?new Rectangle(-40,-39,73,78):new Rectangle(-48,-49,94,98);
            g.DrawImage(equipment,box,crop,GraphicsUnit.Pixel);
            g.TranslateTransform(small?15:17,0);
            g.ScaleTransform(.53f,1);
            g.RotateTransform(tick*(14+heat*13));
            using(var arc=new Pen(Color.FromArgb(155,215,245,255),2)){
                int r=small?27:35;
                for(int j=0;j<3;j++)g.DrawArc(arc,-r,-r,r*2,r*2,120*j,56);
            }
        }
        g.Restore(rotor);
    }
}
