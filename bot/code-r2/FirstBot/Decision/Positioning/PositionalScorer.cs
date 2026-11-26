using System.Numerics;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Positioning;
// Per missing admitted contributor: damage-over-the-field-horizon for threat, support units for safety.
public readonly record struct UnknownContributionPrior(UncertainPolicy Policy,float Pessimistic,float Neutral,float Optimistic)
{
    public bool TryResolve(out float value){value=Policy switch {UncertainPolicy.Pessimistic=>Pessimistic,UncertainPolicy.Neutral=>Neutral,_=>Optimistic};return float.IsFinite(value)&&value>=0;}
}
public readonly record struct PositionWeights(float Threat,float Safety,float Travel,float SafetyFloor,float Hysteresis);
public readonly record struct PositionCandidate(int Id,PositionEstimate Point,bool NativeSnapConfirmed,FieldResult Fields,Estimate Attractor,Estimate Travel);
public enum PositionReason : byte { Scored, SnapUnready, UnknownField, UnknownAttractorOrTravel, InvalidConfiguration }
public readonly record struct PositionScore(int Id,Estimate Score,float DamageTerm,float SafetyTerm,float AttractorTerm,float TravelTerm,bool UsedPrior,PositionReason Reason);
public readonly record struct PositionChoice(bool HasChoice,int Id,PositionEstimate Point,Estimate Score,bool KeptIncumbent,EstimateStatus Status);
public static class PositionAttractors
{
    // Shared soft attractor; radius is a response-curve scale, never an eligibility wall.
    public static Estimate NearWave(Vector3 point,PositionEstimate wave,float radius,float weight)
    {
        if(!PositionEstimate.Finite(point)||!wave.HasValue||!float.IsFinite(radius)||radius<=0||!float.IsFinite(weight))return default;
        return Estimate.From(weight*MathF.Exp(-Vector3.Distance(point,wave.Value)/radius),SourceId.Assessment,age:wave.Age,estimated:true);
    }
    public static int Ring(Vector3 center,float radius,Span<Vector3> candidates)
    {
        if(candidates.Length<8||candidates.Length>16||!PositionEstimate.Finite(center)||!float.IsFinite(radius)||radius<0)return 0;
        candidates[0]=center;
        for(int i=1;i<candidates.Length;i++){float angle=(i-1)*MathF.Tau/(candidates.Length-1);candidates[i]=center+new Vector3(MathF.Cos(angle),MathF.Sin(angle),0)*radius;}
        return candidates.Length; // Geometry proposals only; native snap/level validation is still required.
    }
}
public static class PositionalScorer
{
    private static bool Resolve(Estimate partial,int unknown,UnknownContributionPrior prior,out float value,out bool usedPrior)
    {
        usedPrior=unknown>0;if(unknown<0){value=0;return false;}bool known=partial.TryValue(out value);
        if(unknown==0)return known;
        if(!prior.TryResolve(out float contribution)){value=0;return false;}
        if(!known)value=0; // All contributors are explicitly unknown, not an invented zero total.
        value+=unknown*contribution;return float.IsFinite(value);
    }
    public static PositionChoice Choose(ReadOnlySpan<PositionCandidate> candidates,Span<PositionScore> trace,PositionWeights weights,
        UnknownContributionPrior threatPrior,UnknownContributionPrior supportPrior,int? incumbent=null)
    {
        if(trace.Length<candidates.Length)throw new ArgumentException("One score slot per position required");
        bool configured=float.IsFinite(weights.Threat)&&weights.Threat>=0&&float.IsFinite(weights.Safety)&&weights.Safety>=0&&float.IsFinite(weights.Travel)&&weights.Travel>=0&&
            float.IsFinite(weights.SafetyFloor)&&weights.SafetyFloor>0&&float.IsFinite(weights.Hysteresis)&&weights.Hysteresis>=0;
        int best=-1,previous=-1;float maximum=float.NegativeInfinity;
        for(int i=0;i<candidates.Length;i++)
        {
            ref readonly var c=ref candidates[i];PositionReason reason=!configured?PositionReason.InvalidConfiguration:!c.NativeSnapConfirmed||!c.Point.HasValue?PositionReason.SnapUnready:PositionReason.Scored;
            float damage=0,safety=0,attractor=0,travel=0;bool damagePrior=false,safetyPrior=false;
            if(reason==PositionReason.Scored&&(!Resolve(c.Fields.ExpectedDamage,c.Fields.UnknownThreats,threatPrior,out damage,out damagePrior)||
                !Resolve(c.Fields.Safety,c.Fields.UnknownSupports,supportPrior,out safety,out safetyPrior)))reason=PositionReason.UnknownField;
            if(reason==PositionReason.Scored&&(!c.Attractor.TryValue(out attractor)||!c.Travel.TryValue(out travel)||travel<0))reason=PositionReason.UnknownAttractorOrTravel;
            float d=reason==PositionReason.Scored?-weights.Threat*damage:0,s=reason==PositionReason.Scored?weights.Safety*MathF.Log(MathF.Max(weights.SafetyFloor,safety)):0,t=reason==PositionReason.Scored?-weights.Travel*travel:0;
            var score=reason==PositionReason.Scored?Estimate.From(d+s+attractor+t,SourceId.Utility,
                age:MathF.Max(c.Point.Age,MathF.Max(c.Fields.ExpectedDamage.Age,MathF.Max(c.Fields.Safety.Age,MathF.Max(c.Attractor.Age,c.Travel.Age)))),estimated:true):default;
            if(reason==PositionReason.Scored&&!score.HasValue)reason=PositionReason.InvalidConfiguration;
            trace[i]=new(c.Id,score,d,s,attractor,t,damagePrior||safetyPrior,reason);
            if(!score.TryValue(out float value))continue;
            if(c.Id==incumbent)previous=i;
            if(value>maximum||value==maximum&&(best<0||c.Id==incumbent||candidates[best].Id!=incumbent&&c.Id<candidates[best].Id)){maximum=value;best=i;}
        }
        if(best<0)return new(false,0,default,default,false,EstimateStatus.Deferred);
        bool kept=false;
        if(previous>=0&&previous!=best&&trace[previous].Score.TryValue(out float old)&&maximum<=old+weights.Hysteresis){best=previous;kept=true;}
        return new(true,candidates[best].Id,candidates[best].Point,trace[best].Score,kept,EstimateStatus.Estimated);
    }
}
