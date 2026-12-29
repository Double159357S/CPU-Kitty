struct Sample {
    public int cpu,ram,pulse;
    public string network;
    public bool offline,low;
    public uint quiet;
}

class Behavior {
    const int StartupMs=5000;
    public Sample current;
    public int heat;
    static readonly int[] limits={0,50,70,85,95};
    int eventMode;
    long expires, hotSince=-1, recovery=-1;
    int peak,firstPose;
    void TrackEffort(long ms){
        if(ms<StartupMs)return;
        if(heat>0){
            recovery=-1;
            if(hotSince<0)hotSince=ms;
            peak=System.Math.Max(peak,heat);
        }else if(hotSince>=0){
            if(peak==4 || ms-hotSince>=2000){
                firstPose=peak==4?25:peak==3?26:28;
                recovery=ms;
            }
            peak=0;
            hotSince=-1;
        }
    }
    int RecoveryPose(long ms){
        if(recovery<0)return 0;
        long elapsed=ms-recovery;
        int[] duration={1700,1450,1400,1150,1100};
        for(int pose=firstPose;pose<=29;pose++){
            if(elapsed<duration[pose-25])return pose;
            elapsed-=duration[pose-25];
        }
        return 0;
    }
    public void Update(Sample sample,long ms){
        current=sample;
        while(heat<4 && sample.cpu>=limits[heat+1])heat++;
        while(heat>0 && sample.cpu<limits[heat]-4)heat--;
        TrackEffort(ms);
        if(sample.offline && eventMode==8)expires=0;
        if(ms>=StartupMs && sample.pulse!=0){
            eventMode=sample.pulse;
            expires=ms+3000;
        }
    }
    public int Mode(long ms,bool roam){
        if(ms<StartupMs)return 0;
        if(current.cpu>=99)return 4;
        if(heat>=3)return 3;
        if(ms<expires)return eventMode;
        if(current.offline)return 7;
        if(current.low)return 9;
        if(heat>0)return heat==1?2:3;
        if(current.ram>=85)return 5;

        int pose=RecoveryPose(ms);
        if(pose!=0)return pose;
        if(current.quiet>=120000)return 24;
        if(current.quiet>=60000)return 14;
        if(current.quiet>=20000)return roam?16:1;
        return current.cpu>=25?15:1;
    }
}

