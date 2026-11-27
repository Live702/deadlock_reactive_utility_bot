// GENERATED exact production methods/blocks. Provider stubs are separate.
#nullable enable
#pragma warning disable CS0649, CS0169, CS0414
using System.Numerics;
using Stopwatch=System.Diagnostics.Stopwatch;
using System.Text.Json;
using Bot.Contracts;
using EntityKind=MetaBot.Decision.EntityKind;
using Bot.Utility;
using MetaBot.Perception.Legacy;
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
private sealed class Actor
    {
        internal uint Handle,Controller,Life=1;internal int Team,Lane;internal JsonDocument Profile;
        internal readonly LeashScene Scene=new();internal readonly Belief Belief=new();internal readonly ActivityRunner Runner;
        internal readonly UtilitySelector Selector=new();internal readonly ParameterState Preview=new();
        internal readonly Dictionary<uint,ObservedEntity> Admitted=new(256);
        internal readonly List<CBaseEntity> Candidates=new(256);internal readonly List<Combatant> Combatants=new(256);internal readonly List<LeashTarget> Targets=new(64);
        internal readonly Vector3[] Proposals=new Vector3[8];internal readonly PositionCandidate[] Positions=new PositionCandidate[9];internal readonly PositionScore[] PositionTrace=new PositionScore[9];
        internal readonly float[] ActivityTerms=new float[3*ActivityTraceTermCount]; // schema IDs1001..1009
        internal readonly uint[] ActivityApproximate=new uint[3];
        internal readonly LeashHealthProfile HealthProfile;
        internal readonly StructureDangerProfile DangerProfile;
        internal readonly Bot.Utility.CommonGoalState UtilityGoals=new();internal readonly Bot.Contracts.BotId UtilityIdentity=new(++nextUtilityBotId);internal readonly Bot.Contracts.MatchId UtilityMatch=new(utilityMatchGeneration);internal ulong UtilityObservation,UtilityCompletionEvent;
        internal PositionEstimate CommittedGoal=>CommonCommittedGoal(this);internal bool WeaponRangeVerified;internal ulong AppliedUtilityUrgency;
        internal readonly float[] CommitmentCosts=new float[9];
        internal readonly BearingBuffer Bearings=new();
        internal readonly PositionNetProfile NetProfile;internal readonly HoldPositionHistory HoldHistory;internal bool SelfPoseKnown;
        internal readonly HotStoveProfile HotProfile;internal readonly HotStoveState HotStove;internal HotStoveView HotView;
        internal long HotDamageRecordCalls;
        internal bool HotPending,HotCancelNative;internal uint HotLife=1;internal int HotTriggerTick=-1,HotResponseTick=-1;
        internal readonly List<StructureHazard> StructureHazards=new(32);
        internal readonly Dictionary<uint,float> SeenStompUntil=new(),VisibleWalkerAt=new();
        internal readonly StructureDangerTerms[] DangerTerms=new StructureDangerTerms[9];
        internal float LastStructureDamage=float.NegativeInfinity,StructureRetreatBonus,StructureIncomingBonus,StructureWindupBonus;

        internal readonly ScoredOption[] Options=new ScoredOption[3];internal readonly OptionAssessment[] OptionTrace=new OptionAssessment[3];
        internal readonly LeashExecutionPort Port;internal readonly IActivity[] Activities;internal readonly CoupledMotor Motor;
        internal NativeMovementOrder NativeOrder,NativeFacingOrder;
        internal readonly GoalDelegationAdapter Delegation=new();internal float NextDelegationReadback;
        internal ulong DelegationUrgentRevision=>UtilityGoals.UrgentRevision;internal long DelegationMoveRequests,DelegationStopRequests;internal float DelegationMeasuredAt=-1;
        internal bool DelegationThreatOverride=>UtilityGoals.ThreatOverride;
        internal LeashMovementExecutor Executor;
        internal readonly LegacyPerceptionFacade Perception=new();
        internal Vector2 NativeWorldMove;internal int NativeAdmissionTick=-1;internal uint NativeChosen;
        internal readonly CBaseEntity[] NativeCandidate=new CBaseEntity[1];
        internal int NativeInputTick=-1,LastReselectionTick=-1;internal long NativeInputCalls;
        internal long NativeGunFired,NativeConfirmedTrooperKills;
        internal float NextNativeActions;
        internal readonly Dictionary<uint,(string Name,int Upgrades)> NativeAbilities=new();
        internal double ExecutorMs;internal long ExecutorCalls;internal double ExecutorTotalMs,ExecutorMaxMs;
        internal double LastPlanMs;internal long Snaps;
        internal readonly MetaBot.Movement.Legacy.OwnArrivalFreshness OwnArrivalFreshness=new(),OwnArrivalCommandFreshness=new();
        internal int OwnArrivalLifeStartedTick;
        internal bool OwnArrivalInhibited,OwnArrivalStopRequested;internal int OwnArrivalObservedTick=-1;
        internal uint OwnArrivalIntentLife,OwnArrivalLeaseLife;internal ulong OwnArrivalLeaseEpoch;
        internal float OwnArrivalVerticalOffset;internal float NextOwnArrivalDiagnostic,NextOwnArrivalAttemptDiagnostic;
        internal bool OwnArrivalLastInhibited,OwnArrivalLastReleased;
        internal long OwnArrivalAttemptUnknown;
        internal long OwnArrivalAttemptObservations,OwnArrivalJumpAttempts,OwnArrivalMantleAttempts,OwnArrivalInnate1Attempts;
        internal ulong OwnArrivalLastAttemptBits;
        internal uint NavLife;internal int BootstrapAttempts;internal bool BootstrapDone,BootstrapActive,NeedsJump;internal ActivityKind RouteActivity;
        internal int FrontObservedTick=-1;internal float FrontObservedTime;internal long FrontAuditId;
        internal float NextPlan,NextContext,NextPath,TargetAt,EnteredAt;internal uint Focus;internal PositionEstimate LastFace;internal NavPathFollower? Follower;internal Vector3 PathGoal;
        internal ActivityKind Activity=ActivityKind.LanePresence;internal ulong Decision;internal bool WasAlive=true;
        internal PositionEstimate OwnGuardian,EnemyGuardian,Wave,Home;internal Estimate Front;internal float Range=1100,Dps=80,Bullet=20;internal bool WeaponBound;
        internal Actor(JsonDocument profile,uint handle,string faultPath)
        {
            Profile=profile;Handle=handle;Scene.Actor=handle;var root=profile.RootElement;
            float Read(string key)=>root.GetProperty(key).GetSingle();
            var tw=root.GetProperty("targets");Scene.TargetWeights=new(tw.GetProperty("minion").GetSingle(),tw.GetProperty("tower").GetSingle(),tw.GetProperty("hero").GetSingle(),tw.GetProperty("lastHit").GetSingle(),tw.GetProperty("distancePenalty").GetSingle());
            Scene.TargetUtility=TargetUtilityProfile.Read(root.GetProperty("targetUtility"));
            HealthProfile=LeashHealthProfile.Read(root.GetProperty("activityHealth"));
            DangerProfile=StructureDangerProfile.Read(root.GetProperty("structureDanger"));
            NetProfile=PositionNetProfile.Read(root.GetProperty("positionNet"));HoldHistory=new(NetProfile);
            HotProfile=HotStoveProfile.Read(root.GetProperty("hotStove"));HotStove=new(HotProfile);
            LinearParameterModel[] models=[new(LeashParameterSpecs.Standoff,Read("standoff"),0,0,0),new(LeashParameterSpecs.StepForwardDepth,Read("stepForwardDepth"),0,0,0),new(LeashParameterSpecs.Aggression,Read("aggression"),0,0,0),new(LeashParameterSpecs.DamageBudget(Read("damageOverrunScale")),0,0,0,Read("damageBudgetFraction"))];
            Port=new(Scene,models);Activities=[new LanePresence(Port),new PressureStructure(Port),new RetreatHeal(Port)];Runner=new(new ActivityFaultJournal(faultPath));
            using var bytes=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(root.GetProperty("motor").GetRawText()));Motor=new(MotorProfile.Read(bytes),handle);
        }
    }

