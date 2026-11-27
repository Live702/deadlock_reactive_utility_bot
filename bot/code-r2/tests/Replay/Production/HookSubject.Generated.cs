// GENERATED exact production methods/blocks. Provider stubs are separate.
#nullable enable
#pragma warning disable CS0649, CS0169, CS0414, CS0618
using System.Numerics;
using MetaBot.Perception.Legacy;
using Bot.Contracts;
using Bot.Utility;
using EntityKind=MetaBot.Decision.EntityKind;
using NavPath=Bot.Replay.Production.Route;
using System.Diagnostics;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using ActivityContext=MetaBot.Decision.Activities.ActivityContext;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Fixtures;
namespace Bot.Replay.Production;
internal static partial class ProductionSubject
{
private static void HookOwn(Actor a,CCitadelPlayerPawn pawn)
    {
        if(a.CommittedLife!=a.Life||UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime)<a.CommittedAt){a.CommittedLife=a.Life;a.CommittedGoal=default;}
        a.CommittedAt=UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime);
        if(a.HotLife!=a.Life){a.HotLife=a.Life;a.HotStove.Clear();a.HotPending=a.HotCancelNative=false;a.HotTriggerTick=a.HotResponseTick=-1;}
        a.HotView=a.HotStove.Read(UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime),UtilityBoundaryCapture.Tap("pawn.GetMaxHealth()",pawn.GetMaxHealth()));
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        a.SelfPoseKnown=UtilityBoundaryCapture.Tap("own-scene-node",pawn.BodyComponent?.SceneNode!=null)&&PositionEstimate.Finite(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position));
        if(a.SelfPoseKnown)a.HoldHistory.Observe(a.Life,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime));
        a.Scene.Tick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount);a.Scene.Alive=UtilityBoundaryCapture.Tap("pawn.IsAlive",pawn.IsAlive);a.Scene.Self=HookOwnPosition(pawn);a.Scene.Health=K(UtilityBoundaryCapture.Tap("pawn.Health",pawn.Health));a.Scene.MaximumHealth=K(UtilityBoundaryCapture.Tap("pawn.GetMaxHealth()",pawn.GetMaxHealth()));
        var primary=UtilityBoundaryCapture.TapReference("own-primary",UtilityBoundaryCapture.TapReference("own-ability-component",pawn.AbilityComponent)?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary));
        if(!a.WeaponBound&&UtilityBoundaryCapture.Tap("own-primary-valid",primary is{IsValid:true})&&HookCapturePrimarySchema(primary!.Schema) is Schema.CCitadel_Ability_PrimaryWeapon weapon&&UtilityBoundaryCapture.TapReference("own-vdata",weapon.VData) is{} data)
            foreach(var pair in data.m_mapWeaponInfos)if(UtilityBoundaryCapture.Tap("own-map-entry",UtilityBoundaryCapture.Tap("own-map-key",pair.Key)=="primary"))
            {var w=pair.Value;if(float.IsFinite(UtilityBoundaryCapture.Tap("w.m_flRange",w.m_flRange))&&UtilityBoundaryCapture.Tap("w.m_flRange",w.m_flRange)>0){a.Range=UtilityBoundaryCapture.Tap("w.m_flRange",w.m_flRange);a.WeaponRangeVerified=true;}if(float.IsFinite(UtilityBoundaryCapture.Tap("w.m_flBulletDamage",w.m_flBulletDamage))&&UtilityBoundaryCapture.Tap("w.m_flBulletDamage",w.m_flBulletDamage)>0)a.Bullet=UtilityBoundaryCapture.Tap("w.m_flBulletDamage",w.m_flBulletDamage);if(UtilityBoundaryCapture.Tap("w.m_flCycleTime",w.m_flCycleTime)>0)a.Dps=a.Bullet*Math.Max(1,UtilityBoundaryCapture.Tap("w.m_iBullets",w.m_iBullets))/UtilityBoundaryCapture.Tap("w.m_flCycleTime",w.m_flCycleTime);a.WeaponBound=true;break;}
        a.Scene.WeaponDamage=Prior(a.Bullet);
    }

