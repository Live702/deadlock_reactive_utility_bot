using Bot.Contracts;

namespace Bot.Utility;

// R2 (USER: "jump onto the plinth"; n8 04:16 read of Valve's traversal, re-implemented, no code copied). Valve climbs a
// Jump/Climb link that rises above step height by facing the waypoint, moving toward it and pressing MANTLE, retrying
// every 0.3 s. Ours, for a goal on a ledge above us near an enemy shrine: an attempt = Jump at once, Mantle at +0.15 s and
// +0.45 s, while walking at the goal; judged at +1.0 s (z rose to within 60 u of the goal = climbed). An attempt starts
// when close (<= 220 u horizontal) or stalled (< 32 u horizontal progress in 0.5 s). At most 8 attempts per 30 s.
public sealed class PlinthClimbPolicy
{
    public const float StepRise=24,MaxRise=134,MaxHorizontal=450,CloseHorizontal=220,StallDistance=32,StallSeconds=.5f,ClimbedMargin=60,AttemptSeconds=1;
    public const int MaxAttempts=8;public const float AttemptWindow=30;
    public enum Press : byte { None, Jump, Mantle }
    public readonly record struct Action(bool Active,Press Press,int Attempt,bool Started,bool Judged,bool Climbed,float ZBefore,float ZAfter);
    double attemptAt=double.NaN,anchorAt=double.NaN;WorldPoint anchor;float z0;int attempt;bool p1,p2;readonly Queue<double> recent=new();
    public int Attempts=>attempt;
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    public static bool Applies(WorldPoint self,WorldPoint goal,bool nearShrine,bool onZipline)
        =>nearShrine&&!onZipline&&float.IsFinite(self.Z)&&float.IsFinite(goal.Z)&&goal.Z-self.Z>=StepRise&&goal.Z-self.Z<=MaxRise&&H(self,goal)<=MaxHorizontal;   // n2 07:51: mantle-height rises only (no jump spam at a tall wall)
    public Action Observe(double now,WorldPoint self,WorldPoint goal,bool nearShrine,bool onZipline)
    {
        if(!double.IsFinite(now))return default;
        if(!double.IsNaN(attemptAt))
        {
            double t=now-attemptAt;
            if(t>=AttemptSeconds)
            {
                bool climbed=self.Z>=goal.Z-ClimbedMargin;attemptAt=double.NaN;anchorAt=now;anchor=self;
                return new(false,Press.None,attempt,false,true,climbed,z0,self.Z);
            }
            if(onZipline){attemptAt=double.NaN;return default;}
            Press press=Press.None;
            if(t>=.15&&!p1){p1=true;press=Press.Mantle;}
            else if(t>=.45&&!p2){p2=true;press=Press.Mantle;}
            return new(true,press,attempt,false,false,false,z0,self.Z);
        }
        if(!Applies(self,goal,nearShrine,onZipline)){anchorAt=double.NaN;return default;}
        if(double.IsNaN(anchorAt)||now<anchorAt){anchorAt=now;anchor=self;}
        bool close=H(self,goal)<=CloseHorizontal;
        bool stalled=now-anchorAt>=StallSeconds&&H(self,anchor)<StallDistance;
        if(now-anchorAt>=StallSeconds&&!stalled){anchorAt=now;anchor=self;}
        if(!close&&!stalled)return default;
        while(recent.Count>0&&now-recent.Peek()>AttemptWindow)recent.Dequeue();
        if(recent.Count>=MaxAttempts)return default;
        recent.Enqueue(now);attempt++;attemptAt=now;z0=self.Z;p1=p2=false;
        return new(true,Press.Jump,attempt,true,false,false,z0,self.Z);
    }
}