private static void Own(Actor a,CCitadelPlayerPawn pawn)
    {
        BeginCommonUtility(a);
        if(a.HotLife!=a.Life){a.HotLife=a.Life;a.HotStove.Clear();a.HotPending=a.HotCancelNative=false;a.HotTriggerTick=a.HotResponseTick=-1;}
        a.HotView=a.HotStove.Read(GlobalVars.CurTime,pawn.GetMaxHealth());
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        a.SelfPoseKnown=pawn.BodyComponent?.SceneNode!=null&&PositionEstimate.Finite(pawn.Position);
        if(a.SelfPoseKnown)a.HoldHistory.Observe(a.Life,pawn.Position,GlobalVars.CurTime);
        a.Scene.Tick=GlobalVars.TickCount;a.Scene.Alive=pawn.IsAlive;a.Scene.Self=OwnPosition(pawn);a.Scene.Health=K(pawn.Health);a.Scene.MaximumHealth=K(pawn.GetMaxHealth());
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        if(!a.WeaponBound&&primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.VData is{} data)
            foreach(var pair in data.m_mapWeaponInfos)if(pair.Key=="primary")
            {var w=pair.Value;if(float.IsFinite(w.m_flRange)&&w.m_flRange>0){a.Range=w.m_flRange;a.WeaponRangeVerified=true;}if(float.IsFinite(w.m_flBulletDamage)&&w.m_flBulletDamage>0)a.Bullet=w.m_flBulletDamage;if(w.m_flCycleTime>0)a.Dps=a.Bullet*Math.Max(1,w.m_iBullets)/w.m_flCycleTime;a.WeaponBound=true;break;}
        ObserveCommonGoalCompletion(a);
        a.Scene.WeaponDamage=Prior(a.Bullet);
    }