private static void HookPlan(Actor a,CCitadelPlayerPawn pawn)
    {
        HookOwn(a,pawn);a.Candidates.Clear();Vector3 self=UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position);
        foreach(int category in new[]{NativeCandidateInventory.Hero,NativeCandidateInventory.Trooper,NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker})
            foreach(var e in UtilityBoundaryCapture.TapInventory(category,NativeCandidateInventory.For(category)))if(UtilityBoundaryCapture.TapEntity("candidate.IsValid",e,e.IsValid)&&UtilityBoundaryCapture.TapEntity("candidate.EntityHandle",e,e.EntityHandle)!=a.Handle&&(category is NativeCandidateInventory.Guardian or NativeCandidateInventory.Walker||UtilityBoundaryCapture.TapEntity("candidate.TeamNum",e,e.TeamNum)==a.Team||Vector3.DistanceSquared(self,UtilityBoundaryCapture.TapEntity("candidate.Position",e,e.Position))<=2500*2500))a.Candidates.Add(e);
        // Producer scheduling only: spend bounded sensing slots on nearest possible enemies
        // before optional public-structure enrichment. Ordering grants no policy knowledge.
        a.Candidates.Sort((x,y)=>{
            int Group(CBaseEntity e)=>UtilityBoundaryCapture.TapEntity("candidate.TeamNum",e,e.TeamNum)==a.Team?2:UtilityBoundaryCapture.TapEntity("candidate.is-structure",e,e.Schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2)?1:0;
            int c=Group(x).CompareTo(Group(y));if(c!=0)return c;
            c=Vector3.DistanceSquared(self,UtilityBoundaryCapture.TapEntity("candidate.Position",x,x.Position)).CompareTo(Vector3.DistanceSquared(self,UtilityBoundaryCapture.TapEntity("candidate.Position",y,y.Position)));return c!=0?c:UtilityBoundaryCapture.TapEntity("candidate.EntityHandle",x,x.EntityHandle).CompareTo(UtilityBoundaryCapture.TapEntity("candidate.EntityHandle",y,y.EntityHandle));});
        var frame=PolicyPerception.Capture(pawn,a.Candidates,"leash-plan");var ownState=new OwnState(a.Scene.Health,a.Scene.MaximumHealth,default,default,default,Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth));
        var lease=a.Belief.Capture(frame,UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),ownState);if(!lease.TryEntities(UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),out var facts))return;
        var lane=LaneGeometryCatalog.Current[a.Lane];a.Front=default;a.FrontObservedTick=-1;a.FrontAuditId=0;a.Wave=default;a.Combatants.Clear();a.Targets.Clear();
        var admittedTroops=LanePositioning.Troops(frame);var grounded=WaveFrontDefinition.Grounded(admittedTroops,ApprovedGroundMovement.ClassifierReference).ToArray();var groundedHandles=grounded.Select(t=>t.Handle).ToHashSet();float front=float.NegativeInfinity;
        foreach(var t in grounded)if(t.Team==a.Team&&t.Lane==a.Lane)
        {float troopProgress=lane.ProjectXY(t.Position,a.Team).Progress;if(troopProgress>front){front=troopProgress;a.Wave=PositionEstimate.From(t.Position,SourceId.Admission);}}
        if(float.IsFinite(front)){a.Front=Estimate.From(front,SourceId.Admission);a.FrontObservedTick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount);a.FrontObservedTime=frame.Time;a.FrontAuditId=frame.AuditId;}
        foreach(var e in frame.AdmittedEntities)if(e.Kind=="Structure"&&e.Lane==a.Lane&&e.StructureRole=="guardian")
        {if(e.Team==a.Team)a.OwnGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);else a.EnemyGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);}
        a.NativeAdmissionTick=-1;
        a.Admitted.Clear();foreach(var e in frame.AdmittedEntities)a.Admitted[e.Handle]=e;
        HookRefreshStructureHazards(a,frame,pawn);
        foreach(ref readonly var fact in facts)
        {
            if(!fact.Position.HasValue||fact.Alive.TryValue(out float alive)&&alive==0)continue;
            var original=a.Admitted[fact.Handle];
            bool tower=fact.Kind==EntityKind.Structure,hero=fact.Kind==EntityKind.Hero,trooper=fact.Kind==EntityKind.Trooper;
            if(!tower&&!hero&&!trooper)continue;if(trooper&&fact.Team==a.Team&&!groundedHandles.Contains(fact.Handle))continue;if(tower&&original.StructureRole!="guardian")continue;
            float dps=tower?116:hero?a.Dps:25,range=tower?MathF.Max(1300,MathF.Max(original.StructureRange??0,UtilityBoundaryCapture.Tap("runtime-guardian-range",StructureSafetyObserver.RuntimeGuardianRange())??0))+100:hero?a.Range:700;
            bool targetAdmitted=original.Fields.HasFlag(PolicyField.VisibleStructureTarget);
            bool? tanked=targetAdmitted?original.StructureTankedByFriendly:null,targetsSelf=targetAdmitted?original.StructureTargetsSelf:null;
            Estimate targetProbability=tower?tanked==true?K(0):targetsSelf==true?K(1):Prior(1,.5f):Prior(1,.25f); // conservative untanked guardian exposure prior; public range/DPS never become zero when aggro is withheld
            Estimate health=fact.Health.HasValue?fact.Health:fact.HealthFraction.TryValue(out float fraction)?Estimate.From(fraction*1000,SourceId.Assessment,fact.HealthFraction.Spread*1000,age:fact.HealthFraction.Age,estimated:true):Prior(hero?1000:200,.5f);
            a.Combatants.Add(new(fact.Handle,fact.Team,fact.Position,health,Prior(dps),Prior(range,.1f),hero?default:Estimate.From(1,SourceId.Admission),targetProbability));
            if(fact.Team!=a.Team&&a.Targets.Count<64&&LeashExecutionRules.InRange(UtilityBoundaryCapture.Tap("pawn.EyePosition",pawn.EyePosition),fact.Position.Value,TeamKnowledge.ObserverRange))
            {
                Estimate tank=tower?tanked==true?K(1):targetsSelf==true?K(0):default:default;
                var ttk=hero?Fields.RelativeTtk(a.Scene.Health,Prior(a.Dps),health,Prior(dps)):default;
                if(LeashTargetProducer.Create(fact,a.Team,UtilityBoundaryCapture.Tap("pawn.EyePosition",pawn.EyePosition),TeamKnowledge.ObserverRange,a.Range,UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),tank,ttk) is{} candidate)a.Targets.Add(candidate);
            }
        }
        a.Scene.SetTargets(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Targets));
        HookRefreshHotStove(a,pawn);
        var currentField=Fields.At(self,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        a.Scene.Threat=currentField.UnknownThreats==0?currentField.ExpectedDamage:default; // partial admitted sums are not complete exposure
        var p=a.Profile.RootElement;float standoff=p.GetProperty("standoff").GetSingle();
        var behind=PositionAttractors.BehindFront(lane,a.Team,a.Front,K(standoff));
        if(behind.HasValue&&a.Wave.HasValue)behind=behind with {Value=new Vector3(behind.Value.X,behind.Value.Y,a.Wave.Value.Z)}; // admitted ground-wave level, not fitted transport height
        PositionEstimate reference=behind.HasValue?behind:PositionAttractors.BehindGuardian(lane,a.Team,a.OwnGuardian,K(standoff));
        if(!reference.HasValue)reference=a.Scene.Self;
        Estimate progress=behind.HasValue?Estimate.From(lane.ProjectXY(behind.Value,a.Team).Progress,SourceId.Assessment):default;
        PositionAttractors.LaneCandidates(lane,a.Team,progress,self,200,a.Proposals);
        HookAddStructureEscapeProposals(a,self);HookAddHotStoveEscapeProposals(a,self);
        HookPreparePoints(a,pawn);a.Scene.LanePoint=HookChoosePoint(a,pawn,reference);a.Scene.TowerPoint=HookChoosePoint(a,pawn,a.EnemyGuardian.HasValue?a.EnemyGuardian:reference,purpose:1);
        float hp=Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float h)?h:0;
        a.Scene.RetreatPoint=HookChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.OwnGuardian.HasValue?a.OwnGuardian:a.Scene.Self,(1-hp)*(1-hp),purpose:2);
        var choices=new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal};
        // Health affects desirability and exposure cost, never candidate eligibility.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float value=point.Score.TryValue(out float v)?v:0;
            var target=LeashTargetSelection.Choose(a.Scene,choices[i]);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_UTILITY",new{actor=a.Handle,life=a.Life,tick=UtilityBoundaryCapture.Tap("GlobalVars.TickCount",GlobalVars.TickCount),decision=a.Decision+1,activity=choices[i].ToString(),option=target.HasTarget?"Entity":"NoOverride",chosen=target.HasTarget?target.Target.Handle:0,utility=target.Score,runnerUp=target.RunnerUpTarget,runnerUpUtility=target.RunnerUpScore,eligible=target.EligibleTargets,scope="planning-admitted target argmax including neutral native-free0; not fire or hit proof"});
            // Target utility ranks shots; an unattractive distant shot is not a tax on walking to lane.
            float opportunity=i==1&&target.HasTarget&&target.Target.InPrimaryRange?target.Score:0; // Pressure only; local target ranking/fire remains unchanged
            var score=LeashActivityScoring.Score(value,opportunity,i==1&&a.Activity==ActivityKind.PressureStructure?a.Port.OverBudgetCost:K(0),
                a.Scene.Health,a.Scene.MaximumHealth,a.Scene.Threat,a.HealthProfile,new(choices[i],target.HasTarget?target.Target.Handle:0,0),
                a.Runner.Running?new(a.Activity,a.Focus,0):null,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            score=HookScoreHotStoveResponse(a,i,HookScoreStructureResponse(a,i,score));
            a.Options[i]=new(new(choices[i],target.HasTarget?target.Target.Handle:0,0),score);
        }
        var selected=a.Selector.Select(a.Options,a.OptionTrace,a.Runner.Running?new(a.Activity,a.Focus,0):null);
        bool changed=selected.Key.Kind!=a.Activity||!a.Runner.Running; a.Activity=selected.Key.Kind;
        // LOOK may follow a planning-admitted/last-seen point before self FOV is
        // acquired. It is never firing authority. Refresh from this actor's frame.
        if(selected.Key.Target!=0&&a.Admitted.TryGetValue(selected.Key.Target,out var look)&&look.Fields.HasFlag(PolicyField.Position))
        {a.Focus=selected.Key.Target;a.LastFace=PositionEstimate.From(look.Position,SourceId.Admission);a.TargetAt=frame.Time;}
        else{a.Focus=0;a.LastFace=default;}
        int index=a.Activity==ActivityKind.PressureStructure?1:a.Activity==ActivityKind.RetreatHeal?2:0;
        if(a.Executor==LeashMovementExecutor.Delegation){var actual=index==0?a.Scene.LanePoint:index==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;a.CommittedGoal=actual.HasChoice&&!actual.HoldOnly&&actual.Point.HasValue&&!a.Delegation.IsCompleted(actual.Point.Value)?actual.Point:default;}
        if(changed)a.EnteredAt=UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime);
        a.Runner.Select(a.Activities[index],selected.Key,Context(a),Channel.None);a.Decision++;
        EmitDecision(a,selected,changed);CaptureBearing(a,pawn,frame);
    }

