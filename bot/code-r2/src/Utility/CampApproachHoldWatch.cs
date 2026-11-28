namespace Bot.Utility;

// n1/n2 10:00 GO (run 124: a camp approach held a bot in place 97 s, "ApproachPublicCamp;OccupancyUnknown", stand =
// self, no MoveTo, past its own 45 s trip cap). N5_CAMP_APPROACH_NO_HOLD: while a camp approach is active, a bot that
// moves less than HeldDistance in HeldSeconds while still farther than ArrivalDistance from its approach point is
// HELD IN PLACE: the trip ends (return) and that camp is not offered again for BackoffSeconds. Pure, outcome-judged.
public sealed class CampApproachHoldWatch
{
    public const float HeldDistance=100,ArrivalDistance=150;public const double HeldSeconds=8,BackoffSeconds=60;
    int camp=-1;uint life;float ax,ay;double at=double.NaN;readonly Dictionary<int,double> blocked=new();
    public bool Blocked(int c,double now)=>blocked.TryGetValue(c,out double until)&&now<until;
    // Returns true when the approach to `activeCamp` is held in place and must end now.
    public bool Observe(uint actorLife,int activeCamp,bool approaching,double now,float x,float y,float? toApproachPoint)
    {
        if(!approaching||activeCamp<0||!double.IsFinite(now)||!float.IsFinite(x)||!float.IsFinite(y)){camp=-1;return false;}
        if(camp!=activeCamp||life!=actorLife||double.IsNaN(at)||now<at){camp=activeCamp;life=actorLife;ax=x;ay=y;at=now;return false;}
        if(MathF.Sqrt((x-ax)*(x-ax)+(y-ay)*(y-ay))>=HeldDistance){ax=x;ay=y;at=now;return false;}
        if(now-at<HeldSeconds||toApproachPoint is not{} d||!float.IsFinite(d)||d<=ArrivalDistance)return false;
        blocked[activeCamp]=now+BackoffSeconds;camp=-1;at=double.NaN;return true;
    }
}
