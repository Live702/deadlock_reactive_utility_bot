using Bot.Contracts;
namespace Bot.Utility;

// n1 18:3x (with n4's roaming progression) and USER's 18:45 ONE-formula rule: map-wide PEEL and early WALKER WATCH
// only WIDEN THE CANDIDATE SET. They produce ordinary JoinFight / DefendWalker roaming candidates that the unchanged
// RoamingPolicy.Assess scores (same basis, travel, risk, health and safety rules). Nothing here adds a score.
//
// TeamSightBoard: what ANY own bot currently admits, pooled per (match, team). Each reporter writes a plain-data copy
// taken INSIDE its own leash-plan lease (FIX F pattern: no perception view is retained), and a report is used for at
// most MaximumAge seconds. Only own-team admissions go in: no hidden native read, no inferred enemy.
public enum TeamSightKind : byte { EnemyHero, AlliedHero, Trooper, Structure }
public readonly record struct TeamSightEntry(uint Handle,TeamSightKind Kind,int Team,int? Lane,WorldPoint Position,
    float? HealthFraction=null,int? NetWorth=null,string? StructureRole=null,float? StructureRange=null);

public sealed class TeamSightBoard
{
    public const double MaximumAge=1.0;
    readonly Dictionary<uint,(double Time,TeamSightEntry[] Entries)> reports=[];

    public int Reporters=>reports.Count;

    public void Report(uint reporter,double time,IEnumerable<TeamSightEntry> entries)
    {
        if(reporter==0||!double.IsFinite(time))return;
        reports[reporter]=(time,entries.Where(e=>e.Handle!=0&&Finite(e.Position)).ToArray());
    }

    public void Forget(uint reporter)=>reports.Remove(reporter);
    public void Clear()=>reports.Clear();

    // Freshest copy per (kind, handle) among reports at most MaximumAge old (and not from the future).
    public IReadOnlyList<TeamSightEntry> Union(double now)
    {
        var best=new Dictionary<(TeamSightKind,uint),(double Time,TeamSightEntry Entry)>();
        foreach(var (_,(time,entries)) in reports)
        {
            if(!double.IsFinite(now)||time>now||now-time>MaximumAge)continue;
            foreach(var e in entries)
                if(!best.TryGetValue((e.Kind,e.Handle),out var old)||time>old.Time)best[(e.Kind,e.Handle)]=(time,e);
        }
        return best.Values.Select(x=>x.Entry).ToArray();
    }

    // A reporter's own last report time (for receipts).
    public double? ReportedAt(uint reporter)=>reports.TryGetValue(reporter,out var r)?r.Time:null;

    static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}

public readonly record struct MapWideCandidate(uint Subject,uint Focus,int? Lane,WorldPoint Destination,int EnemyHeroesNearDestination,int AlliesNear,float Distance,string Reason);

public static class MapWideCandidates
{
    // The same radii the local JoinFight/Gank and DefendWalker producers use (Roaming.cs).
    public const float SupportRadius=1300,EngagedRadius=800,LocalWalkerThreatRadius=1300,WalkerStandBack=400;
    // Candidate-set limits, not scores. A fight we cannot reach in time is not a peel option; an enemy hero inside
    // this ring around our Walker is an early approach (before the 1300 u fire ring, before any damage).
    public const double MaximumPeelTravelSeconds=15;
    public const float EarlyWalkerRing=3000;

