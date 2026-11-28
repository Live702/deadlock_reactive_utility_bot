namespace Bot.Utility;

// N5_ESCAPE_NO_PROGRESS (run 121: one bot frozen 138 s, 559 Escape plans toward an unreachable stand). A goal is STALLED
// when, outside arrival, the distance to it has not fallen by MinimumGain within Window. A new goal (moved more than
// GoalMoved) restarts the watch. USER-visible bar (n1 09:01): release to the next-best option within about 2 s.
public sealed class GoalProgressWatch
{
    public const float MinimumGain=100f,Arrival=150f,GoalMoved=300f;public const double Window=2;
    private double startAt=double.NaN;private float startDistance;private float gx,gy,gz;private bool has;
    public bool Observe(double now,float distance,float goalX,float goalY,float goalZ)
    {
        if(!double.IsFinite(now)||!float.IsFinite(distance)){Reset();return false;}
        if(distance<=Arrival){Reset();return false;}
        bool moved=!has||MathF.Sqrt((goalX-gx)*(goalX-gx)+(goalY-gy)*(goalY-gy)+(goalZ-gz)*(goalZ-gz))>GoalMoved;
        if(moved||double.IsNaN(startAt)||now<startAt){has=true;gx=goalX;gy=goalY;gz=goalZ;startAt=now;startDistance=distance;return false;}
        if(startDistance-distance>=MinimumGain){startAt=now;startDistance=distance;return false;}
        return now-startAt>=Window;
    }
    public void Reset(){startAt=double.NaN;has=false;}
}
