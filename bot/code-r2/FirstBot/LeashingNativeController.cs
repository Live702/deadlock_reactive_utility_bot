using MetaBot.Perception.Legacy;
using MetaBot.Movement.Legacy;
using System.Diagnostics;
using ActivityContext=MetaBot.Decision.Activities.ActivityContext;
using ActivityKind=MetaBot.Decision.Selection.ActivityKind;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Trace;
using MetaBot.Decision.Fixtures;
internal static partial class LeashingNativeController
{
    // n4: E escape credit scaled to real threat (n2 20:12 condition a). Default OFF; OFF keeps the reviewed E credit.
    internal static readonly bool DangerRealThreatEnabled=Environment.GetEnvironmentVariable("N5_DANGER_REAL_THREAT")=="1";
    internal static readonly bool Enabled=Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1";
    internal static readonly bool LaneTankedPushEnabled=Environment.GetEnvironmentVariable("N5_LANE_TANKED_PUSH")=="1";
    internal static readonly bool LaneEdgeWaveLineEnabled=Environment.GetEnvironmentVariable("N5_LANE_EDGE_WAVE_LINE")=="1";
    internal static readonly bool LaneTowerEdgeEnabled=Environment.GetEnvironmentVariable("N5_LANE_TOWER_EDGE")=="1";
    private const int ActivityTraceTermCount=LeashActivityScoring.TermCount+3; // Incoming structure damage and seen wind-up responses.
    private sealed class Actor
    {
        public int BaseAttackNextReceipt;
        internal readonly EndingState Ending=new();
        internal Bot.Utility.PhaseGatePolicy? PhasePolicy;internal Bot.Contracts.PhaseGateObservation? PhaseObservation;
        internal Bot.Contracts.PhaseGateDecision? PhaseDecision;internal readonly Bot.Utility.PhaseOfferSet<PhaseOffer> PhaseOffers=new();
        internal readonly Dictionary<ActivityKind,IActivity> PhaseActivities=[];internal int PhaseOptionCount=3;internal float NextPhaseReceipt;
        internal Bot.Utility.TargetChoicePolicy? ChoicePolicy;internal Bot.Perception.TargetChoiceThreatHistory? ChoiceThreats;internal uint ChoiceLegacyFocus,ChoiceLife;internal uint SightHoldHandle,SightHoldLife;internal int SightHoldTick=-1;internal long TargetSourceUtility,TargetSourceActivity,TargetSourceHeld,TargetSourceNativeFree,TargetSourceRune,TargetSourceSoul;internal int TargetSourceNextReceipt;
        internal uint Handle,Controller,Life=1;internal int Team,Lane;internal JsonDocument Profile;
        internal uint TradePrimaryWeapon;internal float TradeNominalShot,HeroCycleSeconds;internal Estimate HeroSelfPointScore;internal TradeState? Trade;internal bool TradeBulletVerified,TradeDpsVerified;
        internal readonly LeashScene Scene=new();internal readonly Belief Belief=new();internal readonly ActivityRunner Runner;
        internal readonly UtilitySelector Selector=new();internal readonly ParameterState Preview=new();
        internal readonly Dictionary<uint,ObservedEntity> Admitted=new(256);
        internal readonly Dictionary<uint,int> RoamingProducerRanks=new(12);
        internal readonly List<CBaseEntity> Candidates=new(256);internal readonly List<Combatant> Combatants=new(256);internal readonly List<LeashTarget> Targets=new(64);
        internal readonly List<LaneStructure> RetreatStructures=[];internal readonly List<uint> RetreatSelfAggro=[];internal float NextRetreatSafetyReceipt;
        internal float NextLaneEdgeReceipt;
        internal readonly Vector3[] Proposals=new Vector3[8];internal readonly PositionCandidate[] Positions=new PositionCandidate[10];internal readonly PositionScore[] PositionTrace=new PositionScore[10];internal int PositionCount=9; // slot 9: N5_GUARDIAN_RAISED_STAND only
        internal readonly float[] ActivityTerms=new float[32*ActivityTraceTermCount]; // schema IDs1001..1009
        internal readonly uint[] ActivityApproximate=new uint[32];
        internal readonly LeashHealthProfile HealthProfile;
        internal readonly StructureDangerProfile DangerProfile;
        internal readonly Bot.Utility.CommonGoalState UtilityGoals=new();internal readonly Bot.Contracts.BotId UtilityIdentity=new(++nextUtilityBotId);internal readonly Bot.Contracts.MatchId UtilityMatch=new(utilityMatchGeneration);internal ulong UtilityObservation,UtilityCompletionEvent;
        internal PositionEstimate CommittedGoal=>CommonCommittedGoal(this);internal bool WeaponRangeVerified;internal ulong AppliedUtilityUrgency;
        internal readonly float[] CommitmentCosts=new float[10];
        internal readonly BearingBuffer Bearings=new();
        internal readonly PositionNetProfile NetProfile;internal readonly HoldPositionHistory HoldHistory;internal bool SelfPoseKnown;
        internal bool SlamZoneThreat;internal readonly HotStoveProfile HotProfile;internal readonly HotStoveState HotStove;internal HotStoveView HotView;
        internal long HotDamageRecordCalls;
        internal bool HotPending,HotCancelNative;internal uint HotLife=1;internal int HotTriggerTick=-1,HotResponseTick=-1;
        internal readonly List<StructureHazard> StructureHazards=new(32);
        internal readonly Dictionary<uint,float> SeenStompUntil=new(),VisibleWalkerAt=new();
        internal readonly StructureDangerTerms[] DangerTerms=new StructureDangerTerms[10];
        internal float LastStructureDamage=float.NegativeInfinity,StructureRetreatBonus,StructureIncomingBonus,StructureWindupBonus;