private static void HookPreparePoints(Actor a,CCitadelPlayerPawn pawn)
    {
        for(int i=0;i<a.Proposals.Length;i++)
        {
            var proposed=a.Proposals[i];
            // Current point retains its native level; lane proposals use admitted ground-wave/public guardian Z.
            proposed.Z=i==0?UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position).Z:a.Wave.HasValue?a.Wave.Value.Z:a.OwnGuardian.HasValue?a.OwnGuardian.Value.Z:proposed.Z;a.Snaps++;var snap=UtilityBoundaryCapture.Tap("nav-snap",Nav.GetNearestPoint(UtilityBoundaryCapture.TapNavQuery(250,0,proposed),maxDistance:250,hull:0));
            var point=snap is{} native?PositionEstimate.From(native,SourceId.NativeRouteSample,estimated:true):default;Vector3 at=point.HasValue?point.Value:proposed;
            var fields=Fields.At(at,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            a.DangerTerms[i]=HookScoreStructurePoint(a,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),at);
            a.Positions[i]=new(i,point,snap!=null,fields,default,Estimate.From(Vector3.Distance(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),at),SourceId.Assessment));
            EmitStructurePoint(a,i,at);
        }
        // Extra candidate preserves all8 proposals including safety/escape points.
        var previous=a.Executor==LeashMovementExecutor.Delegation&&a.Delegation.MayRetainIncumbent(a.CommittedGoal)?a.CommittedGoal:default;
        Vector3? retained=previous.HasValue?UtilityBoundaryCapture.Tap("nav-snap",Nav.GetNearestPoint(UtilityBoundaryCapture.TapNavQuery(40,0,previous.Value),maxDistance:40,hull:0)):null;
        var retainedPoint=retained is{} rp?PositionEstimate.From(rp,SourceId.NativeRouteSample,estimated:true):default;
        var atOld=retainedPoint.HasValue?retainedPoint.Value:UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position);
        a.DangerTerms[8]=HookScoreStructurePoint(a,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),atOld);
        a.Positions[8]=new(8,retainedPoint,retained!=null,Fields.At(atOld,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500),default,Estimate.From(Vector3.Distance(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),atOld),SourceId.Assessment));
    }

