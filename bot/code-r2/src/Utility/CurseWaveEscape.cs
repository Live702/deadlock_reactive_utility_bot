using Bot.Contracts;
namespace Bot.Utility;
// N5_CURSE_WAVE_EMERGENCY (USER 23:03-23:05 via n1/n3): the curse removes primary fire, abilities and stamina, so no player
// would choose to be in it. A detected, telegraphed curse wave with us inside its radius + margin is a HARD emergency:
// leave now, preempting every ordinary objective; only a stun (we cannot move) exempts. No utility input exists here,
// so the decision is 100% by construction.
public enum CurseWaveAction { None, Escape, StunnedCannotMove }
public static class CurseWaveEscape
{
    // n8: the Patron aoe_wave ring reaches ~472 u. Exit radius 590 u (~15 m, USER's bound) = 472 + 118 u margin
    // (disclosed prior). Hold 1.5 s after the cast delay ends (the existing CurseWaveHoldSeconds prior).
    public const float RingRadius=472,ExitRadius=590,HoldSeconds=1.5f;
    public static float Horizontal(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    public static bool Inside(WorldPoint self,WorldPoint centre)=>Finite(self)&&Finite(centre)&&Horizontal(self,centre)<=ExitRadius;
    public static CurseWaveAction Decide(bool waveActive,bool inside,bool stunned)
        =>!waveActive||!inside?CurseWaveAction.None:stunned?CurseWaveAction.StunnedCannotMove:CurseWaveAction.Escape;
    // Nearest point outside the exit radius: straight out from the centre through us (a fixed direction if on the centre).
    public static WorldPoint ExitPoint(WorldPoint self,WorldPoint centre,float clearance=25)
    {
        float dx=self.X-centre.X,dy=self.Y-centre.Y,l=MathF.Sqrt(dx*dx+dy*dy);
        if(!(l>1)){dx=1;dy=0;l=1;}
        float r=ExitRadius+clearance;
        return new(centre.X+dx/l*r,centre.Y+dy/l*r,self.Z);
    }
    // Active while the native cast delay is on, and HoldSeconds after it ends (the ring is still expanding).
    public static bool Active(bool inCastDelay,double lastCastingAt,double now)=>inCastDelay||double.IsFinite(lastCastingAt)&&now>=lastCastingAt&&now-lastCastingAt<=HoldSeconds;
    // Generic sources (n1 23:12): a telegraphed curse AoE may have several candidate centres while its true centre is not
    // decoded. Inside = within the exit radius of ANY centre; the exit must be outside ALL of them.
    public static bool InsideAny(WorldPoint self,IReadOnlyList<WorldPoint> centres){foreach(var c in centres)if(Inside(self,c))return true;return false;}
    // The wave's own reach (n8 09:36: radius up to 472 u, height band 400 u), as opposed to the escape's 590 u exit target.
    public const float HeightBand=400;
    public static bool InRing(WorldPoint self,WorldPoint centre)=>Finite(self)&&Finite(centre)&&Horizontal(self,centre)<=RingRadius&&MathF.Abs(self.Z-centre.Z)<=HeightBand;
    public static bool InRingAny(WorldPoint self,IReadOnlyList<WorldPoint> centres){foreach(var c in centres)if(InRing(self,c))return true;return false;}
    public static WorldPoint ExitPoint(WorldPoint self,IReadOnlyList<WorldPoint> centres)
    {
        WorldPoint? best=null;float bestTravel=float.PositiveInfinity;
        foreach(var c in centres)
        {
            if(!Inside(self,c))continue;
            var p=ExitPoint(self,c);
            for(int i=0;i<4&&InsideAny(p,centres);i++){foreach(var o in centres)if(Inside(p,o)){p=ExitPoint(p,o);break;}}
            float travel=Horizontal(self,p);if(!InsideAny(p,centres)&&travel<bestTravel){best=p;bestTravel=travel;}
        }
        return best??(centres.Count>0?ExitPoint(self,centres[0]):self);
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