        internal readonly UtilityWinnerSlot[] WinnerLabels=new UtilityWinnerSlot[32];
        internal readonly ScoredOption[] Options=new ScoredOption[32];internal readonly OptionAssessment[] OptionTrace=new OptionAssessment[32];
        internal float EndingNarrowReceiptAt;internal readonly LeashExecutionPort Port;internal readonly IActivity[] Activities;internal readonly CoupledMotor Motor;
        internal readonly ValveAimMotor? BAim;internal bool BHero;internal Vector3? BOrigin;internal float BEyeHeight,BSeenAt=-1000,BLastShot=-1000,BNextReceipt;internal int BCapacity;internal uint BOriginFocus,BDirtyFocus;internal float ThroughEnemyRerankAt;internal float WeaponCycleSeconds;internal PhaseOffer? LastPhaseOffer;internal uint LastPhaseLife;internal float LastPhaseSeenAt=-1000,LastPhaseScore;internal float NextOpenSetReceipt;internal int OpenSetGraces,EscapeZeroRemoved;internal bool LastPhaseGraced;internal float PressureRealPlanReceiptAt,SwitchCostReceiptAt;internal readonly Dictionary<uint,(Vector3 Position,Bot.Perception.TowerDamageLimit Limit)> TowerFireLimits=new();internal uint FightContactLostTarget;internal float FightContactLostAt=-1000;internal string? BReload;
        internal NativeMovementOrder NativeOrder,NativeFacingOrder;
        internal readonly MetaBot.Movement.Legacy.HoldDeliveryState HoldDelivery=new();
        internal long HoldLastRetaskAttempts;internal ulong HoldLastEdge,HoldCancelledEdge;internal bool HoldLastRequested;internal int HoldReceiptTick=-64;
        internal bool PendingIntervalCancellation;internal uint PendingCancellationLife,PendingCancellationBrain;
        internal long CommonCancellationDeferred,CommonCancellationDrained,CommonCancellationDropped;
        internal int CommonStopReturnedTick=-1;internal ulong CommonStopReturnedInterval;
        internal readonly MetaBot.Movement.Legacy.OwnArrivalFreshness OwnArrivalFreshness=new(),OwnArrivalCommandFreshness=new();
        internal int OwnArrivalLifeStartedTick;
        internal bool OwnArrivalInhibited;internal int OwnArrivalObservedTick=-1;
        internal bool OwnRouteNullShortLeg,OwnNullLegDelegated;internal uint OwnNullLegLife;internal ulong OwnNullLegEpoch;internal int OwnNullLegFrame=-1;
        internal uint OwnArrivalIntentLife,OwnArrivalLeaseLife;internal ulong OwnArrivalLeaseEpoch;
        internal float OwnArrivalVerticalOffset;internal float NextOwnArrivalDiagnostic,NextOwnArrivalAttemptDiagnostic;
        internal bool OwnArrivalLastInhibited,OwnArrivalLastReleased;
        internal long OwnArrivalAttemptUnknown;
        internal long OwnArrivalAttemptObservations,OwnArrivalJumpAttempts,OwnArrivalMantleAttempts,OwnArrivalInnate1Attempts;
        internal ulong OwnArrivalLastAttemptBits;
        internal readonly GoalDelegationAdapter Delegation=new(){ArriveRelease=MetaBot.ReplicaControlFlag.ArriveRelease,SameGoalNoResend=MetaBot.ReplicaControlFlag.SameGoalNoResend,GoalSnap=MetaBot.ReplicaControlFlag.GoalNavSnap?(g=>Nav.GetNearestPoint(g,maxDistance:500,hull:0)):null};internal float NextDelegationReadback;
        internal ulong DelegationUrgentRevision=>UtilityGoals.UrgentRevision;internal long DelegationMoveRequests,DelegationStopRequests;internal float DelegationMeasuredAt=-1;internal NavSnapProbe? SnapProbe;
        internal bool DelegationThreatOverride=>UtilityGoals.ThreatOverride;
        internal LeashMovementExecutor Executor;
        internal readonly LegacyPerceptionFacade Perception=new();
        internal Vector2 NativeWorldMove;internal bool CurseEscapeOwned;internal int NativeAdmissionTick=-1;internal uint NativeChosen;internal bool NativeHeld;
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
        internal bool SustainedPressureCommit,SustainedHealthRetreatSuppressed;internal uint SustainedHeroDamager,SustainedHeroDamageLife;internal float SustainedHeroDamageAt=float.NegativeInfinity;internal Bot.Contracts.AbilityUseIntent? AbilityIntent;internal bool WavePush;internal float NextPushReceipt;internal PositionEstimate OwnGuardian,EnemyGuardian,Wave,Home;internal Estimate Front;internal float Range=1100,Dps=80,Bullet=20;internal bool WeaponBound;
        internal Actor(JsonDocument profile,uint handle,string faultPath)
        {
            Profile=profile;Handle=handle;Scene.Actor=handle;var root=profile.RootElement;
            float Read(string key)=>root.GetProperty(key).GetSingle();
            var tw=root.GetProperty("targets");Scene.TargetWeights=new(tw.GetProperty("minion").GetSingle(),tw.GetProperty("tower").GetSingle(),tw.GetProperty("hero").GetSingle(),tw.GetProperty("lastHit").GetSingle(),tw.GetProperty("distancePenalty").GetSingle());
            Scene.TargetUtility=TargetUtilityProfile.Read(root.GetProperty("targetUtility"));
            HealthProfile=LeashHealthProfile.Read(root.GetProperty("activityHealth"));
            DangerProfile=StructureDangerProfile.Read(root.GetProperty("structureDanger"));
            NetProfile=PositionNetProfile.Read(root.GetProperty("positionNet"));HoldHistory=new(NetProfile);
            HotProfile=HotStoveProfile.Read(root.GetProperty("hotStove"));HotStove=new(HotProfile,HotStoveDpsReleaseEnabled);
            LinearParameterModel[] models=[new(LeashParameterSpecs.Standoff,Read("standoff"),0,0,0),new(LeashParameterSpecs.StepForwardDepth,Read("stepForwardDepth"),0,0,0),new(LeashParameterSpecs.Aggression,Read("aggression"),0,0,0),new(LeashParameterSpecs.DamageBudget(Read("damageOverrunScale")),0,0,0,Read("damageBudgetFraction"))];
            Port=new(Scene,models);Activities=[new LanePresence(Port),new PressureStructure(Port),new RetreatHeal(Port)];Runner=new(new ActivityFaultJournal(faultPath));
            using var bytes=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(root.GetProperty("motor").GetRawText()));Motor=new(MotorProfile.Read(bytes),handle);
            BAim=BAimEnabled?new(BAimProfile,handle):null;
        }
    }
    private static readonly Dictionary<uint,Actor> Actors=new();
    // The movement executor this actor runs on, null when the actor is not registered (N5_REPLICA_CONTROL order row: applied or computed only).
    internal static MetaBot.Decision.Fixtures.LeashMovementExecutor? ExecutorOf(uint handle)=>Actors.TryGetValue(handle,out var a)?a.Executor:null;
    // The seated-actors receipt: every registered actor's team and executor, and how many run on Delegation.
    internal static (int Delegation,string[] Seated) SeatedReceipt()
    {
        var rows=Actors.Values.Select(a=>a.Handle+":t"+a.Team+":l"+a.Lane+":"+a.Executor).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        return (Actors.Values.Count(a=>a.Executor==MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation),rows);
    }
    private static readonly Dictionary<uint,(int Team,int Lane,uint Life)> Controllers=new();private static readonly WorkScheduler Scheduler=new(LeashingFixture.M1?12:6);
    private static DecisionTraceWriter? Trace;private static string TracePath="";private static long Started;private static ulong Receipt;private static int PumpTick=-1;
    internal static void Register(CCitadelPlayerPawn pawn,int lane)
    {
        if(Actors.ContainsKey(pawn.EntityHandle))return;
        string name=LeashingFixture.PersonaForTeam(pawn.TeamNum);
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona."+name)??throw new InvalidOperationException("Missing persona");
        TracePath=Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE")??throw new InvalidOperationException("Leash trace path required");
        Trace??=new(new NativeDecisionTraceSink(TracePath));Started=Started==0?Stopwatch.GetTimestamp():Started;
        var executor=LeashingFixture.ExecutorForTeam(pawn.TeamNum,MetaBot.ReplicaControlFlag.Enabled?Bot.Utility.ValveReplica.ReplicaSeating.Team2Executor(Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")):Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")??"ours",Environment.GetEnvironmentVariable("N5_LEASH_TEAM3_EXECUTOR")??"valve");
        if(executor==LeashMovementExecutor.Delegation&&!LeashAiGuard.NativeAim)throw new InvalidOperationException("Delegation requires labelled native-aim research mode");
        var actor=new Actor(JsonDocument.Parse(input),pawn.EntityHandle,TracePath+".faults.jsonl"){Team=pawn.TeamNum,Lane=lane,NextPlan=GlobalVars.CurTime+Actors.Count/32f,
            Executor=executor,
            Home=PositionEstimate.From(new LeashingSeat(pawn.TeamNum,lane).BirthPoint,SourceId.PublicMap)};actor.Controller=pawn.Controller?.EntityHandle??0;
        string loadedPersona=actor.Profile.RootElement.GetProperty("name").GetString()??throw new InvalidOperationException("Missing embedded persona name");
        if(name!="leash-"+loadedPersona)throw new InvalidOperationException("Loaded persona does not match selected resource");
        if(Controllers.TryGetValue(actor.Controller,out var prior))actor.Life=prior.Life+1;
        Controllers[actor.Controller]=(actor.Team,lane,actor.Life);Actors.Add(pawn.EntityHandle,actor);
        ArmWalkerDamageEvidence(actor);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_PERSONA_LOADED",new{actor=actor.Handle,life=actor.Life,team=actor.Team,lane,resource=name,loadedPersona,executor=actor.Executor.ToString(),source="actual parsed embedded profile; Register uses fixture resolver"});
        FixtureBotDisplayNames.Apply(pawn,new(actor.Team,lane),actor.Executor,loadedPersona);
        EmitStructureProfile(actor);
        EvidenceJournalWorker.EnqueueDiagnostic("N5_POSITION_VALUE_PROFILE",new{actor=actor.Handle,life=actor.Life,executor=actor.Executor.ToString(),appliesTo="delegation only; comparator unchanged",profile=actor.Profile.RootElement.GetProperty("positionNet").Clone()});
        Console.WriteLine("N5_LEASH_REGISTER "+JsonSerializer.Serialize(new{actor.Handle,actor.Team,actor.Lane,persona=name,executor=actor.Executor.ToString(),hero="existing Infernus fixture",nativeAI=Bots.AiEnabled,
            movementMechanism=actor.Executor==LeashMovementExecutor.Delegation?"delegation adapter: Valve movement executor driven by our goals":"existing comparator",
            scope=LeashAiGuard.NativeAim?"USER-approved native-perception research/F17 exception; native aim/fire; utility goals; native actions observed":"USER leashing; custom aim/fire"}));
    }
    internal static bool TryControllerLane(uint controller,out int lane)
    {if(Controllers.TryGetValue(controller,out var known)){lane=known.Lane;return true;}lane=0;return false;}
    internal static void Deleted(uint handle)
    {
        if(Actors.Remove(handle,out var actor)){CloseWalkerDamageEvidence(actor,"removed");EndNullLegDelegation(actor,"Deleted");actor.Runner.Yield(Context(actor));Scheduler.Remove(handle);actor.Profile.Dispose();}
        Controllers.Remove(handle);
    }
    internal static void Reset()
    {ResetTowerTradeEpoch();foreach(var actor in Actors.Values){Scheduler.Remove(actor.Handle);actor.Profile.Dispose();}Actors.Clear();Controllers.Clear();utilityMatchGeneration=checked(utilityMatchGeneration+1);Trace=null;Started=0;PumpTick=-1;NativeLethals.Clear();ConfirmTick=-1;LeashAiGuard.Reset();}
    private static Estimate K(float x)=>Estimate.From(x,SourceId.OwnNative);
    private static Estimate Prior(float x,float fraction=.25f)=>Estimate.From(x,SourceId.DeveloperPrior,MathF.Abs(x)*fraction,estimated:true);
    private static PositionEstimate OwnPosition(CCitadelPlayerPawn p)=>PositionEstimate.From(p.Position,SourceId.OwnNative);
    private static ActivityContext Context(Actor a)=>new(a.Handle,GlobalVars.TickCount,GlobalVars.CurTime,0,new(a.Activity,a.Focus,0),Channel.None);
    internal static void Pump()
    {
        if(!Enabled||!GlobalVars.IsValid||PumpTick==GlobalVars.TickCount)return;PumpTick=GlobalVars.TickCount;PerfStages.MaybeEmit();
        if(Bots.AiEnabled&&!LeashAiGuard.NativeAim){foreach(var a in Actors.Values)a.Runner.Yield(Context(a));return;}
        foreach(var a in Actors.Values)
        {
            FlushBearing(a);
            var current=CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Handle);
            if(current is{IsValid:true}&&!current.IsAlive&&a.WasAlive){EndNullLegDelegation(a,"Death");Emit(a,TraceRowType.Death,[],reason:0);a.WasAlive=false;a.Runner.Yield(Context(a));}
            if(current is{IsValid:true,IsAlive:true}&&!a.WasAlive){a.WasAlive=true;a.Life++;Controllers[a.Controller]=(a.Team,a.Lane,a.Life);}
            if(GlobalVars.CurTime>=a.NextPlan){Scheduler.MarkDirty(a.Handle,DirtyReason.Scheduled,GlobalVars.TickCount);a.NextPlan=GlobalVars.CurTime+.2f;}
        }
        if(Scheduler.TryRun(GlobalVars.TickCount,true,out var work)&&Actors.TryGetValue(work.Actor,out var actor))
        {
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(actor.Handle);
            if(pawn is{IsValid:true,IsAlive:true}&&BotOwnership.IsInitialized(actor.Handle))try{long at=Stopwatch.GetTimestamp();Plan(actor,pawn);actor.LastPlanMs=Stopwatch.GetElapsedTime(at).TotalMilliseconds;}catch(Exception error){EvidenceJournalWorker.Invalidate("leash plan: "+error.GetType().Name);actor.Follower=null;}
        }
    }
    private static void Own(Actor a,CCitadelPlayerPawn pawn)
    {
        BeginCommonUtility(a);
        if(a.HotLife!=a.Life){a.HotLife=a.Life;a.HotStove.Clear();if(HotStoveDpsReleaseEnabled)a.HotView=default;a.HotPending=a.HotCancelNative=false;a.HotTriggerTick=a.HotResponseTick=-1;}
        a.HotView=ReadHotStove(a,GlobalVars.CurTime,pawn.GetMaxHealth());
        SetDelegatedThreatOverride(a.Handle,a.HotView.Active);
        a.SelfPoseKnown=pawn.BodyComponent?.SceneNode!=null&&PositionEstimate.Finite(pawn.Position);
        if(a.SelfPoseKnown)a.HoldHistory.Observe(a.Life,pawn.Position,GlobalVars.CurTime);
        a.Scene.Tick=GlobalVars.TickCount;a.Scene.Alive=pawn.IsAlive;a.Scene.Self=OwnPosition(pawn);a.Scene.Health=K(pawn.Health);a.Scene.MaximumHealth=K(pawn.GetMaxHealth());
        // Perf (behaviour-neutral): the weapon slot is only read until the weapon is bound (its only use).
        var primary=a.WeaponBound?null:pawn.AbilityComponent?.GetAbilityBySlot(EAbilitySlot.WeaponPrimary);
        if(!a.WeaponBound&&primary is{IsValid:true}&&primary.Schema is Schema.CCitadel_Ability_PrimaryWeapon weapon&&weapon.VData is{} data)
            foreach(var pair in data.m_mapWeaponInfos)if(pair.Key=="primary")
            {var w=pair.Value;if(float.IsFinite(w.m_flRange)&&w.m_flRange>0){a.Range=w.m_flRange;a.WeaponRangeVerified=true;}if(float.IsFinite(w.m_flBulletDamage)&&w.m_flBulletDamage>0){a.Bullet=w.m_flBulletDamage;if(TradeCaptureEnabled)a.TradeBulletVerified=true;}if(w.m_flCycleTime>0){a.WeaponCycleSeconds=w.m_flCycleTime;a.Dps=a.Bullet*Math.Max(1,w.m_iBullets)/w.m_flCycleTime;if(TradeCaptureEnabled)a.TradeDpsVerified=true;}if(ProjectedTowerKillEnabled||HeroFinisherAdmission.Enabled){a.TradePrimaryWeapon=primary.EntityHandle;a.TradeNominalShot=a.Bullet*Math.Max(1,w.m_iBullets);if(HeroFinisherAdmission.Enabled)a.HeroCycleSeconds=w.m_flCycleTime;}a.WeaponBound=true;break;}
        ObserveCommonGoalCompletion(a);
        a.Scene.WeaponDamage=Prior(a.Bullet);
    }
    private static void Plan(Actor a,CCitadelPlayerPawn pawn)
    {
        long perf=PerfStages.Start();
        Own(a,pawn);PerfStages.Mark(PerfStages.Stage.Own,ref perf);a.Candidates.Clear();Vector3 self=pawn.Position;
        bool endingCandidatesOpen=EndingCandidateScope.Open(EndingContentEnabled,a.PhaseDecision);
        foreach(int category in EndingCandidateScope.Select<int>(EndingContentEnabled,a.PhaseDecision,OrdinarySensingCategories,EndingSensingCategories))
            foreach(var e in NativeCandidateInventory.For(category))if(e.IsValid&&e.EntityHandle!=a.Handle&&(category is NativeCandidateInventory.Guardian or NativeCandidateInventory.Walker||endingCandidatesOpen&&category is NativeCandidateInventory.Barrack or NativeCandidateInventory.Building or NativeCandidateInventory.Patron or NativeCandidateInventory.MidBoss||e.TeamNum==a.Team||Vector3.DistanceSquared(self,e.Position)<=2500*2500))a.Candidates.Add(e);
        AddRoamingProducerCandidates(a,self);AddRuneProducerCandidates(a,self);
        // Producer scheduling only: spend bounded sensing slots on nearest possible enemies
        // before optional public-structure enrichment. Ordering grants no policy knowledge.
        // Perf (behaviour-neutral): the same total order as before, but each candidate's group, neutral flag, roaming
        // rank and distance are read ONCE (native TeamNum/Schema/Position calls) instead of in every comparison.
        // Array.Sort and List.Sort share one introsort, so identical comparisons give the identical permutation.
        bool roamSort=RoamingOptionsEnabled||SideCampsEnabled;
        var sortKeys=new (int Group,bool Neutral,int Rank,float Distance,uint Handle,CBaseEntity Entity)[a.Candidates.Count];
        for(int k=0;k<sortKeys.Length;k++)
        {
            var e=a.Candidates[k];var schema=e.Schema;bool neutral=schema is Schema.CNPC_TrooperNeutral;
            int group=e.TeamNum==a.Team?(roamSort?3:2):schema is Schema.CNPC_TrooperBoss or Schema.CNPC_Boss_Tier2?1:roamSort&&neutral?2:0;
            sortKeys[k]=(group,neutral,roamSort&&neutral?a.RoamingProducerRanks.GetValueOrDefault(e.EntityHandle):0,Vector3.DistanceSquared(self,e.Position),e.EntityHandle,e);
        }
        Array.Sort(sortKeys,(x,y)=>{
            int c=x.Group.CompareTo(y.Group);if(c!=0)return c;
            if(roamSort&&x.Neutral&&y.Neutral){c=x.Rank.CompareTo(y.Rank);if(c!=0)return c;}
            c=x.Distance.CompareTo(y.Distance);return c!=0?c:x.Handle.CompareTo(y.Handle);});
        for(int k=0;k<sortKeys.Length;k++)a.Candidates[k]=sortKeys[k].Entity;
        PrioritizeCampSensing(a);
        PrioritizeSustainedStructureSensing(a,self);
        PrioritizeEndingSensing(a,self);
        PerfStages.Mark(PerfStages.Stage.Candidates,ref perf);
        var frame=PolicyPerception.Capture(pawn,a.Candidates,"leash-plan");PerfStages.Mark(PerfStages.Stage.Capture,ref perf);var ownState=new OwnState(a.Scene.Health,a.Scene.MaximumHealth,default,default,default,Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth));
        var lease=a.Belief.Capture(frame,GlobalVars.TickCount,ownState);if(!lease.TryEntities(GlobalVars.TickCount,out var facts))return;
        var lane=LaneGeometryCatalog.Current[a.Lane];a.Front=default;a.FrontObservedTick=-1;a.FrontAuditId=0;a.Wave=default;a.Combatants.Clear();a.Targets.Clear();
        var admittedTroops=LanePositioning.Troops(frame);var grounded=WaveFrontDefinition.Grounded(admittedTroops,ApprovedGroundMovement.ClassifierReference).ToArray();var groundedHandles=grounded.Select(t=>t.Handle).ToHashSet();float front=float.NegativeInfinity;
        foreach(var t in grounded)if(t.Team==a.Team&&t.Lane==a.Lane)
        {float troopProgress=lane.ProjectXY(t.Position,a.Team).Progress;if(troopProgress>front){front=troopProgress;a.Wave=PositionEstimate.From(t.Position,SourceId.Admission);}}
        if(float.IsFinite(front)){a.Front=Estimate.From(front,SourceId.Admission);a.FrontObservedTick=GlobalVars.TickCount;a.FrontObservedTime=frame.Time;a.FrontAuditId=frame.AuditId;}
        foreach(var e in frame.AdmittedEntities)if(e.Kind=="Structure"&&e.Lane==a.Lane&&e.StructureRole=="guardian")
        {if(e.Team==a.Team)a.OwnGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);else a.EnemyGuardian=PositionEstimate.From(e.Position,SourceId.PublicMap);}
        a.NativeAdmissionTick=-1;
        a.Admitted.Clear();foreach(var e in frame.AdmittedEntities)a.Admitted[e.Handle]=e;SnapshotTowerFireLimits(a);
        // Think step, plain data for usercmd time: the tower range gate (above), the tower-aggro escape, and the curse-wave
        // tick. (B14, run 125: these two calls had been appended INSIDE the preceding // comment and never ran.)
        SnapshotTowerAggro(a);
        if(CurseWaveEmergencyEnabled)TickCurseWaves();
        PerfStages.Mark(PerfStages.Stage.Belief,ref perf);
        RefreshStructureHazards(a,frame,pawn);SnapshotLaningPlay(a,frame,self); // FIX F: plain-data copy inside the lease
        ObserveReentryGates(a,grounded);
        foreach(ref readonly var fact in facts)
        {
            if(!fact.Position.HasValue||fact.Alive.TryValue(out float alive)&&alive==0)continue;
            var original=a.Admitted[fact.Handle];
            bool tower=fact.Kind==EntityKind.Structure||endingCandidatesOpen&&fact.Kind==EntityKind.Neutral&&original.Fields.HasFlag(PolicyField.StructureIdentity)&&original.StructureRole=="mid-boss",hero=fact.Kind==EntityKind.Hero,trooper=fact.Kind==EntityKind.Trooper;
            if(!tower&&!hero&&!trooper)continue;if(trooper&&fact.Team==a.Team&&!groundedHandles.Contains(fact.Handle))continue;if(tower&&original.StructureRole!="guardian"&&!(SustainedStructureFireEnabled&&original.StructureRole=="walker")&&!(endingCandidatesOpen&&original.StructureRole is "barrack" or "shrine" or "patron" or "mid-boss"))continue;
            float dps=tower?(EndingContentEnabled&&original.StructureRole=="shrine"?0:116):hero?a.Dps:25*(fact.Team!=a.Team?Bot.Utility.LaningPlayPolicy.TrooperDpsScale(DangerOptionSpecificEnabled,Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float trooperHp)?trooperHp:float.NaN):1), // FIX E: trooper danger barely counts above ~3% HP
                  range=tower?MathF.Max(1300,MathF.Max(original.StructureRange??0,StructureSafetyObserver.RuntimeGuardianRange()??0))+100:hero?a.Range:700;
            bool targetAdmitted=original.Fields.HasFlag(PolicyField.VisibleStructureTarget);
            bool? tanked=targetAdmitted?original.StructureTankedByFriendly:null,targetsSelf=targetAdmitted?original.StructureTargetsSelf:null;
            Estimate targetProbability=tower?tanked==true?K(0):targetsSelf==true?K(1):Prior(1,.5f):Prior(1,.25f); // conservative untanked guardian exposure prior; public range/DPS never become zero when aggro is withheld
            Estimate health=fact.Health.HasValue?fact.Health:fact.HealthFraction.TryValue(out float fraction)?Estimate.From(fraction*1000,SourceId.Assessment,fact.HealthFraction.Spread*1000,age:fact.HealthFraction.Age,estimated:true):Prior(hero?1000:200,.5f);
            a.Combatants.Add(new(fact.Handle,fact.Team,fact.Position,health,Prior(dps),Prior(range,.1f),hero?default:Estimate.From(1,SourceId.Admission),targetProbability));
            if(fact.Team!=a.Team&&a.Targets.Count<64&&PerceptionRange.InRange(pawn.EyePosition,fact.Position.Value,TeamKnowledge.ObserverRange))
            {
                Estimate tank=tower?tanked==true?K(1):targetsSelf==true?K(0):default:default;
                var ttk=hero?Fields.RelativeTtk(a.Scene.Health,Prior(a.Dps),health,Prior(dps)):default;
                if(LeashTargetProducer.Create(tower&&fact.Kind==EntityKind.Neutral?fact with{Kind=EntityKind.Structure}:fact,a.Team,PerceptionRange.ObserveTarget(pawn.EyePosition,fact.Position.Value,TeamKnowledge.ObserverRange,a.Range),GlobalVars.TickCount,tank,ttk) is{} candidate)
                {
                    // n8 20:37: a Guardian/Walker only counts as in fire range where its native gate lets our damage land.
                    string? towerRole=tower&&original.Fields.HasFlag(PolicyField.StructureIdentity)?original.StructureRole:null;
                    if(towerRole is "guardian" or "walker"&&candidate.InPrimaryRange&&!Bot.Perception.SustainedFireGeometry.FireAdmitted(TowerLimitFor(fact.Handle,towerRole),World(pawn.Position),World(fact.Position.Value)))candidate=candidate with{InPrimaryRange=false};
                    a.Targets.Add(candidate);
                }
            }
        }
        a.Scene.SetTargets(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Targets));
        PerfStages.Mark(PerfStages.Stage.Hazards,ref perf);
        RefreshHotStove(a,pawn);
        var currentField=Fields.At(self,a.Team,System.Runtime.InteropServices.CollectionsMarshal.AsSpan(a.Combatants),1,500);
        a.Scene.Threat=currentField.UnknownThreats==0?currentField.ExpectedDamage:default; // partial admitted sums are not complete exposure
        var p=a.Profile.RootElement;float standoff=p.GetProperty("standoff").GetSingle();
        var behind=PositionAttractors.BehindFront(lane,a.Team,a.Front,K(standoff));
        if(behind.HasValue&&a.Wave.HasValue)behind=behind with {Value=new Vector3(behind.Value.X,behind.Value.Y,a.Wave.Value.Z)}; // admitted ground-wave level, not fitted transport height
        bool push=LanePushEligible(a,frame,pawn);
        if(push)behind=PositionAttractors.BehindFront(lane,a.Team,a.Front,K(Bot.Utility.LanePushPolicy.WaveStandoff));
        if(push&&behind.HasValue&&a.Wave.HasValue)behind=behind with{Value=new Vector3(behind.Value.X,behind.Value.Y,a.Wave.Value.Z)};
        a.WavePush=push;
        PositionEstimate reference=behind.HasValue?behind:PositionAttractors.BehindGuardian(lane,a.Team,a.OwnGuardian,K(standoff));
        if(!reference.HasValue)reference=a.Scene.Self;
        Estimate progress=behind.HasValue?Estimate.From(lane.ProjectXY(behind.Value,a.Team).Progress,SourceId.Assessment):default;
        // N5_LANE_TOWER_EDGE: stand at the edge of an untanked enemy tower's range, never inside it (one tank fact).
        if(LaneTowerEdgeEnabled&&behind.HasValue&&progress.TryValue(out float rawProgress))
        {
            Span<(Vector3,bool,bool)> towers=stackalloc (Vector3,bool,bool)[Math.Min(a.StructureHazards.Count,16)];int tn=0;
            foreach(var hz in a.StructureHazards){if(tn>=towers.Length)break;towers[tn++]=(hz.Position,hz.Walker,hz.Tanked);}
            float clamped=Bot.Utility.LaneTowerEdge.Clamp(rawProgress,x=>lane.AtProgress(x,a.Team),towers[..tn]);
            if(clamped<rawProgress)
            {
                var edge=lane.AtProgress(clamped,a.Team);if(a.Wave.HasValue)edge.Z=a.Wave.Value.Z;
                // B N5_LANE_EDGE_WAVE_LINE: with our wave within 1,300 u of the untanked tower, stand on the tower->wave line.
                if(LaneEdgeWaveLineEnabled&&WaveLineEdge(a,frame) is{} onLine)edge=onLine;
                reference=PositionEstimate.From(edge,SourceId.Assessment,estimated:true);progress=Estimate.From(clamped,SourceId.Assessment);
                if(GlobalVars.CurTime>=a.NextLaneEdgeReceipt){a.NextLaneEdgeReceipt=GlobalVars.CurTime+1;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_LANE_TOWER_EDGE",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,lane=a.Lane,rawProgress,clamped,moved=rawProgress-clamped,
                        towers=tn,edge=new{edge.X,edge.Y,edge.Z},scope="lane reference moved back to the edge of an untanked enemy tower's player range + 100 u (one tank fact)"});}
            }
        }
        // N5_LANE_TANKED_PUSH: play under our wave at a tanked enemy tower on our lane (one tank fact; candidate set only).
        if(LaneTankedPushEnabled&&TankedPushStand(a,self) is{} tankedStand)
        {
            reference=PositionEstimate.From(tankedStand,SourceId.Assessment,estimated:true);progress=Estimate.From(lane.ProjectXY(tankedStand,a.Team).Progress,SourceId.Assessment);
        }
        PositionAttractors.LaneCandidates(lane,a.Team,progress,self,200,a.Proposals);
        AddStructureEscapeProposals(a,self);AddHotStoveEscapeProposals(a,self);
        PerfStages.Mark(PerfStages.Stage.HotStoveFields,ref perf);
        PreparePoints(a,pawn);PerfStages.Mark(PerfStages.Stage.PreparePoints,ref perf);a.Scene.LanePoint=ChoosePoint(a,pawn,reference);
        if(HeroFinisherAdmission.Enabled)a.HeroSelfPointScore=a.Positions[0].Point.HasValue&&a.Scene.Self.HasValue&&Vector3.Distance(a.Positions[0].Point.Value,a.Scene.Self.Value)<=25?a.PositionTrace[0].Score:default;
        a.Scene.TowerPoint=ChoosePoint(a,pawn,a.EnemyGuardian.HasValue?a.EnemyGuardian:reference,purpose:1);
        float hp=Estimate.Divide(a.Scene.Health,a.Scene.MaximumHealth).TryValue(out float h)?h:0;
        a.Scene.RetreatPoint=ChoosePoint(a,pawn,a.Home.HasValue?a.Home:a.OwnGuardian.HasValue?a.OwnGuardian:a.Scene.Self,(1-hp)*(1-hp),purpose:2);
        ReceiptGuardianStand(a);
        PerfStages.Mark(PerfStages.Stage.ChoosePoints,ref perf);
        Bot.Contracts.TowerTradeDecision? trade=TradeCaptureEnabled?PrepareTowerTrade(a,frame,pawn.EyePosition,groundedHandles):null;PerfStages.Mark(PerfStages.Stage.TowerTrade,ref perf);
        if(!TowerTradeEnabled)trade=null;
        RefreshPhaseGate(a,pawn,frame);CaptureZiplineSafety(a,frame);PerfStages.Mark(PerfStages.Stage.PhaseGate,ref perf);
        CollectSustainedPressure(a,pawn,frame,grounded);PerfStages.Mark(PerfStages.Stage.Sustained,ref perf);
        var choices=new[]{ActivityKind.LanePresence,ActivityKind.PressureStructure,ActivityKind.RetreatHeal};
        // Health affects desirability and exposure cost, never candidate eligibility.
        for(int i=0;i<3;i++)
        {
            var point=i==0?a.Scene.LanePoint:i==1?a.Scene.TowerPoint:a.Scene.RetreatPoint;
            float value=point.Score.TryValue(out float v)?v:0;
            var target=LeashTargetSelection.Choose(a.Scene,choices[i]);
            EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_UTILITY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,decision=a.Decision+1,activity=choices[i].ToString(),option=target.HasTarget?"Entity":"NoOverride",chosen=target.HasTarget?target.Target.Handle:0,utility=target.Score,runnerUp=target.RunnerUpTarget,runnerUpUtility=target.RunnerUpScore,eligible=target.EligibleTargets,scope=TargetChoiceEnabled?"legacy activity-scoring target only; executed focus in N5_TARGET_CHOICE and Context":"planning-admitted target argmax including neutral native-free0; not fire or hit proof"});
            // Target utility ranks shots; an unattractive distant shot is not a tax on walking to lane.
            float opportunity=i==1&&trade is null&&target.HasTarget&&target.Target.InPrimaryRange?target.Score:0; // Pressure only; local target ranking/fire remains unchanged
            var score=LeashActivityScoring.Score(value,opportunity,i==1&&a.Activity==ActivityKind.PressureStructure?a.Port.OverBudgetCost:K(0),
                a.Scene.Health,a.Scene.MaximumHealth,OptionThreat(a,point),a.HealthProfile,new(choices[i],target.HasTarget?target.Target.Handle:0,0),
                a.Runner.Running?new(a.Activity,TargetChoiceEnabled?a.ChoiceLegacyFocus:a.Focus,0):null,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,LeashActivityScoring.TermCount),out a.ActivityApproximate[i]);
            if(i==0&&HeroFinisherAdmission.Enabled&&a.Scene.HeroFinisherOverrideEnabled&&a.Trade?.HeroDecision is{Target.HasValue:true} hero)
                score=TowerTradeCompatibility.PressureScore(true,hero,score);
            if(i==1&&trade is not null)
            {
                float before=score.TryValue(out float commonValue)?commonValue:0;
                score=TowerTradeCompatibility.PressureScore(true,trade,score);
                if(score.TryValue(out float calibrated))a.ActivityTerms[i*ActivityTraceTermCount+2]=calibrated-before;
                a.ActivityApproximate[i]|=1u<<2;
                // F7 (N5_ONE_VALUE_UNIT; n2 23:12): while our wave tanks this tower (n6's TankWindow), the pressure value is
                // the shared one-unit split-push value; otherwise the trade term above stands unchanged.
                if(OneValueUnitEnabled&&TowerPressureOneValue(a,frame,trade,point) is{} f7)
                {
                    score=Estimate.From(before+f7,SourceId.Utility,score.Spread,score.Age,estimated:true);
                    a.ActivityTerms[i*ActivityTraceTermCount+2]=f7;
                }
                score=ScoreHotStoveResponse(a,i,score);
            }
            else score=ScoreHotStoveResponse(a,i,ScoreStructureResponse(a,i,score));
            if(i==2&&DangerOptionSpecificEnabled&&point.Point.HasValue&&score.TryValue(out float retreatScore))
            {
                // FIX E: retreat escapes the shared destination penalty and is credited with the danger it leaves.
                float escape=DangerRealThreatEnabled
                    // n2 20:12 (a): credit = real threat avoided (expected damage over N s / HP), not structure-danger units.
                    ?Bot.Utility.LaningPlayPolicy.RealThreatEscapeCredit(a.HealthProfile.ThreatWeight,a.Scene.Threat.TryValue(out float selfThreat)?selfThreat:null,
                        OptionThreat(a,point).TryValue(out float destThreat)?destThreat:null,a.Scene.Health.TryValue(out float ownHealth)?ownHealth:float.NaN,
                        a.DangerProfile.IncomingMemorySeconds,a.HealthProfile.UnknownThreatFraction)
                    :Bot.Utility.LaningPlayPolicy.EscapeAdjustment(true,ScoreStructurePoint(a,self,self).Total,ScoreStructurePoint(a,self,point.Point.Value).Total);
                // n2 20:21 (iii): Escape's value = health bonus + threat avoided; no position utility above the 30% floor (rail 1).
                float positionCredit=DangerRealThreatEnabled&&!Bot.Utility.DangerRealThreatPolicy.KeepsRetreatPositionUtility(OwnHealthFraction(a))?a.ActivityTerms[i*ActivityTraceTermCount]:0;
                score=Estimate.From(retreatScore+escape-positionCredit,SourceId.Utility,score.Spread,score.Age,estimated:true);
                a.ActivityTerms[i*ActivityTraceTermCount+7]+=escape;a.ActivityTerms[i*ActivityTraceTermCount]-=positionCredit;
            }
            if(i==1&&a.WavePush&&trade is{Target.HasValue:true}&&a.Scene.PressureOverrideTarget!=0&&
                a.Admitted.TryGetValue(a.Scene.PressureOverrideTarget,out var pressureTarget)&&
                pressureTarget.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&pressureTarget.StructureTankedByFriendly==true&&score.TryValue(out float pressureScore))
            {
                float bonus=Bot.Utility.LanePushPolicy.PressureBonus(true,true,true);
                score=Estimate.From(pressureScore+bonus,SourceId.Utility,score.Spread,score.Age,estimated:true);
                a.ActivityTerms[i*ActivityTraceTermCount+2]+=bonus;
            }
            // N5_PRESSURE_NEEDS_TARGET (run 117: 3,960 of 3,997 TankSupportedTower-labelled winners were this legacy option with
            // target 0; they walked to the positional standoff, >2,500 u from the tower in 54/56 samples, and never fired;
            // towers took 8 HP in 10 min). A pressure option with no structure target delivers no structure damage, so it is
            // unscored and the targeted sustained TankSupportedTower plan or the next real option wins.
            if(PressureNeedsTargetEnabled&&choices[i]==ActivityKind.PressureStructure&&!target.HasTarget)score=default;
            a.Options[i]=new(new(choices[i],target.HasTarget?target.Target.Handle:0,0),score);
            a.WinnerLabels[i]=new(UtilityWinnerLabel.Legacy(choices[i]),HoldOnly:point.HasChoice?point.HoldOnly:null);
            RecordChoiceIdentity(a,i,new((int)choices[i],-1,0));
        }
        PerfStages.Mark(PerfStages.Stage.LegacyOptions,ref perf);
        AppendPhaseOptions(a);
        ApplyEndingNarrow(a); // N5_ENDING_NARROW: ENDING with a base structure attackable closes camps / other waves
        ApplyPressureRealPlan(a); // N5_PRESSURE_REAL_PLAN: the targeted tower plan carries the one pressure value
        ApplyAntiOscillation(a);ApplyKillPreference(a);
        ApplySwitchCostPriced(a); // N5_SWITCH_COST_PRICED: challengers pay the real switch time (n2 GO 10:47)
        ApplyWindowNoPoke(a); // N5_WINDOW_NO_POKE: no hero poke near the tower while its F7 window is open
        ApplyFightHoldFloor(a); // N5_FIGHT_HOLD: LAST score adjustment before Select (run 116: 0 lifts when applied before anti-oscillation)
        ApplyOpenSetHold(a); // N5_OPEN_SET_HOLD: incumbent grace + Escape needs value > 0
        ApplyTowerWindowHold(a); // N5_TOWER_WINDOW_HOLD: after the grace, so a re-added window plan is lifted too
        var selected=a.Selector.Select(a.Options.AsSpan(0,a.PhaseOptionCount),a.OptionTrace.AsSpan(0,a.PhaseOptionCount),a.Runner.Running?new(a.Activity,TargetChoiceEnabled?a.ChoiceLegacyFocus:a.Focus,0):null);
        EmitUtilityWinner(a,selected);
        ObserveAntiOscillation(a,selected);PerfStages.Mark(PerfStages.Stage.PhaseOptionsSelect,ref perf);
        bool changed=selected.Key.Kind!=a.Activity||!a.Runner.Running; a.Activity=selected.Key.Kind;
        if(SelectedPhaseOffer(a,selected.Key) is{} phaseOffer)
        {
            a.ChoiceLegacyFocus=selected.Key.Target;CommitPhaseOffer(a,phaseOffer);a.Decision++;
            PublishUtilityAbilityIntent(a,frame);EmitDecision(a,selected,changed);CaptureBearing(a,pawn,frame);PerfStages.Mark(PerfStages.Stage.Commit,ref perf);PerfStages.PlanDone();return;
        }
        var executionKey=selected.Key;
        if(TargetChoiceEnabled){a.ChoiceLegacyFocus=selected.Key.Target;executionKey=executionKey with{Target=ChooseUtilityTarget(a,pawn,frame,selected.Key.Target)};}
        // LOOK may follow a planning-admitted/last-seen point before self FOV is
        // acquired. It is never firing authority. Refresh from this actor's frame.
        if(executionKey.Target!=0&&a.Admitted.TryGetValue(executionKey.Target,out var look)&&look.Fields.HasFlag(PolicyField.Position))
        {a.Focus=executionKey.Target;a.LastFace=PositionEstimate.From(look.Position,SourceId.Admission);a.TargetAt=frame.Time;}
        else{a.Focus=0;a.LastFace=default;}
        int index=a.Activity==ActivityKind.PressureStructure?1:a.Activity==ActivityKind.RetreatHeal?2:0;
        if(EscapeRealStandEnabled&&index==2)a.Scene.RetreatPoint=EnsureEscapeMoves(a,pawn,a.Scene.RetreatPoint); // executed point only
        if(EscapeNoProgressEnabled)ObserveEscapeProgress(a,pawn,index==2);
        ApplyCommonSelectedGoal(a,index);
        if(changed)a.EnteredAt=GlobalVars.CurTime;
        a.Runner.Select(a.Activities[index],executionKey,Context(a),Channel.None);a.Decision++;
        // Preserve activity-candidate trace membership; N5_TARGET_CHOICE/Context carry executed focus.
        PublishUtilityAbilityIntent(a,frame);EmitDecision(a,selected,changed);CaptureBearing(a,pawn,frame);PerfStages.Mark(PerfStages.Stage.Commit,ref perf);PerfStages.PlanDone();
    }
    private static void PreparePoints(Actor a,CCitadelPlayerPawn pawn)
    {
        ObserveHoldProgress(a,pawn);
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
        PrepareGuardianStand(a,pawn); // sets PositionCount: 9, or 10 with the raised-ground Guardian stand
        CaptureGuardianGoalFacts(a); // N5_GUARDIAN_GOAL_GUARD: snapshot inside the lease; the usercmd reads plain values only
        CapturePlinthFacts(a); // N5_PLINTH_CLIMB: enemy shrine positions inside the lease
    }
    private static PositionChoice ChoosePoint(Actor a,CCitadelPlayerPawn pawn,PositionEstimate reference,float attractionWeight=1,int purpose=0,string evaluation="plan")
    {
        var p=a.Profile.RootElement.GetProperty("position");var weights=new PositionWeights(p.GetProperty("threat").GetSingle(),p.GetProperty("safety").GetSingle(),p.GetProperty("travel").GetSingle(),p.GetProperty("safetyFloor").GetSingle(),p.GetProperty("hysteresis").GetSingle());
        bool enabled=PositionValueEnabled(a);bool ongoing=enabled&&a.UtilityGoals.MayRetainIncumbent;var shots=enabled?CurrentPositionShots(a):[];
        int count=a.PositionCount;
        Span<PositionNetTerms> net=stackalloc PositionNetTerms[count];Span<HoldPositionTerms> hold=stackalloc HoldPositionTerms[count];net.Clear();hold.Clear();
        Span<PositionCandidate> scoring=stackalloc PositionCandidate[count];
        // Net damage replaces this profile's old one-second threat cost, avoiding a duplicate ordinary incoming-damage tax.
        if(enabled)weights=weights with{Threat=0};
        for(int i=0;i<count;i++)
        {
            var candidate=a.Positions[i];Vector3 at=candidate.Point.HasValue?candidate.Point.Value:i<a.Proposals.Length?a.Proposals[i]:pawn.Position;
            Estimate attractor=reference.HasValue?Estimate.From(attractionWeight*(2*MathF.Exp(-Vector3.Distance(at,reference.Value)/500)+(Vector3.Distance(pawn.Position,reference.Value)-Vector3.Distance(at,reference.Value))*.002f),SourceId.DeveloperPrior,estimated:true):default;
            if(purpose==0&&a.WavePush&&a.Front.TryValue(out float pushFront))
            {
                float bonus=Bot.Utility.LanePushPolicy.PositionBonus(true,LaneGeometryCatalog.Current[a.Lane].ProjectXY(at,a.Team).Progress,pushFront);
                attractor=Estimate.From((attractor.TryValue(out float ordinary)?ordinary:0)+bonus,SourceId.Utility,estimated:true);
            }
            float structureCost=a.DangerTerms[i].Total+HotStoveCost.At(pawn.Position,at,a.HotView,a.HotProfile)-LaningPositionBonus(a,at)+ReentryCost(a,at); // FIX F: own safe positions are SAFER, never a cost; A4a re-entry gate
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
            scoring[i]=a.Positions[i] with {RetiredByUtility=candidate.Point.HasValue&&!IsCommonGoalCandidate(a,purpose,at),StructureUnsafe=RetreatStructureSafeEnabled&&purpose==2&&candidate.Point.HasValue&&!RetreatStructureSafety.Allows(pawn.Position,at,a.RetreatStructures)};
            if(EscapeNoProgressEnabled&&purpose==2&&candidate.Point.HasValue&&EscapeStandRetired(a,at))scoring[i]=scoring[i] with{RetiredByUtility=true}; // stalled stand, 10 s
            if(RetreatRouteSafeEnabled&&purpose==2&&candidate.Point.HasValue&&RetreatLegCrossesUntanked(a,pawn.Position,at))scoring[i]=scoring[i] with{RetiredByUtility=true}; // (b) leg through an untanked tower
        }
        var choice=PositionalScorer.Choose(scoring,a.PositionTrace.AsSpan(0,count),weights,new(UncertainPolicy.Neutral,100,50,0),new(UncertainPolicy.Neutral,0,1,2),incumbent:ongoing&&a.Positions[8].Point.HasValue?8:null,currentPosition:a.Scene.Self);
        if(RetreatStructureSafeEnabled&&purpose==2)choice=EnsureRetreatStructureSafe(a,pawn,choice);
        if(RetreatRouteSafeEnabled&&purpose==2)choice=EnsureRetreatExitsTower(a,pawn,choice); // (a) start inside: exit first
        // N5_ESCAPE_REAL_STAND is applied AFTER selection (Plan), never to the point Escape is scored at: a synthetic step
        // must not raise Escape's threat-avoided credit (run 109: Escape 20.5% -> 37% of LANING).
        ObserveGuardianStandChoice(a,purpose,choice);
        EmitPositionChoice(a,purpose,evaluation,choice,net,hold);return choice;
    }
    internal static readonly bool PressureNeedsTargetEnabled=Environment.GetEnvironmentVariable("N5_PRESSURE_NEEDS_TARGET")=="1";
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB cmd)
    {
        if(!Enabled)return false;if(!Actors.TryGetValue(pawn.EntityHandle,out var a))return true;Own(a,pawn);ExpireUtilityTarget(a);ExpireHeroIntent(a);
        if(!pawn.IsAlive){if(a.WasAlive){Emit(a,TraceRowType.Death,[],reason:0);a.WasAlive=false;}a.Runner.Yield(Context(a));return true;}a.WasAlive=true;
        // N5_REPLICA_CONTROL (n2 Q2): our own emergencies are off while the replica controls, so the control is the replica's alone.
        if(!MetaBot.ReplicaControlFlag.Enabled&&CurseWaveEmergency(a,pawn,cmd))return true; // N5_CURSE_WAVE_EMERGENCY: preempts every ordinary objective
        if(!MetaBot.ReplicaControlFlag.Enabled&&TowerAggroEmergency(a,pawn,cmd))return true; // N5_TOWER_AGGRO_ESCAPE: instant step-out of tower fire
        if(LeashAiGuard.NativeAim){long perfCmd=PerfStages.Start();bool applied=ApplyNativeAim(a,pawn,cmd);PerfStages.Mark(PerfStages.Stage.Usercmd,ref perfCmd);PerfStages.UsercmdDone();return applied;}
        FiringLease proof=new(){AdmissionDenial=FireDenial.Invalid};
        if(a.Focus!=0&&CBaseEntity.FromHandle(a.Focus) is{IsValid:true} target)
        {
            var visible=PolicyPerception.CaptureFiring(pawn,target,out proof);var seen=visible.AdmittedEntities.FirstOrDefault(e=>e.Handle==a.Focus);
            if(seen is{Alive:true}&&(!EndingContentEnabled||EndingAttackAdmission.AllowsFocus(seen)))
            {
                var cls=seen.Kind=="Structure"?LeashTargetClass.Tower:seen.Kind=="Trooper"?LeashTargetClass.Minion:seen.Kind=="NeutralUnit"||ChooserPriorityActive&&seen.Kind is "Soul" or "Breakable" or "HeavyBox"?LeashTargetClass.Objective:LeashTargetClass.Hero;
                var hp=PolicyFields.VisibleHealthIfAdmitted(seen) is{} raw?Estimate.From(raw,SourceId.Admission):default;
                Span<LeashTarget> current=stackalloc LeashTarget[1];current[0]=new(a.Focus,cls,PositionEstimate.From(seen.Position,SourceId.Admission),hp,GlobalVars.TickCount,PerceptionRange.InRange(proof.Origin,proof.Endpoint,a.Range),seen.Fields.HasFlag(PolicyField.VisibleStructureTarget)?seen.StructureTankedByFriendly==true?K(1):seen.StructureTargetsSelf==true?K(0):default:default,true);
                a.Scene.SetTargets(current);
                if(a.BAim!=null)
                {
                    a.BHero=cls==LeashTargetClass.Hero;a.BOriginFocus=a.Focus;a.BSeenAt=GlobalVars.CurTime;
                    // Heroes: origin + fraction x eye height (n8 b.3). Every other target: the firing proof's body centre,
                    // never the origin (a trooper's origin is its feet, so aiming there shot the ground).
                    // As<T>: FromHandle returns a base wrapper, so "target is CCitadelPlayerPawn" was always false.
                    var heroPawn=target.As<CCitadelPlayerPawn>();bool heroEye=heroPawn is{IsValid:true}&&PositionEstimate.Finite(heroPawn.EyePosition);
                    a.BEyeHeight=heroEye?MathF.Max(0,heroPawn!.EyePosition.Z-seen.Position.Z):0;
                    a.BOrigin=heroEye||!PositionEstimate.Finite(proof.Endpoint)?seen.Position:proof.Endpoint;
                }
                // The endpoint is native producer geometry, exposed for LOOK only
                // after its matching target passes this frame's perception boundary.
                a.LastFace=PositionEstimate.From(proof.Endpoint,SourceId.Admission);a.TargetAt=GlobalVars.CurTime;
            }
            else a.Scene.SetTargets([]);
        }
        else a.Scene.SetTargets([]);
        ReactHotStoveFromCopiedPoints(a,pawn);
        a.Runner.Tick(Context(a),Channel.None);var intent=a.Port.Command;
        // Option B R4 (N5_OWN_ZIPLINE): the zipline trip on the AI-off path; while it owns locomotion, our own ride command.
        if(OwnZiplineEnabled){if(TryZiplineTravel(a,pawn,intent,out var zipRouted)){OwnZiplineCommand(a,pawn,cmd);return true;}intent=zipRouted;}
        if(OwnZiplineEnabled&&OwnZiplineOrphanRide(a,pawn,cmd))return true;   // failed trip while still on the line: drop off
        bool holdDelivered=ApplyHoldFrame(a,pawn,cmd,intent,false);
        // Losing self LOS revokes attacks immediately, but must not redirect the
        // motor to the stand point before reaction/turning can acquire the target.
        var face=a.Focus!=0&&a.LastFace.HasValue?PositionEstimate.From(a.LastFace.Value,SourceId.LastSeen,
            age:MathF.Max(0,GlobalVars.CurTime-a.TargetAt),precision:a.LastFace.Precision,estimated:true):intent.Face;
        Vector3 move=intent.Stand.HasValue?intent.Stand.Value:pawn.Position;
        move=ApplyTowerReentryBlock(a,move); // N5_TOWER_AGGRO_ESCAPE: no re-entry for 3 s and while the beam is on us
        OwnGuardianGoalGuard(a,pawn,intent.MoveRequested&&intent.Stand.HasValue,ref move);   // N5_GUARDIAN_GOAL_GUARD
        bool onZipline=OwnOnZipline(pawn);   // R4 guard: no unstick, Jump or Mantle while latching or riding
        var unstick=OwnUnstickPlan(a,pawn,intent.MoveRequested&&intent.Stand.HasValue&&!holdDelivered&&!LeashAiGuard.Stopped&&!onZipline,ref move);
        MotorFrame motorFrame=new(pawn.EntityHandle,a.Focus,GlobalVars.TickCount,GlobalVars.CurTime,GlobalVars.FrameTime,pawn.Position,pawn.EyePosition,pawn.EyeAngles.X,pawn.EyeAngles.Y,
            PositionEstimate.From(move,SourceId.OwnNative),face,intent.MoveRequested&&!holdDelivered,intent.FireRequested);
        var motor=a.Motor.Apply(motorFrame);
        ValveAimOutput bAim=default;
        if(a.BAim!=null&&a.BOriginFocus!=a.Focus)a.BHero=a.Focus!=0&&CBaseEntity.FromHandle<CCitadelPlayerPawn>(a.Focus) is{IsValid:true}; // public class, not a sighting
        if(a.BAim!=null)
        {
            // N5_B_AIM: Valve-style view and fire readiness replace the coupled motor's; movement composition is unchanged.
            bool fresh=a.Focus!=0&&a.BOriginFocus==a.Focus&&a.BOrigin.HasValue&&GlobalVars.CurTime-a.BSeenAt<=.5f; // n8 c.2: 0.5 s LOS grace
            // Not freshly seen by the firing capture (e.g. still outside our FOV): turn onto the planning-admitted LOOK point,
            // which is never firing authority, so the view reaches the target before the FOV gate.
            // A FOCUS is aimed only at a target-derived point: the fresh sighting, LastFace (the target's admitted/proof point),
            // else the focus's admitted body point. Never intent.Face: after a phase offer clears LastFace, intent.Face is the
            // activity's stand on the ground near us, and B aimed at the floor (run 118: 615 samples pitched 30-87 deg DOWN,
            // 614 with a focus, mostly OutsideFov).
            Vector3? lookAt=fresh?a.BOrigin:a.Focus!=0&&a.LastFace.HasValue?a.LastFace.Value:null;
            // A phase offer (fight, chase) clears LastFace, so a newly chosen target had no LOOK point until it was already
            // inside our FOV (run 109: OutsideFov 263 of 1,156). Turn at once onto the planning-admitted target's body point.
            if(lookAt==null&&a.Focus!=0&&a.Admitted.ContainsKey(a.Focus)&&CBaseEntity.FromHandle(a.Focus) is{IsValid:true} chosen&&
                NativePlanningSight.TryBodyPoint(chosen,out var body))lookAt=body;
            bAim=a.BAim.Apply(new(a.Focus,a.BHero,GlobalVars.CurTime,GlobalVars.FrameTime,pawn.EyePosition,pawn.EyeAngles.X,pawn.EyeAngles.Y,
                lookAt,fresh?a.BEyeHeight:0,default,intent.FireRequested,BFireOnTargetEnabled?BTargetRadius(a.Focus):0,a.WeaponCycleSeconds));
            // No target, but the activity faces somewhere (camp inspection sweep, movement LOOK): the coupled motor's view
            // drives (run 113: under B the held no-focus yaw overrode the sweep, the camp out of FOV in 46% of near-camp rows).
            // Pitch stays LEVEL with no target (run 114, n5: the no-focus view looked down 22% of the time, because facing
            // points such as stand/goal points sit on the ground; Valve's run 105 no-enemy pitch is level, p50 -0.6).
            // Yaw comes from the facing point; pitch is B's level-eased pitch.
            if(bAim.Phase=="no-focus"&&intent.Face.HasValue&&motor.Phase!="invalid-own-frame")
            {motor=CoupledMotor.Compose(motorFrame,bAim.Pitch,motor.Yaw,motor.ReactionReady,motor.AimAligned,"b-facing-level");a.BAim.Follow(bAim.Pitch,motor.Yaw);}
            else if(bAim.Phase!="invalid-own-frame")motor=CoupledMotor.Compose(motorFrame,bAim.Pitch,bAim.Yaw,bAim.ReactionReady,bAim.AimAligned,"b-"+bAim.Phase);
        }
        if(a.BAim!=null)BAimRerankGate(a);
        var b=cmd.Base!;b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb!.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;b.ButtonsPb.Buttonstate3=0;
        var brain=pawn.BotBrain;
        if(!holdDelivered&&brain is{IsValid:true}&&!LeashAiGuard.Stopped&&PositionEstimate.Finite(pawn.Position)&&PositionEstimate.Finite(pawn.EyePosition)&&PositionEstimate.Finite(move))
        {
            if(intent.MoveRequested&&intent.Stand.HasValue)
            {
                var reason=a.NativeOrder.Update(a.Life,brain.EntityHandle,pawn.Position,move,GlobalVars.CurTime);
                if(reason!=MoveOrderReason.None)
                {
                    long at=Stopwatch.GetTimestamp();brain.MoveTo(move,run:true,tolerance:40);
                    Span<float> values=stackalloc float[4]{Vector3.Distance(pawn.Position,move),motor.Pitch,motor.Yaw,(float)Stopwatch.GetElapsedTime(at).TotalMilliseconds};
                    Emit(a,TraceRowType.Parameter,values,(ushort)reason);
                }
            }
            else if(a.NativeOrder.Active){CancelNativeOrder(a,pawn);a.NativeOrder.Clear();}
            brain.ApplyMovement(cmd,lookAt:LeashExecutionRules.LookPoint(pawn.EyePosition,motor));
            if(!intent.MoveRequested){b.Forwardmove=0;b.Leftmove=0;b.ButtonsPb.Buttonstate1=0;b.ButtonsPb.Buttonstate2=0;}
        }
        else a.NativeOrder.Clear();
        // ApplyMovement supplies locomotion/jump only. Preserve our exact custom view and replace all attack channels below.
        b.Viewangles!.X=motor.Pitch;b.Viewangles.Y=motor.Yaw;
        ulong climb=OwnPlinthClimb(a,pawn,move,intent.MoveRequested&&intent.Stand.HasValue&&!holdDelivered&&!LeashAiGuard.Stopped,onZipline,b,out bool climbing);   // R2, may set axes and yaw
        float unstickForward=b.Forwardmove,unstickLeft=b.Leftmove;ulong unstickJump=OwnUnstickAxes(unstick,motor.Yaw,ref unstickForward,ref unstickLeft);
        if(unstick.Kind==Bot.Utility.UnstickPolicy.Kind.Maneuver&&!climbing){b.Forwardmove=unstickForward;b.Leftmove=unstickLeft;}
        var encoded=DirectionalInput.Encode(b.Forwardmove,b.Leftmove);
        b.Forwardmove=encoded.Forward;b.Leftmove=encoded.Left;
        ulong movement=encoded.Buttons|(onZipline?0:(b.ButtonsPb.Buttonstate1&(ulong)InputButton.Jump)|(climbing?0:unstickJump)|(PlinthClimbEnabled&&(encoded.Forward!=0||encoded.Left!=0)?(b.ButtonsPb.Buttonstate1&MantleBit)|climb:0));   // Mantle/climb only with nonzero move axes
        bool currentIntent=intent.Actor==a.Handle&&intent.Tick==GlobalVars.TickCount;
        var denial=proof.Denial(a.Handle,a.Focus,GlobalVars.TickCount,pawn.EyePosition,face.Value,currentIntent,
            intent.FireRequested&&intent.Target==a.Focus,motor.ReactionReady,motor.AimAligned);
        bool towerOutOfRange=TowerFireOutOfRange(a,pawn);
        bool fire=!towerOutOfRange&&!LeashAiGuard.Stopped&&intent.FireRequested&&denial==FireDenial.None&&proof.Allows(a.Handle,intent.Target,GlobalVars.TickCount,pawn.EyePosition,face.Value);
        ulong reload=OwnReload(a,pawn,intent.FireRequested&&!LeashAiGuard.Stopped,ref fire);
        ulong buttons=movement|(fire?(ulong)InputButton.Attack:0)|reload;
        if(a.BAim!=null)buttons|=BAimReload(a,pawn,fire,denial,bAim);
        b.ButtonsPb.Buttonstate1=buttons;b.ButtonsPb.Buttonstate2=buttons;b.ButtonsPb.Buttonstate3=0;
        if(holdDelivered)ZeroHoldTranslation(cmd);
        // Cached planning range is a diagnostic proposal ONLY. Every Attack still
        // needs the fresh intent + exact current proof above, including on FOV loss.
        bool proposed=false;
        if(a.Activity!=ActivityKind.RetreatHeal&&a.Focus!=0&&proof.AdmissionDenial!=FireDenial.OutsideObserverRange)foreach(var plannedTarget in a.Targets)
            if(plannedTarget.Handle==a.Focus&&plannedTarget.InPrimaryRange&&PerceptionRange.InRange(pawn.EyePosition,plannedTarget.Position.Value,TeamKnowledge.ObserverRange)){proposed=true;break;}
        if(proposed||intent.FireRequested)Emit(a,TraceRowType.Shot,[],reason:(ushort)denial,flags:fire?1u:0);
        if(a.Activity==ActivityKind.FightHero&&denial is FireDenial.Occluded or FireDenial.OutsideObserverRange or FireDenial.OutsidePrimaryRange){a.FightContactLostTarget=a.Focus;a.FightContactLostAt=GlobalVars.CurTime;}
        if(intent.FireRequested&&LeashFiringAuthority.ThroughEnemyBlocker(a.Handle,a.Focus) is var blocker and not 0)
        {
            // Firing into an enemy in front of the target: also let the chooser re-rank (the blocker may be the better target).
            if(GlobalVars.CurTime>=a.ThroughEnemyRerankAt){a.ThroughEnemyRerankAt=GlobalVars.CurTime+.5f;Scheduler.MarkDirty(a.Handle,DirtyReason.TargetChanged,GlobalVars.TickCount);}
            EvidenceJournalWorker.EnqueueDiagnostic("N5_FIRE_THROUGH_ENEMY",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,blocker,fire,denial=denial.ToString(),
                scope="ray reached an enemy unit before the target; fire allowed under N5_FIRE_THROUGH_ENEMY"});
        }
        if(intent.FireRequested&&denial==FireDenial.Occluded&&LeashFiringAuthority.DescribeOccluded(pawn,a.Focus) is{} hit)
            EvidenceJournalWorker.EnqueueDiagnostic("N5_FIRE_OCCLUDED",new{actor=a.Handle,life=a.Life,tick=GlobalVars.TickCount,focus=a.Focus,activity=a.Activity.ToString(),hit,
                scope="what the fire ray hit on an Occluded denial; receipt only, no behaviour reads it"});
        if(GlobalVars.CurTime>=a.NextContext){a.NextContext=GlobalVars.CurTime+.2f;EmitContext(a,pawn,motor,intent);}
        return true;
    }
    // Retained bounded 004 ground-route executor, selected per team in the comparison.
    private static Vector3 Walk(Actor a,CCitadelPlayerPawn pawn,Vector3 destination)
    {
        Vector3 self=pawn.Position;
        if(a.NavLife!=a.Life){a.NavLife=a.Life;a.OwnRouteNullShortLeg=false;a.BootstrapAttempts=0;a.BootstrapDone=false;a.BootstrapActive=false;a.Follower=null;a.NextPath=0;}
        bool changedActivity=a.RouteActivity!=a.Activity;
        if(changedActivity||!a.BootstrapActive&&Vector3.Distance(a.PathGoal,destination)>200){a.Follower=null;a.BootstrapActive=false;}
        a.RouteActivity=a.Activity;
        if(a.Follower?.IsFinished==true){a.Follower=null;a.BootstrapActive=false;}
        if(a.Follower==null&&GlobalVars.CurTime>=a.NextPath)
        {
            bool bootstrap=!a.BootstrapDone&&a.BootstrapAttempts<5&&Vector3.Distance(self,destination)>1000;
            var resolved=ApprovedGroundMovement.Resolve(a.Lane,destination);
            // Do not replace a team3 or home goal with the team2-only fallback pin.
            if(resolved.PinnedRetreat)resolved=new(destination,"policy-selected snapped goal; no team2 pin substitution",false);
            var leg=bootstrap?new ApprovedGroundMovement.Target(destination,"n2 23.24.28 per-life native bootstrap",false):ApprovedGroundMovement.ShortLeg(a.Lane,self,resolved);
            a.OwnRouteNullShortLeg=leg==null;
            Vector3? from=Nav.GetNearestPoint(self,maxDistance:500,hull:0);
            Vector3? goal=leg is{} selected?Nav.GetNearestPoint(selected.Point,maxDistance:200,hull:0):null;
            int shortened=0;
            while(!bootstrap&&from is{} begin&&goal is{} finish&&!SnappedLegPolicy.WithinCap(begin,finish)&&shortened<3)
                goal=Nav.GetNearestPoint(SnappedLegPolicy.Shorten(begin,leg!.Value.Point,shortened++),maxDistance:200,hull:0);
            long at=Stopwatch.GetTimestamp();NavPath? path=null;string status="snap-fail";
            if(from is{} origin&&goal is{} endpoint)
            {
                try
                {
                    path=GlobalNav.FindPath(origin,endpoint,hull:0,allowPartial:false,bootstrap:bootstrap);
                    status=path!=null?"ok":GlobalNav.LastStatus=="admitted"?"path-fail":GlobalNav.LastStatus;
                }
                catch(Exception){status="path-fail";} // bounded failure/backoff; never abort other actors' composition
            }
            bool deferred=status is "frame-token-busy" or "retreat-priority-pending";
            if(!deferred){a.NextPath=GlobalVars.CurTime+(bootstrap?2:1);if(bootstrap)a.BootstrapAttempts++;}
            if(path!=null)
            {a.Follower=new(path,arriveRadius:25);a.PathGoal=destination;a.BootstrapActive=bootstrap;if(bootstrap)a.BootstrapDone=true;}
            int legs=0;
            if(path!=null)for(int i=1;i<path.Waypoints.Count;i++)legs+=(int)MathF.Ceiling(Vector3.Distance(path.Waypoints[i-1].Position,path.Waypoints[i].Position)/1000);
            if(!deferred)
            {
                // Existing typed trace channel; reason IDs documented in schema, no additional logging system.
                ushort reason=status=="ok"?(ushort)110:status=="snap-fail"?(ushort)111:status=="path-fail"?(ushort)112:(ushort)113;
                Span<float> values=stackalloc float[5]{a.BootstrapAttempts,legs,(float)Stopwatch.GetElapsedTime(at).TotalMilliseconds,bootstrap?1:0,path?.Length??0};
                Emit(a,TraceRowType.Parameter,values,reason);
            }
        }
        if(a.Follower?.Update(self) is not{} waypoint){a.NeedsJump=false;return self;}
        a.NeedsJump=a.Follower.ShouldJump(self);
        // Split long native straight segments into <=1000 movement legs; preserve native route order.
        var delta=waypoint-self;float distance=delta.Length();return distance>1000?self+delta/distance*1000:waypoint;
    }
    private static TraceHeader Header(Actor a,TraceRowType type,ushort reason=0,uint flags=0)=>new(type,a.Decision,0,GlobalVars.TickCount,a.Handle,a.Controller,a.Life,(uint)a.Port.Parameters.Epoch,GameRules.GameClock,(uint)Math.Max(0,Stopwatch.GetElapsedTime(Started).TotalMilliseconds),a.Focus,(ushort)a.Activity,0,0,0,0,reason,0,0,0,0,a.Port.Command.Stand.Value,0,0,(uint)a.Team,1,flags);
    private static void Emit(Actor a,TraceRowType type,ReadOnlySpan<float> values,ushort reason=0,uint flags=0)
    {var header=Header(a,type,reason,flags) with {Valid=values.Length==32?uint.MaxValue:(1u<<values.Length)-1};Trace?.Append(in header,values);}
    private static void EmitDecision(Actor a,SelectionResult choice,bool changed)
    {
        var begin=Header(a,TraceRowType.Begin) with {Total=(ushort)a.PhaseOptionCount};Trace?.Append(in begin,[]);int recorded=0;
        for(int i=0;i<a.PhaseOptionCount;i++){var option=a.Options[i];var h=Header(a,TraceRowType.Candidate) with {Kind=(ushort)option.Key.Kind,Candidate=(ushort)i,Total=(ushort)a.PhaseOptionCount,Score=option.Score.TryValue(out float value)?value:0,Flags=a.OptionTrace[i].Scored?1u:0,Reason=(ushort)a.OptionTrace[i].Reason,Valid=(1u<<ActivityTraceTermCount)-1,Approximate=a.ActivityApproximate[i]};if(Trace?.Append(in h,a.ActivityTerms.AsSpan(i*ActivityTraceTermCount,ActivityTraceTermCount))==true)recorded++;}
        ushort selected=0;for(ushort i=0;i<a.PhaseOptionCount;i++)if(a.Options[i].Key==choice.Key){selected=i;break;}
        var end=Header(a,TraceRowType.End) with {Selected=selected,Total=(ushort)a.PhaseOptionCount,Recorded=(ushort)recorded,Kind=(ushort)choice.Key.Kind,Score=choice.Score,Flags=choice.Degraded?2u:0};Trace?.Append(in end,[]);
        if(changed)
        {
            var values=a.ActivityTerms.AsSpan(selected*ActivityTraceTermCount,ActivityTraceTermCount);Span<int> order=stackalloc int[10]{0,1,2,3,4,5,6,7,8,9};
            for(int i=0;i<3;i++)for(int j=i+1;j<order.Length;j++)if(MathF.Abs(values[order[j]])>MathF.Abs(values[order[i]]))(order[i],order[j])=(order[j],order[i]);
            Span<float> terms=stackalloc float[6]{values[order[0]],values[order[1]],values[order[2]],1001+order[0],1001+order[1],1001+order[2]};Emit(a,TraceRowType.Terms,terms);
        }
    }
    private static void EmitContext(Actor a,CCitadelPlayerPawn pawn,MotorOutput motor,LeashCommand intent)
    {
        Span<float> values=stackalloc float[32];values.Clear();uint valid=0;
        values[0]=pawn.Health;values[1]=pawn.GetMaxHealth();valid|=3;
        if(a.OwnGuardian.HasValue){values[2]=Vector3.Distance(pawn.Position,a.OwnGuardian.Value);valid|=1u<<2;}if(a.Wave.HasValue){values[3]=Vector3.Distance(pawn.Position,a.Wave.Value);valid|=1u<<3;}
        float closest=float.PositiveInfinity;foreach(var t in a.Targets)if(t.Class is LeashTargetClass.Hero or LeashTargetClass.Minion)closest=MathF.Min(closest,Vector3.Distance(pawn.Position,t.Position.Value));if(float.IsFinite(closest)){values[4]=closest;valid|=1u<<4;}
        values[5]=pawn.EyeAngles.Y;valid|=1u<<5;
        if(intent.Face.HasValue){var d=intent.Face.Value-pawn.EyePosition;float yaw=MathF.Atan2(d.Y,d.X)*180/MathF.PI;float angle=(yaw-pawn.EyeAngles.Y+540)%360-180;values[6]=angle;valid|=1u<<6;}
        if(pawn.PlayerData is{} data){values[7]=data.LastHits;values[8]=data.Denies;valid|=3u<<7;SoulOriginTracker.LogLeashCounters(pawn.EntityHandle,pawn.Position,data.LastHits,data.Denies);}
        if(a.Port.Parameters.TryRead((ushort)LeashParameterId.DamageBudget,GlobalVars.CurTime,out var budget))
        {if(budget.ConfirmedSpendLowerBound.TryValue(out float spent)){values[9]=spent;valid|=1u<<9;}if(budget.OverrunCost.TryValue(out float over)){values[10]=over;valid|=1u<<10;}}
        values[11]=GlobalVars.CurTime-a.EnteredAt;values[13]=(float)a.LastPlanMs;values[14]=500;valid|=(1u<<11)|(1u<<13)|(1u<<14);
        if(a.Scene.Threat.TryValue(out float expectedDamage)){values[12]=expectedDamage;valid|=1u<<12;}
        if(intent.Stand.HasValue){values[15]=Vector3.Distance(pawn.Position,intent.Stand.Value);valid|=1u<<15;}
        var position=pawn.Position;values[16]=position.X;values[17]=position.Y;values[18]=position.Z;values[19]=(float)a.Executor;values[20]=(float)a.ExecutorMs;
        if(a.Front.TryValue(out float front)){values[21]=front-LaneGeometryCatalog.Current[a.Lane].ProjectXY(position,a.Team).Progress;valid|=1u<<21;}
        values[22]=intent.MoveRequested?1:0;values[23]=a.NativeInputCalls;values[24]=a.NativeGunFired;values[25]=a.NativeConfirmedTrooperKills;
        values[26]=a.ExecutorCalls;values[27]=(float)a.ExecutorTotalMs;values[28]=(float)a.ExecutorMaxMs;values[29]=a.NativeInputTick;values[30]=intent.Stand.HasValue?1:0;values[31]=a.Team;
        valid|=0xffff0000u&~(1u<<21);
        var h=Header(a,TraceRowType.Context,flags:((uint)intent.TargetClass<<8)|(LeashAiGuard.NativeAim?0x80000000u:0)) with {Valid=valid,Approximate=a.Scene.Threat.Status==EstimateStatus.Estimated?1u<<12:0,Goal=intent.Stand.Value,Target=intent.Target};Trace?.Append(in h,values);
    }
    internal static void EndFrame()=>Trace?.Flush();
    internal static void Finish(){EmitTraceBudgetSummary();FinishRuneWindows();FinishWalkerDamageEvidence();FlushNativeAbilityCounts(true);FinishTowerTrade();foreach(var a in Actors.Values)EndNullLegDelegation(a,"RunEnd");if(HoldDeliveryEnabled&&HoldRetaskW1Enabled)foreach(var held in Actors.Values)CloseHoldTelemetry(held);foreach(var a in Actors.Values)EvidenceJournalWorker.EnqueueDiagnostic("N5_HOT_STOVE_DAMAGE_RECORDS",new{actor=a.Handle,life=a.Life,calls=a.HotDamageRecordCalls,scope="actual RecordHotStoveDamage calls across actor lives; per-call life/tick/counter in binary1426; capture losses remain explicit"});foreach(var a in Actors.Values)EvidenceJournalWorker.EnqueueDiagnostic("N5_MOVE_REQUEST_SUMMARY",new{actor=a.Handle,team=a.Team,lane=a.Lane,moveTo=a.DelegationMoveRequests,stop=a.DelegationStopRequests,completedGoalSuppressions=a.Delegation.CompletedGoalSuppressions,seconds=a.DelegationMeasuredAt<0?0:GlobalVars.CurTime-a.DelegationMeasuredAt,moveToPerMinute=a.DelegationMeasuredAt<0||GlobalVars.CurTime<=a.DelegationMeasuredAt?(double?)null:a.DelegationMoveRequests*60/(GlobalVars.CurTime-a.DelegationMeasuredAt),scope="our MoveTo calls and delegated cancellation intents; common owner may coalesce Stops; not private Valve replans or physical adherence"});foreach(var a in Actors.Values)EvidenceJournalWorker.EnqueueDiagnostic("N5_ADMITTED_BEARING_SUMMARY",a.Bearings.Summary(a.Handle));if(CommandReceiptSampler.TakeSummary() is{} commandSampling)EvidenceJournalWorker.EnqueueDiagnostic("N5_COMMAND_RECEIPT_SAMPLING",commandSampling);if(PositionReceiptSampler.TakeSummary() is{} positionSampling)EvidenceJournalWorker.EnqueueDiagnostic("N5_POSITION_VALUE_SAMPLING",positionSampling);if(TargetReceiptSampler.TakeSummary() is{} sampling)EvidenceJournalWorker.EnqueueDiagnostic("N5_TARGET_RECEIPT_COALESCING",sampling);Trace?.Flush();if(Trace!=null)EvidenceJournalWorker.EnqueueTraceSummary(TracePath,Trace.Counters,true);LeashAiGuard.Restore();}
    internal static void Damage(ModifierEvent e)
    {
        ObserveWalkerStompCastEvidence(e);
        ObserveWalkerDamageEvidence(e);
        ObserveStructureSignal(e);
        ObserveHeroFinisherShot(e);
        if(LeashAiGuard.NativeAim)ObserveNativeEvent(e);
        if(!Enabled||e.Event!=EModifierEvent.DamageTaken||e.Damage is not{} damage||damage.HealthLost<=0)return;
        var victimEntity=damage.Victim;uint victim=victimEntity?.EntityHandle??0,attacker=damage.Attacker?.EntityHandle??0;
        if(Actors.TryGetValue(victim,out var own))
        {
            RecordTradeObservation(own,damage.HealthLost,0,0);
            RecordStructureDamage(own,damage.Attacker);ObserveChoiceDamage(own,attacker,damage.HealthLost);RecordSustainedHeroDamage(own,attacker);
            if(OwnedDamageVictim.Matches(own.Handle,victimEntity))RecordHotStoveDamage(own,victimEntity!,damage.HealthLost);
            own.Port.Parameters.Consume(new(++Receipt,own.Port.Parameters.Epoch,victim,K(damage.HealthLost),DamageAttribution.UniqueCompatible));
            Span<float> incoming=stackalloc float[2]{damage.HealthLost,damage.HealthBefore};
            var h=Header(own,TraceRowType.Damage,flags:4) with {Target=attacker,Valid=3};Trace?.Append(in h,incoming);
        }
        if(Actors.TryGetValue(attacker,out var actor))
        {
            ObserveEndingDamage(actor,damage.Victim,damage.HealthBefore,damage.HealthLost);bool tower=damage.Victim?.Schema is Schema.CNPC_TrooperBoss;
            if(TradeCaptureEnabled&&(tower||actor.Admitted.TryGetValue(victim,out var hit)&&hit.Kind=="EnemyHero"))RecordTradeObservation(actor,0,damage.HealthLost,tower?damage.HealthLost:0);
            if(TowerTradeEnabled)ObserveTradeLethal(actor,victim,tower,damage.HealthBefore,damage.HealthLost);
            ObserveHeroFinisherDamage(actor,victimEntity,damage);
            if(ProjectedTowerKillEnabled)ObservePrimaryTowerDamage(actor,victim,tower,damage);
            Span<float> values=stackalloc float[2]{damage.HealthLost,damage.HealthBefore};var h=Header(actor,TraceRowType.Damage,flags:tower?2u:0) with {Target=victim,Valid=3};Trace?.Append(in h,values);}
    }
}