private static PositionChoice HookChoosePoint(Actor a,CCitadelPlayerPawn pawn,PositionEstimate reference,float attractionWeight=1,int purpose=0,string evaluation="plan")
    {
        var p=a.Profile.RootElement.GetProperty("position");var weights=new PositionWeights(p.GetProperty("threat").GetSingle(),p.GetProperty("safety").GetSingle(),p.GetProperty("travel").GetSingle(),p.GetProperty("safetyFloor").GetSingle(),p.GetProperty("hysteresis").GetSingle());
        bool enabled=PositionValueEnabled(a);bool ongoing=enabled&&a.Delegation.MayRetainIncumbent(a.CommittedGoal);var shots=enabled?HookCurrentPositionShots(a):[];
        Span<PositionNetTerms> net=stackalloc PositionNetTerms[a.Positions.Length];Span<HoldPositionTerms> hold=stackalloc HoldPositionTerms[a.Positions.Length];net.Clear();hold.Clear();
        // Net damage replaces this profile's old one-second threat cost, avoiding a duplicate ordinary incoming-damage tax.
        if(enabled)weights=weights with{Threat=0};
        for(int i=0;i<a.Positions.Length;i++)
        {
            var candidate=a.Positions[i];Vector3 at=candidate.Point.HasValue?candidate.Point.Value:i<a.Proposals.Length?a.Proposals[i]:UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position);
            Estimate attractor=reference.HasValue?Estimate.From(attractionWeight*(2*MathF.Exp(-Vector3.Distance(at,reference.Value)/500)+(Vector3.Distance(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),reference.Value)-Vector3.Distance(at,reference.Value))*.002f),SourceId.DeveloperPrior,estimated:true):default;
            float structureCost=a.DangerTerms[i].Total+HotStoveCost.At(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),at,a.HotView,a.HotProfile);
            attractor=attractor.TryValue(out float attraction)?Estimate.From(attraction-structureCost,SourceId.DeveloperPrior,estimated:true):Estimate.From(-structureCost,SourceId.DeveloperPrior,estimated:true);
            if(enabled)
            {
                net[i]=PositionNetValue.Score(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),at,shots,a.Range,a.Dps,candidate.Fields.ExpectedDamage,candidate.Fields.UnknownThreats,a.NetProfile,a.OwnGuardian.HasValue?Vector3.Distance(at,a.OwnGuardian.Value):(float?)null);
                hold[i]=a.HoldHistory.Cost(at,UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime),net[i].ShotAvailable);
                float adjustment=net[i].Score-hold[i].Total;
                attractor=Estimate.From((attractor.TryValue(out float baseAttraction)?baseAttraction:0)+adjustment,SourceId.Utility,estimated:true);
            }
            a.CommitmentCosts[i]=ongoing?GoalCommitment.Cost(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),at,a.CommittedGoal,a.NetProfile.DamageScoreWeight*a.Dps):0;
            if(attractor.TryValue(out float withNet))attractor=Estimate.From(withNet-a.CommitmentCosts[i],SourceId.Utility,estimated:true);
            a.Positions[i]=candidate with {Attractor=attractor};
        }
        var choice=PositionalScorer.Choose(a.Positions,a.PositionTrace,weights,new(UncertainPolicy.Neutral,100,50,0),new(UncertainPolicy.Neutral,0,1,2),incumbent:ongoing&&a.Positions[8].Point.HasValue?8:null,currentPosition:a.Scene.Self);
        EmitPositionChoice(a,purpose,evaluation,choice,net,hold);return choice;
    }

