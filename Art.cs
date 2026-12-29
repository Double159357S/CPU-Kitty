using System;
using System.Drawing;
using System.Drawing.Drawing2D;

partial class Kitty {
    const int Ink=0x28233b, Fur=0xffab54, Milk=0xfff3d7, Gold=0xffcd37, Blue=0x427bd9,
        Teal=0x53d9c1, Red=0xf26152, Wood=0xc47742, Steel=0x8994ae;
    static Graphics canvas;
    static Color C(int c){return Color.FromArgb(c>>16,(c>>8)&255,c&255);}
    static void R(int x,int y,int w,int h,int c){
        using(var b=new SolidBrush(C(c)))canvas.FillRectangle(b,x,y,w,h);
    }
    static void Box(int x,int y,int w,int h,int c){
        R(x,y,w,h,Ink);R(x+1,y+1,w-2,h-2,c);
    }
    static void Dot(int x,int y,int r,int c){
        for(int i=-r;i<=r;i++){
            int w=(int)Math.Sqrt(r*r-i*i);
            R(x-w,y+i,w*2+1,1,c);
        }
    }
    static void Wheel(int x,int y,int r,int c){
        Dot(x,y,r,Ink);Dot(x,y,r-1,c);Dot(x,y,1,Ink);
    }
    static void Paw(int x,int y){
        Dot(x,y,3,Ink);Dot(x,y,2,Milk);R(x-1,y,3,1,0xff9988);
    }
    static void Parcel(int x,int y){
        Box(x,y,16,12,Wood);R(x+1,y+1,12,9,0xe9a461);
        R(x+6,y+1,4,5,Milk);R(x+2,y+8,4,1,Ink);
    }
    static void Draw(Graphics g,int m,int f,int z,string label){
        canvas=g;var original=g.Save();g.ScaleTransform(z,z);
        int beat=(f/4)%2,hop=(int)Math.Round(Math.Sin(f*.42));
        bool hot=m==3||m==4;
        R(15,40,65,2,Ink);
        // Tail and boots
        Dot(22,34,5,Ink);Dot(22,34,3,Fur);R(22,33,11,6,Ink);R(22,34,10,4,Fur);
        Dot(19,31+hop,3,Ink);Dot(19,31+hop,2,Milk);
        Box(24,35,9,6,Milk);Box(36,35,9,6,Milk);
        Box(24,24,21,13,Blue);R(26,25,3,5,Gold);R(40,25,3,5,Gold);
        Box(31,30,7,5,0x274e97);R(33,31,3,1,Milk);
        var head=g.Save();g.TranslateTransform(0,hot?beat:hop);
        // Ears, cheeks and muzzle
        for(int i=0;i<9;i++){
            R(18,5+i,i+2,1,Ink);R(49-i,5+i,i+2,1,Ink);
            if(i>1){R(19,5+i,i-1,1,Fur);R(51-i,5+i,i-1,1,Fur);}
        }
        R(18,11,33,13,Ink);R(20,13,29,13,Ink);R(23,24,23,4,Ink);
        R(20,12,29,11,Fur);R(22,21,25,4,Fur);R(24,24,21,2,Milk);
        R(29,20,11,5,Milk);R(26,22,17,3,Milk);
        foreach(int a in new[]{26,40}){
            if(f%49<2||m==1 && f%36<7)R(a,19,4,1,Ink);
            else{R(a,16,3,5,Ink);R(a,16,1,1,Milk);}
        }
        R(22,21,4,2,0xff8170);R(43,21,4,2,0xff8170);
        R(33,20,3,2,Ink);R(32,22,2,1,Ink);R(35,22,2,1,Ink);
        if(hot)Box(32,22,5,4,Red);
        R(16,19,5,1,Ink);R(48,19,5,1,Ink);
        // Hard hat
        R(24,4,21,9,Ink);R(28,2,13,5,Ink);R(22,7,25,6,Ink);
        R(26,5,17,6,Gold);R(24,8,21,4,Gold);R(29,4,11,4,Gold);
        R(29,5,3,2,Milk);Box(19,10,31,5,Gold);R(21,13,27,1,0xf59126);
        Box(32,5,6,6,Ink);R(34,6,2,4,Gold);R(33,7,4,2,Gold);
        if(hot)Dot(53,14+f%8,2,Teal);
        g.Restore(head);
        Paw(25,31+hop);if(m!=2 && m!=3)Paw(45,31-hop);
        if(m==1||m==10){
            int y=29+hop;
            Box(56,y+2,6,6,Milk);Box(47,y,11,10,m==1?Milk:Teal);
            R(49,y+1,7,2,Wood);R(51,y+5,3,2,Red);
            for(int j=0;j<3;j++)R(50+j*2+hop,y-3-j*2,2,2,Steel);
        }else if(m==2||m==3){
            Box(65,24,5,15,Steel);Box(58,37,19,4,Teal);
            Wheel(67,20,14,Milk);
            for(int j=0;j<4;j++){
                double a=j*Math.PI/2+f*(m==2?.21:.64);
                Dot(67+(int)Math.Round(Math.Cos(a)*7),20+(int)Math.Round(Math.Sin(a)*7),4,Blue);
            }
            Wheel(67,20,3,Gold);Box(47,28,12,3,Steel);Paw(48,28+hop*2);
        }else if(m==4){
            for(int j=0;j<5;j++){
                int y=24+(f+j*3)%8;
                R(68+j*3,y-3,4,42-y,Red);R(69+j*3,y+2,2,38-y,Gold);
            }
            Box(48,24,10,16,Red);Box(50,20,10,5,Steel);R(49,30,8,4,Milk);
            for(int j=0;j<6;j++)Dot(59+j*3,22+(j+f)%4,1+j/2,0x9fe5fa);
        }else if(m==5||m==6||m==11){
            Parcel(47,28+hop);
            if(m==5){Parcel(14,28);Parcel(30,28);Parcel(46,16);Parcel(62,28);Parcel(62,16);Parcel(54,4+beat);}
            if(m==6)Parcel(63,(f*2)%30);
            if(m==11)Parcel(64,28-hop);
        }else if(m==7||m==8){
            Box(69,21,13,15,Steel);Box(70,25,8,7,Ink);
            int end=m==8?73:57+hop*3;
            for(int j=45;j<end;j++)R(j,32+(int)(4*Math.Sin((j-45)*Math.PI/(end-45))),1,3,Ink);
            Box(end-3,27,7,7,m==8?Teal:Gold);R(end+4,28,3,4,Steel);
            Dot(76,23,1,m==8?Teal:Red);
        }else if(m==9){
            Wheel(25,35,7,Steel);Wheel(52,35,7,Steel);Box(25,33,28,4,Teal);
            Wheel(38,35,5,Gold);Dot(38+(int)(4*Math.Cos(f)),35+(int)(4*Math.Sin(f)),2,Ink);
            Box(51,24,3,12,Ink);Box(46,23,8,3,Ink);
            Box(66,21,14,9,Milk);R(68,23,2+f%9,5,Teal);R(80,23,2,5,Ink);
        }else if(m==12){
            int a=44+f%12;
            Box(a,21,21,16,Teal);Box(a+20,25,11,12,Blue);R(a+23,26,7,5,Milk);
            Wheel(a+6,38,3,Steel);Wheel(a+25,38,3,Steel);
            Box(a+7,25,6,8,Milk);R(a+6,24,8,2,Ink);
        }else{
            Box(52,24+hop,9,8,Ink);Box(46,28+hop,21,12,Wood);
            R(48,31+hop,17,2,Ink);R(55,31+hop,3,3,Gold);
            if(m==0){Box(20,27,9,12,Milk);R(22,29,5,3,Blue);R(22,34,5,1,Ink);}
            else{R(55,12+hop,3,8,Gold);R(52,15+hop,9,2,Gold);}
        }
        R(17,43,62,9,Ink);R(19,46,2,2,Teal);
        g.Restore(original);
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
        using(var font=new Font("Microsoft YaHei UI",4.6f*z,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var fmt=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})
            g.DrawString(label,font,Brushes.White,new RectangleF(21*z,43*z,57*z,9*z),fmt);
    }
}

