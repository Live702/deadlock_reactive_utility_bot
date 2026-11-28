using Bot.Contracts;

namespace Bot.Utility;

// Option B R3 (n2 04:26, mandatory, outcome-judged): OUR OWN stall and unstick recovery. The native mover is only the
// locomotion subroutine (n1 04:16); the decision to recover, and how, is ours. Stalled = a move is wanted toward a goal
// more than ArriveRadius away and we moved less than ProgressDistance (horizontal) in StallSeconds. Escalation, each
// step re-measured from where it leaves us: 1 back-off + strafe left with a jump, 2 the same to the right, 3 a detour
// point DetourDistance to the side for DetourSeconds (the host snaps it to the nav mesh), then repeat. Any real
// progress resets to normal walking and counts as a recovery.
public sealed class UnstickPolicy
{
    public const float StallSeconds=2,ProgressDistance=100,ArriveRadius=120,ManeuverSeconds=.7f,DetourSeconds=2.5f,DetourDistance=350;
    public enum Kind : byte { None, Maneuver, Detour }
    public readonly record struct Action(Kind Kind,int Stage,float DirX,float DirY,bool Jump,WorldPoint? Detour,bool StageStarted,bool Recovered,float StalledSeconds,float Moved);

    WorldPoint anchor;double anchorAt=double.NaN,stageAt;int stage;bool inStep;WorldPoint? detour;
    public int Stage=>stage;public long Stalls,Recoveries;public int Cycles;

    public void Reset(){anchorAt=double.NaN;stage=0;inStep=false;detour=null;}
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));

    public Action Observe(double now,WorldPoint self,WorldPoint goal,bool moveWanted)
    {
        if(!double.IsFinite(now)||!float.IsFinite(self.X)||!float.IsFinite(self.Y)||!float.IsFinite(goal.X)||!float.IsFinite(goal.Y)
           ||!moveWanted||H(self,goal)<=ArriveRadius){Reset();return default;}
        if(double.IsNaN(anchorAt)||now<anchorAt){anchor=self;anchorAt=now;stage=0;inStep=false;detour=null;}
        if(inStep)
        {
            float span=stage==3?DetourSeconds:ManeuverSeconds;
            if(now-stageAt<span)return stage==3?new(Kind.Detour,3,0,0,false,detour,false,false,(float)(now-stageAt),H(self,anchor)):Maneuver(self,goal,false);
            // The step is over: walk normally again and judge it by the outcome from here.
            inStep=false;anchor=self;anchorAt=now;detour=null;return default;
        }
        // Normal walking (stage 0) or probing the last step's outcome (stage > 0): progress toward the goal, or any
        // real displacement while walking normally, re-anchors.
        float moved=H(self,anchor),gained=H(anchor,goal)-H(self,goal);
        if(gained>=ProgressDistance||stage==0&&moved>=ProgressDistance)
        {
            bool recovered=stage>0;if(recovered)Recoveries++;
            float took=(float)(now-anchorAt);anchor=self;anchorAt=now;stage=0;
            return recovered?new(Kind.None,0,0,0,false,null,false,true,took,gained):default;
        }
        if(now-anchorAt<StallSeconds)return default;
        // Stalled, or the last step did not free us: escalate.
        if(stage==0)Stalls++;
        if(stage>=3){stage=1;Cycles++;}else stage++;
        stageAt=now;inStep=true;
        if(stage==3)
        {
            var (px,py)=Perp(self,goal,Cycles%2==0?1:-1);
            detour=new(self.X+px*DetourDistance,self.Y+py*DetourDistance,self.Z);
            return new(Kind.Detour,3,0,0,false,detour,true,false,(float)(now-anchorAt),moved);
        }
        return Maneuver(self,goal,true);
    }
    Action Maneuver(WorldPoint self,WorldPoint goal,bool started)
    {
        float dx=goal.X-self.X,dy=goal.Y-self.Y,l=MathF.Sqrt(dx*dx+dy*dy);if(l<1e-3f){dx=1;dy=0;l=1;}dx/=l;dy/=l;
        var (px,py)=Perp(self,goal,stage==1?1:-1);
        // back off a little and step to the side: (-0.5 along the goal) + (1 sideways), normalised
        float mx=-.5f*dx+px,my=-.5f*dy+py,m=MathF.Sqrt(mx*mx+my*my);
        return new(Kind.Maneuver,stage,mx/m,my/m,started,null,started,false,0,0);
    }
    static (float,float) Perp(WorldPoint self,WorldPoint goal,int side)
    {
        float dx=goal.X-self.X,dy=goal.Y-self.Y,l=MathF.Sqrt(dx*dx+dy*dy);if(l<1e-3f)return (0,side);
        return (-dy/l*side,dx/l*side);
    }
}
