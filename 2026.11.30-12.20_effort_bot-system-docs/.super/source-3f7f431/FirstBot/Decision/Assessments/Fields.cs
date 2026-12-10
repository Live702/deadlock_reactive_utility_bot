using System.Numerics;
namespace MetaBot.Decision.Assessments;
public readonly record struct Combatant(uint Handle,int Team,PositionEstimate Position,Estimate Health,Estimate Dps,Estimate Range,Estimate Readiness,Estimate TargetSelfProbability);
public readonly record struct FieldResult(Estimate ExpectedDamage,Estimate Safety,int KnownThreats=0,int UnknownThreats=0,int KnownSupports=0,int UnknownSupports=0,
    Estimate NearestUnknownThreatReach=default,Estimate NearestUnknownSupportReach=default);
// Counts below describe ADMITTED contributors only; never raw unadmitted candidate scope.
public static class Fields
{
    public static Estimate RelativeTtk(Estimate selfHealth,Estimate selfDps,Estimate enemyHealth,Estimate enemyDps)
        =>Estimate.Divide(Estimate.Divide(enemyHealth,selfDps),Estimate.Divide(selfHealth,enemyDps));
    public static FieldResult At(Vector3 point,int ownTeam,ReadOnlySpan<Combatant> actors,float horizon,float rangeFalloff)
    {
        if(!PositionEstimate.Finite(point)||!float.IsFinite(horizon)||horizon<0||!float.IsFinite(rangeFalloff)||rangeFalloff<=0)return default;
        float damage=0,damageSpread=0,safety=0,safetySpread=0,damageAge=0,safetyAge=0;int knownThreat=0,unknownThreat=0,knownSafety=0,unknownSafety=0;
        float nearestThreat=float.PositiveInfinity,nearestSafety=float.PositiveInfinity;Estimate threatReach=default,safetyReach=default;
        void Missing(in Combatant actor,bool ally)
        {
            if(ally)unknownSafety++;else unknownThreat++;
            if(!actor.Position.HasValue)return;
            float d=Vector3.Distance(point,actor.Position.Value);
            Estimate reach=actor.Range.TryValue(out float r)?Estimate.From(r-d,SourceId.Assessment,actor.Range.Spread,MathF.Max(actor.Range.Age,actor.Position.Age),estimated:true):default;
            if(ally&&d<nearestSafety){nearestSafety=d;safetyReach=reach;}
            if(!ally&&d<nearestThreat){nearestThreat=d;threatReach=reach;}
        }
        foreach(ref readonly var actor in actors)
        {
            bool ally=actor.Team==ownTeam;
            if(!actor.Position.HasValue||!actor.Range.TryValue(out float range)||range<0||!actor.Dps.TryValue(out float dps)||dps<0)
            {Missing(actor,ally);continue;}
            float separation=Vector3.Distance(point,actor.Position.Value);
            float reach=Math.Clamp(1-MathF.Max(0,separation-range)/rangeFalloff,0,1);
            float reachWidth=actor.Range.Spread+actor.Range.Precision+actor.Position.Precision;
            float reachLow=Math.Clamp(1-MathF.Max(0,separation+reachWidth-range)/rangeFalloff,0,1);
            float reachHigh=Math.Clamp(1-MathF.Max(0,separation-reachWidth-range)/rangeFalloff,0,1);
            if(reachHigh==0)continue;
            float reachSpread=MathF.Max(reach-reachLow,reachHigh-reach);
            float reachAge=MathF.Max(actor.Position.Age,actor.Range.Age);
            if(ally)
            {
                if(!actor.Readiness.TryValue(out float ready)){Missing(actor,true);continue;}
                knownSafety++;safety+=dps*reach*Math.Clamp(ready,0,1);safetySpread+=actor.Dps.Spread*reach+actor.Readiness.Spread*dps*reach+reachSpread*(dps+actor.Dps.Spread);
                safetyAge=MathF.Max(safetyAge,MathF.Max(reachAge,MathF.Max(actor.Dps.Age,actor.Readiness.Age)));
            }
            else
            {
                if(!actor.TargetSelfProbability.TryValue(out float probability)){Missing(actor,false);continue;}
                knownThreat++;float p=Math.Clamp(probability,0,1);damage+=dps*reach*p*horizon;
                damageSpread+=(actor.Dps.Spread*p+actor.TargetSelfProbability.Spread*dps)*reach*horizon+reachSpread*(dps+actor.Dps.Spread)*horizon;
                damageAge=MathF.Max(damageAge,MathF.Max(reachAge,MathF.Max(actor.Dps.Age,actor.TargetSelfProbability.Age)));
            }
        }
        return new(unknownThreat>0&&knownThreat==0?default:Estimate.From(damage,SourceId.Assessment,damageSpread,damageAge,estimated:true),
            unknownSafety>0&&knownSafety==0?default:Estimate.From(safety,SourceId.Assessment,safetySpread,safetyAge,estimated:true),knownThreat,unknownThreat,knownSafety,unknownSafety,threatReach,safetyReach);
    }
}
// A tick alone is not an authority key. Each observer and admission/model revision has a separate cache.
public readonly record struct AssessmentKey(uint Observer,int BeliefRevision,int Tick,int ModelRevision,Vector3 Point);
public sealed class AssessmentCache(int capacity=64)
{
    private readonly AssessmentKey[] keys=new AssessmentKey[capacity];private readonly FieldResult[] values=new FieldResult[capacity];
    private int count,tick=int.MinValue;
    public bool TryRead(AssessmentKey key,out FieldResult value)
    {
        Begin(key.Tick);for(int i=0;i<count;i++)if(keys[i]==key){value=values[i];return true;}value=default;return false;
    }
    public bool Store(AssessmentKey key,FieldResult value)
    {
        Begin(key.Tick);for(int i=0;i<count;i++)if(keys[i]==key){values[i]=value;return true;}
        if(count==keys.Length)return false;keys[count]=key;values[count++]=value;return true;
    }
    private void Begin(int current){if(tick!=current){count=0;tick=current;}}
}