    // PEEL: a teammate ENGAGED by an enemy hero (the existing JoinFight 'fighting' test, within 800 u), seen by ANY
    // own bot. The beatable test is the existing one, unchanged: RoamingTuningPolicy.GankEligible when tuning is on,
    // else the legacy 'weaker by visible health and an ally there'. Enemies this bot admits itself are skipped:
    // the local producer already offers them, so a fight is never offered twice.
    public static IReadOnlyList<MapWideCandidate> Peel(uint self,WorldPoint selfPosition,float ownHealthFraction,float range,bool roamingTuning,
        IReadOnlyList<TeamSightEntry> union,IReadOnlySet<uint> locallyAdmittedEnemies,float travelSpeed)
    {
        var result=new List<MapWideCandidate>();
        if(!Finite(selfPosition)||!float.IsFinite(ownHealthFraction)||!(travelSpeed>0))return result;
        var enemies=union.Where(e=>e.Kind==TeamSightKind.EnemyHero).ToArray();
        var allies=union.Where(e=>e.Kind==TeamSightKind.AlliedHero&&e.Handle!=self).ToArray();
        foreach(var enemy in enemies)
        {
            if(locallyAdmittedEnemies.Contains(enemy.Handle))continue;
            int nearby=allies.Count(x=>Distance(x.Position,enemy.Position)<=SupportRadius);
            bool engaged=allies.Any(x=>Distance(x.Position,enemy.Position)<EngagedRadius);
            if(!engaged)continue;
            int enemiesThere=enemies.Count(x=>Distance(x.Position,enemy.Position)<=SupportRadius);
            bool beatable=roamingTuning
                ?RoamingTuningPolicy.GankEligible(enemy.HealthFraction,ownHealthFraction,nearby,enemiesThere)
                :enemy.HealthFraction is{} fraction&&fraction<ownHealthFraction&&nearby>=1;
            if(!beatable)continue;
            // Same stand as the local producer: on our side of the enemy, at most min(0.8 x range, 700) away from it.
            float dx=selfPosition.X-enemy.Position.X,dy=selfPosition.Y-enemy.Position.Y,dz=selfPosition.Z-enemy.Position.Z;
            float length=MathF.Sqrt(dx*dx+dy*dy+dz*dz),back=MathF.Min(range*.8f,700);
            var point=length>.1f?new WorldPoint(enemy.Position.X+dx/length*back,enemy.Position.Y+dy/length*back,enemy.Position.Z+dz/length*back):enemy.Position;
            float distance=Distance(selfPosition,point);
            if(distance/travelSpeed>MaximumPeelTravelSeconds)continue;
            int heroes=enemies.Count(x=>Distance(x.Position,point)<=SupportRadius);
            result.Add(new(enemy.Handle,enemy.Handle,enemy.Lane,point,heroes,nearby,distance,"AllyEngagedWithinReach"));
        }
        return result;
    }

    // WALKER WATCH: an enemy HERO inside EarlyWalkerRing of an own living Walker, seen by any own bot, while the local
    // producer has not already fired for that Walker (no threat inside its 1300 u / structure-range ring).
    // Troopers alone do not make it early; they are the local producer's case.
    public static IReadOnlyList<MapWideCandidate> WalkerWatch(int ownTeam,IReadOnlyList<TeamSightEntry> union,IReadOnlySet<uint> locallyTriggeredWalkers)
    {
        var result=new List<MapWideCandidate>();
        var enemies=union.Where(e=>e.Kind==TeamSightKind.EnemyHero).ToArray();
        foreach(var walker in union.Where(e=>e.Kind==TeamSightKind.Structure&&e.Team==ownTeam&&e.StructureRole=="walker"))
        {
            if(locallyTriggeredWalkers.Contains(walker.Handle)||walker.Lane is null)continue;
            var threat=enemies.OrderBy(e=>Distance(e.Position,walker.Position)).Cast<TeamSightEntry?>().FirstOrDefault();
            if(threat is not{} t)continue;
            float distance=Distance(t.Position,walker.Position);
            if(distance>EarlyWalkerRing)continue;
            result.Add(new(walker.Handle,t.Handle,walker.Lane,walker.Position,enemies.Count(e=>Distance(e.Position,walker.Position)<=EarlyWalkerRing),0,distance,
                distance<=Math.Max(LocalWalkerThreatRadius,walker.StructureRange??LocalWalkerThreatRadius)?"EnemyHeroAtWalker":"EarlyEnemyHeroApproach"));
        }
        return result;
    }

    static float Distance(WorldPoint a,WorldPoint b){float dx=a.X-b.X,dy=a.Y-b.Y,dz=a.Z-b.Z;return MathF.Sqrt(dx*dx+dy*dy+dz*dz);}
    static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
}
