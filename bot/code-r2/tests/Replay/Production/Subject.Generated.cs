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
private sealed class Actor
    {
        internal uint Handle,Controller,Life=1;internal int Team,Lane;internal JsonDocument Profile;
        internal uint TradePrimaryWeapon;internal float TradeNominalShot;internal TradeState? Trade;internal bool TradeBulletVerified,TradeDpsVerified;
        internal readonly LeashScene Scene=new();internal readonly Belief Belief=new();internal readonly ActivityRunner Runner;
        internal readonly UtilitySelector Selector=new();internal readonly ParameterState Preview=new();
        internal readonly Dictionary<uint,ObservedEntity> Admitted=new(256);
        internal readonly List<CBaseEntity> Candidates=new(256);internal readonly List<Combatant> Combatants=new(256);internal readonly List<LeashTarget> Targets=new(64);
        internal readonly Vector3[] Proposals=new Vector3[8];internal readonly PositionCandidate[] Positions=new PositionCandidate[9];internal readonly PositionScore[] PositionTrace=new PositionScore[9];
        internal readonly float[] ActivityTerms=new float[3*ActivityTraceTermCount]; // schema IDs1001..1009
        internal readonly uint[] ActivityApproximate=new uint[3];
        internal readonly LeashHealthProfile HealthProfile;
        internal readonly StructureDangerProfile DangerProfile;
        internal PositionEstimate CommittedGoal;internal uint CommittedLife;internal float CommittedAt;internal bool WeaponRangeVerified;
        internal readonly float[] CommitmentCosts=new float[9];
        internal readonly BearingBuffer Bearings=new();
        internal readonly PositionNetProfile NetProfile;internal readonly HoldPositionHistory HoldHistory;internal bool SelfPoseKnown;
        internal readonly HotStoveProfile HotProfile;internal readonly HotStoveState HotStove;internal HotStoveView HotView;
        internal long HotDamageRecordCalls;
        internal bool HotPending,HotCancelNative;internal uint HotLife=1;internal int HotTriggerTick=-1,HotResponseTick=-1;
        internal readonly List<StructureHazard> StructureHazards=new(32);
        internal readonly Dictionary<uint,float> SeenStompUntil=new(),VisibleWalkerAt=new();
        internal readonly StructureDangerTerms[] DangerTerms=new StructureDangerTerms[9];
        internal float LastStructureDamage=float.NegativeInfinity,StructureRetreatBonus,StructureIncomingBonus,StructureWindupBonus,StructureRouteCost;

        internal readonly ScoredOption[] Options=new ScoredOption[3];internal readonly OptionAssessment[] OptionTrace=new OptionAssessment[3];
        internal readonly LeashExecutionPort Port;internal readonly IActivity[] Activities;internal readonly CoupledMotor Motor;
        internal NativeMovementOrder NativeOrder,NativeFacingOrder;
        internal readonly GoalDelegationAdapter Delegation=new();internal float NextDelegationReadback;
        internal ulong DelegationUrgentRevision;internal long DelegationMoveRequests,DelegationStopRequests;internal float DelegationMeasuredAt=-1;
        internal bool DelegationThreatOverride;
        internal LeashMovementExecutor Executor;
        internal readonly LegacyPerceptionFacade Perception=new();internal readonly LegacyMovementRouteReporter RouteReports=new();
        internal Vector2 NativeWorldMove;internal int NativeAdmissionTick=-1;internal uint NativeChosen;
        internal readonly CBaseEntity[] NativeCandidate=new CBaseEntity[1];
        internal int NativeInputTick=-1,LastReselectionTick=-1;internal long NativeInputCalls;
        internal long NativeGunFired,NativeConfirmedTrooperKills;
        internal float NextNativeActions;
        internal readonly Dictionary<uint,(string Name,int Upgrades)> NativeAbilities=new();
        internal double ExecutorMs;internal long ExecutorCalls;internal double ExecutorTotalMs,ExecutorMaxMs;
        internal double LastPlanMs;internal long Snaps;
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

private sealed class TradeState
    {
        internal readonly MatchId Match=new(tradeMatchGeneration);internal readonly BotId Identity=new(++nextTradeIdentity);internal ulong Observation;
        internal readonly TowerTradePolicy Policy;
        internal readonly Dictionary<uint,EntityRef> Ids=[];
        internal readonly List<TradeDamageObservation> Events=[];
        internal readonly List<Combatant> Defenders=[];internal readonly List<TradeTargetObservation> Targets=[];
        internal readonly Bot.Perception.TowerKillConfirmation Kills=new();
        internal readonly Bot.Perception.StaticTowerKillPerception Forecast=new();
        internal readonly List<Bot.Perception.TowerCover> Covers=[];
        internal long PrimaryTowerDamageAccepted,PrimaryTowerDamageRejected,TowerShotEvents;
        internal double LastForecastQuery=double.NegativeInfinity;
        internal long Frames,IncompleteInputs,IncompleteDecisions,Recoveries,ConfirmedKills;internal bool WasIncomplete;
        internal ulong NextId,NextEvent;internal bool Complete=true;internal float? PreviousHealth;internal uint HealthLife;
        internal TradeState(Actor actor)
        {
            var p=actor.Scene.TargetUtility!;
            Policy=new(new(Enabled:true,UnknownHpOutcome:p.UnknownOutcome,UnknownTankDps:p.UnknownDamage,
                HealthCurveScale:p.HealthCurveScale,TowerBias:actor.Scene.TargetWeights.Tower,
                DistancePenalty:actor.Scene.TargetWeights.DistancePenalty,TowerExposureWeight:p.TowerExposureWeight));
        }
        internal EntityRef Identify(Actor a,uint handle)
        {
            if(Ids.TryGetValue(handle,out var id))return id;
            if(Ids.Count>=512){Complete=false;return default;}
            id=new(new(++NextId),new(1),a.Trade!.Match);Ids.Add(handle,id);return id;
        }
    }

private static int ReadTradeBuild()
    {
        if(Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")!="1")return 0;
        if(!int.TryParse(Environment.GetEnvironmentVariable("N5_TOWER_TRADE_GAME_BUILD"),out int build)||build<=0)
            throw new InvalidOperationException("Tower trade requires explicit N5_TOWER_TRADE_GAME_BUILD provenance pin");
        return build;
    }

private static TowerTradeDecision PrepareTowerTrade(Actor a,PolicyFrame frame,Vector3 eye,IReadOnlySet<uint> grounded)
    {
        if(TradeGameBuild==0)return new(true,default,-5,0,0,0,0,0,0,0,null,false,false,"PinnedGameBuildRequired");
        var observation=CaptureTowerTrade(a,frame,eye,grounded);var state=a.Trade!;var now=TradeNow();
        var decision=state.Policy.ChoosePressure(observation);
        bool incomplete=decision.Reason=="IncompleteDamageEvidence";
        if(incomplete)state.IncompleteDecisions++;else if(state.WasIncomplete)state.Recoveries++;
        state.WasIncomplete=incomplete;state.Events.Clear();state.Complete=true;
        a.Scene.PressureOverrideEnabled=true;a.Scene.PressureOverrideTarget=0;a.Scene.PressureOverrideRank=decision.Rank;
        if(decision.Target.HasValue)
            foreach(var pair in state.Ids)if(pair.Value==decision.Target.Value){a.Scene.PressureOverrideTarget=pair.Key;break;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_TOWER_TRADE_DECISION",new{actor=a.Handle,life=a.Life,tick=now.Tick.Value,
            decision,feedComplete=observation.DamageFeedComplete.Value.Value,state.IncompleteInputs,state.IncompleteDecisions,state.Recoveries,state.ConfirmedKills,selectedLegacyTarget=a.Scene.PressureOverrideTarget,scope="flagged Utility trade projection; not shot, kill, safe-exit or native-adherence proof"});
        return decision;
    }

private static ulong nextTradeIdentity,tradeMatchGeneration=1;

private static TimePoint TradeNow()=>new(new(DeadworksManaged.Api.GlobalVars.TickCount),new(DeadworksManaged.Api.GlobalVars.CurTime),default);

private static readonly bool TowerTradeEnabled=Environment.GetEnvironmentVariable("N5_TOWER_TRADE_FIX")=="1";

private static readonly int TradeGameBuild=ReadTradeBuild();

private static BotSession TradeActor(Actor a)=>new(a.Trade!.Match,a.Trade!.Identity,new(1),new(a.Life));

private static readonly bool ProjectedTowerKillEnabled=TowerTradeEnabled&&Environment.GetEnvironmentVariable("N5_PROJECTED_TOWER_KILL")=="1";

private static LegacyRouteContribution CaptureMovementRoute(Actor a)
    {
        // Capture is an argument of the assessment call, never a separate publish.
        // No new route query, admission, follower update, or goal is requested.
        return a.RouteReports.Capture(a.Handle,a.Life,a.Scene.Tick,a.Follower,a.PathGoal);
    }

private static void Own(Actor a,CCitadelPlayerPawn pawn)
    {
        if(a.CommittedLife!=a.Life||GlobalVars.CurTime<a.CommittedAt){a.CommittedLife=a.Life;a.CommittedGoal=default;}
        a.CommittedAt=GlobalVars.CurTime;
        if(a.HotLife!=a.Life){a.HotLife=a.Life;a.HotStove.Clear();a.HotPending=a.HotCancelNative=false;a.HotTriggerTick=a.HotResponseTick=-1;}
        a.HotView=a.HotStove.Read(GlobalVars.CurTime,pawn.GetMaxHealth());
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        a.SelfPoseKnown=pawn.BodyComponent?.SceneNode!=null&&PositionEstimate.Finite(pawn.Position);
        if(a.SelfPoseKnown)a.HoldHistory.Observe(a.Life,pawn.Position,GlobalVars.CurTime);
        a.Scene.Tick=GlobalVars.TickCount;a.Scene.Alive=pawn.IsAlive;a.Scene.Self=OwnPosition(pawn);a.Scene.Health=K(pawn.Health);a.Scene.MaximumHealth=K(pawn.GetMaxHealth());
        var primary=pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        if(!a.WeaponBound&&primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.VData is{} data)
            foreach(var pair in data.m_mapWeaponInfos)if(pair.Key=="primary")
            {var w=pair.Value;if(float.IsFinite(w.m_flRange)&&w.m_flRange>0){a.Range=w.m_flRange;a.WeaponRangeVerified=true;}if(float.IsFinite(w.m_flBulletDamage)&&w.m_flBulletDamage>0){a.Bullet=w.m_flBulletDamage;if(TowerTradeEnabled)a.TradeBulletVerified=true;}if(w.m_flCycleTime>0){a.Dps=a.Bullet*Math.Max(1,w.m_iBullets)/w.m_flCycleTime;if(TowerTradeEnabled)a.TradeDpsVerified=true;}if(ProjectedTowerKillEnabled){a.TradePrimaryWeapon=primary.EntityHandle;a.TradeNominalShot=a.Bullet*Math.Max(1,w.m_iBullets);}a.WeaponBound=true;break;}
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
        RefreshStructureHazards(a,frame,pawn,CaptureMovementRoute(a));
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
                if(LeashTargetProducer.Create(fact,a.Team,PerceptionRange.ObserveTarget(pawn.EyePosition,fact.Position.Value,TeamKnowledge.ObserverRange,a.Range),GlobalVars.TickCount,tank,ttk) is{} candidate)a.Targets.Add(candidate);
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
        Bot.Contracts.TowerTradeDecision? trade=TowerTradeEnabled?PrepareTowerTrade(a,frame,pawn.EyePosition,groundedHandles):null;
        var choices=new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal};
        // Health affects desirability and exposure cost, never candidate eligibility.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float value=point.Score.TryValue(out float v)?v:0;
            var target=LeashTargetSelection.Choose(a.Scene,choices[i]);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_UTILITY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,activity=choices[i].ToString(),option=target.HasTarget?"Entity":"NoOverride",chosen=target.HasTarget?target.Target.Handle:0,utility=target.Score,runnerUp=target.RunnerUpTarget,runnerUpUtility=target.RunnerUpScore,eligible=target.EligibleTargets,scope="planning-admitted target argmax including neutral native-free0; not fire or hit proof"});
            // Target utility ranks shots; an unattractive distant shot is not a tax on walking to lane.
            float opportunity=i==1&&trade is null&&target.HasTarget&&target.Target.InPrimaryRange?target.Score:0; // Pressure only; local target ranking/fire remains unchanged
            var score=LeashActivityScoring.Score(value,opportunity,i==1&&a.Activity==ActivityKind.PressureStructure?a.Port.OverBudgetCost:K(0),
                a.Scene.Health,a.Scene.MaximumHealth,a.Scene.Threat,a.HealthProfile,new(choices[i],target.HasTarget?target.Target.Handle:0,0),
                a.Runner.Running?new(a.Activity,a.Focus,0):null,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            if(i==1&&trade is not null)
            {
                float before=score.TryValue(out float commonValue)?commonValue:0;
                score=TowerTradeCompatibility.PressureScore(true,trade,score);
                if(score.TryValue(out float calibrated))a.ActivityTerms[i*ActivityTraceTermCount+2]=calibrated-before;
                a.ActivityApproximate[i]|=1u<<2;
                score=ScoreHotStoveResponse(a,i,score);
            }
            else score=ScoreHotStoveResponse(a,i,ScoreStructureResponse(a,i,score));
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
        var previous=a.Executor==LeashMovementExecutor.Delegation&&a.Delegation.MayRetainIncumbent(a.CommittedGoal)?a.CommittedGoal:default;
        Vector3? retained=previous.HasValue?Nav.GetNearestPoint(previous.Value,maxDistance:40,hull:0):null;
        var retainedPoint=retained is{} rp?PositionEstimate.From(rp,SourceId.NativeRouteSample,estimated:true):default;
        var atOld=retainedPoint.HasValue?retainedPoint.Value:pawn.Position;
        a.DangerTerms[8]=ScoreStructurePoint(a,pawn.Position,atOld);
        a.Positions[8]=new(8,retainedPoint,retained!=null,Fields.At(atOld,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500),default,Estimate.From(Vector3.Distance(pawn.Position,atOld),SourceId.Assessment));
    }

