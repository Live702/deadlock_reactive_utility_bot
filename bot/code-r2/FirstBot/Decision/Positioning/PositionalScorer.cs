using System.Numerics;
using System.Text.Json;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Selection;
using MetaBot.Model;
namespace MetaBot.Decision.Positioning;
// Per missing admitted contributor: damage-over-the-field-horizon for threat, support units for safety.
public readonly record struct UnknownContributionPrior(UncertainPolicy Policy,float Pessimistic,float Neutral,float Optimistic,float Spread=0)
{
    public bool TryResolve(out float value){value=Policy switch {UncertainPolicy.Pessimistic=>Pessimistic,UncertainPolicy.Neutral=>Neutral,_=>Optimistic};return float.IsFinite(value)&&value>=0&&float.IsFinite(Spread)&&Spread>=0;}
}
public readonly record struct PositionWeights(float Threat,float Safety,float Travel,float SafetyFloor,float Hysteresis);
public readonly record struct PositionCandidate(int Id,PositionEstimate Point,bool NativeSnapConfirmed,FieldResult Fields,Estimate Attractor,Estimate Travel);
public enum PositionReason : byte { Scored, SnapUnready, UnknownField, UnknownAttractorOrTravel, InvalidConfiguration, MechanicallyUnavailable }
public readonly record struct PositionScore(int Id,Estimate Score,float DamageTerm,float SafetyTerm,float AttractorTerm,float TravelTerm,bool UsedPrior,PositionReason Reason);
public readonly record struct PositionChoice(bool HasChoice,int Id,PositionEstimate Point,Estimate Score,bool KeptIncumbent,EstimateStatus Status,bool Degraded=false,bool HoldOnly=false,PositionReason Cause=PositionReason.Scored);
public static class PositionAttractors
{
    // Optional known-front-only persona prior; fallback landmark clearance stays separate.
    public static float ReadKnownFrontStandoff(JsonElement persona)
    {
        float value=persona.TryGetProperty("knownFrontStandoff",out var configured)?configured.GetSingle():persona.GetProperty("standoff").GetSingle();
        if(!float.IsFinite(value)||value<0)throw new InvalidDataException("Invalid known-front standoff");
        return value;
    }