private static void Plan(Actor a,CCitadelPlayerPawn pawn)
    {
        Own(a,pawn);a.Candidates.Clear();Vector3 self=pawn.Position;
        foreach(int category in new[]{NativeCandidateInventory.Hero,NativeCandidateInventory.Trooper,NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker})
            foreach(var e in NativeCandidateInventory.For(category))if(e.IsValid&&e.EntityHandle!=a.Handle&&(category is NativeCandidateInventory.Guardian or NativeCandidateInventory.Walker||e.TeamNum==a.Team||Vector3.DistanceSquared(self,e.Position)<=2500*2500))a.Candidates.Add(e);
        // Producer scheduling only: spend bounded sensing slots on nearest possible enemies
        // before optional public-structure enrichment. Ordering grants no policy knowledge.
        a.Candidates.Sort((x,y)=>{
            int Group(CBaseEntity e)=>e.TeamNum==a.Team?2:e.Schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2?1:0;
            int c=Group(x).CompareTo(Group(y));if(c!=0)return c;
            c=Vector3.DistanceSquared(self,x.Position).CompareTo(Vector3.DistanceSquared(self,y.Position));return c!=0?c:x.EntityHandle.CompareTo(y.EntityHandle);});
        var frame=PolicyPerception.Capture(pawn,a.Candidates,"leash-plan");var ownState=new OwnState(a.Scene.Health,a.Scene.MaximumHealth,default,default,default,Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth));
        var lease=a.Belief.Capture(frame,GlobalVars.TickCount,ownState);if(!lease.TryEntities(GlobalVars.TickCount,out var facts))return;
        var lane=LaneGeometryCatalog.Current[a.Lane];a.Front=default;a.FrontObservedTick=-1;a.FrontAuditId=0;a.Wave=default;a.Combatants.Clear();a.Targets.Clear();
        var admittedTroops=LanePositioning.Troops(frame);var grounded=WaveFrontDefinition.Grounded(admittedTroops,ApprovedGroundMovement.ClassifierReference).ToArray();var groundedHandles=grounded.Select(t=>t.Handle).ToHashSet();float front=float.NegativeInfinity;
        foreach(var t in grounded)if(t.Team==a.Team&&t.Lane==a.Lane)
        {float troopProgress=lane.ProjectXY(t.Position,a.Team).Progress;if(troopProgress>front){front=troopProgress;a.Wave=PositionEstimate.From(t.Position,SourceId.Admission);}}
        if(float.IsFinite(front)){a.Front=Estimate.From(front,SourceId.Admission);a.FrontObservedTick=GlobalVars.TickCount;a.FrontObservedTime=frame.Time;a.FrontAuditId=frame.AuditId;}
        foreach(var e in frame.AdmittedEntities)if(e.Kind=="Structure"&&e.Lane==a.Lane&&e.StructureRole=="guardian")
        {if(e.Team==a.Team)a.OwnGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);else a.EnemyGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);}
        a.NativeAdmissionTick=-1;
        a.Admitted.Clear();foreach(var e in frame.AdmittedEntities)a.Admitted[e.Handle]=e;
        RefreshStructureHazards(a,frame,pawn);
        foreach(ref readonly var fact in facts)
        {
            if(!fact.Position.HasValue||fact.Alive.TryValue(out float alive)&&alive==0)continue;
            var original=a.Admitted[fact.Handle];
            bool tower=fact.Kind==EntityKind.Structure,hero=fact.Kind==EntityKind.Hero,trooper=fact.Kind==EntityKind.Trooper;
            if(!tower&&!hero&&!trooper)continue;if(trooper&&fact.Team==a.Team&&!groundedHandles.Contains(fact.Handle))continue;if(tower&&original.StructureRole!="guardian")continue;
            float dps=tower?116:hero?a.Dps:25,range=tower?MathF.Max(1300,MathF.Max(original.StructureRange??0,StructureSafetyObserver.RuntimeGuardianRange()??0))+100:hero?a.Range:700;
            bool targetAdmitted=original.Fields.HasFlag(PolicyField.VisibleStructureTarget);
            bool? tanked=targetAdmitted?original.StructureTankedByFriendly:null,targetsSelf=targetAdmitted?original.StructureTargetsSelf:null;
            Estimate targetProbability=tower?tanked==true?K(0):targetsSelf==true?K(1):Prior(1,.5f):Prior(1,.25f); // conservative untanked guardian exposure prior; public range/DPS never become zero when aggro is withheld
            Estimate health=fact.Health.HasValue?fact.Health:fact.HealthFraction.TryValue(out float fraction)?Estimate.From(fraction*1000,SourceId.Assessment,fact.HealthFraction.Spread*1000,age:fact.HealthFraction.Age,estimated:true):Prior(hero?1000:200,.5f);
            a.Combatants.Add(new(fact.Handle,fact.Team,fact.Position,health,Prior(dps),Prior(range,.1f),hero?default:Estimate.From(1,SourceId.Admission),targetProbability));
            if(fact.Team!=a.Team&&a.Targets.Count<64&&PerceptionRange.InRange(pawn.EyePosition,fact.Position.Value,TeamKnowledge.ObserverRange))
            {
                Estimate tank=tower?tanked==true?K(1):targetsSelf==true?K(0):default:default;
                var ttk=hero?Fields.RelativeTtk(a.Scene.Health,Prior(a.Dps),health,Prior(dps)):default;
                if(LeashTargetProducer.Create(fact,a.Team,pawn.EyePosition,TeamKnowledge.ObserverRange,a.Range,GlobalVars.TickCount,tank,ttk) is{} candidate)a.Targets.Add(candidate);
            }
        }
        a.Scene.SetTargets(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Targets));
        RefreshHotStove(a,pawn);
        var currentField=Fields.At(self,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        a.Scene.Threat=currentField.UnknownThreats==0?currentField.ExpectedDamage:default; // partial admitted sums are not complete exposure
        var p=a.Profile.RootElement;float standoff=p.GetProperty("standoff").GetSingle();
        var behind=PositionAttractors.BehindFront(lane,a.Team,a.Front,K(standoff));
        if(behind.HasValue&&a.Wave.HasValue)behind=behind with {Value=new Vector3(behind.Value.X,behind.Value.Y,a.Wave.Value.Z)}; // admitted ground-wave level, not fitted transport height
        PositionEstimate reference=behind.HasValue?behind:PositionAttractors.BehindGuardian(lane,a.Team,a.OwnGuardian,K(standoff));
        if(!reference.HasValue)reference=a.Scene.Self;
        Estimate progress=behind.HasValue?Estimate.From(lane.ProjectXY(behind.Value,a.Team).Progress,SourceId.Assessment):default;
        PositionAttractors.LaneCandidates(lane,a.Team,progress,self,200,a.Proposals);
        AddStructureEscapeProposals(a,self);AddHotStoveEscapeProposals(a,self);
        PreparePoints(a,pawn);a.Scene.LanePoint=ChoosePoint(a,pawn,reference);a.Scene.TowerPoint=ChoosePoint(a,pawn,a.EnemyGuardian.HasValue?a.EnemyGuardian:reference,purpose:1);
        float hp=Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float h)?h:0;
        a.Scene.RetreatPoint=ChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.OwnGuardian.HasValue?a.OwnGuardian:a.Scene.Self,(1-hp)*(1-hp),purpose:2);
        var choices=new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal};
        // Health affects desirability and exposure cost, never candidate eligibility.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float value=point.Score.TryValue(out float v)?v:0;
            var target=LeashTargetSelection.Choose(a.Scene,choices[i]);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_UTILITY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,activity=choices[i].ToString(),option=target.HasTarget?"Entity":"NoOverride",chosen=target.HasTarget?target.Target.Handle:0,utility=target.Score,runnerUp=target.RunnerUpTarget,runnerUpUtility=target.RunnerUpScore,eligible=target.EligibleTargets,scope="planning-admitted target argmax including neutral native-free0; not fire or hit proof"});
            // Target utility ranks shots; an unattractive distant shot is not a tax on walking to lane.
            float opportunity=i==1&&target.HasTarget&&PerceptionRange.InRange(pawn.EyePosition,target.Target.Position.Value,a.Range)?target.Score:0; // Pressure only; local target ranking/fire remains unchanged
            var score=LeashActivityScoring.Score(value,opportunity,i==1&&a.Activity==ActivityKind.PressureStructure?a.Port.OverBudgetCost:K(0),
                a.Scene.Health,a.Scene.MaximumHealth,a.Scene.Threat,a.HealthProfile,new(choices[i],target.HasTarget?target.Target.Handle:0,0),
                a.Runner.Running?new(a.Activity,a.Focus,0):null,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            score=ScoreHotStoveResponse(a,i,ScoreStructureResponse(a,i,score));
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
        ApplyCommonSelectedGoal(a,index);
        if(changed)a.EnteredAt=GlobalVars.CurTime;
        a.Runner.Select(a.Activities[index],selected.Key,Context(a),Channel.None);a.Decision++;
        EmitDecision(a,selected,changed);CaptureBearing(a,pawn,frame);
    }