private static PositionChoice ChoosePoint(Actor a,CCitadelPlayerPawn pawn,PositionEstimate reference,float attractionWeight=1,int purpose=0,string evaluation="plan")
    {
        var p=a.Profile.RootElement.GetProperty("position");var weights=new PositionWeights(p.GetProperty("threat").GetSingle(),p.GetProperty("safety").GetSingle(),p.GetProperty("travel").GetSingle(),p.GetProperty("safetyFloor").GetSingle(),p.GetProperty("hysteresis").GetSingle());
        bool enabled=PositionValueEnabled(a);bool ongoing=enabled&&a.Delegation.MayRetainIncumbent(a.CommittedGoal);var shots=enabled?CurrentPositionShots(a):[];
        Span<PositionNetTerms> net=stackalloc PositionNetTerms[a.Positions.Length];Span<HoldPositionTerms> hold=stackalloc HoldPositionTerms[a.Positions.Length];net.Clear();hold.Clear();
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
        }
        var choice=PositionalScorer.Choose(a.Positions,a.PositionTrace,weights,new(UncertainPolicy.Neutral,100,50,0),new(UncertainPolicy.Neutral,0,1,2),incumbent:ongoing&&a.Positions[8].Point.HasValue?8:null,currentPosition:a.Scene.Self);
        EmitPositionChoice(a,purpose,evaluation,choice,net,hold);return choice;
    }

