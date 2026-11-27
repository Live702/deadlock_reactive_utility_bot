using Bot.Contracts;
namespace Bot.Utility;
public static class EndingTuningPolicy
{
    public const float ReadyAttackBonus=2,UnknownApproachCost=2,MaximumStage=800,MinimumStage=75,MinimumProgress=25;
    public static EndingCandidate Evaluate(bool enabled,EndingSituation self,EndingTuningObjective target)
    {
        var c=EndingPolicy.Evaluate(self,target.Objective);
        if(!enabled||!c.Available||c.Kind==EndingObjectiveKind.MidBoss)return c;
        if(c.Kind==EndingObjectiveKind.BaseGuardian&&target.GroundedFriendlyWaveTanking!=true)
            c=c with{Action=EndingAction.Approach,Focus=default,RequestFire=false,Reason="AwaitCurrentGroundedFriendlyWaveTanking"};
        float adjustment=c.RequestFire?ReadyAttackBonus:c.Action==EndingAction.Approach?-UnknownApproachCost:0;
        return c with{Score=c.Score+adjustment}; // Existing health/exposure/transition costs remain.
    }
    public static EndingStageProposal Stage(EndingStageObservation o)
    {
        if(!o.Candidate.Available||!Finite(o.Self))return default;
        if(o.Candidate.RequestFire&&o.Candidate.Focus.HasValue&&o.OwnGrounded==true)
            return new(true,o.Self,true,"RetainCurrentGroundedQualifiedFiringStand");
        if(!o.BehindFriendlyWave.HasValue||o.WaveStageSafe!=true||!Finite(o.BehindFriendlyWave.Value))return new(false,default,false,"NoKnownSafeGroundedWaveStage");
        var step=BoundWaveStep(o.Self,o.BehindFriendlyWave.Value,o.Candidate.Destination);
        return step.HasValue?new(true,step.Value,false,"BoundedSafeWaveApproach;TerminalObjectiveIsNotAMoveGoal")
            :new(false,default,false,"AlreadyAtStageOrNoObjectiveProgress;OrdinaryUtilityContinues");
    }
    // Geometry only: the binding assesses THIS short chord before Stage may offer it.
    public static Optional<WorldPoint> BoundWaveStep(WorldPoint self,WorldPoint wave,WorldPoint objective)
    {
        if(!Finite(self)||!Finite(wave)||!Finite(objective))return default;
        float distance=Distance(self,wave);if(distance<MinimumStage)return default;
        float scale=Math.Min(1,MaximumStage/distance);
        var point=new WorldPoint(self.X+(wave.X-self.X)*scale,self.Y+(wave.Y-self.Y)*scale,self.Z+(wave.Z-self.Z)*scale);
        return Distance(point,objective)<=Distance(self,objective)-MinimumProgress?new(true,point):default;
    }
    // The host supplies a ranked detached list and the existing native route port.
    // Compare at most TWO post-route scores; no unbounded rerank/retry loop.
    public static bool BestBaseAlternatives(ReadOnlySpan<EndingCandidate> ranked,Func<EndingCandidate,float?> prepare,out EndingCandidate chosen)
    {
        chosen=default;float best=float.NegativeInfinity;
        foreach(ref readonly var c in ranked[..Math.Min(2,ranked.Length)])
        {
            var score=c.Available?prepare(c):null;
            if(score is{} value&&float.IsFinite(value)&&value>best){chosen=c with{Score=value};best=value;}
        }
        return chosen.Available;
    }
    public static float? FinalScore(EndingCandidate candidate,float destinationExposure,float structureCost,float hotStoveCost)
    {
        if(!candidate.Available||!float.IsFinite(destinationExposure)||destinationExposure<0||!float.IsFinite(structureCost)||structureCost<0
            ||!float.IsFinite(hotStoveCost)||hotStoveCost<0)return null;
        float score=candidate.Score+candidate.DangerCost-destinationExposure-structureCost-hotStoveCost;
        return float.IsFinite(score)?score:null;
    }
    private static bool Finite(WorldPoint p)=>float.IsFinite(p.X)&&float.IsFinite(p.Y)&&float.IsFinite(p.Z);
    private static float Distance(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y)+(a.Z-b.Z)*(a.Z-b.Z));
}
public sealed class EndingSnapBudget
{
    public const int Maximum=2;
    public int Used {get;private set;}
    public bool Spend(bool reserveForMidBoss=false)
    {
        if(Used>=Maximum-(reserveForMidBoss?1:0))return false;
        Used++;return true;
    }
}