    // Shared soft attractor; radius is a response-curve scale, never an eligibility wall.
    public static Estimate NearWave(Vector3 point,PositionEstimate wave,float radius,float weight)
    {
        if(!PositionEstimate.Finite(point)||!wave.HasValue||!float.IsFinite(radius)||radius<=0||!float.IsFinite(weight))return default;
        return Estimate.From(weight*MathF.Exp(-Vector3.Distance(point,wave.Value)/radius),SourceId.Assessment,age:wave.Age,estimated:true);
    }
    public static PositionEstimate BehindFront(LaneGeometry lane,int team,Estimate friendlyFrontProgress,Estimate standoff)
    {
        if(team is not(2 or 3)||!friendlyFrontProgress.TryValue(out float front)||!standoff.TryValue(out float distance)||distance<0)return default;
        return PositionEstimate.From(lane.AtProgress(Math.Clamp(front-distance,0,lane.Length),team),SourceId.Assessment,
            MathF.Max(friendlyFrontProgress.Age,standoff.Age),friendlyFrontProgress.Precision+friendlyFrontProgress.Spread+standoff.Precision+standoff.Spread,estimated:true);
    }
    // No-front soft reference: use the persona standoff behind the public landmark.
    // This estimates a position, not an observed wave front or a cleared native destination.
    public static PositionEstimate BehindGuardian(LaneGeometry lane,int team,PositionEstimate guardian,Estimate standoff)
    {
        if(team is not(2 or 3)||!guardian.HasValue||!PositionEstimate.Finite(guardian.Value))return default;
        var progress=Estimate.From(lane.ProjectXY(guardian.Value,team).Progress,SourceId.Assessment,age:guardian.Age,precision:guardian.Precision,estimated:true);
        var behind=BehindFront(lane,team,progress,standoff);
        return behind.HasValue?behind with {Value=new Vector3(behind.Value.X,behind.Value.Y,guardian.Value.Z)}:default;
    }
    // Proposals use team-oriented lane progress; Z remains unverified until native snap/level checks.
    public static int LaneCandidates(LaneGeometry lane,int team,Estimate behindProgress,Vector3 current,float step,Span<Vector3> candidates)
    {
        if(candidates.Length<8||candidates.Length>16||team is not(2 or 3)||!PositionEstimate.Finite(current)||!float.IsFinite(step)||step<=0)return 0;
        float progress=behindProgress.TryValue(out float front)?front:lane.ProjectXY(current,team).Progress;
        Vector3 Point(float offset)=>lane.AtProgress(Math.Clamp(progress+offset,0,lane.Length),team);
        candidates[0]=current;candidates[1]=Point(0);candidates[2]=Point(-3*step);candidates[3]=Point(-step);candidates[4]=Point(step);candidates[5]=Point(3*step);
        var direction=Point(step)-Point(-step);var flat=new Vector2(direction.X,direction.Y);
        flat=flat.LengthSquared()>0?Vector2.Normalize(flat):Vector2.UnitX;var side=new Vector3(-flat.Y,flat.X,0)*step;
        candidates[6]=Point(0)+side;candidates[7]=Point(0)-side;
        for(int i=8;i<candidates.Length;i++){float angle=(i-8)*MathF.Tau/(candidates.Length-8);candidates[i]=Point(0)+new Vector3(MathF.Cos(angle),MathF.Sin(angle),0)*step;}
        return candidates.Length;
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
    private static bool Resolve(Estimate partial,int unknown,UnknownContributionPrior prior,out float value,out bool usedPrior,out float spread)
    {
        spread=partial.Spread;usedPrior=unknown>0;if(unknown<0){value=0;return false;}bool known=partial.TryValue(out value);
        if(unknown==0&&known)return true;
        if(unknown==0)
        {
            // Entire field unavailable: a declared aggregate prior, not a fictitious entity count.
            usedPrior=true;spread=prior.Spread;return prior.TryResolve(out value);
        }
        if(!prior.TryResolve(out float contribution)){value=0;return false;}
        if(!known)value=0; // All contributors are explicitly unknown, not an invented zero total.
        value+=unknown*contribution;spread+=unknown*prior.Spread;return float.IsFinite(value)&&float.IsFinite(spread);
    }
    public static PositionChoice Choose(ReadOnlySpan<PositionCandidate> candidates,Span<PositionScore> trace,PositionWeights weights,
        UnknownContributionPrior threatPrior,UnknownContributionPrior supportPrior,int? incumbent=null,PositionEstimate currentPosition=default,UnknownContributionPrior? attractorPrior=null,UnknownContributionPrior? travelPrior=null)
    {
        if(trace.Length<candidates.Length)throw new ArgumentException("One score slot per position required");
        bool configured=float.IsFinite(weights.Threat)&&weights.Threat>=0&&float.IsFinite(weights.Safety)&&weights.Safety>=0&&float.IsFinite(weights.Travel)&&weights.Travel>=0&&
            float.IsFinite(weights.SafetyFloor)&&weights.SafetyFloor>0&&float.IsFinite(weights.Hysteresis)&&weights.Hysteresis>=0;
        // Unknown wave attraction is neutral by default, so danger/support still choose a retreat.
        var missingAttractor=attractorPrior??new UnknownContributionPrior(UncertainPolicy.Neutral,0,0,0);
        var missingTravel=travelPrior??new UnknownContributionPrior(UncertainPolicy.Neutral,1000,0,0);
        PositionReason aggregate=PositionReason.SnapUnready;bool deferred=false,knowledgeMissing=false;
        int best=-1,previous=-1;float maximum=float.NegativeInfinity;
        for(int i=0;i<candidates.Length;i++)
        {
            ref readonly var c=ref candidates[i];PositionReason reason=!configured?PositionReason.InvalidConfiguration:!c.NativeSnapConfirmed||!c.Point.HasValue?PositionReason.SnapUnready:PositionReason.Scored;
            if(reason==PositionReason.Scored&&c.Travel.Status==EstimateStatus.Unavailable)reason=PositionReason.MechanicallyUnavailable;
            float damage=0,safety=0,attractor=0,travel=0,damageSpread=0,supportSpread=0,attractorSpread=0,travelSpread=0;bool damagePrior=false,safetyPrior=false,usedAttractorPrior=false,usedTravelPrior=false;
            if(reason==PositionReason.Scored&&(!Resolve(c.Fields.ExpectedDamage,c.Fields.UnknownThreats,threatPrior,out damage,out damagePrior,out damageSpread)||
                !Resolve(c.Fields.Safety,c.Fields.UnknownSupports,supportPrior,out safety,out safetyPrior,out supportSpread)))reason=PositionReason.InvalidConfiguration;
            if(reason==PositionReason.Scored&&(!Resolve(c.Attractor,0,missingAttractor,out attractor,out usedAttractorPrior,out attractorSpread)||
                !Resolve(c.Travel,0,missingTravel,out travel,out usedTravelPrior,out travelSpread)||travel<0))reason=PositionReason.InvalidConfiguration;
            float d=reason==PositionReason.Scored?-weights.Threat*damage:0,s=reason==PositionReason.Scored?weights.Safety*MathF.Log(MathF.Max(weights.SafetyFloor,safety)):0,t=reason==PositionReason.Scored?-weights.Travel*travel:0;
            float safetyLow=reason==PositionReason.Scored?weights.Safety*MathF.Log(MathF.Max(weights.SafetyFloor,safety-supportSpread)):0;
            float safetyHigh=reason==PositionReason.Scored?weights.Safety*MathF.Log(MathF.Max(weights.SafetyFloor,safety+supportSpread)):0;
            float spread=weights.Threat*damageSpread+MathF.Max(MathF.Abs(s-safetyLow),MathF.Abs(safetyHigh-s))+attractorSpread+weights.Travel*travelSpread;
            var score=reason==PositionReason.Scored?Estimate.From(d+s+attractor+t,SourceId.Utility,spread:spread,
                age:MathF.Max(c.Point.Age,MathF.Max(c.Fields.ExpectedDamage.Age,MathF.Max(c.Fields.Safety.Age,MathF.Max(c.Attractor.Age,c.Travel.Age)))),estimated:true):default;
            if(reason==PositionReason.Scored&&!score.HasValue){reason=PositionReason.InvalidConfiguration;d=s=attractor=t=0;}
            if(reason==PositionReason.InvalidConfiguration)aggregate=reason;
            else if(reason==PositionReason.MechanicallyUnavailable&&aggregate==PositionReason.SnapUnready)aggregate=reason;
            else if(aggregate!=PositionReason.InvalidConfiguration&&reason is PositionReason.UnknownField or PositionReason.UnknownAttractorOrTravel)aggregate=reason;
            deferred|=reason==PositionReason.SnapUnready&&c.Point.Status==EstimateStatus.Deferred;
            knowledgeMissing|=reason is PositionReason.UnknownField or PositionReason.UnknownAttractorOrTravel||reason==PositionReason.SnapUnready&&c.Point.Status!=EstimateStatus.Deferred;
            trace[i]=new(c.Id,score,d,s,attractor,t,damagePrior||safetyPrior||usedAttractorPrior||usedTravelPrior,reason);
            if(!score.TryValue(out float value))continue;
            if(c.Id==incumbent)previous=i;
            if(value>maximum||value==maximum&&(best<0||c.Id==incumbent||candidates[best].Id!=incumbent&&c.Id<candidates[best].Id)){maximum=value;best=i;}
        }
        if(best<0)return new(true,incumbent??-1,currentPosition,default,false,aggregate is PositionReason.InvalidConfiguration or PositionReason.MechanicallyUnavailable?EstimateStatus.Unavailable:deferred&&!knowledgeMissing?EstimateStatus.Deferred:EstimateStatus.Unknown,Degraded:true,HoldOnly:true,Cause:aggregate);
        // HoldOnly is an explicit motor request: no fabricated snapped destination and no known score.
        bool kept=false;
        if(previous>=0&&previous!=best&&trace[previous].Score.TryValue(out float old)&&maximum<=old+weights.Hysteresis){best=previous;kept=true;}
        return new(true,candidates[best].Id,candidates[best].Point,trace[best].Score,kept,EstimateStatus.Estimated);
    }
}
