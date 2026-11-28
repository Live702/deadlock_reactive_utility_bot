using Bot.Contracts;

namespace Bot.Utility;

// n1 12:3x (post-demo; run 132: staging reached, then no hero came inside 615 u 3-D of a live enemy shrine, 0 Admitted).
// N5_FIRE_STAND, default OFF: the final step from the staging point to a FIRE stand.
//  - Shrine: the fire stand is any point within ShrineTarget3D (400 u) 3-D of the shrine origin. Preferred: the plinth
//    top (n4's route, then the mantle / dash climb). If, inside the staging radius, the 3-D distance to the shrine has
//    not improved by ProgressDistance within StallSeconds, the goal switches to a GROUND stand on our bearing from the
//    shrine, at our own height, at most GroundHorizontal (330 u) out and inside 400 u 3-D (horizontal shrinks with the
//    height gap). If the ground stand also stalls, the offer is withdrawn for BackoffSeconds (no stalling below it).
//  - Patron: the same, with the fire stand inside PatronFire3D of the Patron and the ground stand at PatronGroundHorizontal.
// A gap of more than GapSeconds between observations (another option won the selection) restarts the progress clock.
public sealed class FireStandPolicy
{
    public const float StageRadius=PlinthStaging.StageRadius,ProgressDistance=100,StallSeconds=5,GapSeconds=2,BackoffSeconds=20;
    public const float ShrineFire=BaseAssaultPolicy.ShrineTarget3D,GroundHorizontal=BaseAssaultPolicy.ShrineGroundStandHorizontal,StandMargin=15;
    public const float PatronFire3D=BaseAssaultPolicy.PatronFire3D,PatronGroundHorizontal=550;
    public enum Stage : byte { None, Top, Ground, AtFireStand, Withdrawn }
    public readonly record struct Verdict(Stage Stage,WorldPoint? Stand,float Distance3D,float Best,double SinceProgress,string Reason);
    ulong objective;uint life;Stage stage=Stage.None;double bestAt=double.NaN,last=double.NaN,withdrawnUntil=double.NegativeInfinity;float best=float.PositiveInfinity;WorldPoint? ground;
    public Stage Current=>stage;
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    static float D(WorldPoint a,WorldPoint b){float dz=a.Z-b.Z;float h=H(a,b);return MathF.Sqrt(h*h+dz*dz);}
    static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    public static float FireRange(bool patron)=>patron?PatronFire3D:ShrineFire;

    // A ground stand on our bearing from the objective, at our height, inside the fire range in 3-D. null if the height
    // gap alone exceeds the range.
    public static WorldPoint? GroundStand(WorldPoint objective,WorldPoint self,bool patron)
    {
        if(!Finite(objective)||!Finite(self))return null;
        float range=FireRange(patron)-StandMargin,dz=self.Z-objective.Z;if(MathF.Abs(dz)>=range)return null;
        float h=MathF.Min(patron?PatronGroundHorizontal:GroundHorizontal,MathF.Sqrt(range*range-dz*dz));
        float d=H(self,objective);float ux=1,uy=0;if(d>1){ux=(self.X-objective.X)/d;uy=(self.Y-objective.Y)/d;}
        return new(objective.X+ux*h,objective.Y+uy*h,self.Z);
    }
    // The host's acceptance of a nav-snapped ground stand: inside the fire range in 3-D and within the horizontal bound.
    public static bool AcceptGround(WorldPoint snapped,WorldPoint objective,bool patron)
        =>Finite(snapped)&&D(snapped,objective)<=FireRange(patron)&&H(snapped,objective)<=(patron?PatronGroundHorizontal:GroundHorizontal)+20;

    public Verdict Observe(double now,uint actorLife,ulong objectiveId,WorldPoint self,WorldPoint objective,bool patron)
    {
        if(!double.IsFinite(now)||!Finite(self)||!Finite(objective))return default;
        if(objectiveId!=objective_||actorLife!=life){objective_=objectiveId;life=actorLife;Restart(now);withdrawnUntil=double.NegativeInfinity;}
        float d=D(self,objective);
        if(now<withdrawnUntil)return new(Stage.Withdrawn,null,d,d,0,"StandStalled_Backoff");
        if(H(self,objective)>StageRadius){Restart(now);return new(Stage.None,null,d,d,0,"OutsideStageRadius");}
        if(double.IsNaN(last)||now<last||now-last>GapSeconds)Restart(now);   // another option held the selection
        last=now;
        if(d<=FireRange(patron))
        {
            // Inside the fire range: hold here (the ground stand if we came by it, else our own position).
            best=MathF.Min(best,d);bestAt=now;var hold=stage==Stage.Ground?ground:self;stage=stage==Stage.Ground?Stage.Ground:Stage.AtFireStand;
            return new(Stage.AtFireStand,hold,d,best,0,"InsideFireRange");
        }
        if(stage is Stage.None or Stage.AtFireStand)stage=Stage.Top;
        if(float.IsPositiveInfinity(best)||d<=best-ProgressDistance){best=d;bestAt=now;}
        double since=now-bestAt;
        if(since>=StallSeconds)
        {
            if(stage==Stage.Top&&GroundStand(objective,self,patron) is{} g){stage=Stage.Ground;ground=g;best=d;bestAt=now;return new(Stage.Ground,g,d,d,since,"TopStalled_GroundStand");}
            var was=stage;withdrawnUntil=now+BackoffSeconds;Restart(now);
            return new(Stage.Withdrawn,null,d,d,since,was==Stage.Ground?"GroundStandStalled":"TopStalled_NoGroundStand");
        }
        return new(stage,stage==Stage.Ground?ground:null,d,best,since,stage==Stage.Ground?"GroundStand":"Top");
    }
    ulong objective_{get=>objective;set=>objective=value;}
    void Restart(double now){best=float.PositiveInfinity;bestAt=now;last=now;ground=null;stage=Stage.None;}
}