private static void PreparePoints(Actor a,CCitadelPlayerPawn pawn)
    {
        for(int i=0;i<a.Proposals.Length;i++)
        {
            var proposed=a.Proposals[i];
            // Current point retains its native level; lane proposals use admitted ground-wave/public guardian Z.
            proposed.Z=i==0?pawn.Position.Z:a.Wave.HasValue?a.Wave.Value.Z:a.OwnGuardian.HasValue?a.OwnGuardian.Value.Z:proposed.Z;a.Snaps++;var snap=Nav.GetNearestPoint(proposed,maxDistance:250,hull:0);
            var point=snap is{} native?PositionEstimate.From(native,SourceId.NativeRouteSample,estimated:true):default;Vector3 at=point.HasValue?point.Value:proposed;
            var fields=Fields.At(at,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            a.DangerTerms[i]=ScoreStructurePoint(a,pawn.Position,at);
            a.Positions[i]=new(i,point,snap!=null,fields,default,Estimate.From(Vector3.Distance(pawn.Position,at),SourceId.Assessment));
            EmitStructurePoint(a,i,at);
        }
        // Extra candidate preserves all8 proposals including safety/escape points.
        var previous=a.UtilityGoals.MayRetainIncumbent?a.CommittedGoal:default;
        Vector3? retained=previous.HasValue?Nav.GetNearestPoint(previous.Value,maxDistance:40,hull:0):null;
        var retainedPoint=retained is{} rp?PositionEstimate.From(rp,SourceId.NativeRouteSample,estimated:true):default;
        var atOld=retainedPoint.HasValue?retainedPoint.Value:pawn.Position;
        a.DangerTerms[8]=ScoreStructurePoint(a,pawn.Position,atOld);
        a.Positions[8]=new(8,retainedPoint,retained!=null,Fields.At(atOld,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500),default,Estimate.From(Vector3.Distance(pawn.Position,atOld),SourceId.Assessment));
    }

private static PositionChoice ChoosePoint(Actor a,CCitadelPlayerPawn pawn,PositionEstimate reference,float attractionWeight=1,int purpose=0,string evaluation="plan")
    {
        var p=a.Profile.RootElement.GetProperty("position");var weights=new PositionWeights(p.GetProperty("threat").GetSingle(),p.GetProperty("safety").GetSingle(),p.GetProperty("travel").GetSingle(),p.GetProperty("safetyFloor").GetSingle(),p.GetProperty("hysteresis").GetSingle());
        bool enabled=PositionValueEnabled(a);bool ongoing=enabled&&a.UtilityGoals.MayRetainIncumbent;var shots=enabled?CurrentPositionShots(a):[];
        Span<PositionNetTerms> net=stackalloc PositionNetTerms[a.Positions.Length];Span<HoldPositionTerms> hold=stackalloc HoldPositionTerms[a.Positions.Length];net.Clear();hold.Clear();
        Span<PositionCandidate> scoring=stackalloc PositionCandidate[a.Positions.Length];
        // Net damage replaces this profile's old one-second threat cost, avoiding a duplicate ordinary incoming-damage tax.
        if(enabled)weights=weights with{Threat=0};
        for(int i=0;i<a.Positions.Length;i++)
        {
            var candidate=a.Positions[i];Vector3 at=candidate.Point.HasValue?candidate.Point.Value:i<a.Proposals.Length?a.Proposals[i]:pawn.Position;
            Estimate attractor=reference.HasValue?Estimate.From(attractionWeight*(2*MathF.Exp(-Vector3.Distance(at,reference.Value)/500)+(Vector3.Distance(pawn.Position,reference.Value)-Vector3.Distance(at,reference.Value))*.002f),SourceId.DeveloperPrior,estimated:true):default;
            float structureCost=a.DangerTerms[i].Total+HotStoveCost.At(pawn.Position,at,a.HotView,a.HotProfile);
            attractor=attractor.TryValue(out float attraction)?Estimate.From(attraction-structureCost,SourceId.DeveloperPrior,estimated:true):Estimate.From(-structureCost,SourceId.DeveloperPrior,estimated:true);
            if(enabled)
            {
                net[i]=PositionNetValue.Score(pawn.Position,at,shots,a.Range,a.Dps,candidate.Fields.ExpectedDamage,candidate.Fields.UnknownThreats,a.NetProfile,a.OwnGuardian.HasValue?Vector3.Distance(at,a.OwnGuardian.Value):(float?)null);
                hold[i]=a.HoldHistory.Cost(at,GlobalVars.CurTime,net[i].ShotAvailable);
                float adjustment=net[i].Score-hold[i].Total;
                attractor=Estimate.From((attractor.TryValue(out float baseAttraction)?baseAttraction:0)+adjustment,SourceId.Utility,estimated:true);
            }
            a.CommitmentCosts[i]=ongoing?GoalCommitment.Cost(pawn.Position,at,a.CommittedGoal,a.NetProfile.DamageScoreWeight*a.Dps):0;
            if(attractor.TryValue(out float withNet))attractor=Estimate.From(withNet-a.CommitmentCosts[i],SourceId.Utility,estimated:true);
            a.Positions[i]=candidate with {Attractor=attractor};
            scoring[i]=a.Positions[i] with {RetiredByUtility=candidate.Point.HasValue&&!IsCommonGoalCandidate(a,purpose,at)};
        }
        var choice=PositionalScorer.Choose(scoring,a.PositionTrace,weights,new(UncertainPolicy.Neutral,100,50,0),new(UncertainPolicy.Neutral,0,1,2),incumbent:ongoing&&a.Positions[8].Point.HasValue?8:null,currentPosition:a.Scene.Self);
        EmitPositionChoice(a,purpose,evaluation,choice,net,hold);return choice;
    }

private static Estimate K(float x)=>Estimate.From(x,SourceId.OwnNative);

private static Estimate Prior(float x,float fraction=.25f)=>Estimate.From(x,SourceId.DeveloperPrior,MathF.Abs(x)*fraction,estimated:true);

private static PositionEstimate OwnPosition(CCitadelPlayerPawn p)=>PositionEstimate.From(p.Position,SourceId.OwnNative);

private static ActivityContext Context(Actor a)=>new(a.Handle,GlobalVars.TickCount,GlobalVars.CurTime,0,new(a.Activity,a.Focus,0),Channel.None);

private static void RefreshStructureHazards(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn)
    {
        a.StructureHazards.Clear();a.VisibleWalkerAt.Clear();float windupStrength=0;float now=GlobalVars.CurTime;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Structure"||e.Team==a.Team||e.Alive==false||!PositionEstimate.Finite(e.Position))continue;
            bool walker=e.StructureRole=="walker";if(!walker&&e.StructureRole!="guardian")continue;
            if(walker&&e.Fields.HasFlag(PolicyField.StructureWindup))a.VisibleWalkerAt[e.Handle]=frame.Time;
            bool windup=walker&&((e.Fields.HasFlag(PolicyField.StructureWindup)&&e.StructureWindup==true)||a.SeenStompUntil.GetValueOrDefault(e.Handle)>now);
            bool tanked=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true;
            a.StructureHazards.Add(new(e.Handle,e.Position,walker,tanked,windup,e.StructureRange??1300));
            windupStrength=MathF.Max(windupStrength,StructureDanger.WindupStrength(pawn.Position,a.StructureHazards[^1],a.DangerProfile));
        }
        foreach(uint key in a.SeenStompUntil.Where(p=>p.Value<=now).Select(p=>p.Key).ToArray())a.SeenStompUntil.Remove(key);
        a.StructureIncomingBonus=StructureDanger.RetreatBonus(now,a.LastStructureDamage,0,a.DangerProfile);
        a.StructureWindupBonus=windupStrength*a.DangerProfile.WindupRetreatWeight;
        a.StructureRetreatBonus=a.StructureIncomingBonus+a.StructureWindupBonus;
    }

