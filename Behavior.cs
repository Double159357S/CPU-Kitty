struct Sample {
    public int cpu,ram,pulse;
    public double speed;
    public bool offline,low;
    public uint quiet;
}

class Behavior {
    public Sample current;
    public int heat;
    static readonly int[] limits={0,50,70,85,95};
    int eventMode;
    long expires;
    public void Update(Sample sample,long ms){
        current=sample;
        while(heat<4 && sample.cpu>=limits[heat+1])heat++;
        while(heat>0 && sample.cpu<limits[heat]-4)heat--;
        if(ms>=30000 && sample.pulse!=0){
            eventMode=sample.pulse;
            expires=ms+3000;
        }
    }
    public int Mode(long ms,bool roam){
        if(ms<30000)return 0;
        if(current.cpu>=99)return 4;
        if(heat>=3)return 3;
        if(ms<expires)return eventMode;
        if(current.offline)return 7;
        if(current.low)return 9;
        if(heat>0)return heat==1?2:3;
        if(current.ram>=85)return 5;
        if(current.speed>=1)return 6;
        if(current.quiet>=120000)return 24;
        if(current.quiet>=60000)return 14;
        if(current.quiet>=20000)return roam?16:1;
        return current.cpu>=25?15:1;
    }
}