private static void HookRefreshStructureHazards(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn)
    {
        a.StructureHazards.Clear();a.VisibleWalkerAt.Clear();float windupStrength=0;float now=UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime);
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive==false||!PositionEstimate.Finite(e.Position))continue;
            bool walker=e.StructureRole=="walker";if(!walker&&e.StructureRole!="guardian")continue;
            if(walker&&e.Fields.HasFlag(PolicyField.StructureWindup))a.VisibleWalkerAt[e.Handle]=frame.Time;
            bool windup=walker&&((e.Fields.HasFlag(PolicyField.StructureWindup)&&e.StructureWindup==true)||a.SeenStompUntil.GetValueOrDefault(e.Handle)>now);
            bool tanked=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true;
            a.StructureHazards.Add(new(e.Handle,e.Position,walker,tanked,windup,e.StructureRange??1300));
            windupStrength=MathF.Max(windupStrength,StructureDanger.WindupStrength(UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position),a.StructureHazards[^1],a.DangerProfile));
        }
        foreach(uint key in a.SeenStompUntil.Where(p=>p.Value<=now).Select(p=>p.Key).ToArray())a.SeenStompUntil.Remove(key);
        a.StructureIncomingBonus=StructureDanger.RetreatBonus(now,a.LastStructureDamage,0,a.DangerProfile);
        a.StructureWindupBonus=windupStrength*a.DangerProfile.WindupRetreatWeight;
        a.StructureRetreatBonus=a.StructureIncomingBonus+a.StructureWindupBonus;
        a.StructureRouteCost=HookScoreStructureRoute(a,UtilityBoundaryCapture.Tap("pawn.Position",pawn.Position));
    }

