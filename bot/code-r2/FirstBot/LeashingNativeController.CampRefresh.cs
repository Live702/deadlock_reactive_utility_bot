using System.Diagnostics;
using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Camps;
internal static partial class LeashingNativeController
{
    // n1-directed, explicitly default OFF; independent of the later roster-memory option.
    internal static readonly bool CampProducerRefreshEnabled=Environment.GetEnvironmentVariable("N5_CAMP_PRODUCER_REFRESH")=="1";
    private static CampRefreshLimiter CampRefreshBudget=new();private static float NextCampRefreshSummary;private static long CampRefreshMeasuredTicks;private static double CampRefreshTotalMs,CampRefreshMaxTickMs;
    private static long CampRefreshFullPlansEligible,CampRefreshFullPlansAttempted,CampRefreshFullPlanSlotConflicts;
    private static long CampRefreshSkippedFullPlans=>CampRefreshFullPlansEligible-CampRefreshFullPlansAttempted;
    private static bool CampRefreshEligible(Actor actor)
    {
        int focus=actor.CampSensing.CampId;if(focus<=0)return false;
        var camp=actor.Camps[focus-1];if(camp.Ambiguous)return false;
        for(int i=0;i<3;i++){uint id=actor.CampSensing.Handles[i];if(id!=0&&(camp.Members[i].Handle!=id||!camp.Members[i].Dead))return true;}
        return false;
    }
    private static void RefreshCampProducer(bool fullPlan)
    {
        if(!SideCampsEnabled||!CampProducerRefreshEnabled)return;
        long at=Stopwatch.GetTimestamp();
        try{RefreshCampProducerCore(fullPlan);}
        finally{double ms=Stopwatch.GetElapsedTime(at).TotalMilliseconds;CampRefreshMeasuredTicks++;CampRefreshTotalMs+=ms;CampRefreshMaxTickMs=Math.Max(CampRefreshMaxTickMs,ms);}
    }
    private static void RefreshCampProducerCore(bool fullPlan)
    {
        if(!SideCampsEnabled||!CampProducerRefreshEnabled)return;
        float now=GlobalVars.CurTime;int tick=GlobalVars.TickCount;
        if(now>=NextCampRefreshSummary)
        {
            NextCampRefreshSummary=now+1;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_REFRESH",new{time=now,tick,direction="n1-directed",enabled=true,
                skippedFullPlans=CampRefreshSkippedFullPlans,eligibleFullPlans=CampRefreshFullPlansEligible,attemptedFullPlans=CampRefreshFullPlansAttempted,fullPlanSlotConflicts=CampRefreshFullPlanSlotConflicts,
                fullPlanCountScope="eligible scheduled invocations; attempts include separately invalidated plan exceptions; slot conflicts advisory only",
                maxCapturesPerSecond=CampRefreshLimiter.PerSecond,maxCandidatesPerCapture=CampRefreshLimiter.PerCapture,onlySpareFullPlanFrames=true,
                rosterWindowSeconds=.25f,measuredTicks=CampRefreshMeasuredTicks,totalAddedTickWallMs=CampRefreshTotalMs,maxAddedTickWallMs=CampRefreshMaxTickMs,scope="cumulative added work and measured game-tick wall time; admission only, not occupancy or fire authority",
                actors=Actors.Values.Select(a=>new{actor=a.Handle,life=a.Life,captures=a.CampRefreshCaptures,candidateAttempts=a.CampRefreshCandidates,
                    chargedNativeProbes=a.CampRefreshRays,admitted=a.CampRefreshAdmitted,completeCaptures=a.CampRefreshComplete,
                    captureWallMs=a.CampRefreshMs,maxCaptureWallMs=a.CampRefreshMaxMs}).ToArray()});
        }
        if(fullPlan)return;
        Actor? selected=null;
        foreach(var a in Actors.Values)
            if(a.WasAlive&&a.CampMemoryLife==a.Life&&CampRefreshEligible(a)&&now-a.CampRefreshAt>=.1f&&
                (selected==null||a.CampRefreshAt<selected.CampRefreshAt||a.CampRefreshAt==selected.CampRefreshAt&&a.Handle<selected.Handle))selected=a;
        if(selected is not{} actor)return;
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor.Handle);
        if(pawn is not{IsValid:true,IsAlive:true}||!BotOwnership.IsInitialized(actor.Handle)){actor.CampRefreshAt=now;return;}
        var camp=actor.Camps[actor.CampSensing.CampId-1];if(camp.Ambiguous)return;
        var candidates=actor.CampRefreshCandidatesList;candidates.Clear();
        for(int slot=0;slot<3;slot++)
        {
            uint handle=actor.CampSensing.Handles[slot];if(handle==0)continue;
            var entity=CBaseEntity.FromHandle(handle);
            if(entity is not{IsValid:true}||entity.EntityHandle!=handle||!(Vector3.DistanceSquared(pawn.Position,entity.Position)<=TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange))actor.CampSensing.Forget(slot);
        }
        if(!PolicyPerception.TryPlanActor(actor.Handle)||!CampRefreshBudget.TryStart(tick,now,false))return;
        actor.CampRefreshAt=now;
        Span<uint> handles=stackalloc uint[CampRefreshLimiter.PerCapture];int count=actor.CampRefreshOrder.Select(actor.CampSensing,camp.Members,now,handles);
        for(int i=0;i<count;i++){var entity=CBaseEntity.FromHandle(handles[i]);if(entity is{IsValid:true}&&entity.EntityHandle==handles[i])candidates.Add(entity);}
        if(candidates.Count==0)return;
        long at=Stopwatch.GetTimestamp(),rays=TeamKnowledge.PlanningNativeTraces(actor.Handle);actor.CampRefreshCaptures++;actor.CampRefreshCandidates+=candidates.Count;
        try
        {
            var frame=PolicyPerception.Capture(pawn,candidates,"leash-plan");int admitted=0;
            foreach(var fact in frame.AdmittedEntities)
                if(admitted<actor.CampRefreshObservations.Length&&NativeSideCampObservation.TryRead(actor.Handle,frame,fact,tick,out var observation))actor.CampRefreshObservations[admitted++]=observation;
            // Never overwrite the full-plan frame, targets, leases, safety projection
            // timestamp or HP. Only genuinely admitted members update this roster.
            camp.Capture(actor.Handle,actor.Life,tick,frame.Time,actor.CampRefreshObservations.AsSpan(0,admitted),actor.CampProfile!);
            CampRoster.CheckDisjoint(actor.Camps);actor.CampRefreshAdmitted+=admitted;if(camp.Complete)actor.CampRefreshComplete++;
        }
        catch(Exception error){EvidenceJournalWorker.Invalidate("camp producer refresh: "+error.GetType().Name);}
        finally
        {
            actor.CampRefreshRays+=TeamKnowledge.PlanningNativeTraces(actor.Handle)-rays;
            double ms=Stopwatch.GetElapsedTime(at).TotalMilliseconds;actor.CampRefreshMs+=ms;actor.CampRefreshMaxMs=Math.Max(actor.CampRefreshMaxMs,ms);
        }
    }
}
