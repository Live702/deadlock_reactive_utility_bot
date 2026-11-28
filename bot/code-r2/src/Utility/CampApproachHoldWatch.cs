namespace Bot.Utility;

// n1/n2 10:00 GO, n2 10:05 hold + 10:01 amendment (run 124: a camp approach held a bot in place 97 s,
// "ApproachPublicCamp;OccupancyUnknown", stand = self, NO approach point, no MoveTo, past its own 45 s trip cap).
// N5_CAMP_APPROACH_NO_HOLD: while a camp approach is active, a bot that moves less than HeldDistance in HeldSeconds is
// HELD IN PLACE unless it is within ArrivalDistance of a known approach point (inspection's job). An UNKNOWN distance
// (no approach point) counts as held. First hold in an approach: Retarget (the host sends it to the camp's public
// inspection point). A second hold in the same approach, or no inspection point: End (return) and refuse the camp for
// BackoffSeconds. Pure, outcome-judged.
public sealed class CampApproachHoldWatch
{
    public const float HeldDistance=100,ArrivalDistance=150;public const double HeldSeconds=8,BackoffSeconds=60;
    public enum Verdict : byte { None, Retarget, End }
    int camp=-1,holds;uint life;float ax,ay;double at=double.NaN;readonly Dictionary<int,double> blocked=new();
    // Run 130: the hold count reset whenever the trip phase flickered out of Approaching, so the second hold (End) never
    // came and approaches cycled 30+ s. Holds now persist per camp for HoldMemorySeconds (same life).
    public const double HoldMemorySeconds=60;readonly Dictionary<int,(int Holds,double At)> campHolds=new();
    public int Holds=>holds;
    public bool Blocked(int c,double now)=>blocked.TryGetValue(c,out double until)&&now<until;
    public Verdict Observe(uint actorLife,int activeCamp,bool approaching,double now,float x,float y,float? toApproachPoint)
    {
        if(!approaching||activeCamp<0||!double.IsFinite(now)||!float.IsFinite(x)||!float.IsFinite(y)){camp=-1;holds=0;return Verdict.None;}
        if(life!=actorLife){campHolds.Clear();}
        if(camp!=activeCamp||life!=actorLife||double.IsNaN(at)||now<at){camp=activeCamp;life=actorLife;ax=x;ay=y;at=now;holds=0;return Verdict.None;}
        if(MathF.Sqrt((x-ax)*(x-ax)+(y-ay)*(y-ay))>=HeldDistance){ax=x;ay=y;at=now;return Verdict.None;}
        if(now-at<HeldSeconds)return Verdict.None;
        if(toApproachPoint is{} d&&float.IsFinite(d)&&d<=ArrivalDistance)return Verdict.None;   // at a known point: inspection decides
        int prior=campHolds.TryGetValue(activeCamp,out var ch)&&now-ch.At<=HoldMemorySeconds?ch.Holds:0;
        holds=prior+1;campHolds[activeCamp]=(holds,now);ax=x;ay=y;at=now;
        if(holds>=2){End(activeCamp,now);return Verdict.End;}
        return Verdict.Retarget;
    }
    // The host could not place an inspection point (or gave up): end now.
    public void End(int c,double now){blocked[c]=now+BackoffSeconds;camp=-1;holds=0;at=double.NaN;campHolds.Remove(c);}
}