private static StructureDangerTerms HookScoreStructurePoint(Actor a,Vector3 start,Vector3 end)
    {
        StructureDangerTerms terms=default;
        foreach(var hazard in a.StructureHazards)terms+=StructureDanger.Score(start,end,hazard,a.DangerProfile);
        return terms with {NativeRoute=a.Follower is{IsFinished:false}&&Vector3.Distance(end,a.PathGoal)<=a.DangerProfile.RouteMatchDistance?a.StructureRouteCost:0};
    }

private static float HookScoreStructureRoute(Actor a,Vector3 start)
    {
        float route=0;
        if(a.Follower is not{IsFinished:false} follower)return route;
        var from=start;
        for(int i=follower.Index;i<follower.Path.Waypoints.Count;i++)
        {
            var to=follower.Path.Waypoints[i].Position;float segment=0;
            foreach(var hazard in a.StructureHazards)
            {var t=StructureDanger.Score(from,to,hazard,a.DangerProfile);segment+=t.GuardianPath+t.StompPath+t.MeleePath+t.RangedPath;}
            route=MathF.Max(route,segment);from=to;
        }
        return route; // Managed path already available to our movement executor; no additional native path request.
    }

private static void HookAddStructureEscapeProposals(Actor a,Vector3 self)
    {
        if(a.StructureHazards.Count==0)return;
        StructureHazard nearest=default;float max=-1;
        foreach(var hazard in a.StructureHazards)
        {float risk=StructureDanger.Score(self,self,hazard,a.DangerProfile).Total;if(risk>max){max=risk;nearest=hazard;}}
        var away=new Vector2(self.X-nearest.Position.X,self.Y-nearest.Position.Y);
        if(away.LengthSquared()<.001f)away=a.Home.HasValue?new(a.Home.Value.X-self.X,a.Home.Value.Y-self.Y):new(0,a.Team==2?-1:1);
        if(away.LengthSquared()<.001f)away=Vector2.UnitY;away=Vector2.Normalize(away);
        // Two additional soft proposals replace side proposals; ordinary native snap/path validity still applies.
        a.Proposals[6]=self+new Vector3(away.X,away.Y,0)*a.DangerProfile.EscapeStep;
        var side=new Vector2(-away.Y,away.X);
        a.Proposals[7]=self+new Vector3(away.X+side.X*.5f,away.Y+side.Y*.5f,0)*a.DangerProfile.EscapeStep;
    }

