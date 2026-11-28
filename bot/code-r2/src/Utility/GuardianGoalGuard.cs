using Bot.Contracts;

namespace Bot.Utility;

// n1 05:3x (run 109 face-tank 24 -> 89 bot-s; USER: never enter a Guardian's range unless our wave is tanking it).
// One final filter on the mover goal, whatever chose it (stand, chase, camp route, escape): a goal inside an enemy
// Guardian's public attack range (+ Margin) while that Guardian is NOT tanked by our troopers is moved to the range
// edge on the same bearing from the Guardian (the goal's bearing; the bot's own if the goal is on the Guardian).
// Repeated for overlapping ranges (at most 3 passes). Then the ROUTE: exit first when inside, go around the edge when
// the straight walk would cut the range. Unknown range or unknown positions change nothing.
public static class GuardianGoalGuard
{
    public const float Margin=100;
    public readonly record struct Guardian(uint Handle,WorldPoint Position,float? Range,bool Tanked);
    public enum RouteKind : byte { None, Exit, Around }
    public readonly record struct Result(WorldPoint Goal,bool Changed,uint Guardian,float Range,float GoalDistanceBefore,RouteKind Route=RouteKind.None);
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    static bool Any(WorldPoint p,ReadOnlySpan<Guardian> gs){foreach(var g in gs)if(!g.Tanked&&Inside(p,g))return true;return false;}
    public static bool Inside(WorldPoint p,in Guardian g)=>g.Range is{} r&&float.IsFinite(r)&&r>0&&H(p,g.Position)<=r+Margin;
    // retreat (n1 09:3x, run 123): an Escape/RetreatHeal inside an untanked range ALWAYS exits radially first (the shortest
    // way out of the damage disc); a diagonal "outward" goal kept us in the disc for seconds.
    public static Result Apply(WorldPoint goal,WorldPoint self,ReadOnlySpan<Guardian> guardians,bool retreat=false)
    {
        if(!float.IsFinite(goal.X)||!float.IsFinite(goal.Y)||!float.IsFinite(self.X)||!float.IsFinite(self.Y))return new(goal,false,0,0,0);
        var g0=goal;bool changed=false;uint which=0;float range=0,before=0;var route=RouteKind.None;
        for(int pass=0;pass<3;pass++)
        {
            bool moved=false;
            foreach(var g in guardians)
            {
                if(g.Tanked||!Inside(goal,g))continue;
                float r=g.Range!.Value+Margin+1;
                float dx=goal.X-g.Position.X,dy=goal.Y-g.Position.Y,l=MathF.Sqrt(dx*dx+dy*dy);
                if(l<1){dx=self.X-g.Position.X;dy=self.Y-g.Position.Y;l=MathF.Sqrt(dx*dx+dy*dy);}
                if(l<1||!float.IsFinite(l))continue;   // no bearing: leave it (receipt shows it)
                if(!changed){which=g.Handle;range=g.Range.Value;before=H(g0,g.Position);}
                goal=new(g.Position.X+dx/l*r,g.Position.Y+dy/l*r,goal.Z);changed=moved=true;
            }
            if(!moved)break;
        }
        // Overlapping ranges can oscillate: if still inside one, hold our own position when it is outside them all,
        // else step out from the nearest such Guardian along our own bearing.
        if(changed&&Any(goal,guardians))
        {
            if(!Any(self,guardians))goal=new(self.X,self.Y,goal.Z);
            else
            {
                Guardian? near=null;float best=float.PositiveInfinity;
                foreach(var g in guardians)if(!g.Tanked&&Inside(self,g)&&H(self,g.Position)<best){best=H(self,g.Position);near=g;}
                if(near is{} n&&best>=1){float r=n.Range!.Value+Margin+1;goal=new(n.Position.X+(self.X-n.Position.X)/best*r,n.Position.Y+(self.Y-n.Position.Y)/best*r,goal.Z);}
            }
        }
        // ROUTE (run 109: the goals were outside, the walk to them crossed the range). The mover walks roughly straight
        // at its goal, so: if we stand inside an untanked range and the goal does not lead outward, first exit
        // radially; if we stand outside and the straight line to the goal cuts an untanked range, go around its edge
        // (a waypoint on the ring at most RingStepDegrees round from our bearing toward the goal's).
        foreach(var g in guardians)
        {
            if(g.Tanked||g.Range is not{} gr||!float.IsFinite(gr)||gr<=0)continue;
            float ring=gr+Margin+RingClearance,sd=H(self,g.Position);
            if(sd<1)continue;
            float ox=(self.X-g.Position.X)/sd,oy=(self.Y-g.Position.Y)/sd;   // outward bearing at our position
            if(sd<=gr+Margin)
            {
                float gx=goal.X-self.X,gy=goal.Y-self.Y,gl=MathF.Sqrt(gx*gx+gy*gy);
                if(retreat||gl<1||(gx*ox+gy*oy)/gl<.5f)   // retreat, or not clearly outward: exit first
                {
                    if(!changed){which=g.Handle;range=gr;before=H(g0,g.Position);}
                    goal=new(g.Position.X+ox*ring,g.Position.Y+oy*ring,goal.Z);changed=true;route=RouteKind.Exit;
                }
                break;
            }
            // n5 07:35 J21: only an IMMINENT crossing matters (the mover follows the nav path, not this straight line). A
            // far Guardian whose disk a long line happens to cut must not turn a 14,000 u trip into a ring walk beside it.
            if(sd<=gr+Margin+RouteHorizon&&SegmentDistance(self,goal,g.Position)<gr+Margin)
            {
                float a=MathF.Atan2(oy,ox),b=MathF.Atan2(goal.Y-g.Position.Y,goal.X-g.Position.X);
                float d=b-a;while(d>MathF.PI)d-=2*MathF.PI;while(d< -MathF.PI)d+=2*MathF.PI;
                float step=MathF.Sign(d)*MathF.Min(MathF.Abs(d),RingStepDegrees*MathF.PI/180);
                if(!changed){which=g.Handle;range=gr;before=H(g0,g.Position);}
                goal=new(g.Position.X+MathF.Cos(a+step)*ring,g.Position.Y+MathF.Sin(a+step)*ring,goal.Z);changed=true;route=RouteKind.Around;
                break;
            }
        }
        return new(goal,changed,which,range,before,route);
    }
    public const float RingClearance=60,RingStepDegrees=40,RouteHorizon=1200;
    static float SegmentDistance(WorldPoint a,WorldPoint b,WorldPoint p)
    {
        float vx=b.X-a.X,vy=b.Y-a.Y,l2=vx*vx+vy*vy;if(l2<1)return H(a,p);
        float u=Math.Clamp(((p.X-a.X)*vx+(p.Y-a.Y)*vy)/l2,0,1);
        return H(new(a.X+vx*u,a.Y+vy*u,0),p);
    }
}
