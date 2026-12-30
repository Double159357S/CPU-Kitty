using System;
using System.IO;
using System.Drawing;

partial class Kitty {
    static bool trace;
    int previous=-1;
    void TraceState(long ms,int m,int heat){
        if(!trace || (previous==m && frame%13!=0))return;
        previous=m;
        File.AppendAllText("trace.log",String.Format("{0}ms {1} CPU={2} RAM={3} network={4} idle={5} heat={6} x={7}\r\n",
            ms,modes[m],brain.current.cpu,brain.current.ram,brain.current.network,brain.current.quiet,heat,Left));
    }
    static int passed;
    static void Expect(bool ok,string name){
        if(!ok)throw new InvalidOperationException(name);
        passed++;
    }
    static void CheckRules(){
        Expect(CpuUtility.Normalize(49.5)==50,"CPU rounding");
        Expect(CpuUtility.Normalize(124)==100,"CPU boost");
        Expect(CpuUtility.Normalize(0)==0,"CPU idle");
        Expect(CpuUtility.Normalize(double.NaN)==null,"CPU fallback");
        Expect(Caption(2,1)=="呼呼呼～","fan caption");
        Expect(Caption(3,3)=="滴答滴答～","rain caption");
        Expect(Caption(3,4)=="雪落鼻尖啦","snow caption");
        Expect(Caption(4,4)==modes[4],"fire caption");
        using(var image=new Bitmap(360,100))
        using(var g=Graphics.FromImage(image)){
            for(int z=2;z<=5;z++){
                using(var font=new Font("Microsoft YaHei UI",15*z/4f,FontStyle.Bold,GraphicsUnit.Pixel)){
                    foreach(string line in modes){
                        if(line.Length>0)Expect(g.MeasureString("CPU 100%  "+line,font).Width<=43*z,line);
                    }
                }
            }
        }
        var screen=new Rectangle(-1920,100,1920,1080);
        foreach(int z in new[]{2,3,4,5})
        foreach(int m in new[]{2,3,4})
        foreach(int x in new[]{0,1,2})
        foreach(int y in new[]{0,1,2}){
            Point loc=new Point(screen.Left+x*(1920-72*z)/2,100+y*(1080-99*z)/2);
            var a=Target(screen,loc,z,m);
            double radians=a.angle*Math.PI/180;
            double dx=Math.Cos(radians)*(a.mirror?-1:1),dy=Math.Sin(radians);
            double tx=-960-a.outlet.X,ty=640-a.outlet.Y;
            Expect(Math.Abs(dx*ty-dy*tx)<1 && dx*tx+dy*ty>=-1,"aim");
        }
        using(var sample=new Bitmap(864,608))
        using(var g=Graphics.FromImage(sample)){
            g.Clear(Color.FromArgb(238,241,247));
            for(int i=0;i<6;i++){
                int m=i==0?2:i<4?3:4;
                g.ResetTransform();g.TranslateTransform(i%3*288,i/3*304);
                Draw(g,m,7,4,Caption(m,i+1),i%2==1,0,Math.Min(4,i+1),i%2==0?-30:30);
            }
            sample.Save("directions.png");
        }
        var link=new Connection();
        var system=new Behavior();
        bool?[] readings={true,true,false,false,null,true,true,false,true,true,true};
        int[] wanted={1,1,7,7,7,8,8,7,8,8,1};
        int[] at={5000,6000,7000,8000,9000,10000,11000,12000,13000,15999,16000};
        for(int j=0;j<readings.Length;j++){
            var sample=new Sample();
            link.Apply(ref sample,readings[j]);
            system.Update(sample,at[j]);
            Expect(system.Mode(at[j],true)==wanted[j],"connection "+j);
        }
        var first=new Sample();
        new Connection().Apply(ref first,false);
        Expect(first.offline && first.pulse==0,"start offline");
        Expect(modes[6]=="","unused pose");
        var effort=new Behavior();
        effort.Update(new Sample{cpu=96},31000);
        effort.Update(new Sample{cpu=9},32500);
        int[] times={0,1700,3150,4550,5700,6800};
        for(int k=0;k<times.Length;k++)
            Expect(effort.Mode(32500+times[k],true)==(k==5?1:25+k),"recovery "+k);
        effort.Update(new Sample{cpu=95},42000);
        effort.Update(new Sample(),43000);
        effort.Update(new Sample{cpu=80},46200);
        Expect(effort.Mode(46200,true)==3,"fan interrupts drink");
        effort.Update(new Sample(),47400);
        Expect(effort.Mode(47400,true)==1,"brief warm spike");
        for(int i=0;i<16;i++)Expect(Array.IndexOf(drink,i)>=0,"coffee frame "+i);
        for(int k=0;k<drink.Length;k++)Expect(Sip(onset[k],false)==drink[k],"sip timing");
        Expect(Sip(5200,false)==0,"sip loop");
        var b=new Behavior();
        b.Update(new Sample{cpu=100,pulse=12},4999);
        Expect(b.Mode(4999,true)==0,"startup");
        Expect(b.Mode(5000,true)==4,"deadline");
        b.Update(new Sample(),5000);
        Expect(b.Mode(5000,true)==1,"discard startup pulse");
        int[] levels={49,50,69,70,84,85,94,95,100,91,90,80,65,45};
        int[] expected={0,1,1,2,2,3,3,4,4,4,3,2,1,0};
        for(int i=0;i<levels.Length;i++){
            b.Update(new Sample{cpu=levels[i]},31000);
            Expect(b.heat==expected[i],"CPU "+levels[i]);
        }
        foreach(int pulse in new[]{8,10,11,12}){
            b.Update(new Sample{pulse=pulse},40000);
            b.Update(new Sample(),41000);
            Expect(b.Mode(42999,true)==pulse,"pulse "+pulse);
            Expect(b.Mode(43000,true)==1,"expiry");
        }
        Sample[] inputs={new Sample{offline=true},new Sample{low=true},new Sample{ram=85},
            new Sample{quiet=20000},new Sample{quiet=60000},
            new Sample{quiet=120000},new Sample(),new Sample{cpu=25},new Sample{cpu=50},
            new Sample{cpu=70},new Sample{cpu=86,offline=true,pulse=11}};
        int[] modesExpected={7,9,5,16,14,24,1,15,2,3,3};
        for(int i=0;i<inputs.Length;i++){
            b.Update(inputs[i],50000);
            Expect(b.Mode(50000,true)==modesExpected[i],"input "+i);
        }
        b.Update(new Sample{quiet=30000},51000);
        b.Update(new Sample{quiet=30000},60000);
        Expect(b.Mode(60000,false)==1,"pinned");
        b.current.quiet=119999;
        Expect(b.Mode(61000,true)==14,"rest");
        b.current.quiet=120000;
        Expect(b.Mode(61001,true)==24,"sleep");
        b.current.quiet=0;
        Expect(b.Mode(61002,true)==1,"wake without CPU sample");
        b.Update(new Sample{cpu=96,quiet=150000},62000);
        Expect(b.Mode(62000,true)==3 && b.heat==4,"cooling during idle");
        using(var test=new Kitty()){
            test.loop.Stop();
            try{
                test.path=Path.GetTempFileName();
                try{
                    test.roam.Checked=true;
                    var left=System.Windows.Forms.MouseButtons.Left;
                    test.OnMouseDown(new System.Windows.Forms.MouseEventArgs(left,1,10,10,0));
                    test.OnMouseMove(new System.Windows.Forms.MouseEventArgs(left,0,20,10,0));
                    test.OnMouseUp(new System.Windows.Forms.MouseEventArgs(left,1,20,10,0));
                    Expect(test.roam.Checked && File.ReadAllLines(test.path)[3]=="True","drag keeps roaming enabled");
                    int x=test.Left;
                    test.Animate(19999,19999);
                    Expect(test.Left==x,"before patrol");
                    test.Animate(20000,20000);
                    Expect(test.lastPose==16,"patrol starts at 20s");
                    for(int t=20016;t<=20992;t+=16){
                        int prev=test.Left;
                        test.Animate(t,(uint)t);
                        Expect(Math.Abs(test.Left-prev)<=2,"steady patrol");
                    }
                    Expect(test.Left!=x,"patrol moves");
                    x=test.Left;
                    test.Animate(21000,0);
                    Expect(test.Left==x,"input stops patrol");
                    test.Animate(81000,60000);
                    Expect(test.Left==x && test.lastPose==14,"rest after patrol");
                    test.roam.Checked=false;
                    test.Animate(90000,25000);
                    Expect(test.Left==x,"manual pin");
                }finally{File.Delete(test.path);}
                for(int i=1;i<=4;i++){
                    test.weather.PaintEffect(test,i,1000*i);
                    Expect(test.weather.Visible,"weather window "+i);
                }
                test.weather.PaintEffect(test,0,5000);
                Expect(!test.weather.Visible,"clear weather");
            }finally{test.weather.Dispose();}
        }
        using(var bmp=new Bitmap(800,480))
        using(var g=Graphics.FromImage(bmp)){
            g.Clear(Color.FromArgb(31,42,59));
            for(int i=0;i<4;i++){
                var save=g.Save();
                g.TranslateTransform(i%2*400,i/2*240);
                g.SetClip(new Rectangle(0,0,400,240));
                DrawWeather(g,new Point(i%2==0?30:370,210),new Point(200,120),100,i+1,890);
                g.Restore(save);
            }
            bmp.Save("weather-test.png");
        }
    }
}