private static Estimate HookScoreStructureResponse(Actor a,int activity,Estimate score)
    {
        float contribution=(activity==2?1:-1)*a.StructureRetreatBonus;
        float sign=activity==2?1:-1;
        a.ActivityTerms[activity*ActivityTraceTermCount+7]=sign*a.StructureIncomingBonus;
        a.ActivityTerms[activity*ActivityTraceTermCount+8]=sign*a.StructureWindupBonus;
        a.ActivityApproximate[activity]|=3u<<7;
        Span<float> values=stackalloc float[4]{activity,sign*a.StructureIncomingBonus,sign*a.StructureWindupBonus,a.LastStructureDamage};
        // A missing damage timestamp is not serialized as infinity.
        values[3]=float.IsFinite(a.LastStructureDamage)?a.LastStructureDamage:-1;Emit(a,TraceRowType.Terms,values,1410);
        return score.TryValue(out float value)?Estimate.From(value+contribution,SourceId.Utility,score.Spread,score.Age,estimated:true):score;
    }

private static void HookRefreshHotStove(Actor a,CCitadelPlayerPawn pawn)
    {
        bool active=a.HotView.Active;bool safe=false;
        if(active)
        {
            var field=Fields.At(a.HotView.Zone,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            safe=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float exposure)&&exposure/UtilityBoundaryCapture.Tap("hot-max-health",pawn.GetMaxHealth())<a.HotProfile.SafeExposureFraction;
            // Public Guardian/Walker geometry remains a cost even if its current aggro is unavailable.
            foreach(var hazard in a.StructureHazards)if(StructureDanger.Score(a.HotView.Zone,a.HotView.Zone,hazard,a.DangerProfile).Total>1)safe=false;
        }
        a.HotView=a.HotStove.Read(UtilityBoundaryCapture.Tap("GlobalVars.CurTime",GlobalVars.CurTime),UtilityBoundaryCapture.Tap("hot-max-health",pawn.GetMaxHealth()),safe);
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        if(active&&!a.HotView.Active)Emit(a,TraceRowType.Parameter,stackalloc float[3]{a.HotView.DamageFractionPerSecond,a.HotView.LastDamageAt,safe?1:0},1422);
    }

