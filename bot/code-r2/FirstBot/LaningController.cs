using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using System.IO.Compression;
using DeadworksManaged.Api;
using DeadworksManaged.Game;
using MetaBot.Model;
public sealed class LaningController : N5PluginBase
{
    public override string Name=>"LaningController";
    private sealed class State
    {
        public LanePositioning Position=new();public CombatCommandOwnership Ownership=new();
        public float? PreviousFront,FrontResponseAt;public bool FrontSeen;public bool LastFightDecision,LosingWave,ForcedRetreat,AheadRetreat;public int RetreatCandidate;public float RetreatFront;public int PreviousGroundedCount;public float? GroundedVanishedAt;
        public RetreatFallbackDecision Fallback=new();
        public float PlanAt,IntentAt;public float? FriendlyFront,EnemyFront,SupportFront;public bool HasIntent,IntentMove,IntentJump,EnemyFrontRetreat;
        public LaneFacingControl Facing;public Vector3? AttackLook,NearestLook;public float AttackLookUntil,NearestLookUntil;
        public Func<Vector3,bool>? FireSelfGate;
        public Vector3 IntentPoint,IntentLook,SidePoint;public GroundStuckRecovery Recovery=new();
        public PublicGroundObstacle[] Obstacles=[];public float OwnRadius=24;public string OwnRadiusSource="developer fallback24";
        public Func<Vector3,Vector3,bool>? StructureTraverse;public Func<Vector3,bool>? GroundThreatGate;public bool SideValid,RoutePinnedRetreat;public PublicGroundObstacle? EpisodeObstacle;public Func<Vector3,bool>? IntentGate;
        public NavPathFollower? Route;public Vector3? FailedStart,FailedGoal;public Vector3 Goal;public bool HasGoal;public float RepathAt,LogAt;public string? LastReason;public int Lane=-1,Team=-1;
    }
    protected override void OnLoadCore(bool isReload)=>ApprovedGroundMovement.ValidateHolds();
    private static readonly Dictionary<uint,State> Actors=new();
    private static int LastPlanningTick=-1;
    internal static void UrgentRetreat(uint actor)
    {if(Actors.TryGetValue(actor,out var s)){s.PlanAt=0;s.RepathAt=0;s.HasIntent=false;s.Route=null;s.HasGoal=false;}}
    internal static bool Enabled(uint actor)=>Actors.ContainsKey(actor);
    internal static void Remove(uint actor){ProtoUtilityController.Remove(actor);Actors.Remove(actor);GlobalNav.SetRetreat(actor,false);}
    internal static void Clear(){ProtoUtilityController.Clear();StructureIdentityInventory.Clear();NativeCandidateInventory.Clear();foreach(var actor in Actors.Keys)GlobalNav.SetRetreat(actor,false);Actors.Clear();CollisionRadii.Clear();stateCandidates.Clear();LastPlanningTick=-1;}
    [Command("meta_lane",Description="Opt in an owned initialized bot to admitted wave positioning")]
    public void Configure(Caller caller,uint actor,bool enabled=true)
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Configure");
        if(caller.Player!=null || !BotOwnership.IsInitialized(actor)) throw new CommandException("Dedicated console and owned initialized bot required.");
        if(enabled) Actors[actor]=new();else {Remove(actor);CombatController.DisableLane(actor);SoulActuator.Withdraw(actor);}
        Log("configured",new{actor,enabled,LanePositioning.HoldBehind,LanePositioning.FallbackBehindLast,LanePositioning.StructureMargin,
            source="developer positioning defaults; not completed SME policy; structures use native VData range plus 100 margin; shared minimap perception provisional"});
    }
    private static readonly JsonSerializerOptions Json=LaneBranchEvidence.Json;
    private static readonly List<object> BoundDecisions=new();private static float _nextBoundLog;
    private static string? EventJournal;private static long EventSequence;
    private static void Log(string kind,object value)
    {
        string payload=LaneBranchEvidence.Serialize(GlobalVars.CurTime,kind,value);
        if(payload.Length<1400){Console.WriteLine("N5_LANING "+payload);return;}
        EventJournal ??=Environment.GetEnvironmentVariable("N5_LANE_EVENT_FILE")??throw new InvalidOperationException("Lane event journal required");
        byte[] bytes=Encoding.UTF8.GetBytes(payload);string sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        using var buffer=new MemoryStream();using(var gzip=new GZipStream(buffer,CompressionLevel.Fastest,true))gzip.Write(bytes);
        string envelope=JsonSerializer.Serialize(new{sequence=++EventSequence,sha256,payloadEncoding="gzip-base64",payload=Convert.ToBase64String(buffer.ToArray())});
        EvidenceJournalWorker.Enqueue(EventJournal,envelope,"N5_LANING_JOURNAL_MARKER "+JsonSerializer.Serialize(new{time=GlobalVars.CurTime,kind,sequence=EventSequence,sha256}));
    }
    private static void RecordBounds(uint actor,long frame,LaneEnvelope envelope,LanePositionPlan plan)
    {
        var decisions=envelope.BoundExclusions.Concat(plan.BoundExclusions??[]).Distinct().ToArray();
        if(decisions.Length>0) BoundDecisions.Add(new{time=GlobalVars.CurTime,actor,frame,decisions,
            envelope.UnknownRangeBound,sources=envelope.UnknownBoundSources});
        if(BoundDecisions.Count>0 && (GlobalVars.CurTime>=_nextBoundLog || BoundDecisions.Count>=256))
        {_nextBoundLog=GlobalVars.CurTime+1;Log("unsourced-range-exclusions",new{records=BoundDecisions.ToArray(),truncated=false});BoundDecisions.Clear();}
    }
    internal static IEnumerable<CBaseEntity> Candidates(CCitadelPlayerPawn pawn)
    {
        var candidates=stateCandidates;
        candidates.Clear();
        var self=pawn.Position;int team=pawn.TeamNum;
        for(int category=0;category<NativeCandidateInventory.Categories;category++)
            foreach(var entity in NativeCandidateInventory.For(category))
                if(entity.IsValid && (entity.TeamNum==team || category is >=2 and <=6 || Vector3.DistanceSquared(entity.Position,self)<=2500*2500))
                    candidates.Add(entity);
        return candidates;
    }
    private static readonly List<CBaseEntity> stateCandidates=new(16384);
    private static Vector3 QuantizedEndpoint(Vector3 point)=>new(MathF.Round(point.X/25)*25,MathF.Round(point.Y/25)*25,MathF.Round(point.Z/25)*25);
    private static Func<Vector3,bool> DetachedGate(LaneEnvelope envelope,bool farm,Vector3 actorPoint)=>
        point=>farm?envelope.FarmSafe(actorPoint)&&envelope.FarmSafe(point):envelope.Opportunity(point);
    private static float ActorProgress(LaneGeometry geometry,int lane,int team,Vector3 point)=>
        ApprovedGroundMovement.ClassifierReference.ActorProjection(geometry,lane,team,point).Progress;
    private static bool EnemyGoalAllowed(Vector3 point,LaneGeometry geometry,int lane,int team,float? friendly,float? enemy)=>
        EnemyWaveGuard.GoalAllowed(ActorProgress(geometry,lane,team,point),friendly,enemy);
    private static bool RetreatWaypointAllowed(State state,Vector3 from,Vector3 to)=>
        !state.ForcedRetreat || LaneGeometryCatalog.Current.TryGetValue(state.Lane,out var g) &&
            LaningGoalPolicy.RetreatStepAllowed(true,ActorProgress(g,state.Lane,state.Team,from),ActorProgress(g,state.Lane,state.Team,to));
    private static Func<Vector3,Vector3,bool> DetachedTraversal(LaneEnvelope envelope,float? health,int team,bool outsideOnly,
        LaneGeometry geometry,int lane,float? friendly,float? enemy,float? support)=>
        (from,to)=>StructureSafetyRules.MayTraverse(from,to,health,team,envelope.GroundedTroops,envelope.Structures,outsideOnly) &&
            SupportFrontPolicy.StepAllowed(ActorProgress(geometry,lane,team,from),ActorProgress(geometry,lane,team,to),support) &&
            EnemyWaveGuard.StepAllowed(ActorProgress(geometry,lane,team,from),ActorProgress(geometry,lane,team,to),friendly,enemy);
    private static void RecordEscape(uint actor,State state,Vector3 from,Vector3 to,bool move)
    {
        if(!move || state.EnemyFront is not{} enemy || state.FriendlyFront is{} friendly && friendly>enemy ||
            !LaneGeometryCatalog.Current.TryGetValue(state.Lane,out var geometry))return;
        float progress=ActorProgress(geometry,state.Lane,state.Team,from);
        if(progress>enemy)Log("enemy-front-escape-step",LaneBranchEvidence.Escape(actor,state.Lane,progress,ActorProgress(geometry,state.Lane,state.Team,to),
            ActorProgress(geometry,state.Lane,state.Team,state.Goal),state.FriendlyFront,enemy));
    }
    internal static void ObserveAttackLook(uint actor,Vector3 point,float time)
    {if(Actors.TryGetValue(actor,out var state)){state.AttackLook=point;state.AttackLookUntil=time+.25f;}}
    internal static void ApplyFacing(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        if(ProtoUtilityController.Enabled)return;
        if(!Combat028Producer.TrooperOnly || !Actors.TryGetValue(pawn.EntityHandle,out var state) || !LaneGeometryCatalog.Current.TryGetValue(state.Lane,out var geometry))return;
        var cmd=command.Base!;var buttons=cmd.ButtonsPb!;float now=GlobalVars.CurTime;
        bool firing=(buttons.Buttonstate1&(ulong)InputButton.Attack)!=0;
        var own=pawn.Position;
        var look=firing && now<=state.AttackLookUntil && state.AttackLook is{} attack?attack:
            now<=state.NearestLookUntil && state.NearestLook is{} nearest?nearest:
            geometry.AtProgress(MathF.Min(geometry.Length,ActorProgress(geometry,state.Lane,state.Team,own)+1000),state.Team);
        var delta=look-own;float yaw=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI;
        var angles=cmd.Viewangles!;
        var applied=state.Facing.Apply(now,pawn.EyeAngles,firing?angles.X:0,yaw,angles.Y,cmd.Forwardmove,cmd.Leftmove);
        angles.X=applied.Pitch;angles.Y=applied.Yaw;angles.Z=0;cmd.Forwardmove=applied.Forward;cmd.Leftmove=applied.Left;
        const ulong mask=(ulong)(InputButton.Forward|InputButton.Back|InputButton.MoveLeft|InputButton.MoveRight);
        ulong directions=(MathF.Abs(applied.Forward)>.01f?(ulong)(applied.Forward>0?InputButton.Forward:InputButton.Back):0)|
            (MathF.Abs(applied.Left)>.01f?(ulong)(applied.Left>0?InputButton.MoveLeft:InputButton.MoveRight):0);
        buttons.Buttonstate1=(buttons.Buttonstate1&~mask)|directions;
        buttons.Buttonstate2=(buttons.Buttonstate2&~mask)|directions;buttons.Buttonstate3&=~mask;
    }
    private static bool FireGate(State state,PolicyFrame frame,ObservedEntity target)
    {
        if(!Combat028Producer.TrooperOnly || target.Kind!="Trooper")return state.IntentGate?.Invoke(target.Position)==true;
        if(!LaneGeometryCatalog.Current.TryGetValue(state.Lane,out var geometry) || target.Team==frame.Self.Team || target.Lane!=state.Lane)return false;
        return LaningGoalPolicy.Allowed(ActorProgress(geometry,state.Lane,frame.Self.Team,frame.Self.Position),state.FriendlyFront,state.EnemyFront,state.SupportFront,state.EnemyFrontRetreat,
            state.FireSelfGate?.Invoke(frame.Self.Position)==true);
    }
    internal static bool Apply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)
    {
        if(ProtoUtilityController.Enabled && BotOwnership.IsInitialized(pawn.EntityHandle))return ProtoUtilityController.Apply(pawn,command);
        if(!BotOwnership.IsInitialized(pawn.EntityHandle)||!Actors.TryGetValue(pawn.EntityHandle,out var state))return false;
        if(Bots.AiEnabled){state.HasIntent=false;return PlanAndApply(pawn,command);}
        float now=GlobalVars.CurTime;
        if((!state.HasIntent || now<state.IntentAt || now>=state.PlanAt) && LastPlanningTick!=GlobalVars.TickCount && PolicyPerception.TryPlanActor(pawn.EntityHandle))
        {
            LastPlanningTick=GlobalVars.TickCount;
            int lane=NativeBotLane.Read(pawn)??1,index=lane==1?0:lane==4?1:2;
            state.PlanAt=PeriodicWorkSchedule.Next(now,.2f,.015625f+index*.0625f);
            state.HasIntent=true;state.IntentAt=now;state.IntentMove=false;state.IntentPoint=pawn.Position;state.IntentLook=pawn.Position;state.IntentGate=null;
            bool planned=PlanAndApply(pawn,command);ApplyRecovery(pawn,command,state);return planned;
        }
        // Execute only a short-lived derived intent; never retain/re-read a scoped PolicyFrame.
        bool move=state.IntentMove && now>=state.IntentAt && now-state.IntentAt<=.25f && Vector3.Distance(pawn.Position,state.IntentPoint)>25 && state.StructureTraverse?.Invoke(pawn.Position,state.IntentPoint)==true && RetreatWaypointAllowed(state,pawn.Position,state.IntentPoint);
        Bots.SetMoveInput(command,pawn,move?state.IntentPoint:pawn.Position,lookAt:state.IntentLook,jump:move && state.IntentJump);
        RecordEscape(pawn.EntityHandle,state,pawn.Position,state.IntentPoint,move);
        if(state.IntentGate==null){CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true);ApplyRecovery(pawn,command,state);return true;}
        if(!Combat028Producer.TrooperOnly && SoulActuator.HasRequest(pawn.EntityHandle))
        {CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true,state.IntentGate);}
        else CombatController.Apply(pawn,command,true,(current,target)=>FireGate(state,current,target));
        ApplyRecovery(pawn,command,state);return true;
    }
    private static bool PlanAndApply(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command)

    {
        if(!BotOwnership.IsInitialized(pawn.EntityHandle) || !Actors.TryGetValue(pawn.EntityHandle,out var state)) return false;
        var ownership=state.Ownership.Evaluate(Bots.AiEnabled);
        if(!ownership.Controls)
        {
            CombatController.Apply(pawn,command,true); // one release, then yield; no movement write
            SoulActuator.ReleaseOwned(pawn,command);
            if(ownership.LogYield) Log("yields",new{actor=pawn.EntityHandle,reason="native AI on; lane controller yields"});
            return false;
        }
        try
        {
            if(Server.MapName!="dl_midtown") throw new InvalidOperationException("River geometry is not sourced for this map.");
            var configuredRiver=Environment.GetEnvironmentVariable("N5_RIVER_Y");
            float riverY=0;
            if(configuredRiver!=null && (!float.TryParse(configuredRiver,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out riverY) || !float.IsFinite(riverY)))
                throw new InvalidOperationException("Invalid developer river configuration.");
            long stageStart=Stopwatch.GetTimestamp();
            var candidateSet=Candidates(pawn);
            double candidateSetupMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;
            var frame=PolicyPerception.Capture(pawn,candidateSet,"lane-command");
            double captureMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;double admissionMs=captureMs-candidateSetupMs;stageStart=Stopwatch.GetTimestamp();
            int lane=frame.Self.Lane??-1;
            if(!LaneGeometryCatalog.Current.TryGetValue(lane,out var geometry))
            {Bots.SetMoveInput(command,pawn,pawn.Position);CombatController.DisableLane(pawn.EntityHandle);SoulActuator.Withdraw(pawn.EntityHandle);CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true);return true;}
            if(state.Lane!=lane || state.Team!=frame.Self.Team)
            {state.Lane=lane;state.Team=frame.Self.Team;state.Position=new();state.Route=null;state.HasGoal=false;state.LastReason=null;}
            long policyStage=Stopwatch.GetTimestamp();
            var phase=PhaseController.Observe(frame);
            bool outsideOnly=phase.Phase=="laning";
            float? selfHealth=ResourceReadiness.HealthFraction(pawn.Health,pawn.GetMaxHealth());
            var envelope=LanePositioning.Envelope(frame,lane,LaneGeometryCatalog.Current,riverY,ApprovedGroundMovement.ClassifierReference,selfHealth,outsideOnly,StructureSafetyObserver.RuntimeGuardianRange());
            StructureSafetyObserver.Observe(pawn,envelope.Structures,state.LastFightDecision,outsideOnly);
            bool emergency=StructureSafetyObserver.Emergency(pawn.EntityHandle);
            int selfTeam=frame.Self.Team;
            bool currentUnsafe=!StructureSafetyRules.MayOccupy(frame.Self.Position,selfHealth,selfTeam,envelope.GroundedTroops,envelope.Structures,outsideOnly);
            double envelopeMs=Stopwatch.GetElapsedTime(policyStage).TotalMilliseconds;policyStage=Stopwatch.GetTimestamp();
            var plan=state.Position.Plan(frame,lane,LaneGeometryCatalog.Current,riverY,envelope,ApprovedGroundMovement.ClassifierReference);
            float? supportFront=plan.SupportFront; // reuse the existing filtered projections; no extra native scan or geometry projections
            state.FriendlyFront=plan.FriendlyFront;state.EnemyFront=plan.EnemyFront;state.SupportFront=supportFront;
            state.FireSelfGate=point=>StructureSafetyRules.MayOccupy(point,selfHealth,selfTeam,envelope.GroundedTroops,envelope.Structures,outsideOnly);
            state.StructureTraverse=DetachedTraversal(envelope,selfHealth,selfTeam,outsideOnly,geometry,lane,plan.FriendlyFront,plan.EnemyFront,supportFront);
            plan=plan with {Destination=supportFront is{} support?geometry.AtProgress(SupportFrontPolicy.Goal(support,plan.EnemyFront),selfTeam):ApprovedGroundMovement.Pinned(lane),
                Reason=plan.Reason+"; developer default: second-furthest grounded friendly support front, stay with wave body; fewer than2 uses approved pin"};
            double planMs=Stopwatch.GetElapsedTime(policyStage).TotalMilliseconds;policyStage=Stopwatch.GetTimestamp();
            ProactiveExitObserver.Evaluate(frame,phase,envelope);
            double proactiveMs=Stopwatch.GetElapsedTime(policyStage).TotalMilliseconds;
            bool rotateFarm=!Combat028Producer.TrooperOnly && phase.Phase=="roaming" && (phase.Cause?.Team==frame.Self.Team || phase.ExitKind=="proactive last-standing guardian");
            var farm=rotateFarm?frame.AdmittedEntities.Where(e=>e.Kind=="NeutralUnit" && e.Alive==true && envelope.FarmSafe(e.Position))
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault():null;
            var proactiveTarget=phase.ExitKind=="proactive last-standing guardian"?frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==phase.OpportunityTarget && e.Alive==true &&
                envelope.FarmSafe(e.Position) && (e.Kind=="NeutralUnit" || e.Kind=="EnemyHero" && EngagementObserver.Decision(pawn.EntityHandle,e.Handle)?.Decision.Action=="accept")):null;
            var rotateTarget=proactiveTarget??farm;
            float actorRuleProgress=ApprovedGroundMovement.ClassifierReference.ActorProjection(geometry,lane,frame.Self.Team,frame.Self.Position).Progress;
            var ownGuardian=ApprovedGroundMovement.ClassifierReference.Guardian(lane,frame.Self.Team);
            float? guardianProgress=ownGuardian is{} guardian?ApprovedGroundMovement.ClassifierReference.ActorProjection(geometry,lane,frame.Self.Team,guardian).Progress:null;
            int groundedCount=envelope.GroundedTroops.Count(t=>t.Lane==lane && t.Team==frame.Self.Team);
            if(groundedCount==0 && state.PreviousGroundedCount>0)state.GroundedVanishedAt=GlobalVars.CurTime;
            state.PreviousGroundedCount=groundedCount;
            int groundedEnemies=envelope.GroundedTroops.Count(t=>t.Lane==lane && t.Team!=frame.Self.Team);
            bool losing=WaveRetreatPolicy.Losing(groundedCount,groundedEnemies);
            bool startLosing=!rotateFarm && guardianProgress is{} gp && WaveRetreatPolicy.Anticipate(groundedCount,actorRuleProgress,gp,groundedEnemies);
            bool nextLosing=!rotateFarm && losing && (state.LosingWave || startLosing);
            if(nextLosing!=state.LosingWave)Log("losing-wave-transition",LaneBranchEvidence.Losing(pawn.EntityHandle,lane,nextLosing,groundedCount,groundedEnemies,actorRuleProgress,guardianProgress));
            state.LosingWave=nextLosing;bool anticipate=nextLosing;
            bool ahead=WaveRetreatPolicy.Ahead(actorRuleProgress,supportFront,new LaneThresholds().WithWaveTolerance);
            bool enemyFrontRetreat=EnemyWaveGuard.Retreat(actorRuleProgress,plan.FriendlyFront,plan.EnemyFront);
            if(enemyFrontRetreat)
            {
                Log("enemy-front-guard",LaneBranchEvidence.EnemyFront(pawn.EntityHandle,lane,actorRuleProgress,plan.FriendlyFront,plan.EnemyFront,"priority pin retreat"));
                if(!state.EnemyFrontRetreat){state.RepathAt=0;state.Route=null;state.HasGoal=false;state.SideValid=false;}
            }
            state.EnemyFrontRetreat=enemyFrontRetreat;
            if(ahead && (!state.AheadRetreat || supportFront<state.RetreatFront-80))
            {state.RetreatCandidate=0;state.RetreatFront=supportFront!.Value;state.RepathAt=0;state.Route=null;state.HasGoal=false;}
            state.AheadRetreat=ahead;
            bool forcePin=supportFront==null || enemyFrontRetreat || emergency || currentUnsafe || !rotateFarm && anticipate || ahead && state.RetreatCandidate>3;
            bool forceRetreat=forcePin || ahead;
            bool frontFallback=GroundHoldPolicy.NeedsImmediateFallback(state.PreviousFront,supportFront,state.FrontSeen);
            if(frontFallback || forceRetreat && !state.ForcedRetreat)
            {state.RepathAt=0;state.Route=null;state.HasGoal=false;state.FrontResponseAt??=GlobalVars.CurTime;state.SideValid=false;}
            if(forcePin && (!state.ForcedRetreat || frontFallback))Log("wave-retreat-trigger",new{actor=pawn.EntityHandle,lane,groundedCount,actorRuleProgress,guardianProgress,
                plan.FriendlyFront,anticipate,ahead,state.GroundedVanishedAt,deadband=80,reason=anticipate?"losing grounded wave beyond own guardian; latched pin retreat":ahead?"ahead of grounded front; same-cycle pin retreat":"missing grounded front; approved pin hold"});
            state.ForcedRetreat=forceRetreat;state.FrontSeen=true;state.PreviousFront=supportFront;
            if(forcePin)plan=plan with {Destination=ApprovedGroundMovement.Pinned(lane),Reason=plan.Reason+"; immediate approved pin retreat: "+(anticipate?"anticipate grounded wave death":ahead?"ahead of grounded friendly front":"no grounded friendly front")};
            GlobalNav.SetRetreat(pawn.EntityHandle,forceRetreat && (state.Route==null || GlobalVars.CurTime>=state.RepathAt));
            if(ahead && !forcePin)plan=plan with {Destination=geometry.AtProgress(WaveRetreatPolicy.BackwardGoal(state.RetreatFront,state.RetreatCandidate),frame.Self.Team),
                Reason=plan.Reason+"; grounded front-200 backward retreat candidate"};
            Vector3 destination=forceRetreat?plan.Destination:rotateTarget?.Position??plan.Destination;
            var actorPoint=frame.Self.Position;
            var gate=DetachedGate(envelope,rotateFarm,actorPoint);
            bool Gate(Vector3 point)=>gate(point);
            state.IntentGate=gate;
            if(!forceRetreat && SoulActuator.RequestedGroundTarget(pawn.EntityHandle) is {} ground && frame.AdmittedEntities.SingleOrDefault(e=>e.Handle==ground) is {} soul && Gate(soul.Position))
                destination=soul.Position;
            Vector3 classifiedDestination=destination;
            var groundDestination=forcePin?new ApprovedGroundMovement.Target(ApprovedGroundMovement.Pinned(lane),"wave-death/ahead/vanished-front approved pinned retreat",true):state.Recovery.Unresolved?new ApprovedGroundMovement.Target(ApprovedGroundMovement.Pinned(lane),"stuck-unresolved: hold at approved pin",true):ApprovedGroundMovement.Resolve(lane,destination);
            if(outsideOnly)
            {
                var unclamped=groundDestination.Point;
                var clamped=StructureSafetyRules.ClampFromPin(ApprovedGroundMovement.Pinned(lane),unclamped,envelope.Structures);
                if(Vector3.Distance(clamped,unclamped)>.01f)
                {
                    var resolved=ApprovedGroundMovement.Resolve(lane,clamped);
                    if(!StructureSafetyRules.MayOccupy(resolved.Point,selfHealth,selfTeam,envelope.GroundedTroops,envelope.Structures,true))resolved=new(ApprovedGroundMovement.Pinned(lane),"clamped goal unresolved; approved safe pin",true);
                    groundDestination=resolved;
                    Log("clamped",LaneBranchEvidence.Clamp(pawn.EntityHandle,lane,unclamped,groundDestination.Point));
                }
            }
            if(plan.EnemyFront is{} admittedEnemyFront)
            {
                float bound=EnemyWaveGuard.RetreatLimit(plan.FriendlyFront,admittedEnemyFront);
                if(ActorProgress(geometry,lane,selfTeam,groundDestination.Point)>bound)
                    groundDestination=ApprovedGroundMovement.Resolve(lane,geometry.AtProgress(bound,selfTeam));
            }
            bool GoalAllowed(Vector3 point)=>LaningGoalPolicy.Allowed(ActorProgress(geometry,lane,selfTeam,point),plan.FriendlyFront,plan.EnemyFront,supportFront,enemyFrontRetreat,
                StructureSafetyRules.MayOccupy(point,selfHealth,selfTeam,envelope.GroundedTroops,envelope.Structures,outsideOnly));
            destination=groundDestination.Point;
            if(supportFront is{} body && (!SupportFrontPolicy.GoalAllowed(ActorProgress(geometry,lane,selfTeam,destination),supportFront) ||
                !LaningGoalPolicy.UnknownCoverageAllowed(ActorProgress(geometry,lane,selfTeam,destination),plan.EnemyFront,supportFront)))
            {
                groundDestination=ApprovedGroundMovement.Resolve(lane,geometry.AtProgress(SupportFrontPolicy.Goal(body,plan.EnemyFront),selfTeam));
                destination=groundDestination.Point;state.Route=null;state.RepathAt=0;state.HasGoal=false;state.SideValid=false;
            }
            if(state.HasGoal && !GoalAllowed(state.Goal))
            {
                state.Route=null;state.RepathAt=0;state.HasGoal=false;state.SideValid=false;
                Log("wave-bound-cached-goal-withdrawn",LaneBranchEvidence.EnemyFront(pawn.EntityHandle,lane,actorRuleProgress,plan.FriendlyFront,plan.EnemyFront,"previous final goal violates enemy or support front; invalidate route and sidestep"));
            }
            bool enemyGoalClamped=!EnemyGoalAllowed(destination,geometry,lane,selfTeam,plan.FriendlyFront,plan.EnemyFront);
            if(enemyGoalClamped)
            {
                groundDestination=ApprovedGroundMovement.Resolve(lane,geometry.AtProgress(EnemyWaveGuard.RetreatLimit(plan.FriendlyFront,plan.EnemyFront!.Value),selfTeam));
                destination=groundDestination.Point;state.Route=null;state.RepathAt=0;state.HasGoal=false;
                Log("enemy-front-goal-clamped",LaneBranchEvidence.EnemyFront(pawn.EntityHandle,lane,actorRuleProgress,plan.FriendlyFront,plan.EnemyFront,"F1e resolved min admitted fronts minus200 goal; fresh ground legality required"));
            }
            bool proposedAllowed=GoalAllowed(destination);
            if(proposedAllowed && LaningGoalPolicy.Replace(state.HasGoal,state.HasGoal && GoalAllowed(state.Goal),Vector3.Distance(destination,state.Goal),!envelope.Safe(state.Goal) && envelope.Safe(destination)))
            {if(!state.HasGoal || Vector3.Distance(destination,state.Goal)>=50)state.Fallback.Reset();state.Goal=destination;state.HasGoal=true;}
            else if(proposedAllowed && state.HasGoal)destination=state.Goal;
            bool enemyGoalLegal=GoalAllowed(destination); // validate the final destination, including any cached reuse
            var actorProjection=geometry.Project(frame.Self.Position,frame.Self.Team);
            var classifierXY=geometry.ProjectXY(frame.Self.Position,frame.Self.Team);
            float classifierRailDistance=ApprovedGroundMovement.ClassifierReference.RailDistance(lane,actorProjection.Point);
            var classifierLevel=classifierRailDistance<=100?ApprovedGroundMovement.ClassifierReference.Level(lane,frame.Self.Position,classifierXY.Point):(actorProjection.Point.Z,"non-rail fitted z");
            if(ApprovedGroundMovement.ClassifierReference.MatchingApprovedLevel(lane,frame.Self.Team,frame.Self.Position) is {Level:not null} approvedLevel &&
                (classifierLevel.Item1==null || MathF.Abs(frame.Self.Position.Z-classifierLevel.Item1.Value)>150))classifierLevel=approvedLevel;
            bool? classifierOffLevel=classifierLevel.Item1==null?null:MathF.Abs(frame.Self.Position.Z-classifierLevel.Item1.Value)>150;
            // Classifier remains unchanged. Native approved ground movement may start under a rail.
            double policyMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;stageStart=Stopwatch.GetTimestamp();
            if(state.Route!=null && state.RoutePinnedRetreat!=groundDestination.PinnedRetreat){state.Route=null;state.RepathAt=0;}
            if(!enemyGoalLegal){state.Route=null;state.HasGoal=false;Log("enemy-front-no-legal-goal",LaneBranchEvidence.EnemyFront(pawn.EntityHandle,lane,actorRuleProgress,plan.FriendlyFront,plan.EnemyFront,"ground resolution has no legal goal; movement withheld"));}
            if(enemyGoalLegal && GlobalVars.CurTime>=state.RepathAt)
            {
                long setupStart=Stopwatch.GetTimestamp();
                state.RepathAt=GlobalVars.CurTime+1;state.Goal=destination;
                var leg=ApprovedGroundMovement.ShortLeg(lane,frame.Self.Position,groundDestination with {Point=destination});
                float currentProgress=geometry.Project(frame.Self.Position,frame.Self.Team).Progress;
                float destinationProgress=geometry.Project(destination,frame.Self.Team).Progress;
                var legPoint=leg?.Point??frame.Self.Position;
                float legProgress=geometry.Project(legPoint,frame.Self.Team).Progress;
                long nativeStart=Stopwatch.GetTimestamp();
                var start=Nav.GetNearestPoint(frame.Self.Position,maxDistance:500,hull:0);
                double startSnapMs=Stopwatch.GetElapsedTime(nativeStart).TotalMilliseconds;nativeStart=Stopwatch.GetTimestamp();
                var nativeSeed=legPoint;
                bool LegalSnap(Vector3 point,Vector3 seed)=>MathF.Abs(point.Z-seed.Z)<=150 && ApprovedGroundMovement.RailDistance(lane,point)>100 &&
                    (!outsideOnly || StructureSafetyRules.MayOccupy(point,selfHealth,selfTeam,envelope.GroundedTroops,envelope.Structures,true)) &&
                    EnemyWaveGuard.StepAllowed(actorRuleProgress,ActorProgress(geometry,lane,selfTeam,point),plan.FriendlyFront,plan.EnemyFront) &&
                    SupportFrontPolicy.StepAllowed(actorRuleProgress,ActorProgress(geometry,lane,selfTeam,point),supportFront);
                Vector3? goal=leg==null?null:Nav.GetNearestPoint(nativeSeed,maxDistance:200,hull:0);
                int shortenAttempts=0;
                while(start!=null && goal!=null && !SnappedLegPolicy.WithinCap(start.Value,goal.Value) && shortenAttempts<3)
                {
                    var previous=goal.Value;nativeSeed=SnappedLegPolicy.Shorten(start.Value,legPoint,shortenAttempts++);
                    goal=Nav.GetNearestPoint(nativeSeed,maxDistance:200,hull:0);
                    Log("native-leg-shortened",new{actor=pawn.EntityHandle,shortenAttempts,start,previous,nativeSeed,goal,
                        budgetStatus="rejected-distance",previousDistance=Vector3.Distance(start.Value,previous),cap=1000});
                }
                if(goal!=null && !LegalSnap(goal.Value,nativeSeed))goal=null;
                double goalSnapMs=Stopwatch.GetElapsedTime(nativeStart).TotalMilliseconds;nativeStart=Stopwatch.GetTimestamp();
                bool repeatedFailure=start!=null && goal!=null && state.FailedStart is{} failedStart && state.FailedGoal is{} failedGoal &&
                    QuantizedEndpoint(start.Value)==failedStart && QuantizedEndpoint(goal.Value)==failedGoal;
                double setupMs=Stopwatch.GetElapsedTime(setupStart).TotalMilliseconds;nativeStart=Stopwatch.GetTimestamp();
                string budgetStatus=start==null || goal==null?"invalid-snap":repeatedFailure?"cached-failure":"not-requested";
                if(!forceRetreat)state.Fallback.Reset();
                NavPath? route=null;
                if(start!=null && goal!=null && !repeatedFailure && state.Fallback.Candidate<0)
                {route=GlobalNav.FindPath(start.Value,goal.Value,hull:0,allowPartial:false,retreat:forceRetreat);budgetStatus=SnappedLegPolicy.Status(GlobalNav.LastStatus);}
                bool primaryNativeCalled=budgetStatus=="admitted";
                Log("native-primary-query-status",new{actor=pawn.EntityHandle,budgetStatus,nativeCalled=primaryNativeCalled,start,goal,
                    snappedDistance=start!=null && goal!=null?Vector3.Distance(start.Value,goal.Value):(float?)null});
                if(route==null && forceRetreat && start!=null)
                {
                    state.Fallback.Begin(actorRuleProgress);
                    if(!primaryNativeCalled && budgetStatus!="rejected-token")
                    {
                        while(state.Fallback.Pending)
                        {
                            int candidate=state.Fallback.Candidate;
                            var fallback=ApprovedGroundMovement.Resolve(lane,geometry.AtProgress(SnappedLegPolicy.FallbackProgress(state.Fallback.From,candidate),selfTeam));
                            var snapped=Nav.GetNearestPoint(fallback.Point,maxDistance:200,hull:0);
                            bool legal=snapped!=null && !fallback.PinnedRetreat && LegalSnap(snapped.Value,fallback.Point) &&
                                ActorProgress(geometry,lane,selfTeam,snapped.Value)<actorRuleProgress && SnappedLegPolicy.WithinCap(start.Value,snapped.Value);
                            NavPath? alternative=null;string status="invalid-or-unsafe-snap";
                            if(legal){alternative=GlobalNav.FindPath(start.Value,snapped!.Value,hull:0,allowPartial:false,retreat:true);status=SnappedLegPolicy.Status(GlobalNav.LastStatus);}
                            Log("native-retreat-fallback",new{actor=pawn.EntityHandle,candidate,progress=state.Fallback.From,seed=fallback.Point,snapped,status,complete=alternative!=null,
                                snappedDistance=snapped!=null?Vector3.Distance(start.Value,snapped.Value):(float?)null});
                            if(status=="rejected-token")break;
                            state.Fallback.CompleteAttempt(status);
                            if(alternative!=null){route=alternative;goal=snapped;budgetStatus=status;break;}
                            if(status=="admitted")break; // spent the one native token; resume next policy tick
                        }
                    }
                    if(route==null && state.Fallback.Pending)state.RepathAt=GlobalVars.CurTime;
                    if(route==null && state.Fallback.Candidate>=3)Log("native-retreat-fallback-hold",new{actor=pawn.EntityHandle,attempts=3,reason="all bounded backward candidates failed; hold"});
                }
                double findPathMs=Stopwatch.GetElapsedTime(nativeStart).TotalMilliseconds;nativeStart=Stopwatch.GetTimestamp();
                if(budgetStatus=="rejected-token")state.RepathAt=GlobalVars.CurTime; // retry on next actor policy cycle, never wait the ordinary1s timer
                // GlobalNav caches only actual native failures, including fallback endpoints.
                // Do not copy its last status onto a different primary endpoint pair.
                state.FailedStart=null;state.FailedGoal=null;
                bool candidateComplete=route!=null && Vector3.Distance(route.End,goal!.Value)<=40;
                bool backward=true;
                if(ahead && !forcePin && GlobalNav.LastStatus!="frame-token-busy")
                {
                    var result=RetreatPathEvaluation.Evaluate(route,goal??frame.Self.Position,frame.Self.Position,actorRuleProgress,
                        geometry,ApprovedGroundMovement.ClassifierReference,lane,frame.Self.Team);
                    backward=result.Backward;
                    Log("backward-retreat-candidate",LaneBranchEvidence.Backward(pawn.EntityHandle,lane,state.RetreatCandidate,state.RetreatFront,actorRuleProgress,result,GlobalNav.LastStatus));
                    if(!backward){state.RetreatCandidate++;state.RepathAt=0;state.HasGoal=false;}
                }
                state.Route=candidateComplete && backward?new(route!,arriveRadius:25):null;state.RoutePinnedRetreat=groundDestination.PinnedRetreat;
                GlobalNav.SetRetreat(pawn.EntityHandle,forceRetreat && start!=null && goal!=null && !repeatedFailure && GlobalNav.LastStatus=="frame-token-busy");
                double resultProcessingMs=Stopwatch.GetElapsedTime(nativeStart).TotalMilliseconds;
                Log("native-leg-query",new{actor=pawn.EntityHandle,setupMs,startSnapMs,goalSnapMs,findPathMs,resultProcessingMs,
                    latencyScope="FindPath wrapper plus bounded fallback; native calls separately recorded by N5_NATIVE_PATH",budgetStatus,primaryNativeCalled,shortenAttempts,attempted=primaryNativeCalled,
                    start,goal,legPoint,nativeSeed,repeatedFailure,currentProgress,destinationProgress,legProgress,complete=state.Route!=null,
                    snappedDistance=start!=null && goal!=null?Vector3.Distance(start.Value,goal.Value):(float?)null});
            }
            double routeMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;stageStart=Stopwatch.GetTimestamp();
            UpdateObstacles(pawn,frame,state);
            state.GroundThreatGate=envelope.GroundRetreatStep;
            var routeNext=state.Route?.Update(frame.Self.Position);
            var next=routeNext??state.Route?.Path.End??frame.Self.Position;
            foreach(var obstacle in state.Obstacles)
            {
                var adjusted=GroundStuckRecovery.Clear(next,frame.Self.Position,obstacle,state.OwnRadius);
                if(Vector3.DistanceSquared(adjusted,next)<.01f)continue;
                var snapped=Nav.GetNearestPoint(adjusted,maxDistance:200,hull:0);
                bool clear=snapped!=null && MathF.Abs(snapped.Value.Z-adjusted.Z)<=150;
                Log("waypoint-clearance",new{actor=pawn.EntityHandle,obstacle=obstacle.Handle,obstacle.Position,obstacle.Radius,obstacle.RadiusSource,state.OwnRadius,state.OwnRadiusSource,margin=16,original=next,adjusted,snapped,clear});
                if(!clear){state.Route=null;break;}next=snapped!.Value;
            }
            bool safeStep=rotateFarm?rotateTarget!=null && envelope.FarmSafe(next):envelope.Safe(next);
            bool retreatStep=!rotateFarm && !safeStep && envelope.RetreatStep(next);
            bool actorBackward=ApprovedGroundMovement.ClassifierReference.ActorProjection(geometry,lane,frame.Self.Team,next).Progress<=actorRuleProgress+.01f;
            bool groundRetreatStep=(!rotateFarm || forceRetreat) && state.Route!=null && (groundDestination.PinnedRetreat && state.RoutePinnedRetreat || (ahead || enemyFrontRetreat) && actorBackward) && envelope.GroundRetreatStep(next);
            bool groundRejoinStep=!rotateFarm && !groundDestination.PinnedRetreat && envelope.GroundRejoinStep(next);
            bool move=state.Route!=null && routeNext!=null && (safeStep || retreatStep || groundRetreatStep || groundRejoinStep);
            bool structureSegmentSafe=StructureSafetyRules.MayTraverse(frame.Self.Position,next,selfHealth,frame.Self.Team,envelope.GroundedTroops,envelope.Structures,outsideOnly);
            bool retreatWaypointAllowed=RetreatWaypointAllowed(state,frame.Self.Position,next);
            move &= structureSegmentSafe && enemyGoalLegal && state.StructureTraverse(frame.Self.Position,next) && retreatWaypointAllowed;
            if(rotateTarget!=null && !forceRetreat && Vector3.Distance(frame.Self.Position,rotateTarget.Position)<=350) move=false;
            if(move)state.Fallback.Reset();
            else if(forceRetreat && routeNext!=null && Vector3.Distance(frame.Self.Position,destination)>25)
            {
                state.Fallback.Begin(actorRuleProgress);state.Route=null;
                if(state.Fallback.Pending)state.RepathAt=GlobalVars.CurTime;
                Log("native-retreat-move-withheld",new{actor=pawn.EntityHandle,candidate=state.Fallback.Candidate,next,
                    safeStep,retreatStep,groundRetreatStep,groundRejoinStep,structureSegmentSafe,enemyGoalLegal,retreatWaypointAllowed,
                    reason=state.Fallback.Pending?"safe backward fallback continues next policy tick":"all3 fallback candidates exhausted; hold"});
            }
            if(move && state.FrontResponseAt is{} observedAt)
            {Log("front-fallback-latency",new{actor=pawn.EntityHandle,observedAt,moveStart=GlobalVars.CurTime,latencySeconds=GlobalVars.CurTime-observedAt,
                scope="first commanded movement after policy observes vanished/retreating front; not physical displacement or unseen-transition timing"});state.FrontResponseAt=null;}
            state.IntentMove=move;state.IntentPoint=next;state.IntentLook=destination;state.IntentAt=GlobalVars.CurTime;state.IntentJump=move && state.Route?.ShouldJump(frame.Self.Position)==true;
            Bots.SetMoveInput(command,pawn,move?next:frame.Self.Position,lookAt:destination,jump:state.IntentJump);
            RecordEscape(pawn.EntityHandle,state,frame.Self.Position,next,move);
            float? nativeRange=CombatController.PrimaryRange(pawn);
            var trooper=Combat028Producer.TrooperOnly?TrooperAttackPolicy.Select(frame,lane,pawn.EyePosition,nativeRange):
                frame.AdmittedEntities.Where(e=>e.Kind=="Trooper" && e.Team!=frame.Self.Team && e.Lane==lane && e.Alive==true && envelope.Opportunity(e.Position))
                .OrderBy(e=>Vector3.DistanceSquared(e.Position,frame.Self.Position)).FirstOrDefault();
            if(Combat028Producer.TrooperOnly)
            {
                ObservedEntity? nearest=null;float nearestDistance=float.PositiveInfinity;
                foreach(var e in frame.AdmittedEntities)
                {
                    if(e.Team==selfTeam || e.Kind is not("Trooper" or "EnemyHero") || e.Alive!=true || e.Dormant==true)continue;
                    float distance=Vector3.DistanceSquared(e.Position,frame.Self.Position);
                    if(distance<nearestDistance){nearest=e;nearestDistance=distance;}
                }
                state.NearestLook=nearest?.Position;state.NearestLookUntil=frame.Time+.25f;
                Combat028Producer.FacingObservation(pawn,frame,nativeRange,phase.Phase,lane);
            }
            var acceptedHero=Combat028Producer.TrooperOnly?null:frame.AdmittedEntities.Where(e=>e.Kind=="EnemyHero" && e.Alive==true && Gate(e.Position) && EngagementObserver.Decision(pawn.EntityHandle,e.Handle)?.Decision.Action=="accept")
                .OrderByDescending(e=>EngagementObserver.Decision(pawn.EntityHandle,e.Handle)!.Decision.PostureAdvantage??0).FirstOrDefault();
            state.LastFightDecision=acceptedHero!=null;
            var attackTarget=rotateFarm?rotateTarget:acceptedHero??trooper;
            CombatController.OfferLaneTarget(pawn.EntityHandle,attackTarget?.Handle,attackTarget?.Kind??"Trooper");
            if(!Combat028Producer.TrooperOnly && SoulActuator.HasRequest(pawn.EntityHandle))
            {
                CombatController.ReleaseLane(pawn,command);
                SoulActuator.Apply(pawn,command,true,Gate);
            }
            else CombatController.Apply(pawn,command,true,(current,target)=>FireGate(state,current,target));
            if(GlobalVars.CurTime>=state.LogAt || state.LastReason!=plan.Reason)
            {
                state.LogAt=GlobalVars.CurTime+1;state.LastReason=plan.Reason;
                Log("movement-source",new{actor=pawn.EntityHandle,lane,move,
                    laneGoalSource=geometry.Provenance,planningTick=GlobalVars.TickCount,intentTime=state.IntentAt,planningPeriod=.2f,
                    intentScope="pure derived values, no retained PolicyFrame; attack admission fresh at game-frame composition",nativeHull=0,nativeLegWorldDistanceLimit=1000,nativeStartSnapLimit=500,nativeGoalSnapLimit=200,nativeSeed="approved ground cluster/probe anchor; native hull0 snap, deltaZ<=150, rail distance>100",negativeCacheQuantization=25,nativeRetryPeriod=1,nativeRouteLength=state.Route?.Path.Length,
                    routeComplete=state.Route!=null,movementSource=state.Route==null?"hold; no complete native movement route":"native complete path follower",
                    nativeBrainUsed=false});
                Log("position",new{actor=pawn.EntityHandle,lane,sourceFrame=frame.AuditId,riverY,phase.Phase,phase.ExitKind,phase.NextAction,phase.Cause,phase.OpportunityTarget,rotateFarm,farmTarget=farm?.Handle,plan.Reason,plan.FriendlyFront,plan.EnemyFront,supportFront,plan.GroundedFriendlyCount,
                    supportFrontSource="n2 10.01.34 developer default: second-furthest grounded friendly, always/all phases; fewer than2 approved pin; diagnostic classifier unchanged",
                    goalDeadband=50,candidateSetupMs,admissionMs,selfHealth,outsideOnly,emergency,currentUnsafe,structureSegmentSafe,selfHealthAuthority="owned self health, explicit n2 structure-safety ruling",state.Position.LastFrontObservedAt,plan.EnemyCoverageKnown,plan.UnknownEnemyCandidates,
                    enemyCoverageScope="withheld local enemy-lane candidate count; no raw identity/position disclosure or global absence claim",plan.WavePresent,plan.FrontComplete,plan.ThreatCoverageKnown,move,routeComplete=state.Route!=null,
                    laneGoalGeometrySource=geometry.Provenance,
                    movementRouteSource=state.Route==null?"none; complete native route unavailable":"native Nav.FindPath hull0, complete endpoint, NavPathFollower steering",
                    movementRouteLength=state.Route?.Path.Length,
                    movementRouteAuthority="fitted lines define lane-scale goals; this field records the actual native movement route and length, not a claim that a fitted polyline is walkable",
                    destination=new{x=destination.X,y=destination.Y,z=destination.Z},target=attackTarget?.Handle,engagementDecision=acceptedHero==null?null:EngagementObserver.Decision(pawn.EntityHandle,acceptedHero.Handle),
                    structureExclusion=envelope.Structures,envelope.UnknownRangeBound,envelope.UnknownBoundSources,structureRangeSource="guardian/barrack VData player-autoattack range; walker/patron max authored weapon range; unsourced structures use logged bound; not exhaustive ability reach",
                    classifiedDestination,groundSource=groundDestination.Source,groundDestination.PinnedRetreat,classifierOffLevel,classifierLevel=classifierLevel.Item1,classifierLevelSource=classifierLevel.Item2,
                    classifierOriginalProgress=actorProjection.Progress,classifierXYProgress=classifierXY.Progress,classifierRailDistance,
                    nextWaypoint=next,nextWaypointProgress=geometry.Project(next,frame.Self.Team).Progress,actorProgress=geometry.Project(frame.Self.Position,frame.Self.Team).Progress,safeStep,retreatStep,groundRetreatStep,groundRejoinStep,
                    groundGateAuthority="movement only: native-complete route to pinned behind-guardian retreat, or decreasing classifier lateral distance with unchanged front/structure exclusions; attack gate unchanged",
                    nativeWaypoints=state.Route?.Path.Waypoints.Select(w=>new{w.Position,w.Traverse}).ToArray(),
                    nextActionLimit=rotateFarm && rotateTarget==null?"no admitted safe farm; hold/fallback pending opportunity":null,
                opportunities="admitted target and actor inside assigned-lane front/structure envelope; ordinary attack opportunity, no hidden HP last-hit timing",
                    fallback=plan.WavePresent?null:plan.Reason});
            }
            RecordBounds(pawn.EntityHandle,frame.AuditId,envelope,plan);
            double actionAndLogMs=Stopwatch.GetElapsedTime(stageStart).TotalMilliseconds;
            if(captureMs+policyMs+routeMs+actionAndLogMs>5)Log("planning-cost",new{actor=pawn.EntityHandle,candidateSetupMs,admissionMs,captureMs,policyMs,envelopeMs,planMs,proactiveMs,routeMs,actionAndLogMs});
            return true;
        }
        catch(Exception ex)
        {GlobalNav.SetRetreat(pawn.EntityHandle,false);Bots.SetMoveInput(command,pawn,pawn.Position);CombatController.DisableLane(pawn.EntityHandle);SoulActuator.Withdraw(pawn.EntityHandle);CombatController.ReleaseLane(pawn,command);SoulActuator.Apply(pawn,command,true);Log("error",new{actor=pawn.EntityHandle,error=ex.GetType().Name,ex.Message});return true;}
    }
    private static readonly Dictionary<uint,(float Radius,string Source)> CollisionRadii=new();
    private static (float Radius,string Source) Radius(CBaseEntity entity,float fallback)
    {
        if(CollisionRadii.TryGetValue(entity.EntityHandle,out var value))return value;
        var collision=entity.Collision;
        if(collision!=null)
        {
            var a=collision.Mins;var b=collision.Maxs;float x=MathF.Max(MathF.Abs(a.X),MathF.Abs(b.X)),y=MathF.Max(MathF.Abs(a.Y),MathF.Abs(b.Y));
            float radius=MathF.Sqrt(x*x+y*y);
            if(float.IsFinite(radius) && radius>0)value=(radius,"native local collision OBB XY circumradius; conservative under rotation");
            else value=(fallback,"developer fallback: native XY bounds absent/zero/nonfinite");
        }
        else value=(fallback,"developer fallback: no native collision representation");
        CollisionRadii[entity.EntityHandle]=value;
        Log("public-collision-geometry",new{handle=entity.EntityHandle,radius=value.Radius,source=value.Source,fallback,
            authority="n2 04.56.07 public structure collision geometry / owned self hull; separate explicit map/self geometry authority, not enemy hero knowledge"});
        return value;
    }
    private static void UpdateObstacles(CCitadelPlayerPawn pawn,PolicyFrame frame,State state)
    {
        var own=Radius(pawn,24);state.OwnRadius=own.Radius;state.OwnRadiusSource=own.Source;
        state.Obstacles=frame.AdmittedEntities.Where(e=>e.Kind=="Structure" && e.Alive==true).Select(e=>{
            var native=CBaseEntity.FromHandle(e.Handle);var radius=native is{IsValid:true}?Radius(native,64):(64f,"developer fallback64: native handle unavailable");
            return new PublicGroundObstacle(e.Handle,e.Position,radius.Item1,radius.Item2);
        }).ToArray();
    }
    private static void ApplyRecovery(CCitadelPlayerPawn pawn,CCitadelUserCmdPB command,State state)
    {
        float now=GlobalVars.CurTime;var position=pawn.Position;
        if(state.Recovery.Unresolved && Vector3.Distance(position,ApprovedGroundMovement.Pinned(state.Lane))<=25)state.Recovery.ReachedPin();
        string action=state.Recovery.Observe(now,position,state.IntentMove && Vector3.Distance(position,state.IntentPoint)>25,state.Route!=null);
        if(action=="sidestep-started")state.EpisodeObstacle=state.Obstacles.MinBy(o=>Vector3.DistanceSquared(o.Position,position));
        var nearest=state.EpisodeObstacle;
        if(action=="sidestep-started")
        {
            var seed=GroundStuckRecovery.Side(position,state.IntentPoint,nearest?.Position);var snapped=Nav.GetNearestPoint(seed,maxDistance:200,hull:0);
            state.SideValid=snapped!=null && MathF.Abs(snapped.Value.Z-seed.Z)<=150 && ApprovedGroundMovement.RailDistance(state.Lane,snapped.Value)>100;
            state.SidePoint=snapped??position;
            Log("stuck-episode",new{actor=pawn.EntityHandle,state.Recovery.Episode,action,position,obstacle=nearest,displacement=Vector3.Distance(position,state.Recovery.EpisodeOrigin),seed,snapped,state.SideValid,until=state.Recovery.Until,
                requestedSeconds=.45,maximumSeconds=.5,maximumTries=3,windowSeconds=10,state.OwnRadius,state.OwnRadiusSource});
        }
        if(action=="sidestep-ended" || action=="stuck-unresolved")
        {
            state.Route=null;state.RepathAt=0;state.HasIntent=false;
            Log("stuck-episode",new{actor=pawn.EntityHandle,state.Recovery.Episode,action,position,obstacle=nearest,displacement=Vector3.Distance(position,state.Recovery.EpisodeOrigin),
                outcome=action=="stuck-unresolved"?"hold at pin":Vector3.Distance(position,state.Recovery.EpisodeOrigin)>=20?"sidestep moved; replan, recovery not yet proven":"sidestep no progress; replan"});
        }
        if(state.Recovery.Active)
        {
            bool move=state.SideValid && now>=state.IntentAt && now-state.IntentAt<=.25f && state.GroundThreatGate?.Invoke(state.SidePoint)==true && state.StructureTraverse?.Invoke(position,state.SidePoint)==true && RetreatWaypointAllowed(state,position,state.SidePoint);
            Bots.SetMoveInput(command,pawn,move?state.SidePoint:position,lookAt:state.IntentLook);
            RecordEscape(pawn.EntityHandle,state,position,state.SidePoint,move);
        }
    }
    private static int LastCollisionTraceTick=-1;
    internal static void ObserveStationaryRoute(CCitadelPlayerPawn pawn)
    {
        if(Environment.GetEnvironmentVariable("N5_COLLISION_DIAGNOSTIC")!="1" || !Actors.TryGetValue(pawn.EntityHandle,out var state) ||
            !state.IntentMove || !state.HasIntent || Vector3.Distance(pawn.Position,state.IntentPoint)<=50 || pawn.AbsVelocity.LengthSquared()>=100 || LastCollisionTraceTick==GlobalVars.TickCount)return;
        LastCollisionTraceTick=GlobalVars.TickCount;
        try
        {
            var collision=pawn.Collision;if(collision==null)return;
            var origin=pawn.Position;var direction=Vector3.Normalize(state.IntentPoint-origin);
            var center=origin+(collision.Mins+collision.Maxs)*.5f;var end=center+direction*MathF.Min(200,Vector3.Distance(origin,state.IntentPoint));
            var trace=CGameTrace.Create();trace.Fraction=float.NaN;long start=Stopwatch.GetTimestamp();
            DeadworksManaged.Api.Trace.SimpleTrace(center,end,RayType_t.Line,RnQueryObjectSet.All,collision.InteractsWith,collision.InteractsExclude,collision.InteractsAs,collision.CollisionGroup,ref trace,pawn);
            double traceMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            var guardians=GameEntities.OfType<Schema.CNPC_TrooperBoss>().Where(b=>b.m_iLane==state.Lane && b.Entity is{IsValid:true} e && e.TeamNum==pawn.TeamNum && e.SubclassVData?.Name is "npc_boss_tier1" or "alt_npc_boss_tier1")
                .Select(b=>b.Entity!).Where(e=>Vector3.DistanceSquared(origin,e.Position)<=500*500).Select(e=>new{handle=e.EntityHandle,position=e.Position,rotation=e.Rotation,
                    localMins=e.Collision?.Mins,localMaxs=e.Collision?.Maxs,boundingRadius=e.Collision?.BoundingRadius}).ToArray();
            Log("collision-diagnostic",new{actor=pawn.EntityHandle,lane=state.Lane,origin,velocity=pawn.AbsVelocity,next=state.IntentPoint,goal=state.Goal,
                actorLocalMins=collision.Mins,actorLocalMaxs=collision.Maxs,actorRadius=collision.BoundingRadius,collisionGroup=collision.CollisionGroup.ToString(),
                maskAs=(ulong)collision.InteractsAs,maskWith=(ulong)collision.InteractsWith,maskExclude=(ulong)collision.InteractsExclude,
                center,end,traceMs,fraction=float.IsFinite(trace.Fraction)?trace.Fraction:(float?)null,trace.StartInSolid,
                hit=trace.HitEntity?.EntityHandle,hitClass=trace.HitEntity?.DesignerName,guardians,
                diagnosticOnly=true,policyInput=false,scope="one line trace/native tick maximum, only1Hz stationary route samples; actual actor collision masks; local OBB bounds not rotated/world-transformed; no avoidance or actuation"});
        }
        catch(Exception error){Log("collision-diagnostic-error",new{actor=pawn.EntityHandle,error=error.GetType().Name,error.Message,policyInput=false});}
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || Environment.GetEnvironmentVariable("N5_LANE_AUTOSTART")!="1") return;
        StructureIdentityInventory.Tick();
        foreach(uint actor in BotOwnership.Snapshot()) if(BotOwnership.IsInitialized(actor) && !Actors.ContainsKey(actor))
        {Actors[actor]=new();Log("autostart",new{actor,source="N5_LANE_AUTOSTART=1; owned initialized bot only"});}
    }
    protected override void OnStartupServerCore()=>Clear();
    protected override void OnEntityCreatedCore(EntityCreatedEvent e){StructureIdentityInventory.Created(e.Entity.EntityHandle);NativeCandidateInventory.Created(e.Entity.EntityHandle);}
    protected override void OnEntityDeletedCore(EntityDeletedEvent e){StructureIdentityInventory.Deleted(e.Entity.EntityHandle);NativeCandidateInventory.Deleted(e.Entity.EntityHandle);Remove(e.Entity.EntityHandle);}
}
