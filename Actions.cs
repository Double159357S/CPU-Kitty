using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Kitty {
    static readonly Bitmap coffee=LoadSheet("sip.png"), fans=LoadSheet("cooling.png");
    static readonly int[] cupX={174,476,778,1080};
    static readonly int[] cupY={155,470,785,1101};
    // Hold at the lip, then lower the cup through the matching hand positions.
    static readonly int[] drink={0,1,2,3,4,5,6,7,8,9,10,11,12,10,9,8,13,14,15,0};
    static readonly int[] onset={0,220,287,354,421,488,555,622,702,790,871,960,1340,1520,1590,1660,1730,1820,2060,2270};
    static int Sip(long elapsed,bool sleepy){
        int t=(int)(elapsed%5200);
        if(sleepy)return 14;
        int i=Array.BinarySearch(onset,t);
        return drink[i>=0?i:~i-1];
    }
    static bool DrawAction(Graphics g,int m,int tick,int heat,int cup){
        if(m==1 || m==14){
            int index=cup<0?Sip(tick*80L,m==14):cup;
            var bounds=new Rectangle(cupX[index%4]-150,cupY[index/4]-153,300,306);
            g.DrawImage(coffee,new Rectangle(19,4,251,256),bounds,GraphicsUnit.Pixel);
            return true;
        }
        if(m<25)return false;
        int n=m-21;
        int x=n%3,y=n/3;
        var src=Rectangle.FromLTRB(x*fans.Width/3,y*fans.Height/3,(x+1)*fans.Width/3,(y+1)*fans.Height/3);
        int dy=(int)Math.Round(Math.Sin(tick*(n==4?1.3:.35))*(n==4?4:1));
        g.DrawImage(fans,new Rectangle(16,5+dy,256,256),src,GraphicsUnit.Pixel);
        if(n>=2 && n<=5){
            for(int i=0;i<(n==4?6:3);i++){
                float t=((tick+5*i)%16)/16f;
                float px=(i%2==0?50:146)+10*(float)Math.Sin(i*4);
                float py=72+t*71+dy;
                using(var water=new SolidBrush(Color.FromArgb((int)(215*(1-t)),126,218,255))){
                    g.FillEllipse(water,px,py,5,9);
                    g.FillEllipse(Brushes.White,px+1,py+2,2,2);
                }
            }
        }
        return true;
    }
}


