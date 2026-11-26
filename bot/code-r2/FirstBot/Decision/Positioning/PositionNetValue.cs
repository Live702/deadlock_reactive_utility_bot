using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Positioning;
public sealed record PositionNetProfile(float HorizonSeconds,float DamageScoreWeight,float MoveSpeed,float RecoveryHpPerSecond,float RecoveryOpportunityFraction,float UnknownIncomingPerThreat,float HoldGraceSeconds,float HoldRampSeconds,float HoldWeight,float ProductiveHoldScale,float HoldRadius,float MovementResetDistance,float RevisitSeconds,float RevisitMinimumCost,float UnknownRetreatSeconds)
{
    public static PositionNetProfile Read(JsonElement json)
    {
        var p=JsonSerializer.Deserialize<PositionNetProfile>(json.GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("position net profile missing");
        foreach(var property in typeof(PositionNetProfile).GetProperties())if(property.GetValue(p) is float v&&(!float.IsFinite(v)||v<0))throw new InvalidDataException("invalid position net prior");
        if(p.HorizonSeconds<=0||p.MoveSpeed<=0||p.RecoveryHpPerSecond<=0||p.HoldRampSeconds<=p.HoldGraceSeconds||p.HoldRadius<=0||p.MovementResetDistance<=0||p.RevisitSeconds<=0||p.ProductiveHoldScale>1)throw new InvalidDataException("position net scale invalid");
        return p;
    }
}
public readonly record struct PositionShot(uint Handle,Vector3 Position,Estimate Health,bool VisibleCurrent);
public readonly record struct PositionNetTerms(float Outgoing,float Incoming,float TravelSeconds,float RetreatSeconds,float RecoverySeconds,float RecoveryOpportunity,float NetDamage,float Score,bool ShotAvailable,bool UsedIncomingPrior,int UnknownShotInputs,float IncomingCostScale=1);
public static class PositionNetValue
{
    // One gun/one target. Current admission/visibility is not a LOS proof at a future candidate point.
    public static PositionNetTerms Score(Vector3 self,Vector3 at,ReadOnlySpan<PositionShot> shots,float range,float ownDps,Estimate incomingPerSecond,int unknownThreats,PositionNetProfile p,float? retreatDistance=null,float incomingCostScale=1)
    {
        float travel=Vector2.Distance(new(self.X,self.Y),new(at.X,at.Y))/p.MoveSpeed;
        float active=MathF.Max(0,p.HorizonSeconds-travel),best=0;bool available=false;int unknown=0;
        foreach(ref readonly var shot in shots)
        {
            if(!shot.VisibleCurrent){unknown++;continue;}
            if(Vector3.Distance(at,shot.Position)>range)continue; // physical gun range, never positional eligibility
            available=true;float damage=MathF.Max(0,ownDps)*active;
            if(shot.Health.TryValue(out float hp))damage=MathF.Min(damage,MathF.Max(0,hp));else unknown++;
            best=MathF.Max(best,damage);
        }
        bool prior=!incomingPerSecond.TryValue(out float incoming)||unknownThreats>0;
        incoming=MathF.Max(0,incoming)+(unknownThreats>0?unknownThreats:prior?1:0)*p.UnknownIncomingPerThreat;
        float taken=incoming*p.HorizonSeconds;
        float retreat=taken>0?retreatDistance is{} distance?MathF.Max(0,distance)/p.MoveSpeed:p.UnknownRetreatSeconds:0;
        float recovery=taken/p.RecoveryHpPerSecond+retreat;
        float lost=MathF.Max(0,ownDps)*MathF.Min(p.HorizonSeconds,recovery)*p.RecoveryOpportunityFraction;
        if(!float.IsFinite(incomingCostScale)||incomingCostScale<0||incomingCostScale>1)throw new ArgumentOutOfRangeException(nameof(incomingCostScale));
        float net=best-taken-lost;
        float pricedNet=net+taken*(1-incomingCostScale);
        return new(best,taken,travel,retreat,recovery,lost,net,p.DamageScoreWeight*pricedNet,available,prior,unknown,incomingCostScale);
    }
}
public readonly record struct HoldPositionTerms(float Age,float DurationCost,float RevisitCost,float Total);
// Physical pose, not a repeated goal/IDLE request, defines a stationary episode.
public sealed class HoldPositionHistory(PositionNetProfile p)
{
    private bool known;private uint life;private Vector3 anchor,abandoned;private float began,lastNow,abandonedAt=float.NegativeInfinity,abandonedWeight;
    public void Observe(uint currentLife,Vector3 own,float now)
    {
        if(!PositionEstimate.Finite(own)||!float.IsFinite(now))return;
        if(!known||currentLife!=life||now<lastNow){known=true;life=currentLife;anchor=own;began=now;abandonedAt=float.NegativeInfinity;abandonedWeight=0;}
        else if(Vector2.Distance(new(own.X,own.Y),new(anchor.X,anchor.Y))>=p.MovementResetDistance)
        {
            float age=now-began;if(age>p.HoldGraceSeconds){abandoned=anchor;abandonedAt=now;abandonedWeight=MathF.Max(p.RevisitMinimumCost,Ramp(age));}
            anchor=own;began=now;
        }
        lastNow=now;
    }
    private float Ramp(float age)=>p.HoldWeight*MathF.Pow(Math.Clamp((age-p.HoldGraceSeconds)/(p.HoldRampSeconds-p.HoldGraceSeconds),0,1),3);
    private float Kernel(Vector3 a,Vector3 b){var d=new Vector2(a.X-b.X,a.Y-b.Y);return MathF.Exp(-d.LengthSquared()/(2*p.HoldRadius*p.HoldRadius));}
    public HoldPositionTerms Cost(Vector3 candidate,float now,bool productive)
    {
        if(!known||now<began||!float.IsFinite(now)||!PositionEstimate.Finite(candidate))return default;
        float age=now-began;
        float duration=Ramp(age)*Kernel(candidate,anchor)*(productive?p.ProductiveHoldScale:1);
        float memory=float.IsFinite(abandonedAt)?MathF.Max(0,1-(now-abandonedAt)/p.RevisitSeconds):0;
        float revisit=abandonedWeight*memory*Kernel(candidate,abandoned);
        return new(age,duration,revisit,duration+revisit);
    }
}
public readonly record struct PositionWinnerMargin(float? WinnerScore,float? RunnerUp,float? Margin,int BestRaw,float? BestRawScore);
public static class PositionMargins
{
    public static PositionWinnerMargin Summarize(in PositionChoice choice,ReadOnlySpan<PositionScore> scores)
    {
        float? winner=null,runner=null,best=null;int bestId=-1;
        foreach(ref readonly var score in scores)
        {
            if(!score.Score.TryValue(out float value))continue;
            if(!best.HasValue||value>best){best=value;bestId=score.Id;}
            if(choice.HasChoice&&score.Id==choice.Id)winner=value;
            else if(!runner.HasValue||value>runner)runner=value;
        }
        return new(winner,runner,winner.HasValue&&runner.HasValue?winner-runner:null,bestId,best);
    }
}
