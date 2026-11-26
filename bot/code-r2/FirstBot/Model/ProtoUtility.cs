using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
public sealed record ProtoExecution(float TurnRateDegreesPerSecond,float TurnEasingPerSecond,float AimErrorDegrees,float ReactionDelaySeconds,float LastHitPrecision);
public sealed record ProtoPlanning(float PeriodSeconds,float Hysteresis,float CandidateRadius,float MaximumLeg,float NavSnapDistance,float WaypointRadius,float RepathSeconds,int RadialSamples,float GoalChangeDistance,float MaximumFrameDelta,float ReportSeconds,float RangeFallback,float FailedRoutePenalty);
public sealed record ProtoModel(float OwnDps,float WaveBehind,float WaveBodyBand,float WaveFalloff,float LaneFalloff,float RangeFalloff,float SafetyEpsilon,float HealthFloor,float RelativeTtkMinimum,float RelativeTtkMaximum,float ReadinessRisk,float TimeScaleSeconds,float TargetSelfMultiplier,float TankedStructureMultiplier,float RailRadius,float UnknownReadiness,float MemorySeconds,float MemoryMaximumSeconds);
public sealed record ProtoClass(float Dps,float Health,float Range);
public sealed record ProtoWeights(float NearWave,float LanePresence,float Threat,float Attack,float LastHit);
public sealed record ProtoProfile(string Name,string Authority,ProtoExecution Execution,ProtoPlanning Planning,ProtoModel Model,Dictionary<string,ProtoClass> Classes,Dictionary<string,ProtoWeights> Phases,string[] NotInFirstCut)
{
    public static ProtoProfile Read(Stream stream)=>JsonSerializer.Deserialize<ProtoProfile>(stream,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Prototype profile missing");
}
public readonly record struct ProtoEntity(uint Handle,int Team,string Kind,Vector3 Position,float? Health,float? Range=null,float FarmRatio=1,float MemoryWeight=1,bool Current=true,bool TargetingSelf=false,bool Tanked=false,float? MaximumHealth=null);
public readonly record struct ProtoCandidate(Vector3 Point,float LaneDistance,float ExecutionCost=0);
public readonly record struct ProtoContext(int Team,float Time,string Phase,float Health,float MaximumHealth,float Readiness,float WeaponRange,Vector3 WavePoint);
public readonly record struct ProtoDecision(int Index,Vector3 Point,uint? Target,float Utility,Vector2 Threat,Vector2 Safety,float Ratio,float LaneValue,float Opportunity,float ThreatCost,string Action,float ExecutionCost=0);
public static class ProtoUtility
{
    // Pure fixed-buffer scoring. Native facts must already have crossed admission.
    // Wave distance is an attractor, never an admissibility wall.
    public static ProtoDecision Choose(in ProtoContext context,ReadOnlySpan<ProtoEntity> entities,ReadOnlySpan<ProtoCandidate> candidates,ProtoProfile profile,int previousIndex=-1)
    {
        if(candidates.Length==0)throw new ArgumentException("No native-snapped candidates");
        var weights=profile.Phases.GetValueOrDefault(context.Phase,profile.Phases["laning"]);
        var model=profile.Model;ProtoDecision best=default,previous=default;
        for(int i=0;i<candidates.Length;i++)
        {
            var candidate=candidates[i];Vector2 threat=default,safety=default;float opportunity=0;uint? target=null;
            foreach(ref readonly var entity in entities)
            {
                if(!profile.Classes.TryGetValue(entity.Kind,out var kind))continue;
                var delta=new Vector2(candidate.Point.X-entity.Position.X,candidate.Point.Y-entity.Position.Y);
                float distance=delta.Length();var direction=distance>0?delta/distance:Vector2.UnitX;
                float range=entity.Range is{} native && float.IsFinite(native) && native>0?native:kind.Range;
                float falloff=Math.Clamp(1-MathF.Max(0,distance-range)/model.RangeFalloff,0,1);
                float health=entity.Health??kind.Health;float fraction=Math.Clamp(health/(entity.MaximumHealth is >0?entity.MaximumHealth.Value:kind.Health),model.HealthFloor,1);
                if(entity.Team==context.Team)
                {
                    safety+=direction*(kind.Dps*fraction*falloff);
                    continue;
                }
                float ownTtk=health/model.OwnDps;
                float enemyTtk=MathF.Max(context.Health,1)/kind.Dps;
                float relative=Math.Clamp(ownTtk/enemyTtk,model.RelativeTtkMinimum,model.RelativeTtkMaximum);
                float magnitude=kind.Dps*fraction*relative*entity.FarmRatio*entity.MemoryWeight*falloff;
                if(entity.Kind=="Structure")magnitude*=entity.TargetingSelf?model.TargetSelfMultiplier:entity.Tanked?model.TankedStructureMultiplier:1;
                threat+=direction*magnitude;
                if(entity.Current && entity.Kind=="Trooper" && Vector3.DistanceSquared(candidate.Point,entity.Position)<=context.WeaponRange*context.WeaponRange)
                {
                    float gain=weights.Attack+weights.LastHit*(1-fraction)*profile.Execution.LastHitPrecision;
                    if(gain>opportunity || gain==opportunity && (target==null || entity.Handle<target)){opportunity=gain;target=entity.Handle;}
                }
            }
            float ratio=threat.Length()/(safety.Length()+model.SafetyEpsilon);
            float healthFraction=Math.Clamp(context.Health/MathF.Max(context.MaximumHealth,1),model.HealthFloor,1);
            float risk=(1+model.ReadinessRisk*(1-Math.Clamp(context.Readiness,0,1)))/healthFraction;
            float modulation=1/(1+MathF.Max(0,context.Time)/model.TimeScaleSeconds);
            float lane=weights.NearWave*MathF.Exp(-Vector3.Distance(candidate.Point,context.WavePoint)/model.WaveFalloff)+
                weights.LanePresence*modulation/(1+candidate.LaneDistance/model.LaneFalloff);
            float cost=weights.Threat*ratio*risk;
            var decision=new ProtoDecision(i,candidate.Point,target,lane+opportunity-cost-candidate.ExecutionCost,threat,safety,ratio,lane,opportunity,cost,target==null?"hold-position":"attack-trooper",candidate.ExecutionCost);
            if(i==0 || decision.Utility>best.Utility)best=decision;
            if(i==previousIndex)previous=decision;
        }
        if(previousIndex>=0 && previousIndex<candidates.Length && best.Utility<previous.Utility+profile.Planning.Hysteresis)return previous;
        return best;
    }
}