private static StructureDangerTerms ScoreStructurePoint(Actor a,Vector3 start,Vector3 end)
    {
        // The executor-private extra is NOT PROVIDED, not a known-safe assessment.
        return a.Perception.AssessCandidateChord(start,end,
            System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.StructureHazards),a.DangerProfile);
    }

private static void AddStructureEscapeProposals(Actor a,Vector3 self)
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

private static Estimate ScoreStructureResponse(Actor a,int activity,Estimate score)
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

private static void RecordStructureDamage(Actor a,CBaseEntity? attacker)
    {
        if(attacker?.Schema is not(Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2))return;
        a.LastStructureDamage=GlobalVars.CurTime;a.NextPlan=GlobalVars.CurTime;
        Scheduler.MarkDirty(a.Handle,DirtyReason.Damage,GlobalVars.TickCount);
        Span<float> value=stackalloc float[1]{a.LastStructureDamage};var h=Header(a,TraceRowType.Terms,1411) with {Target=attacker.EntityHandle,Valid=1};Trace?.Append(in h,value);
    }

private static void RefreshHotStove(Actor a,CCitadelPlayerPawn pawn)
    {
        bool active=a.HotView.Active;bool safe=false;
        if(active)
        {
            var field=Fields.At(a.HotView.Zone,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
            safe=field.UnknownThreats==0&&field.ExpectedDamage.TryValue(out float exposure)&&exposure/pawn.GetMaxHealth()<a.HotProfile.SafeExposureFraction;
            // Public Guardian/Walker geometry remains a cost even if its current aggro is unavailable.
            foreach(var hazard in a.StructureHazards)if(StructureDanger.Score(a.HotView.Zone,a.HotView.Zone,hazard,a.DangerProfile).Total>1)safe=false;
        }
        a.HotView=a.HotStove.Read(GlobalVars.CurTime,pawn.GetMaxHealth(),safe);
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        if(active&&!a.HotView.Active)Emit(a,TraceRowType.Parameter,stackalloc float[3]{a.HotView.DamageFractionPerSecond,a.HotView.LastDamageAt,safe?1:0},1422);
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

private static void RecordHotStoveDamage(Actor a,CBaseEntity pawn,int applied)
    {
        ulong count=(ulong)++a.HotDamageRecordCalls;
        float now=GlobalVars.CurTime;int maximum=pawn.GetMaxHealth();
        bool edge=a.HotStove.Record(now,applied,maximum,pawn.Position);
        a.HotView=a.HotStove.Read(now,maximum);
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

private static PositionShot[] CurrentPositionShots(Actor a)
    {
        return a.Targets.Where(t=>t.Alive&&t.AdmittedTick==GlobalVars.TickCount&&t.Position.HasValue)
            .Select(t=>new PositionShot(t.Handle,t.Position.Value,t.Health,a.Admitted.TryGetValue(t.Handle,out var fact)&&CurrentShotAdmission.Own(fact,a.Handle,GlobalVars.CurTime))).ToArray();
    }

private static bool PositionValueEnabled(Actor a)=>a.SelfPoseKnown; // Common utility equations for every execution adapter.


    // Legacy-host identity mapping; these owned IDs are not native handles.
    private static ulong nextUtilityBotId;
    private static ulong utilityMatchGeneration=1;
    // Shared policy configuration copied from legacy declared priors; never read an adapter profile.
    private static readonly ArrivalTolerance CommonArrival=new(new(50),default,DistanceMetric.SpatialXYZ,new(0));
    private const float CommonReacquireDistance=600;
    private const double CommonHoldRecheckSeconds=.2; // Existing scheduled Plan period, not a movement lease.
    private static TimePoint UtilityNow()=>new(new(GlobalVars.TickCount),new(GlobalVars.CurTime),default);
    private static WorldPoint World(Vector3 value)=>new(value.X,value.Y,value.Z);
    private static Vector3 Vector(WorldPoint value)=>new(value.X,value.Y,value.Z);
    private static ActivityId Objective(int purpose)=>new((uint)purpose+1);
    private static void BeginCommonUtility(Actor a)
    {
        a.UtilityGoals.Begin(new(a.UtilityMatch,a.UtilityIdentity,new(1),new(a.Life)),UtilityNow());
    }
    private static Fact<T> CurrentOwnFact<T>(Actor a,T value)
    {
        var now=UtilityNow();ulong id=checked(++a.UtilityObservation);
        var stamp=new EvidenceStamp(new(now,now.Tick,new(id)),EvidenceSource.OwnObservable,new(new(id),new(id),new(id)));
        return new(KnowledgeState.Known,new(true,value),default,stamp);
    }
    // Migration bridge for a common observed arrival. Uses only the already-copied own pose.
    // Step6 replaces this host bridge with the Movement -> Perception outcome intake.
    private static void ObserveCommonGoalCompletion(Actor a)
    {
        if(!a.SelfPoseKnown||!a.Scene.Self.HasValue||!a.UtilityGoals.Current.HasValue
            ||!Bot.Utility.CommonGoalState.Equivalent(World(a.Scene.Self.Value),a.UtilityGoals.RequestedPose.Value,a.UtilityGoals.CurrentTolerance))return;
        var pose=CurrentOwnFact(a,new WorldPose(World(a.Scene.Self.Value),default));
        var stable=CurrentOwnFact(a,new Seconds(0)); // Existing declared arrival has no stability interval.
        a.UtilityGoals.CompleteIfSatisfied(a.UtilityGoals.Actor,pose,stable,new(checked(++a.UtilityCompletionEvent)));
    }
    private static PositionEstimate CommonCommittedGoal(Actor a)
        =>a.UtilityGoals.Incumbent is{HasValue:true} incumbent?PositionEstimate.From(Vector(incumbent.Value),SourceId.Utility,estimated:true):default;
    private static bool CommonReacquire(Actor a,Vector3 point)
        =>a.SelfPoseKnown&&a.Scene.Self.HasValue&&Vector3.Distance(a.Scene.Self.Value,point)>CommonArrival.Position.Value
            &&(a.UtilityGoals.ThreatOverride||Vector3.Distance(a.Scene.Self.Value,point)>CommonReacquireDistance);
    // Arrival must not remove standing still from utility's options in a quiet scene.
    // This is reconsidered from current own evidence on each Plan, not a perpetual executor lease.
    private static bool CurrentPoseHold(Actor a,Vector3 point)
        =>!a.UtilityGoals.ThreatOverride&&a.SelfPoseKnown&&a.Scene.Self.HasValue
            &&Vector3.Distance(a.Scene.Self.Value,point)<=CommonArrival.Position.Value;
    private static bool IsCommonGoalCandidate(Actor a,int purpose,Vector3 point)
        =>a.UtilityGoals.CanPropose(Objective(purpose),World(point))||a.UtilityGoals.IsRetired(Objective(purpose),World(point))
            &&(CommonReacquire(a,point)||CurrentPoseHold(a,point));
    private static void ApplyCommonSelectedGoal(Actor a,int index)
    {
        var point=index==0?a.Scene.LanePoint:index==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
        if(!point.HasChoice||point.HoldOnly||!point.Point.HasValue){a.UtilityGoals.Release();return;}
        if(CurrentPoseHold(a,point.Point.Value))
        {
            ObserveCommonGoalCompletion(a);
            a.UtilityGoals.HoldFor(new(CommonHoldRecheckSeconds),new(8));point=point with{HoldOnly=true};
            if(index==0)a.Scene.LanePoint=point;else if(index==1)a.Scene.TowerPoint=point;else a.Scene.RetreatPoint=point;
            return;
        }
        var directive=a.UtilityGoals.Select(Objective(index),World(point.Point.Value),CommonArrival,CommonReacquire(a,point.Point.Value),new(7));
        ObserveCommonGoalCompletion(a);
        if(directive.Action is UtilityGoalAction.Retire or UtilityGoalAction.NoGoal||!a.UtilityGoals.Current.HasValue)
        {
            // A known completed progress goal is an explicit Hold while Utility evaluates the next candidate.
            // Never mint another Move merely by renaming the same objective/pose.
            point=point with{HoldOnly=true};
            if(index==0)a.Scene.LanePoint=point;else if(index==1)a.Scene.TowerPoint=point;else a.Scene.RetreatPoint=point;
        }
    }
    internal static void SetDelegatedThreatOverride(uint actor,bool active)
    {
        if(!Actors.TryGetValue(actor,out var owned))return;
        BeginCommonUtility(owned);
        bool recent=GlobalVars.CurTime>=owned.LastStructureDamage&&GlobalVars.CurTime-owned.LastStructureDamage<=owned.DangerProfile.IncomingMemorySeconds;
        owned.UtilityGoals.SetThreat(active||recent);
    }


internal readonly record struct NativeFocusContext(CCitadelPlayerPawn Pawn,CBaseEntity[] Candidates,float Range,int Tick);

internal sealed class LegacyNativeFocusReader:ILegacyFocusReader<NativeFocusContext>
{
    internal static readonly LegacyNativeFocusReader Instance=new();
    public bool TryRead(uint focus,in NativeFocusContext context,ref uint chosen,out LeashTarget result)
    {
        result=default;
        if(CBaseEntity.FromHandle(focus) is not{IsValid:true} target)return false;
        context.Candidates[0]=target;
        var frame=PolicyPerception.Capture(context.Pawn,context.Candidates,"native-aim-utility-target",requireSelfShot:true);
        var seen=frame.AdmittedEntities.FirstOrDefault(e=>e.Handle==focus&&e.Alive==true);
        if(seen==null)return false;
        // Preserve the original chosen-before-mapping side-effect order, even
        // if a later getter throws. Do not reuse a previous positive admission.
        chosen=seen.Handle;
        var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:LeashTargetClass.Hero;
        result=new(seen.Handle,cls,PositionEstimate.From(seen.Position,SourceId.Admission),
            PolicyFields.VisibleHealthIfAdmitted(seen) is{} hp?Estimate.From(hp,SourceId.OwnNative):default,
            context.Tick,LeashExecutionRules.InRange(context.Pawn.EyePosition,seen.Position,context.Range),default,true);
        return true;
    }
}

private static void RefreshNativeTarget(Actor a,CCitadelPlayerPawn pawn,int tick)
    {
        if(a.NativeAdmissionTick==tick)return;a.NativeAdmissionTick=tick;a.NativeChosen=0;
        var context=new NativeFocusContext(pawn,a.NativeCandidate,a.Range,tick);
        a.Perception.RefreshFocus(a.Scene,a.Activity,a.Focus,tick,in context,LegacyNativeFocusReader.Instance,ref a.NativeChosen);
    }

private static void SetNativeEnemy(Actor a,CCitadelPlayerPawn pawn,int tick,string phase)
    {
        RefreshNativeTarget(a,pawn,tick);
        var chosen=a.NativeChosen==0?null:CBaseEntity.FromHandle(a.NativeChosen);
        if(chosen==null)
        {
            a.NativeChosen=0;
            uint? enemy=pawn.BotBrain is{IsValid:true} brain?brain.Enemy?.EntityHandle:null;
            if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,null,enemy,enemy,"no-choice -> native free"),false,out long freeCoalesced))
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,status="no-choice -> native free",enemy,coalesced=freeCoalesced,policyInput=false,scope="USER-approved F17 research exception; unchanged target receipts sampled per64ticks; no SetEnemy correction"});
            return;
        }
        var receipt=NativeAdapter.TickTarget(pawn,chosen);
        bool exceptional=receipt.DisagreesBefore==true||receipt.DisagreesAfter==true||receipt.EnemyChangedBetweenSamples==true;
        if(TargetReceiptSampler.ShouldEmit(a.Handle,phase,tick,new(a.Life,receipt.Chosen,receipt.EnemyBefore,receipt.EnemyAfter,receipt.Status),exceptional,out long coalesced))
            EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_TARGET_RECEIPT",new{actor=a.Handle,life=a.Life,command=a.NativeInputCalls,tick,phase,receipt,coalesced,scope="unchanged target receipts sampled per64ticks; changes/disagreements immediate; command receipts unchanged"});
        if(receipt.DisagreesBefore==true||receipt.DisagreesAfter==true)
        {
            Span<float> values=stackalloc float[3]{a.NativeChosen&65535,a.NativeChosen>>16,receipt.DisagreesAfter==true?1:0};
            var h=Header(a,TraceRowType.Parameter,120,0x80000000) with {Target=receipt.EnemyBefore??0,Valid=7};Trace?.Append(in h,values);
        }
    }

internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!Enabled)return false;if(!Actors.TryGetValue(pawn.EntityHandle,out var a))return true;Own(a,pawn);
        if(!pawn.IsAlive){if(a.WasAlive){Emit(a,TraceRowType.Death,[],reason:0);a.WasAlive=false;}a.Runner.Yield(Context(a));return true;}a.WasAlive=true;
        if(LeashAiGuard.NativeAim)return ApplyNativeAim(a,pawn,cmd);
        throw new InvalidOperationException("Only native-aim utility prefix is supported by this tape");
    }

private static bool ApplyNativeAim(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch)
    {
        bool hotOrderCancelled=false;
        if(a.AppliedUtilityUrgency!=a.UtilityGoals.UrgentRevision)
        {
            if(pawn.BotBrain is{IsValid:true} urgentBrain){urgentBrain.Stop();hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;a.NextPath=GlobalVars.CurTime;
            a.AppliedUtilityUrgency=a.UtilityGoals.UrgentRevision;
        }
        if(a.HotCancelNative)
        {
            if(!hotOrderCancelled&&pawn.BotBrain is{IsValid:true} hotBrain){hotBrain.Stop();hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.HotCancelNative=false;
            Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
        }
        ReactHotStoveFromCopiedPoints(a,pawn);
        SetNativeEnemy(a,pawn,GlobalVars.TickCount,"frame");a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        if(OwnArrivalInhibitEnabled)
        {
            if(a.OwnArrivalIntentLife!=a.Life)a.OwnArrivalLifeStartedTick=GlobalVars.TickCount;
            a.OwnArrivalIntentLife=a.Life;
        }
        _ = hotOrderCancelled; LastIntent=intent; if(OwnArrivalActuatorEvidence.Enabled&&a.Executor==LeashMovementExecutor.Ours)RunOwnArrivalActuator(a,pawn,intent,hotOrderCancelled); return true;
    }

    private static readonly bool OwnArrivalInhibitEnabled=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT")=="1";

private static void RunOwnArrivalActuator(Actor a,CCitadelPlayerPawn pawn,in LeashCommand intent,bool hotOrderCancelled)
{
var before=OwnArrivalActuatorEvidence.Before();
        Vector3 destination=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;Vector3 move=pawn.Position;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        Vector3 executionSelf=move;
        bool ownArrivalEnabled=OwnArrivalInhibitEnabled&&a.Executor==LeashMovementExecutor.Ours;
        bool ownExecutionFresh=intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life&&a.SelfPoseKnown
            &&PositionEstimate.Finite(executionSelf)&&(!intent.Stand.HasValue||PositionEstimate.Finite(destination));
        bool releaseOwnArrival=ownArrivalEnabled&&a.OwnArrivalFreshness.Observe(a.Life,GlobalVars.CurTime,ownExecutionFresh);
        bool inhibitOwnArrival=ownArrivalEnabled
            &&MetaBot.Movement.Legacy.OwnArrivalInhibit.MustStop(intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&a.OwnArrivalIntentLife==a.Life,
                a.SelfPoseKnown,intent.Stand.HasValue,intent.MoveRequested,intent.HoldOnly,executionSelf,destination,
                MetaBot.Movement.Legacy.OwnArrivalInhibit.MechanicalRadius,Bot.Contracts.DistanceMetric.SpatialXYZ);
        if(intent.MoveRequested&&intent.Stand.HasValue&&!LeashAiGuard.Stopped&&!inhibitOwnArrival&&!releaseOwnArrival)
        {
            uint identity=a.Executor==LeashMovementExecutor.Valve?brain?.EntityHandle??0:a.Handle;
            var reason=a.NativeOrder.Update(a.Life,identity,pawn.Position,destination,GlobalVars.CurTime,
                retryOutsideArrivalRadius:a.Executor==LeashMovementExecutor.Ours?a.Follower?.ArriveRadius??25:null);
            if(a.Executor==LeashMovementExecutor.Ours)
            {
                if(reason!=MoveOrderReason.None){a.Follower=null;a.BootstrapActive=false;a.NextPath=0;}
                move=Walk(a,pawn,destination);
                // Hint Valve's OWN navigation/facing with our route point. Our final
                // usercmd axes stay authoritative; this never writes native view.
                Vector3 facingGoal=Vector3.DistanceSquared(move,pawn.Position)>1?move:destination;
                bool noOwnPropulsion=OwnArrivalInhibitEnabled
                    &&!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move);
                if(noOwnPropulsion)
                {
                    // A finished/unavailable route is not a request for Valve to navigate
                    // to the stand as a facing fallback. Preserve path retry/backoff state.
                    if(a.NativeFacingOrder.Active&&brain is{IsValid:true})brain.Stop();
                    a.NativeFacingOrder.Clear();a.NeedsJump=false;
                }
                else if(brain is{IsValid:true}&&PositionEstimate.Finite(facingGoal))
                {
                    var facingReason=a.NativeFacingOrder.Update(a.Life,brain.EntityHandle,pawn.Position,facingGoal,GlobalVars.CurTime);
                    if(facingReason!=MoveOrderReason.None)
                    {
                        var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,facingGoal,run:true,tolerance:40);
                        EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_FACING_GOAL_RECEIPT",new{actor=a.Handle,team=a.Team,lane=a.Lane,life=a.Life,
                            command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",reason=facingReason.ToString(),
                            goal=new{x=facingGoal.X,y=facingGoal.Y,z=facingGoal.Z},source="OUR004 waypoint, or OUR stand while route unavailable",
                            movementExecutor="ours",viewOwner="native",receipt});
                    }
                }
                else a.NativeFacingOrder.Clear();
            }
            else if(reason!=MoveOrderReason.None)
            {var receipt=ValveAimResearchAdapter.RequestValveMove(pawn,destination,run:true,tolerance:40);
                EvidenceJournalWorker.EnqueueDiagnostic("N5_NATIVE_MOVE_RECEIPT",new{actor=a.Handle,command=a.NativeInputCalls,tick=GlobalVars.TickCount,phase="frame",goal=new{x=destination.X,y=destination.Y,z=destination.Z},receipt});}
            if(reason!=MoveOrderReason.None)
            {Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,destination),(float)a.Executor,0,(float)Stopwatch.GetElapsedTime(started).TotalMilliseconds};Emit(a,TraceRowType.Parameter,values,(ushort)reason,0x80000000);}
        }
        else
        {
            bool nativeGoalActive=a.Executor==LeashMovementExecutor.Valve?a.NativeOrder.Active:a.NativeFacingOrder.Active;
            bool ownLeaseEntry=ownArrivalEnabled&&inhibitOwnArrival&&!releaseOwnArrival&&(!a.OwnArrivalStopRequested
                ||a.OwnArrivalLeaseLife!=a.Life||a.OwnArrivalLeaseEpoch!=intent.Epoch);
            if(!releaseOwnArrival&&(nativeGoalActive||ownLeaseEntry)&&brain is{IsValid:true})
            {
                if(!hotOrderCancelled)brain.Stop();
                if(ownLeaseEntry)a.OwnArrivalStopRequested=true;
            }
            a.NativeFacingOrder.Clear();a.NativeOrder.Clear();a.Follower=null;a.BootstrapActive=false;a.NeedsJump=false;
        }
        if(!inhibitOwnArrival||releaseOwnArrival)a.OwnArrivalStopRequested=false;
        a.OwnArrivalInhibited=ownArrivalEnabled&&!releaseOwnArrival&&(inhibitOwnArrival
            ||!MetaBot.Movement.Legacy.OwnArrivalInhibit.HasHorizontalMove(executionSelf,move));
        a.OwnArrivalLeaseLife=a.Life;a.OwnArrivalLeaseEpoch=intent.Epoch;
        a.OwnArrivalObservedTick=GlobalVars.TickCount;
        a.OwnArrivalVerticalOffset=intent.Stand.HasValue?destination.Z-executionSelf.Z:0;
        var delta=new Vector2(move.X-pawn.Position.X,move.Y-pawn.Position.Y);float length=delta.Length();
        a.NativeWorldMove=intent.MoveRequested&&length>1?delta/length*Math.Clamp(length/80,0,1):Vector2.Zero;

OwnArrivalActuatorEvidence.Record(a.Handle,a.Life,GlobalVars.TickCount,a.NativeWorldMove,a.NeedsJump,OwnArrivalInhibitEnabled,before);
}
}