private static void HookAddHotStoveEscapeProposals(Actor a,Vector3 self)
    {
        if(!a.HotView.Active)return;
        Vector3 escape=HotStoveCost.Escape(self,a.HotView,a.Home.HasValue?a.Home.Value:self+Vector3.UnitY,a.HotProfile.EscapeStep);
        a.Proposals[6]=escape;
        var delta=escape-self;var side=new Vector3(-delta.Y,delta.X,0)*.5f;a.Proposals[7]=escape+side;
    }

private static void HookReactHotStoveFromCopiedPoints(Actor a,CCitadelPlayerPawn pawn)
    {
        if(!a.HotPending)return;a.HotPending=false;
        // Pure rescore of the last native-snapped candidates. No extra admission, trace or nav query.
        // Every activity gets the finite positional cost; ordinary soft selection follows in the scheduled plan.
        a.Scene.LanePoint=HookChoosePoint(a,pawn,a.Scene.LanePoint.Point,evaluation:"hot-stove");
        a.Scene.TowerPoint=HookChoosePoint(a,pawn,a.Scene.TowerPoint.Point,purpose:1,evaluation:"hot-stove");
        a.Scene.RetreatPoint=HookChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.Scene.Self,purpose:2,evaluation:"hot-stove");
        a.HotResponseTick=GlobalVars.TickCount;
        var point=a.Activity==MetaBot.Decision.Selection.ActivityKind.RetreatHeal?a.Scene.RetreatPoint:a.Activity==MetaBot.Decision.Selection.ActivityKind.PressureStructure?a.Scene.TowerPoint:a.Scene.LanePoint;
        Emit(a,TraceRowType.Parameter,stackalloc float[6]{a.HotResponseTick-a.HotTriggerTick,point.HasChoice?1:0,point.Point.Value.X,point.Point.Value.Y,point.Point.Value.Z,1},1421);
    }

private static Estimate HookScoreHotStoveResponse(Actor a,int activity,Estimate score)
    {
        float term=(activity==2?1:-1)*(a.HotView.Active?a.HotProfile.RetreatWeight:0);
        a.ActivityTerms[activity*ActivityTraceTermCount+9]=term;a.ActivityApproximate[activity]|=1u<<9;
        return score.TryValue(out float value)?Estimate.From(value+term,SourceId.Utility,score.Spread,score.Age,estimated:true):score;
    }

private static PositionShot[] HookCurrentPositionShots(Actor a)
    {
        return a.Targets.Where(t=>t.Alive&&t.AdmittedTick==GlobalVars.TickCount&&t.Position.HasValue)
            .Select(t=>new PositionShot(t.Handle,t.Position.Value,t.Health,a.Admitted.TryGetValue(t.Handle,out var fact)&&CurrentShotAdmission.Own(fact,a.Handle,GlobalVars.CurTime))).ToArray();
    }

private static T HookCapturePrimarySchema<T>(T schema)
    {
        UtilityBoundaryCapture.Current?.WeaponStep("PrimarySchema",schema is Schema.CCitadel_Ability_PrimaryWeapon);
        return schema;
    }

private static PositionEstimate HookOwnPosition(CCitadelPlayerPawn p)=>PositionEstimate.From(UtilityBoundaryCapture.Tap("own-position",p.Position),SourceId.OwnNative);
}
