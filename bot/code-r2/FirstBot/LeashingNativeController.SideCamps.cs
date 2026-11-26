using System.Numerics;
using System.Reflection;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Camps;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Travel;
internal static partial class LeashingNativeController
{
    internal static readonly bool SideCampsEnabled=Environment.GetEnvironmentVariable("N5_SIDE_CAMPS")=="1";
    private static readonly CampDefinition[] CampDefinitions=SideCampsEnabled?CampCatalogue.Load(Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.SideCampPublic")!):[];
    // Public coarse graph, unsampled edges explicitly Estimated. No extra nav calls.
    private static readonly TravelGraph? CampTravel=SideCampsEnabled?new(CampDefinitions.Select(d=>new TravelNode(d.Id-1,d.Key,"weak-camp",d.Anchor,"build6868 side-camp-public.json authored anchor")).ToArray()):null;
    private static void AddCampCandidates(Actor a,Vector3 self)
    {
        float range2=TeamKnowledge.ObserverRange*TeamKnowledge.ObserverRange,best=range2;int focus=0;
        foreach(var camp in a.Camps)
        {float distance=Vector3.DistanceSquared(self,camp.Definition.Anchor);if(!camp.Ambiguous&&distance<best){best=distance;focus=camp.Definition.Id;}}
        a.CampSensing.Focus(focus);a.CampCandidateScratch.Clear();
        var identities=NativeCandidateInventory.For(NativeCandidateInventory.Neutral);int visited=0;
        // Existing <=64 identity-discovery work; only packed IDs persist for one public camp.
        // Raw positions choose admission work, never policy occupancy or HP.
        if(focus>0)
            for(int slot=0;slot<3;slot++)
            {
                var member=a.Camps[focus-1].Members[slot];uint handle=a.CampSensing.Handles[slot];
                if(handle==0&&member.Handle!=0&&!member.Dead){handle=member.Handle;a.CampSensing.Offer(slot,handle);}
                if(handle==0)continue;
                var cached=CBaseEntity.FromHandle(handle);
                if(cached is not{IsValid:true}||cached.EntityHandle!=handle||!(Vector3.DistanceSquared(self,cached.Position)<=range2))a.CampSensing.Forget(slot);
            }
        while(visited<identities.Count&&visited<64&&(focus>0||a.CampCandidateScratch.Count<12))
        {
            var entity=identities[(a.CampCandidateCursor+visited)%identities.Count];visited++;
            if(!entity.IsValid)continue;var position=entity.Position;if(!(Vector3.DistanceSquared(self,position)<=range2))continue;
            if(a.CampCandidateScratch.Count<12)a.CampCandidateScratch.Add(entity);
            if(focus<=0)continue;var camp=a.Camps[focus-1];
            int slot=-1;for(int i=0;i<3;i++)if(camp.Members[i].Handle==entity.EntityHandle){slot=i;break;}
            if(slot<0)slot=CampSensingCohort.MatchSlot(position,camp.Definition,a.CampProfile!.SlotTolerance);
            if(slot>=0&&(a.CampSensing.Handles[slot]==0||a.CampSensing.Handles[slot]==camp.Members[slot].Handle))a.CampSensing.Offer(slot,entity.EntityHandle);
        }
        if(identities.Count>0)a.CampCandidateCursor=(a.CampCandidateCursor+visited)%identities.Count;
        int queued=0;
        for(int slot=0;slot<3;slot++)
        {
            uint handle=a.CampSensing.Handles[slot];if(handle==0)continue;var entity=CBaseEntity.FromHandle(handle);
            if(entity is{IsValid:true}&&entity.EntityHandle==handle&&Vector3.DistanceSquared(self,entity.Position)<=range2){a.Candidates.Add(entity);queued++;}
        }
        foreach(var entity in a.CampCandidateScratch)
        {if(queued>=12)break;if(a.CampSensing.Handles.Contains(entity.EntityHandle))continue;a.Candidates.Add(entity);queued++;}
        a.CampCandidateScratch.Clear();
    }
    private static void PrioritizeCampCandidates(Actor a)
    {
        if(a.CampSensing.CampId<=0)return;
        // Preserve the legacy ordering of every other target. Only up to3
        // identity candidates move ahead AFTER the ordinary distance sort.
        for(int i=a.Candidates.Count-1;i>=0;i--)
            if(a.CampSensing.Handles.Contains(a.Candidates[i].EntityHandle)){a.CampCandidateScratch.Add(a.Candidates[i]);a.Candidates.RemoveAt(i);}
        a.CampCandidateScratch.Sort((x,y)=>a.CampSensing.Compare(x.EntityHandle,y.EntityHandle,a.Camps[a.CampSensing.CampId-1].Members));
        a.Candidates.InsertRange(a.Candidates.FindLastIndex(e=>e.TeamNum!=a.Team&&e.Schema is DeadworksManaged.Game.Schema.CCitadelPlayerPawn)+1,a.CampCandidateScratch);a.CampCandidateScratch.Clear();
    }
    private static void PlanCamps(Actor a,CCitadelPlayerPawn pawn,PolicyFrame frame)
    {
        var p=a.CampProfile!;int count=0;
        // A frozen return-budget prior counts down through the excursion. It
        // cannot refresh merely because utility briefly switches out of camp.
        if(a.Activity!=ActivityKind.FarmCamp&&a.CampReturnPoint.HasValue&&Vector3.Distance(pawn.Position,a.CampReturnPoint.Value)<=GoalDelegationProfile.Default.Arrival)
        {a.CampDeadlineAt=float.NaN;a.CampReturnPoint=default;}
        foreach(var fact in frame.AdmittedEntities)
            if(count<a.CampObservations.Length&&NativeSideCampObservation.TryRead(a.Handle,frame,fact,GlobalVars.TickCount,out var observation))a.CampObservations[count++]=observation;
        a.CampObservedCount=count;a.CampPlanAt=frame.Time;a.CampLastHp=pawn.Health;a.CampCoverageExpired=false;
        foreach(var camp in a.Camps)camp.Capture(a.Handle,a.Life,GlobalVars.TickCount,frame.Time,a.CampObservations.AsSpan(0,count),p);
        CampRoster.CheckDisjoint(a.Camps);
        foreach(var camp in a.Camps)RecordCampMemoryAdmission(a,camp);
        float best=float.NegativeInfinity;int winner=0;
        for(int i=0;i<a.Camps.Length;i++)
        {
            var camp=a.Camps[i];var projection=ProjectCamp(a,pawn,camp);a.CampProjections[i]=projection;a.CampProjectedAt[i]=GlobalVars.CurTime;
            var opportunity=CampOpportunityFor(a,pawn,camp,projection);
            var score=CampUtility.Score(opportunity,projection,a.Scene.MaximumHealth,p);
            EmitCampSnapshot(a,camp,projection,opportunity,score,"candidate");
            if(score.Score.TryValue(out float value)&&value>best){best=value;winner=i;}
        }
        // S0 MAX across camp targets. Duplicating candidates cannot add an activity bonus.
        a.CampCandidateId=a.Camps[winner].Definition.Id;UpdateCampOption(a,pawn,a.Camps[winner]);
        ApplyIncidentalEscapeCost(a,pawn);
    }
    private static CampProjection ProjectCamp(Actor a,CCitadelPlayerPawn pawn,CampRoster camp)
    {
        var p=a.CampProfile!;
        if(camp.ObservedClear)return new(default,default,default,default,"ObservedTerminalMemoryNotCurrentOccupancy");
        bool complete=camp.Remaining(GlobalVars.CurTime,p,out var remaining,out int alive);
        float sustained=a.Dps*p.DpsLowerFactor-alive*p.MemberRegenUpper;
        // Explicit uncalibrated recognized-weak-model priors, not native final damage.
        float recent=a.HotView.DamageFractionPerSecond*pawn.GetMaxHealth();
        var exposure=Fields.At(camp.Definition.Anchor,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        float other=exposure.ExpectedDamage.TryValue(out float damage)?damage:0;
        other+=p.UnseenThreatDpsUpper; // declared aggregate uncertainty prior, never absence-of-enemies proof
        Estimate incoming=exposure.UnknownThreats==0&&exposure.ExpectedDamage.HasValue
            ?Prior(MathF.Max(recent*p.IncomingRateFactor,alive*p.MemberDpsUpper+other),0):default;
        return CampSurvival.Project(K(pawn.Health),K(pawn.GetMaxHealth()),remaining,Prior(sustained,0),incoming,Prior(p.ExitSeconds,0),Prior(p.PendingBurst,0),p,complete,a.WeaponBound);
    }
    private static CampOpportunity CampOpportunityFor(Actor a,CCitadelPlayerPawn pawn,CampRoster camp,CampProjection projection)
    {
        var p=a.CampProfile!;int nearest=0;float distance=float.PositiveInfinity;
        for(int i=0;i<CampDefinitions.Length;i++){float d=Vector3.DistanceSquared(pawn.Position,CampDefinitions[i].Anchor);if(d<distance){nearest=i;distance=d;}}
        // Public coarse graph plus endpoint legs; geometric fallbacks are Estimated priors.
        var route=CampTravel!.Distance(nearest,camp.Definition.Id-1,GlobalVars.CurTime);
        float units=route.TryValue(out float length)?length+Vector3.Distance(pawn.Position,CampDefinitions[nearest].Anchor):float.NaN;
        var outbound=Prior(units/p.TravelSpeedLower,.5f);
        PositionEstimate returnPoint=a.CampReturnPoint.HasValue?a.CampReturnPoint:a.Scene.LanePoint.Point.HasValue?a.Scene.LanePoint.Point:a.OwnGuardian;
        int returnNode=0;float nearestReturn=float.PositiveInfinity;
        if(returnPoint.HasValue)for(int i=0;i<CampDefinitions.Length;i++){float d=Vector3.DistanceSquared(returnPoint.Value,CampDefinitions[i].Anchor);if(d<nearestReturn){nearestReturn=d;returnNode=i;}}
        var returnRoute=CampTravel.Distance(camp.Definition.Id-1,returnNode,GlobalVars.CurTime);
        Estimate back=returnPoint.HasValue&&returnRoute.TryValue(out float r)?Prior((r+Vector3.Distance(CampDefinitions[returnNode].Anchor,returnPoint.Value))/p.TravelSpeedLower,.5f):default;
        Estimate pushed=a.Front.TryValue(out float front)&&a.EnemyGuardian.HasValue?Estimate.From(front-LaneGeometryCatalog.Current[a.Lane].ProjectXY(a.EnemyGuardian.Value,a.Team).Progress,SourceId.Assessment):default;
        int pending=0;foreach(var t in a.Targets)if(t.Class==LeashTargetClass.Minion&&t.Health.TryValue(out float hp)&&hp<=a.Bullet)pending++;
        // A positive admitted lower-bound is useful; zero from a partial sight set stays Unknown.
        Estimate laneHits=pending>0?Estimate.From(pending,SourceId.Admission):default;
        var deadline=Prior(float.IsFinite(a.CampDeadlineAt)?MathF.Max(0,a.CampDeadlineAt-GlobalVars.CurTime):p.DeadlinePriorSeconds,.5f); // frozen return-budget prior, NOT an observed wave deadline or action script
        var souls=Prior(camp.ObservedClear?0:3*p.RewardLower,.5f);
        return new(souls,outbound,back,deadline,pushed,laneHits,a.Scene.Threat,Estimate.Divide(K(pawn.Health),K(pawn.GetMaxHealth())));
    }
    private static void UpdateCampOption(Actor a,CCitadelPlayerPawn pawn,CampRoster camp)
    {
        var p=a.CampProfile!;a.CampProjection=ProjectCamp(a,pawn,camp);a.CampProjections[camp.Definition.Id-1]=a.CampProjection;a.CampProjectedAt[camp.Definition.Id-1]=GlobalVars.CurTime;a.CampOpportunity=CampOpportunityFor(a,pawn,camp,a.CampProjection);
        a.CampScore=CampUtility.Score(a.CampOpportunity,a.CampProjection,K(pawn.GetMaxHealth()),p);a.CampRisk=-a.CampScore.Risk;
        var point=ChoosePoint(a,pawn,PositionEstimate.From(camp.Definition.Anchor,SourceId.PublicMap));a.Scene.CampPoint=point;
        a.Scene.CampAttackSupported=a.CampProjection.Supported&&camp.Complete;
        uint target=0;float lowest=float.PositiveInfinity;
        // Install only this camp's observed members; other activities ignore Neutral targets.
        a.Targets.RemoveAll(t=>t.Class==LeashTargetClass.Neutral);
        foreach(var member in camp.Members)
        {
            float age=GlobalVars.CurTime-member.SeenAt;
            if(member.Dead||member.Handle==0||age<0||age>p.MaxEvidenceAge)continue;
            var position=PositionEstimate.From(member.Position,age==0?SourceId.Admission:SourceId.LastSeen,age:age);
            if(a.Targets.Count<64)a.Targets.Add(new(member.Handle,LeashTargetClass.Neutral,position,member.Health,member.SeenTick,LeashExecutionRules.InRange(pawn.EyePosition,member.Position,a.Range),default,true));
            if(member.Health.TryValue(out float health)&&health<lowest){lowest=health;target=member.Handle;}
        }
        a.Scene.SetTargets(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Targets));
        var chosen=LeashTargetSelection.Choose(a.Scene,ActivityKind.FarmCamp);
        target=chosen.HasTarget?chosen.Target.Handle:target; // remembered LOOK/focus only; native action must re-admit each tick
        var score=a.CampScore.Score;
        float hot=a.HotView.Active?a.HotProfile.RetreatWeight:0;
        if(score.TryValue(out float value))score=Estimate.From(value-hot,SourceId.Utility,estimated:true);
        a.Options[3]=new(new(ActivityKind.FarmCamp,target,camp.Definition.Id),score);
        var terms=a.ActivityTerms.AsSpan(3*ActivityTraceTermCount,ActivityTraceTermCount);terms.Clear();
        terms[0]=p.Bias;terms[1]=a.CampScore.Income;terms[2]=a.CampScore.Pushed+a.CampScore.Health+a.CampScore.Pending;terms[3]=a.CampScore.Travel+a.CampScore.Lateness;terms[6]=a.CampScore.Risk;terms[9]=-hot;a.ActivityApproximate[3]=(1u<<ActivityTraceTermCount)-1;
    }
    private static void ReassessCampRisk(Actor a,CCitadelPlayerPawn pawn)
    {
        if(a.CampMemoryLife!=a.Life){ResetCampLife(a);return;}
        if(a.CampProfile is not{} p||a.CampCandidateId==0||!float.IsFinite(a.CampPlanAt))return;
        bool expired=GlobalVars.CurTime-a.CampPlanAt>p.MaxEvidenceAge;
        // Own HP change and model expiry can re-open selection between scheduled plans.
        if(!a.CampDamageDirty&&pawn.Health==a.CampLastHp&&expired==a.CampCoverageExpired)return;
        a.CampDamageDirty=false;a.CampLastHp=pawn.Health;a.CampCoverageExpired=expired;
        Own(a,pawn);UpdateCampOption(a,pawn,a.Camps[a.CampCandidateId-1]);
        // Refresh health costs of existing cached alternatives, no new native/nav/LOS queries.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float position=point.Score.TryValue(out float value)?value:0;
            var key=a.Options[i].Key;
            var score=LeashActivityScoring.Score(position,0,K(0),a.Scene.Health,a.Scene.MaximumHealth,a.Scene.Threat,a.HealthProfile,key,new(a.Activity,a.Focus,a.Activity==ActivityKind.FarmCamp?a.CampId:0),a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            a.Options[i]=a.Options[i] with {Score=ScoreHotStoveResponse(a,i,ScoreStructureResponse(a,i,score))};
        }
        ApplyIncidentalEscapeCost(a,pawn);
        EmitCampSnapshot(a,a.Camps[a.CampCandidateId-1],a.CampProjection,a.CampOpportunity,a.CampScore,"own-damage-or-expiry-reassessment");
        SelectLeashOption(a,pawn,a.CampPlanAt);
    }
    private static void ApplyIncidentalEscapeCost(Actor a,CCitadelPlayerPawn pawn)
    {
        var p=a.CampProfile!;
        float observed=a.HotView.DamageFractionPerSecond*pawn.GetMaxHealth();
        a.CampOtherRisk=CampSurvival.EscapeCost(K(pawn.Health),K(pawn.GetMaxHealth()),Prior(observed*p.IncomingRateFactor+p.UnseenThreatDpsUpper,0),Prior(p.ExitSeconds,0),Prior(p.PendingBurst,0),p);
        for(int i=0;i<a.Options.Length;i++)if(i!=2&&a.Options[i].Score.TryValue(out float value))
        {a.Options[i]=a.Options[i] with {Score=Estimate.From(value-a.CampOtherRisk,SourceId.Utility,estimated:true)};a.ActivityTerms[i*ActivityTraceTermCount+6]-=a.CampOtherRisk;}
    }
    private static void ResetCampLife(Actor a)
    {
        a.CampSensing.Focus(0);a.CampCandidateScratch.Clear();a.CampRefreshOrder=new();a.CampRefreshAt=float.NegativeInfinity;
        a.CampRefreshCaptures=a.CampRefreshCandidates=a.CampRefreshRays=a.CampRefreshAdmitted=a.CampRefreshComplete=0;a.CampRefreshMs=a.CampRefreshMaxMs=0;
        for(int i=0;i<a.Camps.Length;i++){a.Camps[i]=new(CampDefinitions[i]);a.CampEvidence[i]=new();}
        Array.Clear(a.CampProjections);a.CampMemoryLife=a.Life;a.CampPlanAt=float.NegativeInfinity;
        a.CampUnboundHits.Clear();Array.Clear(a.CampProjectedAt);a.CampId=a.CampCandidateId=0;Array.Clear(a.CampStartedEpochs);
        a.CampDeadlineAt=float.NaN;a.CampReturnPoint=default;a.CampDamageDirty=a.CampExitPending=false;a.Scene.CampAttackSupported=false;
    }
    private static void ObserveCampDamage(uint victim,uint attacker,int healthBefore,int healthLost,bool nativeNeutralDiagnostic)
    {
        if(Actors.TryGetValue(attacker,out var a))
        {
            foreach(var camp in a.Camps)foreach(var member in camp.Members)if(member.Handle!=0&&member.Handle==victim)
            {
                var estimate=a.CampProjections[camp.Definition.Id-1];
                float sampledAt=a.CampProjectedAt[camp.Definition.Id-1];
                bool fresh=GlobalVars.CurTime>=sampledAt&&GlobalVars.CurTime-sampledAt<=a.CampProfile!.MaxEvidenceAge;
                bool first=a.CampStartedEpochs[camp.Definition.Id-1]!=camp.Epoch;
                if(first)a.CampStartedEpochs[camp.Definition.Id-1]=camp.Epoch;
                EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_EVENT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                    kind=first?"B9-start-applied-damage":"camp-applied-damage",camp=camp.Definition.Id,epoch=camp.Epoch,victim,attacker,healthLost,
                    safetySnapshotAt=sampledAt,safetySnapshotFresh=fresh,estimateSupported=fresh&&estimate.Supported,
                    finishSurplus=fresh&&estimate.Surplus.TryValue(out float surplus)?(float?)surplus:null,
                    finishHealth=estimate.FinishHealth.TryValue(out float finish)?(float?)finish:null,reserve=estimate.Reserve.TryValue(out float reserve)?(float?)reserve:null,clearSeconds=estimate.ClearSeconds.TryValue(out float clear)?(float?)clear:null,
                    activity=a.Activity.ToString(),voluntaryCampIntent=a.Activity==ActivityKind.FarmCamp,
                    scope="first actual applied damage, not selection/travel; join preceding snapshot; absent coverage UNKNOWN; residual native fire is not a new voluntary commitment"});
                a.CampDamageDirty=true;return;
            }
            if(nativeNeutralDiagnostic&&victim!=0&&a.CampUnboundHits.Count<64&&a.CampUnboundHits.Add(victim))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_EVENT",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                    kind="B9-start-unknown-roster",victim,attacker,estimateSupported=false,policyInput=false,
                    scope="diagnostic native victim class only; not a camp membership/policy fact; no valid pre-action safety join, UNKNOWN"});
        }
        if(Actors.TryGetValue(victim,out var own)&&healthBefore>0&&healthLost>=healthBefore)
        {
            bool seenNeutral=own.Admitted.TryGetValue(attacker,out var fact)&&fact.Kind=="NeutralUnit";
            EvidenceJournalWorker.EnqueueDiagnostic("N5_CAMP_EVENT",new{actor=own.Handle,life=own.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
                kind="B8-fatal-damage-candidate",attacker,seenNeutral,identityEvidenceAt=seenNeutral?fact!.EvidenceAt:null,
                scope="requires same-life death corroboration; unresolved source UNKNOWN, not a confirmed neutral death"});
        }
    }
    private static void EmitCampSnapshot(Actor a,CampRoster camp,CampProjection projection,CampOpportunity opportunity,CampScore score,string phase)
    {
        static float? V(Estimate e)=>e.TryValue(out float x)?x:null;
        var p=a.CampProfile!;
        Span<float> values=stackalloc float[8]{camp.Definition.Id,(float)camp.Epoch,camp.Complete?1:0,V(projection.Surplus)??float.NaN,-score.Risk,V(score.Score)??float.NaN,V(score.TripSeconds)??float.NaN,V(score.DeadlineSlack)??float.NaN};
        Emit(a,TraceRowType.Parameter,values,1500);
        var m=camp.Members;byte dead=0;for(int i=0;i<3;i++)if(m[i].Dead)dead|=(byte)(1<<i);
        var key=new CampEvidenceKey(camp.Epoch,m[0].Handle,m[1].Handle,m[2].Handle,dead,camp.Complete,camp.Ambiguous,projection.Gap,
            projection.Surplus.TryValue(out float surplus)&&surplus<0,a.HotView.Active){WidenedWindowOnly=camp.WidenedWindowOnly};
        if(!a.CampEvidence[camp.Definition.Id-1].Emit(key,GlobalVars.CurTime,out long coalescedSnapshots))return;
        float? oldestLiveMemberAge=null;foreach(var member in camp.Members)if(member.Handle!=0&&!member.Dead){float age=GlobalVars.CurTime-member.SeenAt;if(float.IsFinite(age))oldestLiveMemberAge=MathF.Max(oldestLiveMemberAge??0,age);}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_SIDE_CAMP",new{rosterObservationWindowSeconds=p.MaxEvidenceAge,rosterMemoryMaxAgeSeconds=p.RosterMaxEvidenceAge,rosterMemoryEnabled=CampRosterMemoryEnabled,strictComplete=camp.StrictComplete,widenedWindowOnly=camp.WidenedWindowOnly,widenedOnlyAdmissions=camp.WidenedAdmissionCount,oldestLiveMemberAge,rosterSource="bounded per-camp observer/life/epoch admitted memory; not3current LOS results",sensingFocusCamp=a.CampSensing.CampId,sensingCandidateHandles=a.CampSensing.Handles.ToArray(),sensingScope="identity-only producer work order; not occupancy, admitted roster, utility choice or attack authority",actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,camp=camp.Definition.Id,epoch=camp.Epoch,phase,coalescedSnapshots,fullSnapshotCadence="1Hz or identity/coverage/model/risk transition; compact score trace every decision",
            complete=camp.Complete,ambiguous=camp.Ambiguous,observedClear=camp.ObservedClear,slotCount=3,eligibleSelfAdmittedCount=a.CampObservedCount,
            observations=a.CampObservations.AsSpan(0,a.CampObservedCount).ToArray().Select(o=>new{handle=o.Handle,subclass=o.Subclass,x=o.Position.X,y=o.Position.Y,z=o.Position.Z,nearestSlotResidual=camp.Definition.Slots.Min(s=>Vector3.Distance(s,o.Position))}).ToArray(),
            admittedMemberCount=camp.Members.ToArray().Count(m=>m.Handle!=0&&m.SeenTick==GlobalVars.TickCount),coveredSlotCount=camp.Members.ToArray().Count(m=>m.Handle!=0),
            witnessedDeadSlots=camp.Members.ToArray().Count(m=>m.Dead),remainingHealthSource="admitted member HP or dated observer memory; no hidden roster",projection.Gap,
            members=camp.Members.ToArray().Select(m=>new{handle=m.Handle,x=m.Position.X,y=m.Position.Y,z=m.Position.Z,health=V(m.Health),healthStatus=m.Health.Status.ToString(),m.Dead,m.SeenTick,m.SeenAt,matchResidual=m.Handle==0?(float?)null:m.MatchResidual}).ToArray(),observedHp=a.Scene.Health.TryValue(out float hp)?(float?)hp:null,evidenceAge=MathF.Max(0,GlobalVars.CurTime-a.CampPlanAt),
            activeCamp=a.CampId==camp.Definition.Id&&a.Activity==ActivityKind.FarmCamp,
            clearSeconds=V(projection.ClearSeconds),finishHealth=V(projection.FinishHealth),reserve=V(projection.Reserve),surplus=V(projection.Surplus),riskCost=-score.Risk,score=V(score.Score),scoreScope="base camp score before shared hot-stove/B8 costs; final alternatives in decision rows",
            income=score.Income,push=score.Pushed,health=score.Health,pending=score.Pending,lateness=score.Lateness,travel=score.Travel,tripSeconds=V(score.TripSeconds),slack=V(score.DeadlineSlack),
            margin=p.MarginFraction,marginSource="n7-proposed uncalibrated; USER reserve concept",modelSource="n6 uncalibrated weak-pattern/DPS/regen/burst/travel priors; not guaranteed bounds",scope="flag-gated research; requests/estimates not camp start, clear/reward or survival proof"});
    }
}
