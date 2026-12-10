namespace MetaBot.Model;
// Read-only measurement bookkeeping: missing samples are not false observations.
public sealed class ZiplineWitnessCounts
{
    public long Samples {get;private set;}public long Unknown {get;private set;}public long Using {get;private set;}
    public long LongGoalUnknown {get;private set;}
    public long LongGoalSamples {get;private set;}public long LongGoalUsing {get;private set;}
    public long UnobservedTicks {get;private set;}public int LastTick {get;private set;}=int.MinValue;
    public bool Add(int tick,bool? usingZipline,bool longGoal)
    {
        if(tick==LastTick)return false;
        if(LastTick!=int.MinValue&&tick>LastTick+1)UnobservedTicks+=(long)tick-LastTick-1;
        if(tick<LastTick)return false;
        LastTick=tick;Samples++;
        if(usingZipline is null)Unknown++;else if(usingZipline==true)Using++;
        if(longGoal){LongGoalSamples++;if(usingZipline is null)LongGoalUnknown++;if(usingZipline==true)LongGoalUsing++;}
        return true;
    }
}
