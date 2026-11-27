using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Selection;
using MetaBot.Model;

internal static partial class LeashingNativeController
{
    private static readonly bool KillConfirmEnabled=Environment.GetEnvironmentVariable("N5_KILL_CONFIRM_PREFERENCE")=="1";
    private static readonly NativeTargetReceiptSampler KillConfirmSampler=new();
    private static void CaptureKillConfirmPlan(Actor a,PolicyFrame frame)
    {
        if(!KillConfirmEnabled||!LeashAiGuard.NativeAim)return;
        a.KillConfirmCount=0;a.KillConfirmLife=a.Life;
        foreach(var target in a.Targets)
        {
            if(a.KillConfirmCount==a.KillConfirmCandidates.Length)break;
            if(!a.Admitted.TryGetValue(target.Handle,out var seen))continue;
            a.KillConfirmCandidates[a.KillConfirmCount++]=KillCandidate(seen,GlobalVars.TickCount,frame.AuditId,target.Class==LeashTargetClass.Tower);
        }
    }
    private static KillConfirmCandidate KillCandidate(ObservedEntity seen,int tick,long audit,bool knownGuardian)
    {
        var required=PolicyField.Position|PolicyField.Team|PolicyField.Kind|PolicyField.Alive|PolicyField.VisibleResources|PolicyField.SelfLineOfFire;
        bool ownSight=seen.Fields.HasFlag(required)&&seen.SelfLineOfFire;
        // Guardian identity came from the existing map-public planning target; no new field grant.
        var kind=seen.Kind=="EnemyHero"?KillConfirmKind.Hero:seen.Kind=="Structure"&&knownGuardian?KillConfirmKind.Tower:KillConfirmKind.None;
        return new(seen.Handle,seen.Team,kind,seen.Alive==true,seen.Position,tick,seen.EvidenceAt??float.NaN,audit,seen.Observer,ownSight,
            kind==KillConfirmKind.Tower?PolicyFields.VisibleHealthIfAdmitted(seen):null,
            kind==KillConfirmKind.Hero&&seen.Fields.HasFlag(PolicyField.VisibleResources)?seen.VisibleHealthFraction:null);
    }
    private static KillConfirmChoice KillChoice(Actor a,CCitadelPlayerPawn pawn,int tick,ReadOnlySpan<KillConfirmCandidate> candidates)
        =>KillConfirmPreference.Choose(candidates,a.Handle,a.Team,tick,GlobalVars.CurTime,pawn.EyePosition,a.Range,a.Dps,
            a.Scene.TargetUtility?.EngageHorizon??float.NaN,a.WeaponBound&&a.WeaponRangeVerified&&a.KillConfirmWeaponVerified,
            a.Activity==ActivityKind.RetreatHeal,a.Activity==ActivityKind.PressureStructure);
    private static void RefreshKillConfirmTarget(Actor a,CCitadelPlayerPawn pawn,int tick)
    {
        var prior=KillChoice(a,pawn,tick,a.KillConfirmLife==a.Life?a.KillConfirmCandidates.AsSpan(0,a.KillConfirmCount):[]);
        var chosen=prior;long? audit=null;Vector3? eye=null;float? healthBin=null;
        if(prior.Focus!=0&&CBaseEntity.FromHandle(prior.Focus) is{IsValid:true} entity)
        {
            a.NativeCandidate[0]=entity;
            // The same existing one-target self-shot consumer; no budget/lease/FOV expansion.
            var frame=PolicyPerception.Capture(pawn,a.NativeCandidate,"native-aim-utility-target",requireSelfShot:true);
            var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==prior.Focus&&e.Alive==true);
            if(seen is not null)
            {
                Span<KillConfirmCandidate> current=stackalloc KillConfirmCandidate[1];current[0]=KillCandidate(seen,tick,frame.AuditId,prior.Kind==KillConfirmKind.Tower);
                chosen=KillChoice(a,pawn,tick,current);audit=frame.AuditId;healthBin=current[0].HeroHealthBin is{} bin&&float.IsFinite(bin)?bin:null;
                if(chosen.Focus!=0)
                {
                    a.NativeChosen=chosen.Focus;
                    Span<LeashTarget> target=stackalloc LeashTarget[1];target[0]=new(chosen.Focus,chosen.Kind==KillConfirmKind.Hero?LeashTargetClass.Hero:LeashTargetClass.Tower,PositionEstimate.From(chosen.Point!.Value,SourceId.Admission),current[0].ExactVisibleHealth is{} hp?K(hp):default,tick,true,default,true);
                    a.Scene.SetTargets(target);
                    var own=TeamKnowledge.CopyOwnView(pawn);eye=own.Alive&&PositionEstimate.Finite(own.Eye)?own.Eye:null;
                    CaptureAimAdmission(a,pawn,tick,frame.AuditId,seen.Handle,seen.Observer,chosen.Point.Value,chosen.Kind.ToString());
                }
            }
            else chosen=prior with{Focus=0,Kind=KillConfirmKind.None,Point=null,ProjectedHealth=null,ProjectedTtk=null,Reason="current self-shot admission absent; native-free"};
        }
        else if(prior.Focus!=0)chosen=prior with{Focus=0,Kind=KillConfirmKind.None,Point=null,ProjectedHealth=null,ProjectedTtk=null,Reason="selected full handle unavailable; native-free"};
        if(a.KillConfirmLife!=a.Life)chosen=chosen with{Focus=0,Kind=KillConfirmKind.None,Point=null,ProjectedHealth=null,ProjectedTtk=null,Reason="no current-life planning facts; native-free"};
        a.KillConfirmCurrent=chosen;a.KillConfirmCurrentTick=tick;a.KillConfirmCurrentLife=a.Life;a.KillConfirmAudit=audit??0;
        if(a.KillConfirmEpisode.Change(a.NativeChosen,chosen.Reason,a.Life) is{} outcome)EmitKillOutcome(a,tick,outcome);
        if(KillConfirmSampler.ShouldEmit(a.Handle,"kill-confirm",tick,new(a.Life,a.NativeChosen,null,null,chosen.Reason),false,out long omitted))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_KILL_CONFIRM_FOCUS",new{sourcePin=AimTelemetrySource,actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick,command=a.NativeInputCalls,enabled=true,legacyUtilityFocus=a.Focus,chosenFocus=a.NativeChosen,currentSelfShotAdmission=a.NativeChosen!=0,reason=chosen.Reason,choice=chosen,planningChoice=prior,auditId=audit,admittedHeroHealthBin=healthBin,weaponProjectionVerified=a.KillConfirmWeaponVerified,eye=eye is{} p?new{x=p.X,y=p.Y,z=p.Z}:null,coalesced=omitted,
                heroReferenceHp=KillConfirmPreference.HeroReferenceHp,admittedClass=chosen.Kind==KillConfirmKind.Hero?"EnemyHero":chosen.Kind==KillConfirmKind.Tower?"Structure/known Guardian":"none",heroArchetype="UNKNOWN: not supplied by frozen admitted frame; no new VData read",
                horizonSource="existing targetUtility.engageHorizon; both profiles1s",dpsSource="bound nominal primary VData DPS; accuracy/armor/barrier/regen/reload/falloff not guaranteed",scope="target preference only; both utility teams; otherwise leave native choice; movement/activity unchanged"},includeFields:true);
    }
    // For n4's separate dive gate: only this actor's revalidated current-tick estimate.
    // This build never consumes it for movement, and previous-tick estimates fail closed.
    private static bool TryKillConfirmEstimate(Actor a,uint target,int tick,out KillConfirmChoice choice)
    {
        choice=default;
        if(!KillConfirmEnabled||target==0||a.KillConfirmCurrentLife!=a.Life||a.KillConfirmCurrentTick!=tick||a.KillConfirmAudit==0||a.KillConfirmCurrent.Focus!=target||a.NativeChosen!=target)return false;
        choice=a.KillConfirmCurrent;return true;
    }
    private static void KillConfirmShot(Actor a)
    {if(KillConfirmEnabled&&a.NativeAdmissionTick==GlobalVars.TickCount)a.KillConfirmEpisode.Shot(a.NativeChosen,a.Life);}
    private static void KillConfirmDamage(Actor a,uint victim,float lost,float before)
    {if(KillConfirmEnabled&&a.KillConfirmEpisode.Damage(victim,lost,before,a.Life) is{} result)EmitKillOutcome(a,GlobalVars.TickCount,result);}
    private static void EmitKillOutcome(Actor a,int tick,object result)
        =>EvidenceJournalWorker.EnqueueDiagnostic("N5_KILL_CONFIRM_OUTCOME",new{sourcePin=AimTelemetrySource,actor=a.Handle,life=a.Life,tick,result});
    internal static void FinishKillConfirm()
    {
        if(!KillConfirmEnabled)return;
        foreach(var a in Actors.Values)EmitKillOutcome(a,GlobalVars.TickCount,a.KillConfirmEpisode.Snapshot("run ended; remaining focus outcome censored"));
        if(KillConfirmSampler.TakeSummary() is{} summary)EvidenceJournalWorker.EnqueueDiagnostic("N5_KILL_CONFIRM_SUMMARY",summary);
    }
}
