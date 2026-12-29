using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Kitty {
    static readonly Bitmap coffee=LoadSheet("sip.png"), fans=LoadSheet("cooling.png");
    static readonly int[] cupX={174,476,778,1080};
    static readonly int[] cupY={155,470,785,1101};
    static readonly int[] drink={0,0,0,1,2,3,4,5,6,7,8,9,10,11,11,11,12,10,9,8,13,13,14,14,15,15,14,1,0};
    static int Sip(int tick,bool sleepy){
        int t=tick%46;
        if(sleepy && (t<7 || t>23))return 14;
        return t<drink.Length?drink[t]:0;
    }
    static bool DrawAction(Graphics g,int m,int tick,int heat){
        if(m==1 || m==14){
            int index=Sip(tick,m==14);
            var bounds=new Rectangle(cupX[index%4]-150,cupY[index/4]-153,300,306);
            g.DrawImage(coffee,new Rectangle(19,4,251,256),bounds,GraphicsUnit.Pixel);
            return true;
        }
        if(m!=2 && m!=3 && m<25)return false;
        int n=m>=25?m-21:m==2?0:Math.Max(1,heat-1);
        int x=n%3,y=n/3;
        var src=Rectangle.FromLTRB(x*fans.Width/3,y*fans.Height/3,(x+1)*fans.Width/3,(y+1)*fans.Height/3);
        int dy=(int)Math.Round(Math.Sin(tick*(n==4?1.3:.35))*(n==4?4:1));
        g.DrawImage(fans,new Rectangle(16,5+dy,256,256),src,GraphicsUnit.Pixel);
        if(n<=3){
            float cx=n==0?186:n==1?195:189;
            float cy=(n==0?151:n==1?139:125)+dy;
            var rotor=g.Save();
            g.TranslateTransform(cx,cy);
            g.ScaleTransform(n==0?.95f:.56f,1);
            g.RotateTransform(tick*(14+n*17));
            using(var arc=new Pen(Color.FromArgb(145,217,245,255),2)){
                int radius=n==0?19:n==1?38:49;
                for(int j=0;j<3;j++)g.DrawArc(arc,-radius,-radius,radius*2,radius*2,120*j,56);
            }
            g.Restore(rotor);
        }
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
