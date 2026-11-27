using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Trace;
internal static partial class LeashingNativeController
{
    internal static bool HasHotStoveThreat(uint actor)=>Actors.TryGetValue(actor,out var a)&&a.HotView.Active;
    private static void RecordHotStoveDamage(Actor a,CBaseEntity pawn,int applied)
    {
        ulong count=(ulong)++a.HotDamageRecordCalls;
        float now=GlobalVars.CurTime;int maximum=pawn.GetMaxHealth();
        bool edge=LeashHotStovePolicy.Enabled?a.HotStove.RecordObserved(count,now,now,applied,maximum,pawn.Position):a.HotStove.Record(now,applied,maximum,pawn.Position);
        a.HotView=a.HotStove.Read(now,maximum);
        if(LeashHotStovePolicy.Enabled&&!a.HotView.Active)a.HotPending=a.HotCancelNative=false;
        // Full-rate batched evidence, not another per-event JSON submission.
        Emit(a,TraceRowType.Parameter,stackalloc float[9]{applied,maximum,a.HotView.DamageFractionPerSecond,count&65535,(count>>16)&65535,(count>>32)&65535,(count>>48)&65535,edge?1:0,a.HotView.Active?1:0},1426);
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        if(!edge)return;
        a.HotPending=true;a.HotCancelNative=true;a.HotTriggerTick=GlobalVars.TickCount;
        // Abandon our previous route before its next command; do not let a bootstrap retain a dangerous order.
        a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;a.NextPath=now;a.NextPlan=now;
        Scheduler.MarkDirty(a.Handle,DirtyReason.Damage,GlobalVars.TickCount);
        Emit(a,TraceRowType.Parameter,stackalloc float[6]{a.HotView.DamageFractionPerSecond,a.HotProfile.TriggerFraction,a.HotView.Zone.X,a.HotView.Zone.Y,a.HotView.Zone.Z,a.HotTriggerTick},1420);
    }
    private static void RefreshHotStove(Actor a,CCitadelPlayerPawn pawn)
    {
        bool active=a.HotView.Active;bool safe=false;
        if(active)
        {
            var safetyPoint=HotStoveSafety.AssessmentPoint(pawn.Position,a.HotView,LeashHotStovePolicy.Enabled);
            var field=Fields.At(safetyPoint,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            safe=(!LeashHotStovePolicy.Enabled||PositionEstimate.Finite(safetyPoint))&&field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float exposure)&&exposure/pawn.GetMaxHealth()<a.HotProfile.SafeExposureFraction;
            // Legacy saved-zone veto only. Enabled authority uses current-pose safety;
            // ordinary Guardian/Walker position and retreat costs elsewhere remain intact.
            if(!LeashHotStovePolicy.Enabled)foreach(var hazard in a.StructureHazards)if(StructureDanger.Score(a.HotView.Zone,a.HotView.Zone,hazard,a.DangerProfile).Total>1)safe=false;
        }
        a.HotView=a.HotStove.Read(GlobalVars.CurTime,pawn.GetMaxHealth(),safe);
        if(LeashHotStovePolicy.Enabled&&!a.HotView.Active)a.HotPending=a.HotCancelNative=false;
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        if(LeashHotStovePolicy.Enabled&&a.HotView.ReleaseSequence<a.HotReleaseReported)a.HotReleaseReported=0; // clock reset
        if(LeashHotStovePolicy.Enabled?a.HotView.ReleaseSequence>a.HotReleaseReported:active&&!a.HotView.Active)
        {
            Emit(a,TraceRowType.Parameter,stackalloc float[3]{a.HotView.DamageFractionPerSecond,a.HotView.LastDamageAt,safe?1:0},1422);
            if(LeashHotStovePolicy.Enabled)
            {
                EvidenceJournalWorker.EnqueueDiagnostic("N5_HOT_STOVE_RELEASE",new{actor=a.Handle,life=a.Life,
                    tick=GlobalVars.TickCount,observedAt=GlobalVars.CurTime,releasedAt=a.HotView.LastReleaseAt,
                    reason=a.HotView.LastReleaseReason.ToString(),releaseSequence=a.HotView.ReleaseSequence,
                    releasesSinceReport=a.HotView.ReleaseSequence-a.HotReleaseReported,authorityExpiresAt=a.HotView.AuthorityExpiresAt,
                    currentPosition=new{x=pawn.Position.X,y=pawn.Position.Y,z=pawn.Position.Z},
                    savedZone=new{x=a.HotView.Zone.X,y=a.HotView.Zone.Y,z=a.HotView.Zone.Z},
                    currentSafetyConfirmedAtReport=safe,overflow=a.HotView.Overflow,lastDamageAt=a.HotView.LastDamageAt,
                    spatialMemoryActive=a.HotView.SpatialMemoryActive,ordinaryRiskUnchanged=true});
                a.HotReleaseReported=a.HotView.ReleaseSequence;
            }
        }
    }
    private static void AddHotStoveEscapeProposals(Actor a,Vector3 self)
    {
        if(!a.HotView.Active)return;
        Vector3 escape=HotStoveCost.Escape(self,a.HotView,a.Home.HasValue?a.Home.Value:self+Vector3.UnitY,a.HotProfile.EscapeStep);
        a.Proposals[6]=escape;
        var delta=escape-self;var side=new Vector3(-delta.Y,delta.X,0)*.5f;a.Proposals[7]=escape+side;
    }
    private static void ReactHotStoveFromCopiedPoints(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!a.HotPending)return;a.HotPending=false;
        // Pure rescore of the last native-snapped candidates. No extra admission, trace or nav query.
        // Every activity gets the finite positional cost; ordinary soft selection follows in the scheduled plan.
        a.Scene.LanePoint=ChoosePoint(a,pawn,a.Scene.LanePoint.Point,evaluation:"hot-stove");
        a.Scene.TowerPoint=ChoosePoint(a,pawn,a.Scene.TowerPoint.Point,purpose:1,evaluation:"hot-stove");
        a.Scene.RetreatPoint=ChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.Scene.Self,purpose:2,evaluation:"hot-stove");
        a.HotResponseTick=GlobalVars.TickCount;
        var point=a.Activity==MetaBot.Decision.Selection.ActivityKind.RetreatHeal?a.Scene.RetreatPoint:a.Activity==MetaBot.Decision.Selection.ActivityKind.PressureStructure?a.Scene.TowerPoint:a.Scene.LanePoint;
        Emit(a,TraceRowType.Parameter,stackalloc float[6]{a.HotResponseTick-a.HotTriggerTick,point.HasChoice?1:0,point.Point.Value.X,point.Point.Value.Y,point.Point.Value.Z,1},1421);
    }
    private static Estimate ScoreHotStoveResponse(Actor a,int activity,Estimate score)
    {
        float term=(activity==2?1:-1)*(a.HotView.Active?a.HotProfile.RetreatWeight:0);
        a.ActivityTerms[activity*ActivityTraceTermCount+9]=term;a.ActivityApproximate[activity]|=1u<<9;
        return score.TryValue(out float value)?Estimate.From(value+term,SourceId.Utility,score.Spread,score.Age,estimated:true):score;
    }
}
