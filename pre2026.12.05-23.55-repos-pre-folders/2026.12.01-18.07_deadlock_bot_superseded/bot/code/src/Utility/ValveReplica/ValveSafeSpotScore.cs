using System.Numerics;
namespace Bot.Utility.ValveReplica;
// SafeSpot tests EXACT (n8 19:51, 0x80b9e0 / 0x80aff0 / 0x823360; float32 throughout). Replaces the all-pass substitute.
//  THREATS, gathered ONCE per SafeSpot call around S' (or the 1300 u leg point): two unit queries relative to OUR team,
//  2-D radius with a z band, appended to ONE list (an entity in both counts TWICE). Masks EXACT (n8 19:53):
//    Q1 radius R_s + R_safe (511.8 u), 0x12727 = heroes, troopers, bosses, minions of BOTH teams + neutrals;
//    Q2 radius R_s + 5 R_safe (1614.2 u), 0x0c0c = bosses + buildings of both teams (a boss within 511.8 counts twice);
//    flags 0xc = NO_INVIS (units invisible to our team excluded) | NO_DORMANT_NEUTRALS. Live units only.
//  SCORE of c, r = R_safe: d = 3-D distance from c to E's collision bounds (0 inside; origin if no bounds).
//    friendly objective: d < 0.127 -> -1000 (veto), else nothing; other entries beyond r (not objective) skipped;
//    else w = E.health / OUR max health: friend +w; enemy -w x (0.75 + 0.25 (r - d) / r), UNCLAMPED.
//    push past front: if |c - B|^2 > |F - B|^2 (3-D), d_front = |c - F|; if our lane has NO enemy lane structures,
//    score -= k d_front with k = 10 if the orb target (m_pBot +0x4af8) resolves, else 20 x 0.0254.
//  INTERPRETED (not decoded): the query z band (strict: decided only when a tight and an unbounded band agree), the
//  "objective" test 0xc6f8e0 (= boss or building), "lane structures" (= the lane's towers), the radius test as strict <,
//  collision bounds as the world AABB; our category map (bosses = guardians, walkers, barracks, patron); minions are not
//  enumerated by the host (a summon in range is missed).
public enum ValveSpotKind : byte { Hero, Trooper, Boss, Minion, Neutral, Building }
public readonly record struct ValveThreatUnit(uint Id,int Team,float Health,Vector3 Origin,Vector3? BoundsMin,Vector3? BoundsMax,ValveSpotKind Kind,bool Alive=true,bool? InvisibleToUs=false,bool? Dormant=false);
public sealed record ValveSafeSpotWorld(int Team,float? OwnMaxHealth,IReadOnlyList<ValveThreatUnit> Units)
{
    public Vector3? Front{get;init;}
    public Vector3? Base{get;init;}
    public bool? NoEnemyLaneStructures{get;init;}
    public bool? OrbTargetResolves{get;init;}
}
public static class ValveSafeSpotScore
{
    public const float VetoDistance=0.127f,Veto=-1000f,EnemyFactorMin=0.75f,OrbK=10f,NoOrbK=20f*0.0254f;
    public const float TightZBand=128f;   // INTERPRETED probe of the undecoded z band; agreement with an unbounded band decides
    public static float Q1Radius(float rs,float rsafe)=>rs+rsafe;
    public static float Q2Radius(float rs,float rsafe)=>rs+5f*rsafe;
    static bool In(Vector3 s,Vector3 p,float r,float zBand){float dx=p.X-s.X,dy=p.Y-s.Y;return dx*dx+dy*dy<r*r&&MathF.Abs(p.Z-s.Z)<=zBand;}
    static bool Q1Type(ValveSpotKind k)=>k is ValveSpotKind.Hero or ValveSpotKind.Trooper or ValveSpotKind.Boss or ValveSpotKind.Minion or ValveSpotKind.Neutral;
    static bool Q2Type(ValveSpotKind k)=>k is ValveSpotKind.Boss or ValveSpotKind.Building;
    // known = false when a unit inside a query has an unread NO_INVIS / NO_DORMANT_NEUTRALS input.
    public static List<ValveThreatUnit> Gather(IReadOnlyList<ValveThreatUnit> units,Vector3 sPrime,float rs,float rsafe,float zBand,out bool known)
    {
        var l=new List<ValveThreatUnit>();float r1=Q1Radius(rs,rsafe),r2=Q2Radius(rs,rsafe);bool k=true;
        void Q(float r,Func<ValveSpotKind,bool> type)
        {
            foreach(var u in units)
            {
                if(!u.Alive||!type(u.Kind)||!In(sPrime,u.Origin,r,zBand))continue;
                bool? excluded=u.Kind==ValveSpotKind.Neutral&&u.Dormant is not false?u.Dormant:u.InvisibleToUs;
                if(excluded is null){k=false;continue;}
                if(excluded==true)continue;
                l.Add(u);
            }
        }
        Q(r1,Q1Type);Q(r2,Q2Type);known=k;return l;
    }
    public static List<ValveThreatUnit> Gather(IReadOnlyList<ValveThreatUnit> units,Vector3 sPrime,float rs,float rsafe,float zBand)=>Gather(units,sPrime,rs,rsafe,zBand,out _);
    public static float BoundsDistance(Vector3 c,in ValveThreatUnit e)
    {
        if(e.BoundsMin is not{} mn||e.BoundsMax is not{} mx)return Vector3.Distance(c,e.Origin);
        return Vector3.Distance(c,Vector3.Clamp(c,mn,mx));
    }
    // null = an input that decides this score is unread.
    public static float? Score(Vector3 c,IReadOnlyList<ValveThreatUnit> threats,ValveSafeSpotWorld w,float r)
    {
        float score=0f;
        foreach(var e in threats)
        {
            float d=BoundsDistance(c,e);bool obj=e.Kind is ValveSpotKind.Boss or ValveSpotKind.Building;bool friend=e.Team==w.Team;
            if(obj&&friend){if(d<VetoDistance)score+=Veto;continue;}
            if(d>r&&!obj)continue;
            if(w.OwnMaxHealth is not{} mh||mh<=0)return null;
            float wt=e.Health/mh;
            if(friend)score+=wt;else score-=wt*(EnemyFactorMin+(1f-EnemyFactorMin)*(r-d)/r);
        }
        if(w.Front is not{} f||w.Base is not{} b)return null;
        float dFront=(c-b).LengthSquared()>(f-b).LengthSquared()?Vector3.Distance(c,f):0f;
        if(dFront>0f)
        {
            if(w.NoEnemyLaneStructures is null)return null;
            if(w.NoEnemyLaneStructures==true)
            {
                if(w.OrbTargetResolves is not{} orb)return null;
                score-=(orb?OrbK:NoOrbK)*dFront;
            }
        }
        return score;
    }
}
// The exact tests for ValveSafeSpot.Pick: Begin gathers the threat list around S' under both z-band readings; a score is
// returned only when both readings agree (else null -> the pick is Unknown).
public sealed class ValveExactSpotTests(ValveSafeSpotWorld world,Func<Vector3,bool> reachable,Func<Vector3,Vector3>? snap=null):IValveSpotTests
{
    List<ValveThreatUnit> _tight=[],_open=[];bool _known=true;
    public void Begin(Vector3 sPrime,float rs,float rsafe)
    {
        _tight=ValveSafeSpotScore.Gather(world.Units,sPrime,rs,rsafe,ValveSafeSpotScore.TightZBand,out var k1);
        _open=ValveSafeSpotScore.Gather(world.Units,sPrime,rs,rsafe,float.PositiveInfinity,out var k2);_known=k1&&k2;
    }
    public bool IsSafe(Vector3 p,float r)=>ScoreOrNull(p,r)is{} s&&s>-1000f;
    public bool Reachable(Vector3 p)=>reachable(p);
    public float? ScoreOrNull(Vector3 p,float r)
    {
        if(!_known)return null;
        var a=ValveSafeSpotScore.Score(p,_tight,world,r);var b=ValveSafeSpotScore.Score(p,_open,world,r);
        return a is{} x&&b is{} y&&x==y?x:null;
    }
    public Vector3 SnapToLaneNode(Vector3 p)=>snap is null?p:snap(p);
}