private static Estimate K(float x)=>Estimate.From(x,SourceId.OwnNative);

private static Estimate Prior(float x,float fraction=.25f)=>Estimate.From(x,SourceId.DeveloperPrior,MathF.Abs(x)*fraction,estimated:true);

private static PositionEstimate OwnPosition(CCitadelPlayerPawn p)=>PositionEstimate.From(p.Position,SourceId.OwnNative);

private static ActivityContext Context(Actor a)=>new(a.Handle,GlobalVars.TickCount,GlobalVars.CurTime,0,new(a.Activity,a.Focus,0),Channel.None);

private static void RefreshStructureHazards(Actor a,PolicyFrame frame,CCitadelPlayerPawn pawn,LegacyRouteContribution route)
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
        a.StructureRouteCost=a.Perception.AssessRoute(route,new(a.Handle),new(a.Life),new(a.Scene.Tick),pawn.Position,
            System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.StructureHazards),a.DangerProfile);
    }

private static StructureDangerTerms ScoreStructurePoint(Actor a,Vector3 start,Vector3 end)
    {
        StructureDangerTerms terms=default;
        foreach(var hazard in a.StructureHazards)terms+=StructureDanger.Score(start,end,hazard,a.DangerProfile);
        return terms with {NativeRoute=a.Perception.ContributionAt(end,a.DangerProfile.RouteMatchDistance,a.StructureRouteCost)};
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

private static bool PositionValueEnabled(Actor a)=>a.Executor==LeashMovementExecutor.Delegation&&a.SelfPoseKnown; // matched policy comparator unchanged

internal static void InvalidateDelegatedGoal(uint actor)
    {if(Actors.TryGetValue(actor,out var owned)&&owned.Executor==LeashMovementExecutor.Delegation)owned.DelegationUrgentRevision++;}

internal static void SetDelegatedThreatOverride(uint actor,bool active)
    {
        if(!Actors.TryGetValue(actor,out var owned)||owned.Executor!=LeashMovementExecutor.Delegation)return;
        if(active&&!owned.DelegationThreatOverride)owned.DelegationUrgentRevision++;
        owned.DelegationThreatOverride=active;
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
        if(a.HotCancelNative)
        {
            if(pawn.BotBrain is{IsValid:true} hotBrain){hotBrain.Stop();hotOrderCancelled=true;}
            a.NativeOrder.Clear();a.NativeFacingOrder.Clear();a.HotCancelNative=false;
            Emit(a,TraceRowType.Parameter,stackalloc float[1]{GlobalVars.TickCount-a.HotTriggerTick},1424);
        }
        ReactHotStoveFromCopiedPoints(a,pawn);
        SetNativeEnemy(a,pawn,GlobalVars.TickCount,"frame");a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        if(a.Executor==LeashMovementExecutor.Delegation)return ApplyDelegatedMovement(a,pawn,scratch,intent,hotOrderCancelled);
        _ = hotOrderCancelled; LastIntent=intent; return true;
    }

internal static void ApplyNativeInput(uint actor,ScalarCommandIntent intent,CCitadelUserCmdPB command,int tick)
    {
        if(!Actors.TryGetValue(actor,out var a))return;
        tick=GlobalVars.TickCount; // research callback: actual engine tick, not an inferred command timestamp
        var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor);
        var b=command.Base;if(b==null)return;
        bool running=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&pawn is{IsValid:true,IsAlive:true};
        if(running)SetNativeEnemy(a,pawn!,tick,"command");
    }

