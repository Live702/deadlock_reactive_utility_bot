using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Positioning;
internal static partial class LeashingNativeController
{
    private static readonly PositionReceiptSampler PositionReceiptSampler=new();
    private static bool PositionValueEnabled(Actor a)=>a.SelfPoseKnown; // Common utility equations for every execution adapter.
    private static PositionShot[] CurrentPositionShots(Actor a)
    {
        return a.Targets.Where(t=>t.Alive&&t.AdmittedTick==GlobalVars.TickCount&&t.Position.HasValue)
            .Select(t=>new PositionShot(t.Handle,t.Position.Value,t.Health,a.Admitted.TryGetValue(t.Handle,out var fact)&&CurrentShotAdmission.Own(fact,a.Handle,GlobalVars.CurTime))).ToArray();
    }
    private static void EmitPositionChoice(Actor a,int purpose,string evaluation,in PositionChoice choice,ReadOnlySpan<PositionNetTerms> net,ReadOnlySpan<HoldPositionTerms> hold)
    {
        if(!PositionReceiptSampler.ShouldEmit(a.Handle,a.Life,GlobalVars.TickCount,purpose,out long omitted))return;
        // Only copied value arrays/records cross the worker boundary. No schema/entity/capability references.
        int count=a.PositionCount;var scores=new object[count];var summary=PositionMargins.Summarize(choice,a.PositionTrace.AsSpan(0,count));
        for(int i=0;i<count;i++)
        {
            var s=a.PositionTrace[i];var point=a.Positions[i].Point;bool valid=s.Score.TryValue(out float value);
            scores[i]=new{candidate=s.Id,point=point.HasValue?new{x=point.Value.X,y=point.Value.Y,z=point.Value.Z}:null,score=valid?(float?)value:null,reason=s.Reason.ToString(),commitmentCost=a.CommitmentCosts[i],incumbent=i==8,s.UsedPrior,s.DamageTerm,s.SafetyTerm,s.AttractorTerm,s.TravelTerm,net=net[i],hold=hold[i],structureCost=a.DangerTerms[i].Total,hotStoveCost=point.HasValue?HotStoveCost.At(a.Scene.Self.Value,point.Value,a.HotView,a.HotProfile):(float?)null};
        }
        bool hasFront=a.Front.TryValue(out float front);var lane=LaneGeometryCatalog.Current[a.Lane];
        float? selectedProgress=choice.HasChoice&&choice.Point.HasValue?lane.ProjectXY(choice.Point.Value,a.Team).Progress:null;
        float? ownProgress=a.Scene.Self.HasValue?lane.ProjectXY(a.Scene.Self.Value,a.Team).Progress:null;
        var personaMetric=new{version=1,persona=a.Profile.RootElement.GetProperty("name").GetString(),standoff=a.Profile.RootElement.GetProperty("standoff").GetSingle(),team=a.Team,lane=a.Lane,
            frontKnown=hasFront,frontProgress=hasFront?(float?)front:null,frontCaptureTick=hasFront?(int?)a.FrontObservedTick:null,frontCaptureTime=hasFront?(float?)a.FrontObservedTime:null,frontAuditId=hasFront?(long?)a.FrontAuditId:null,frontFresh=hasFront&&a.FrontObservedTick==GlobalVars.TickCount,
            chosenStandProgress=selectedProgress,chosenStandLag=hasFront&&selectedProgress.HasValue?front-selectedProgress:(float?)null,ownPoseProgress=ownProgress,ownPoseLag=hasFront&&ownProgress.HasValue?front-ownProgress:(float?)null,
            activityAtEvaluation=a.Activity.ToString(),phase=evaluation=="plan"?"pre-activity-selection":"cached-rescore",scope="join actor/life/decision to selected activity; purpose0 is LanePresence ALTERNATIVE, not proof it won; fresh-front only for primary persona cohort; stance request is not actual movement"};
        EvidenceJournalWorker.EnqueueDiagnostic("N5_POSITION_VALUE",new{personaMetric,schemaVersion=2,candidateCount=count,guardianRaisedStand=count>GuardianStandSlot,actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,sampling=new{periodTicks=PositionReceiptSampler.PeriodTicks,omitted,purposeRotation=true,scope="sampled diagnostics only; omitted scores unknown"},decision=evaluation=="plan"?a.Decision+1:a.Decision,purpose,evaluation,ownWeaponRange=a.Range,ownWeaponDps=a.Dps,weaponVDataBound=a.WeaponBound,executorPrivateRouteExtra="not provided (executor-private term removed)",candidateDangerSource="perception candidate chord / admitted hazards; dimensionless score, not path safety",utilityGoal=a.UtilityGoals.Current,utilityGoalPolicy=a.UtilityGoals.LastDirective,utilityHoldRecheckAt=a.UtilityGoals.HoldRecheckAt,utilityUrgency=a.UtilityGoals.UrgentRevision,utilityThreat=a.UtilityGoals.ThreatOverride,selfPosition=a.SelfPoseKnown?new{x=a.Scene.Self.Value.X,y=a.Scene.Self.Value.Y,z=a.Scene.Self.Value.Z}:null,enabled=PositionValueEnabled(a),winner=choice.Id,winnerScore=summary.WinnerScore,runnerUpScore=summary.RunnerUp,winnerMargin=summary.Margin,bestRawCandidate=summary.BestRaw,bestRawScore=summary.BestRawScore,choice.KeptIncumbent,choice.HoldOnly,choice.Degraded,candidates=scores,scope="admitted model estimates and finite soft hold cost; no future-LOS/hit/heal or actual movement proof"});
    }
}
