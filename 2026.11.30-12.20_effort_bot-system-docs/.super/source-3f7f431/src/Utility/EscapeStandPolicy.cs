using System.Numerics;
namespace Bot.Utility;

// Jank fix (n7 04:59 replay of run 107: 13 of 18 un-unstuck windows were ESCAPE with the retreat stand equal to the
// bot's own position). The movement executor ignores goals under its minimum travel (MinimumTravel3D 195 u), so a
// retreat stand that close is a standing flee. Flag N5_ESCAPE_REAL_STAND, default OFF.
// A retreat stand must be a real point: at least MinimumMove away, toward safety (home) and away from the seen
// threat. When the scorer's stand is not, it is replaced by one escape step in that direction.
public static class EscapeStandPolicy
{
    public const float MinimumMove=200f; // the executor's MinimumTravel3D 195 u plus 5 u margin
    public static bool NeedsReplacement(Vector3 self,Vector3? stand,bool holdOnly)
        =>holdOnly||stand is not{} s||!float.IsFinite(s.X)||!float.IsFinite(s.Y)||!float.IsFinite(s.Z)||Horizontal(self,s)<MinimumMove;
    // Direction: home (safety) plus away-from-threat, both unit vectors, in the ground plane. Either may be unknown.
    public static Vector3? Direction(Vector3 self,Vector3? home,Vector3? threatCentre)
    {
        Vector3 d=Vector3.Zero;
        if(home is{} h&&Horizontal(self,h)>1)d+=Flat(h-self);
        if(threatCentre is{} t&&Horizontal(self,t)>1)d+=Flat(self-t);
        // Threat exactly between us and home: home and away cancel; step sideways (perpendicular) rather than stand.
        if(d.LengthSquared()<1e-6f&&home is{} hh&&Horizontal(self,hh)>1){var f=Flat(hh-self);d=new(-f.Y,f.X,0);}
        if(d.LengthSquared()<1e-6f)return null;
        return Vector3.Normalize(d);
    }
    public static Vector3? Stand(Vector3 self,Vector3? home,Vector3? threatCentre,float step)
    {
        if(!float.IsFinite(step)||step<MinimumMove)step=MathF.Max(MinimumMove*2,float.IsFinite(step)?step:0);
        return Direction(self,home,threatCentre) is{} d?self+d*step:null;
    }
    // Damage-weighted centre of the threats we can see (positions with an expected DPS).
    public static Vector3? ThreatCentre(ReadOnlySpan<(Vector3 Position,float Dps)> threats)
    {
        Vector3 sum=Vector3.Zero;float w=0;
        foreach(var (p,dps) in threats){if(!float.IsFinite(dps)||dps<=0||!float.IsFinite(p.X)||!float.IsFinite(p.Y))continue;sum+=p*dps;w+=dps;}
        return w>0?sum/w:null;
    }
    static Vector3 Flat(Vector3 v){v.Z=0;return v.LengthSquared()>0?Vector3.Normalize(v):v;}
    static float Horizontal(Vector3 a,Vector3 b)=>Vector2.Distance(new(a.X,a.Y),new(b.X,b.Y));
}