private static bool ApplyDelegatedMovement(Actor a,CCitadelPlayerPawn pawn,CCitadelUserCmdPB scratch,in LeashCommand intent,bool hotOrderCancelled)
    {
        if(a.DelegationMeasuredAt<0)a.DelegationMeasuredAt=GlobalVars.CurTime;
        long started=Stopwatch.GetTimestamp();var brain=pawn.BotBrain;
        bool valid=!LeashAiGuard.Stopped&&!PluginFrameCosts.WindowEnded&&brain is{IsValid:true}
            &&intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount&&(intent.MoveRequested||intent.HoldOnly);
        // Native Position returns0 when its scene node is absent. That fallback
        // is not a physical pose we may use as a goal.
        bool poseKnown=pawn.BodyComponent?.SceneNode!=null;
        var self=poseKnown?OwnPosition(pawn):default;
        bool recentStructureDamage=GlobalVars.CurTime>=a.LastStructureDamage&&GlobalVars.CurTime-a.LastStructureDamage<=a.DangerProfile.IncomingMemorySeconds;
        bool threatOverride=a.DelegationThreatOverride||recentStructureDamage;
        // Current own-brain readback only. Cached/relative navigator coordinates
        // are UNKNOWN and cannot become a mismatched world-goal trigger.
        var ownership=ReadDelegationState(brain);
        var ownedVelocity=poseKnown?(Vector3?)pawn.AbsVelocity:null;
        PositionEstimate worldGoal=default; // ReadDelegationState marks navigator coordinates cached; freshness is not certified.
        var receipt=new DelegationNativeReceipt(ownership.Schedule!=null,ownership.Schedule=="SCHED_FORCED_GO",
            ownership.TaskIndex??-1,worldGoal,ownedVelocity??default,ownedVelocity.HasValue,ownership.Schedule=="SCHED_MOVE_WITHOUT_GOAL");
        bool activeRequestBefore=a.Delegation.HasActiveRequest;float sinceMoveBefore=a.Delegation.SecondsSinceMove(GlobalVars.CurTime);
        var order=a.Delegation.Update(a.Life,brain is{IsValid:true}?brain.EntityHandle:0,intent.Epoch,GlobalVars.TickCount,GlobalVars.CurTime,
            valid?self:default,intent.Stand,intent.MoveRequested,DelegationHoldExperiment,a.DelegationUrgentRevision,threatOverride,receipt);
        if(a.CommittedGoal.HasValue&&a.Delegation.IsCompleted(a.CommittedGoal.Value))a.CommittedGoal=default;
        _ = started; _ = activeRequestBefore; _ = sinceMoveBefore; _ = hotOrderCancelled; _ = scratch; LastDelegationBoundary=new{recentStructureDamage,threatOverride,order,cancelBeforeMove=order.CancelBeforeMove(threatOverride)}; LastIntent=intent; return true;
    }
}
