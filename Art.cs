using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Kitty {
    static Bitmap LoadSheet(string name){
        using(var stream=typeof(Kitty).Assembly.GetManifestResourceStream(name))
        using(var source=new Bitmap(stream))return new Bitmap(source);
    }
    static readonly Bitmap work=LoadSheet("kitty.png"), motion=LoadSheet("walk.png");
    static readonly int[] rows={0,314,624,937,1254};
    static readonly int[] steps={0,1,3,4,5,2,1,4};
    static void Draw(Graphics g,int m,int tick,int scale,string label,bool flip=false,int lift=0,int heat=0){
        var state=g.Save();
        g.ScaleTransform(scale/4f,scale/4f);
        g.SmoothingMode=SmoothingMode.AntiAlias;
        g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.TranslateTransform(0,-4f*lift/scale);
        var sheet=m<16?work:motion;
        int n=m<16?m:m-16;
        int cols=m<16?4:3, r=n/cols, c=n%cols;
        int top=m<16?rows[r]:r*sheet.Height/3;
        int bottom=m<16?rows[r+1]:(r+1)*sheet.Height/3;
        var src=Rectangle.FromLTRB(c*sheet.Width/cols,top,(c+1)*sheet.Width/cols,bottom);
        var pose=g.Save();
        if(flip){g.TranslateTransform(288,0);g.ScaleTransform(-1,1);}
        int bob=(int)Math.Round(2*Math.Sin(tick*.18));
        if(m>=16 && m<=21)bob=tick%2*3;
        if(m==3||m==9)bob=(int)(3*Math.Sin(tick*1.6));
        if(m==24)bob-=28;
        if(!DrawAction(g,m,tick,heat))
            g.DrawImage(sheet,new Rectangle(16,5-bob,256,256),src,GraphicsUnit.Pixel);
        g.Restore(pose);
        if(m==4||m==24){
            for(int j=0;j<4;j++){
                float t=((tick+j*6)%24)/24f;
                float x=151+5*(float)Math.Sin(7*t+j),y=155-42*t;

                if(m==4){x=164+110*t;y=143-30*t+20*t*t+j*5*t;}
                using(var p=new Pen(Color.FromArgb((int)(220*(1-t)),235,249,255),3)){
                    if(m==24)g.DrawString("z",SystemFonts.CaptionFont,p.Brush,80-25*t,92-45*t);
                    
                    else g.FillEllipse(p.Brush,x,y,4+9*t,4+9*t);

                }
            }
        }
        g.TranslateTransform(0,4f*lift/scale);
        using(var bg=new SolidBrush(Color.FromArgb(255,24,39,63)))
        using(var font=new Font("Microsoft YaHei UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}){
            g.FillRectangle(bg,73,264,142,30);g.FillEllipse(bg,58,264,30,30);g.FillEllipse(bg,200,264,30,30);
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.DrawString(label,font,Brushes.White,new RectangleF(58,263,172,30),fmt);
        }
        g.Restore(state);
    }
    protected override CreateParams CreateParams{
        get{var cp=base.CreateParams;cp.ExStyle|=0x80000;return cp;}
    }
    [DllImport("user32",SetLastError=true)] static extern bool UpdateLayeredWindow(IntPtr window,IntPtr screen,ref Point location,ref Size size,IntPtr dc,ref Point source,int key,ref uint blend,int flags);
    [DllImport("gdi32")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32")] static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32")] static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32")] static extern bool DeleteDC(IntPtr dc);
    int lastPose=-1,started;
    void Render(int m,string label,int lift){
        if(m!=lastPose){lastPose=m;started=frame;}
        using(var b=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(b)){
                g.TranslateTransform(0,scale*24);
                var area=Screen.FromControl(this).WorkingArea;
                bool faceRight=Left+Width/2<area.Left+area.Width/2;
                bool mirror=(m==3||m==2||m>=25)?!faceRight:m>=16 && m<22 && direction<0;
                Draw(g,m,frame-started,scale,label,mirror,lift,brain.heat);
            }
            Present(this,b);
        }
    }
    static void Present(Form target,Bitmap b){
            var dc=CreateCompatibleDC(IntPtr.Zero);
            var image=b.GetHbitmap(Color.FromArgb(0));
            var old=SelectObject(dc,image);
            try{
                Point loc=target.Location,origin=Point.Empty;
                Size size=target.Size;
                uint blend=0x01ff0000;
                if(!UpdateLayeredWindow(target.Handle,IntPtr.Zero,ref loc,ref size,dc,ref origin,0,ref blend,2))
                    throw new System.ComponentModel.Win32Exception();
            }finally{SelectObject(dc,old);DeleteObject(image);DeleteDC(dc);}
    }
}


