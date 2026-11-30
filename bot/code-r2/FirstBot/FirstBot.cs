using DeadworksManaged.Game;
using MetaBot.Model;
using System.Numerics;
using System.Diagnostics;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.NativeBridge;

// Headless adaptation of the source-checked FirstBot exercise. This is a probe,
// not a claim that the gameplay policy or server compatibility has passed.
public sealed partial class FirstBot : N5PluginBase
{
    public override string Name => "FirstBot";
    // Developer probe thresholds; runtime logs identify the exact governing rule.
    private const float WaypointRadius = 25f;
    private const float ArrivalRadius3D = 55f;
    private const float MinimumTravel3D = 195f;
    private const float BrakeDistance3D = 120f;
    private const float StallSeconds = 5f;
    private const float ProgressStep3D = 5f;
    private const float ArrivalHoldSeconds = 2f;
    private const float MinimumStartSeparation = 80f;
    private sealed class Motion
    {
        public required Vector3 Goal;
        public required Vector3 Start;
        public NavPathFollower? Follower;
        public required string Mode;
        public bool Ordered;
        public bool Arrived;
        public bool Stalled;
        public long Commands;
        public long Applied;
        public long InputsApplied,InputsExpired;public int MaximumInputLag;
        public readonly CCitadelUserCmdPB Scratch=new(){Base=new CBaseUserCmdPB{Viewangles=new CMsgQAngle(),ButtonsPb=new CInButtonStatePB()}};
        public float BestDistance;
        public float LastProgress;
        public bool? FirstApply;
        public bool Ready;
        public int? IntendedLane;
        public float? WithinSince;
        public float? BrainFalseSince;
        public int BrainRetries;
        public long BrakeCommands;
        public float LastBrakeScale = 1f;
    }
    private readonly Dictionary<uint, Motion> _owned = new();
    private sealed record InputSlot(uint Actor,uint Controller,Motion Motion,ScalarCommandIntent Intent){internal int FireTick=int.MinValue;}
    private readonly Dictionary<int,InputSlot> _inputs=new();
    private readonly HashSet<uint> _initialized = new();
    private bool? _previousAi;
    private float _nextReport;
    private float _nextAttempt;
    private int _attempts;
    private bool _autostartDone;
    private float? _runStarted;
    private bool _quitRequested;

    private static object Point(Vector3 p) => new { x = p.X, y = p.Y, z = p.Z };
    private static void Log(string kind, object data)
    {
        var copied=new { kind, time = GlobalVars.CurTime, data };
        if(LeashingNativeController.Enabled&&!PluginFrameCosts.WindowEnded)EvidenceJournalWorker.EnqueueDiagnostic("N5_PROBE",copied);
        else Console.WriteLine("N5_PROBE " + JsonSerializer.Serialize(copied));
    }

    protected override void OnLoadCore(bool isReload)
    {
        Console.WriteLine("N5_PHASE_CONFIG "+JsonSerializer.Serialize(new{enabled=LeashingNativeController.PhaseGateEnabled,endingWalkerCount=2,walkerScope="both teams development default",phaseSets="cumulative",sideCampSeconds=120,runeSeconds=300}));
        Console.WriteLine("N5_RUN58_FLAGS "+JsonSerializer.Serialize(new{targetChoice=LeashingNativeController.TargetChoiceActive,holdDelivery=Environment.GetEnvironmentVariable("N5_HOLD_DELIVERY"),arrivalInhibit=Environment.GetEnvironmentVariable("N5_OWN_ARRIVAL_INHIBIT"),w1=Environment.GetEnvironmentVariable("N5_HOLD_RETASK_W1")}));
        Console.WriteLine("N5_SEAM_CONFIG "+JsonSerializer.Serialize(LeashingNativeController.SeamConfiguration));
        if(NativeBridgeSeats.YieldEnabled)
            Console.WriteLine("N1_FIRSTBOT_YIELD "+JsonSerializer.Serialize(new{yieldsSeats=true,
                scope="FirstBot seats bots and runs its AI-off guard; it composes, orders, aims and writes input for none of its seats"}));
        Log("load", new { candidate = "firstbot-headless-1", framework = "v0.6.5", isReload,
            autostart = Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART") == "1",
            thresholds = new { WaypointRadius, ArrivalRadius3D, MinimumTravel3D, BrakeDistance3D,
                StallSeconds, ProgressStep3D, ArrivalHoldSeconds, MinimumStartSeparation },
            arrivalDomain = "3D", followerDomain = "XY", braking = "axis-scaling-unverified-hypothesis" });
    }

    [GameEventHandler("entity_killed")]
    public HookResult PhaseObjectiveKilled(GameEvent e)=>LeashingNativeController.PhaseObjectiveDeath(e);

    [Command("probe_bots", Description = "Headless movement probe: both|path|brain")]
    public void Add(Caller caller, string mode = "both")
    {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Add");
        if (mode is not ("both" or "path" or "brain")) throw new CommandException("Use both, path or brain.");
        Log("trigger", new { source = caller.Player == null ? "server-console" : "player-console", mode });
        if (!TryAdd(mode)) caller.Reply("Probe refused; inspect N5_PROBE refusal log.");
    }

    private bool TryAdd(string mode)
    {
        if (!GameRules.IsValid) { Log("refused", new { reason = "game-rules-unready" }); return false; }
        // Under N5_OBSERVE_FIXTURE no owned fixture may run: they turn native AI OFF (SetAiEnabled(false)) and add OWNED actors.
        if(ObserveFixture.Enabled){Log("refused",new{mode,reason="N5_OBSERVE_FIXTURE: owned probe / lane / leash fixtures are disabled in observe mode"});return false;}
        if(Environment.GetEnvironmentVariable("N5_LEASHING_SLICE")=="1")return TryAddLeashingFixture();
        if(Environment.GetEnvironmentVariable("N5_LANE_AUTOSTART")=="1")return TryAddLaneFixture();
        // Resolve an actual map entity each attempt; never infer an origin from zero coordinates.
        var origins = Entities.All.Where(e => e.IsValid &&
            (e.DesignerName.Contains("spawn", StringComparison.OrdinalIgnoreCase) ||
             e.Classname.Contains("Spawn", StringComparison.OrdinalIgnoreCase)))
            .Select(e => e.DesignerName).Distinct()
            .SelectMany(Entities.ByDesignerName)
            .Where(e => e.IsValid).OrderBy(e => e.EntityHandle).ToList();
        bool longRoute = Environment.GetEnvironmentVariable("N5_PROBE_LONG_ROUTE") == "1";
        var modes = mode == "both" ? new[] { "path", "brain" } : new[] { mode };
        foreach (var origin in origins)
        {
            var anchor = Nav.GetNearestPoint(origin.Position);
            if (anchor == null) continue;
            var goal = Nav.GetRandomPoint(anchor.Value, minDistance: longRoute ? 1800f : 450f,
                maxDistance: longRoute ? 3000f : 900f);
            if (goal == null) continue;
            var plans = new List<(string Mode, Vector3 Start, NavPath Path)>();
            for (int index = 0; index < modes.Length; index++)
            {
                var start = Nav.GetNearestPoint(anchor.Value + new Vector3(index * 140f, 0, 0));
                if (start == null || plans.Any(p => Vector3.Distance(p.Start, start.Value) < MinimumStartSeparation)) break;
                if (Vector3.Distance(start.Value, goal.Value) < (longRoute ? 1500f : 250f)) break;
                var path = GlobalNav.FindPath(start.Value, goal.Value, hull: 0, allowPartial: false);
                if (path == null || Vector3.Distance(path.End, goal.Value) > 40f) break;
                if (longRoute && !HasTurnOrHeightChange(path)) break;
                plans.Add((modes[index], start.Value, path));
            }
            if (plans.Count != modes.Length) continue;
            _previousAi ??= Bots.AiEnabled;
            bool before = Bots.AiEnabled;
            bool switched = Bots.SetAiEnabled(false);
            bool after = Bots.AiEnabled;
            Log("ai-state", new { previous = before, requested = false, result = switched, observed = after });
            if (!switched || after) { Log("refused", new { reason = "ai-switch-unavailable" }); return false; }
            bool success = true;
            foreach (var plan in plans)
            {
                if (_owned.Values.Any(m => m.Mode == plan.Mode)) continue;
                Log("origin", new { origin.DesignerName, origin.Classname, origin.Name,
                    entityPosition = Point(origin.Position), snapped = Point(plan.Start),
                    goal = Point(goal.Value), mode = plan.Mode, routeLength = plan.Path.Length,
                    longRoute, hasTurnOrHeightChange = HasTurnOrHeightChange(plan.Path),
                    waypointCount=plan.Path.Waypoints.Count });
                for(int waypoint=0;waypoint<plan.Path.Waypoints.Count;waypoint++)
                {
                    var w=plan.Path.Waypoints[waypoint];
                    Log("route-waypoint",new {mode=plan.Mode,index=waypoint,total=plan.Path.Waypoints.Count,
                        position=Point(w.Position),traverse=w.Traverse.ToString()});
                }
                var bot = Bots.Add(Heroes.Inferno, team: 2, position: plan.Start,
                    difficulty: BotDifficulty.Easy, assignLane: false);
                if (bot == null) { Log("refused", new { reason = "bot-add-null", mode = plan.Mode }); success = false; continue; }
                _owned[bot.EntityHandle] = new Motion {
                    Start = plan.Start, Goal = goal.Value, Mode = plan.Mode,
                    Follower = plan.Mode == "path" ? new NavPathFollower(plan.Path, arriveRadius: WaypointRadius) : null,
                    BestDistance = Vector3.Distance(plan.Start, goal.Value), LastProgress = GlobalVars.CurTime,
                    Ready = _initialized.Contains(bot.EntityHandle)
                };
                BotOwnership.Register(bot.EntityHandle,_initialized.Contains(bot.EntityHandle),BotDifficulty.Easy);
                Log("added", new { handle = bot.EntityHandle, mode = plan.Mode, start = Point(plan.Start), goal = Point(goal.Value) });
            }
            return success;
        }
        Log("refused", new { reason = "no-map-spawn-with-complete-nav-route", spawnCandidates = origins.Count });
        return false;
    }

    private bool _laneModelsWarmed;
    private bool TryAddLaneFixture()
    {
        LaneGeometryCatalog.Update();
        if(!new[]{1,4,6}.All(lane=>LaneGeometryCatalog.Current.ContainsKey(lane)))
        {Log("refused",new{reason="three selected lane geometries required"});return false;}
        if(!_laneModelsWarmed)
        {
            if(GlobalVars.CurTime>=15)throw new InvalidOperationException("Synthetic warmup refused outside first15seconds");
            long warmStart=Stopwatch.GetTimestamp();
            var warmup=LaneModelWarmup.Run(LaneGeometryCatalog.Current,ApprovedGroundMovement.ClassifierReference);
            ApprovedGroundMovement.WarmSynthetic();
            var pathBranches=RetreatPathEvaluation.WarmSynthetic(LaneGeometryCatalog.Current,ApprovedGroundMovement.ClassifierReference);
            _laneModelsWarmed=true;
            Log("synthetic-model-warmup",new{elapsedMs=Stopwatch.GetElapsedTime(warmStart).TotalMilliseconds,
                branches=warmup.Branches.Concat(pathBranches).ToArray(),warmup.FirstFrameEqual,
                scope="initialization only; pure synthetic values and SDK managed path processing; local decision state discarded; only static map geometry and CLR code/serializer type metadata warmed; no mutable policy caches, native calls, issued admissions, controllers or commands"});
        }
        StructureIdentityInventory.Prime();NativeCandidateInventory.Prime(); // read-only identity seeds before any actor is added
        var plans=new List<(int Lane,Vector3 Fixture,Vector3 Spawn,float Behind,string Provenance,int Attempts)>();
        foreach(int lane in new[]{1,4,6})
        {
            if(_owned.Values.Any(state=>state.IntendedLane==lane))continue;
            var geometry=LaneGeometryCatalog.Current[lane];
            var fixture=ApprovedGroundMovement.Pinned(lane);
            var snap=Nav.GetNearestPoint(fixture,maxDistance:500,hull:0);
            float? displacement=snap==null?null:Vector3.Distance(fixture,snap.Value);
            if(snap!=null)ApprovedGroundMovement.ValidateHold(lane,geometry,snap.Value);
            bool accepted=displacement<=50;
            Log("lane-fixture-snap",new{lane,pinned=Point(fixture),snapped=snap==null?null:Point(snap.Value),displacement,maximumDisplacement=50,accepted,
                provenance=ApprovedGroundMovement.Pin(lane),authority="n2 04.42.09 exact pinned point; no runtime alternative search"});
            if(!accepted){Log("refused",new{lane,reason="approved pinned snap missing or moved over50; no runtime search"});return false;}
            plans.Add((lane,fixture,snap!.Value,0,"n2 04.42.09 pinned ground fixture, source s08-004-18",1));
        }
        // Plan every required initial position before creating any actor.
        _previousAi ??= Bots.AiEnabled;
        bool previous=Bots.AiEnabled,result=Bots.SetAiEnabled(false),observed=Bots.AiEnabled;
        Log("ai-state",new{previous,requested=false,result,observed});
        if(!result || observed)return false;
        foreach(var plan in plans)
        {
            long addStart=Stopwatch.GetTimestamp();
            var pawn=Bots.Add(Heroes.Inferno,2,plan.Spawn,BotDifficulty.Easy,assignLane:false);
            Log("native-add-cost",new{lane=plan.Lane,elapsedMs=Stopwatch.GetElapsedTime(addStart).TotalMilliseconds,handle=pawn?.EntityHandle,
                scope="native initial bot creation; warmup setup only"});
            if(pawn==null){Log("refused",new{reason="lane fixture native creation failed",lane=plan.Lane});return false;}
            _owned[pawn.EntityHandle]=new(){Start=plan.Spawn,Goal=plan.Spawn,Mode="lane-"+plan.Lane,IntendedLane=plan.Lane,
                BestDistance=0,LastProgress=GlobalVars.CurTime,Ready=_initialized.Contains(pawn.EntityHandle)};
            BotOwnership.Register(pawn.EntityHandle,_initialized.Contains(pawn.EntityHandle),BotDifficulty.Easy);
            bool assigned=pawn.SetBotLane((LaneColor)plan.Lane);
            Log("lane-fixture-created",new{handle=pawn.EntityHandle,lane=plan.Lane,assigned,observedBotLane=(int)pawn.BotLane,
                controllerLane=pawn.Controller==null?(int?)null:(int)pawn.Controller.AssignedLane,
                fixture=Point(plan.Fixture),spawn=Point(plan.Spawn),pinnedZ=plan.Fixture.Z,snappedZ=plan.Spawn.Z,attemptCount=plan.Attempts,pinnedDisplacementLimit=50,nativeSnapLimit=500,geometry=plan.Provenance,
                setup="n2-approved pinned ground fixture, native hull0 snap within50; all positions planned before adds; no relocation after creation",
                movement="lane policy native path follower; native brain movement not used"});
        }
        return true;
    }

    private static bool HasTurnOrHeightChange(NavPath path)
    {
        var points = path.Waypoints;
        for (int i = 1; i < points.Count; i++)
        {
            if (MathF.Abs(points[i].Position.Z - points[i - 1].Position.Z) >= 18f) return true;
            if (i < 2) continue;
            var a = points[i - 1].Position - points[i - 2].Position;
            var b = points[i].Position - points[i - 1].Position;
            if (a.LengthSquared() > 1f && b.LengthSquared() > 1f &&
                Vector3.Dot(Vector3.Normalize(a), Vector3.Normalize(b)) < 0.95f) return true;
        }
        return false;
    }

    protected override void OnProcessUsercmdsCore(ProcessUsercmdsEvent e)
    {
        if(e.Paused || !_inputs.TryGetValue(e.PlayerSlot,out var input))return;
        if(NativeBridgeSeats.FirstBotYields(input.Actor))return;   // the native bridge drives this seat
        int tick=PluginFrameCosts.MeasuredTick; // Clock already captured by measurement wrapper; no native query here.
        if(LeashAiGuard.NativeAim)
        {
            foreach(var command in e.Usercmds){input.Motion.Commands++;LeashingNativeController.ApplyNativeInput(input.Actor,input.Intent,command,tick);LeashingNativeController.ApplyLevelUpCursor(input.Actor,command);}
            return;
        }
        foreach(var command in e.Usercmds)
        {
            input.Motion.Commands++;
            if(!input.Intent.Controls)continue;
            bool fresh=!PluginFrameCosts.WindowEnded && input.Intent.Fresh(tick);
            var value=input.Intent;
            var target=command.Base??=new CBaseUserCmdPB();
            target.Forwardmove=fresh?value.Forward:0;target.Leftmove=fresh?value.Left:0;
            var buttons=target.ButtonsPb??=new CInButtonStatePB();
            if(fresh&&input.FireTick==int.MinValue)input.FireTick=tick; // first callback consuming this intent owns its fire bit
            buttons.Buttonstate1=fresh?value.Buttons1At(tick,input.FireTick):0;buttons.Buttonstate2=fresh?value.Buttons2At(tick,input.FireTick):0;buttons.Buttonstate3=fresh?value.Buttons3At(tick,input.FireTick):0;
            if(fresh)
            {
                var angles=target.Viewangles??=new CMsgQAngle();angles.X=value.Pitch;angles.Y=value.Yaw;angles.Z=value.Roll;
                input.Motion.InputsApplied++;input.Motion.MaximumInputLag=Math.Max(input.Motion.MaximumInputLag,tick-value.DecisionTick);
            }
            else input.Motion.InputsExpired++;
            if(LeashingNativeController.Enabled)EvidenceJournalWorker.EnqueueDiagnostic("N5_DIRECTION_COMMAND",new{
                actor=input.Actor,tick,command=input.Motion.Commands,mode="AI-off",fresh,
                forward=target.Forwardmove,left=target.Leftmove,held=buttons.Buttonstate1,changed=buttons.Buttonstate2,scroll=buttons.Buttonstate3,
                directionsHeld=buttons.Buttonstate1&MetaBot.Decision.Motor.DirectionalInput.Mask,
                directionsChanged=buttons.Buttonstate2&MetaBot.Decision.Motor.DirectionalInput.Mask});
        }
    }
    private void ComposeForFrame(CCitadelPlayerPawn pawn,Motion state,CCitadelUserCmdPB cmd)
    {

            if(LeashingNativeController.Enabled)
            {if(state.IntendedLane is{} lane)LeashingNativeController.Register(pawn,lane);LeashingNativeController.Apply(pawn,cmd);return;}
            if(LaningController.Apply(pawn,cmd)) return;
            if(CombatController.Apply(pawn,cmd)) return;
            if (state.Arrived || state.Stalled)
            {
                Bots.SetMoveInput(cmd, pawn, pawn.Position, lookAt: state.Goal);
                SoulActuator.Apply(pawn,cmd);
                return;
            }
            if (state.Mode == "brain")
            {
                var brain = pawn.BotBrain;
                if (brain == null) return;
                if (!state.Ordered)
                {
                    brain.MoveTo(state.Goal, run: true, tolerance: 40f);
                    state.Ordered = true; state.BrainFalseSince = null;
                    Log("move-request", new { handle = pawn.EntityHandle, mode = state.Mode });
                }
                bool applied = brain.ApplyMovement(cmd, lookAt: state.Goal);
                if (state.FirstApply == null)
                {
                    state.FirstApply = applied;
                    Log("first-apply", new { handle = pawn.EntityHandle, applied });
                }
                if (applied) { state.Applied++; state.BrainFalseSince = null; }
                else if (Vector3.Distance(pawn.Position,state.Goal) > ArrivalRadius3D)
                {
                    state.BrainFalseSince ??= GlobalVars.CurTime;
                    // Pinned Deadworks CAI_BaseNPC.MoveTo: native paths may SCHED_FAIL;
                    // reissue after failure. Developer bounds: 1s quiet, three retries (n2 01.02.54).
                    if (GlobalVars.CurTime-state.BrainFalseSince >= 1f && state.BrainRetries < 3)
                    {
                        Log("brain-retry",new {handle=pawn.EntityHandle,attempt=++state.BrainRetries,
                            schedule=brain.Schedule,npcState=brain.State.ToString(),brainPosition=Point(brain.Position),pawnPosition=Point(pawn.Position),
                            reason="native-no-movement-outside-arrival-for-1s",source="CAI_BaseNPC.MoveTo docs d210ecf2"});
                        brain.MoveTo(state.Goal,run:true,tolerance:40f);
                        state.BrainFalseSince = null;
                    }
                }
            }
            else if (state.Follower is { } follower)
            {
                var next = follower.Update(pawn.Position);
                var target = next ?? (Vector3.Distance(pawn.Position, state.Goal) > WaypointRadius ? state.Goal : pawn.Position);
                Bots.SetMoveInput(cmd, pawn, target, lookAt: state.Goal,
                    jump: next != null && follower.ShouldJump(pawn.Position));
                if (next != null || target != pawn.Position) state.Applied++;
                float distance = Vector3.Distance(pawn.Position, state.Goal);
                if (distance < BrakeDistance3D && cmd.Base is { } baseCmd)
                {
                    float scale = Math.Clamp(distance / BrakeDistance3D, 0.1f, 1f);
                    state.BrakeCommands++; state.LastBrakeScale=scale;
                    float beforeForward=baseCmd.Forwardmove,beforeLeft=baseCmd.Leftmove;
                    baseCmd.Forwardmove *= scale;
                    baseCmd.Leftmove *= scale;
                    Log("braking",new {handle=pawn.EntityHandle,command=state.Commands,distance,scale,
                        velocity=Point(pawn.AbsVelocity),speed=pawn.AbsVelocity.Length(),
                        beforeForward,beforeLeft,afterForward=baseCmd.Forwardmove,afterLeft=baseCmd.Leftmove,
                        source="developer-axis-scaling-candidate; velocity observation is not causal proof"});
                }
            }
            SoulActuator.Apply(pawn,cmd);
    }
    private readonly ActorCompositionBudget _compositionBudget=new();
    private void PlanCommandIntents()
    {
        int tick=GlobalVars.TickCount;bool controls=LeashAiGuard.NativeAim||!Bots.AiEnabled;
        if(LeashingNativeController.Enabled)ControllerHost.Pump();
        if(MetaBot.ReplicaControlFlag.Enabled)MetaBot.ReplicaControl.CheckSeating(GlobalVars.CurTime);
        _compositionBudget.Begin();
        foreach(var entry in _owned.OrderByDescending(e=>_compositionBudget.Priority(e.Key,tick)))
        {
            if(NativeBridgeSeats.FirstBotYields(entry.Key))continue;   // the native bridge drives this seat: no intent, no leash registration
            var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(entry.Key);
            if(pawn is not {IsValid:true,IsAlive:true} || !entry.Value.Ready || pawn.Controller is not{} controller)continue;
            if(controls && !_compositionBudget.Admit(entry.Key,tick))
            {
                Log("composition-deferred",new{actor=entry.Key,tick,triggerMs=_compositionBudget.TriggerMs,
                    budgetMs=ActorCompositionBudget.LimitMs,deadlineTick=tick+1,source="n2 developer default; prior two-tick intent retained; deferred actor first next tick; deadline overrides budget"});
                continue;
            }
            long actorStart=Stopwatch.GetTimestamp();
            var state=entry.Value;var scratch=state.Scratch;var cmd=scratch.Base!;
            cmd.Forwardmove=0;cmd.Leftmove=0;cmd.Viewangles!.X=0;cmd.Viewangles.Y=0;cmd.Viewangles.Z=0;
            cmd.ButtonsPb!.Buttonstate1=0;cmd.ButtonsPb.Buttonstate2=0;cmd.ButtonsPb.Buttonstate3=0;
            if(controls)ComposeForFrame(pawn,state,scratch);
            var angles=cmd.Viewangles!;var buttons=cmd.ButtonsPb!;
            var intent=new ScalarCommandIntent(tick,tick+2,controls,cmd.Forwardmove,cmd.Leftmove,angles.X,angles.Y,angles.Z,
                buttons.Buttonstate1,buttons.Buttonstate2,buttons.Buttonstate3,CurrentFireOnly:LeashingNativeController.Enabled);
            _inputs[controller.Slot]=new(entry.Key,controller.EntityHandle,state,intent);
            _compositionBudget.Complete(Stopwatch.GetElapsedTime(actorStart).TotalMilliseconds);
        }
        if(LeashingNativeController.Enabled)ControllerHost.EndFrame();
    }

    protected override void OnGameFrameCore(bool simulating, bool firstTick, bool lastTick)
    {
        if (!simulating) return;
        RecordOnlyControl.Tick();
        RecordOnlyControl.ObserveGameState();
        _runStarted ??= GlobalVars.CurTime;
        bool m1GameEnded=MetaBot.Decision.Fixtures.LeashingFixture.M1&&GameRules.IsValid&&GameRules.GameState.ToString() is "PostGame" or "PostGamePlayOfTheGame";
        if (!_quitRequested && float.TryParse(Environment.GetEnvironmentVariable("N5_RUN_SECONDS"),
            System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture,
            out var duration) && float.IsFinite(duration) && duration >= 10f &&
            (GlobalVars.CurTime - _runStarted >= duration || m1GameEnded))
        {
            _quitRequested = true;
            Log("run-ended", new { duration, reason = m1GameEnded?"native-game-end":"operator-requested-bounded-probe",gameState=GameRules.IsValid?GameRules.GameState.ToString():null,gameTime=GlobalVars.CurTime });
            RecordOnlyControl.Stop();
            PluginFrameCosts.EndWindow();
            long shutdownStart=Stopwatch.GetTimestamp();
            bool shutdownComplete=false;
            try
            {
                try{PolicyPerception.Flush(true);}catch(Exception error){EvidenceJournalWorker.Invalidate("final audit flush: "+error.Message);}
                if(LeashingNativeController.Enabled)ControllerHost.Finish();
                shutdownComplete=EvidenceJournalWorker.DrainForQuit();
            }
            catch(Exception error){Console.WriteLine("N5_EVIDENCE_INVALID shutdown drain: "+error.Message);}
            finally
            {
                Console.WriteLine("N5_SHUTDOWN_EVIDENCE "+System.Text.Json.JsonSerializer.Serialize(new{elapsedMs=Stopwatch.GetElapsedTime(shutdownStart).TotalMilliseconds,complete=shutdownComplete,scope="post-window final admission summary plus worker drain before native quit"}));
                Server.ExecuteCommand("quit");
            }
            return;
        }
        if(LeashingNativeController.Enabled&&GameRules.IsValid&&!LeashAiGuard.Verify())
        {_inputs.Clear();return;}
        TickObserveFixture();
        if (!_autostartDone && (Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART") == "1"||(MetaBot.ReplicaControlFlag.Enabled&&LeashingNativeController.Enabled)) &&   // run 167: CONTROL implies the leash fixture autostart; nothing else started it
            GameRules.IsValid && GlobalVars.CurTime >= _nextAttempt)
        {
            _nextAttempt = GlobalVars.CurTime + 5f;
            Log("trigger", new { source = "autostart", attempt = ++_attempts });
            _autostartDone = TryAdd("both") || _attempts >= 12;
        }
        PlanCommandIntents();
        if (GlobalVars.CurTime < _nextReport) return;
        _nextReport = PeriodicWorkSchedule.Next(GlobalVars.CurTime,1,.1875f);
        foreach (var id in _owned.Keys.ToArray())
        {
            var pawn = CBaseEntity.FromHandle<CCitadelPlayerPawn>(id);
            if (pawn == null || !pawn.IsValid) { Log("removed", new { handle = id }); _owned.Remove(id); continue; }
            var state = _owned[id];
            float distance = Vector3.Distance(pawn.Position, state.Goal);
            float moved = Vector3.Distance(pawn.Position, state.Start);
            if (distance < state.BestDistance - ProgressStep3D) { state.BestDistance = distance; state.LastProgress = GlobalVars.CurTime; }
            float distanceXY = Vector2.Distance(new(pawn.Position.X, pawn.Position.Y), new(state.Goal.X, state.Goal.Y));
            Log("sample", new { handle = id, mode = state.Mode, position = Point(pawn.Position),
                velocity = Point(pawn.AbsVelocity), brainSchedule=state.Mode=="brain" ? pawn.BotBrain?.Schedule : null,
                brainPosition=state.Mode=="brain" && pawn.BotBrain is { } sampledBrain ? Point(sampledBrain.Position) : null,
                inputsApplied=state.InputsApplied,inputsExpired=state.InputsExpired,maxInputLagTicks=state.MaximumInputLag,
                inputScope="game-frame composition; scalar usercmd apply only; max2-tick intent age",brainRetries=state.BrainRetries,brakeCommands=state.BrakeCommands,lastBrakeScale=state.LastBrakeScale,
                distance, distanceXY, arrivalDomain = "3D", moved, pawn.Health, commands = state.Commands, applied = state.Applied });
            if(state.IntendedLane!=null){LaningController.ObserveStationaryRoute(pawn);continue;} // Movement-probe terminals do not apply to the lane fixture.
            if (state.Arrived && distance > ArrivalRadius3D)
            {
                state.Arrived = false; state.WithinSince = null; state.Ordered = false;
                state.LastProgress = GlobalVars.CurTime;
                Log("arrival-lost", new { handle = id, mode = state.Mode, distance, moved });
            }
            if (state.Ready && !state.Arrived && !state.Stalled)
            {
                if (distance <= ArrivalRadius3D && moved >= MinimumTravel3D)
                {
                    state.WithinSince ??= GlobalVars.CurTime;
                    if (GlobalVars.CurTime - state.WithinSince >= ArrivalHoldSeconds)
                    {
                        state.Arrived = true;
                        Log("arrival", new { handle = id, mode = state.Mode, distance, moved, heldSeconds = GlobalVars.CurTime - state.WithinSince });
                    }
                }
                else if (GlobalVars.CurTime - state.LastProgress >= StallSeconds)
                {
                    state.Stalled = true;
                    Log("stall", new { handle = id, mode = state.Mode, distance, moved, commands = state.Commands });
                }
                if (distance > ArrivalRadius3D) state.WithinSince = null;
            }
        }
    }

    protected override void OnEntityDeletedCore(EntityDeletedEvent e)
    {
        foreach(int slot in _inputs.Where(p=>p.Value.Actor==e.Entity.EntityHandle || p.Value.Controller==e.Entity.EntityHandle).Select(p=>p.Key).ToArray())_inputs.Remove(slot);
        if(LeashingNativeController.Enabled)LeashingNativeController.Deleted(e.Entity.EntityHandle);
        _owned.Remove(e.Entity.EntityHandle);
        BotOwnership.Remove(e.Entity.EntityHandle);
        _initialized.Remove(e.Entity.EntityHandle);
    }
    protected override void OnPawnHeroInitializedCore(CCitadelPlayerPawn pawn)
    {
        if(LeashingNativeController.Enabled&&!_owned.ContainsKey(pawn.EntityHandle)&&pawn.Controller is{} owner&&LeashingNativeController.TryControllerLane(owner.EntityHandle,out int recoveredLane))
        {
            _owned[pawn.EntityHandle]=new(){Start=pawn.Position,Goal=pawn.Position,Mode="leash-"+pawn.TeamNum+"-"+recoveredLane,IntendedLane=recoveredLane,Ready=true};
            BotOwnership.Register(pawn.EntityHandle,true,BotDifficulty.Easy);
        }
        _initialized.Add(pawn.EntityHandle);
        BotOwnership.MarkInitialized(pawn.EntityHandle);
        if(ObserveFixture.Lanes.TryGetValue(pawn.EntityHandle,out int observeLane))
        {
            // The leash fixture's ready-time lane call, for an UNOWNED observe seat; nothing else.
            bool observeAssigned=pawn.SetBotLane((LaneColor)observeLane);
            Log("observe-lane-assignment-ready",new{handle=pawn.EntityHandle,lane=observeLane,result=observeAssigned,observedBotLane=(int)pawn.BotLane});
            return;
        }
        if (!_owned.TryGetValue(pawn.EntityHandle, out var state)) return;
        state.Ready = true;
        if(state.IntendedLane is{} lane)
        {
            bool result=pawn.SetBotLane((LaneColor)lane);
            Log("lane-assignment-ready",new{handle=pawn.EntityHandle,lane,result,observedBotLane=(int)pawn.BotLane,
                controllerLane=pawn.Controller==null?(int?)null:(int)pawn.Controller.AssignedLane});
        }
        state.LastProgress = GlobalVars.CurTime;
        Log("hero-ready", new { handle = pawn.EntityHandle, mode = state.Mode });
    }
    protected override void OnStartupServerCore()
    {
        ObserveFixture.Reset();_observeFixtureDone=false;_observeFixtureAttempts=0;_observeFixtureNext=0;
        ControllerHost.Reset();
        RecordOnlyControl.Reset();
        _compositionBudget.Clear();
        _owned.Clear();_inputs.Clear(); BotOwnership.Clear(); _initialized.Clear(); _previousAi = null; _nextReport = 0; _nextAttempt = 0; _attempts = 0; _autostartDone = false;
        _runStarted = null; _quitRequested = false;
    }
    [GameEventHandler("entity_killed")]
    public HookResult HeroFinisherKilled(GameEvent e)=>LeashingNativeController.HeroPublicDeath(e);
    protected override void OnModifierEventCore(ModifierEvent e)=>LeashingNativeController.Damage(e);
    [Command("probe_clear", Description = "Remove owned probe bots and restore AI")]
    public void Clear(Caller caller) {
        using var callbackCost=PluginFrameCosts.Measure(Name,"Clear"); Cleanup(); caller.Reply("Probe bots removed."); }
    private void Cleanup()
    {
        _compositionBudget.Clear();
        _inputs.Clear();
        foreach (var id in _owned.Keys.ToArray())
        {
            var controller = CBaseEntity.FromHandle<CCitadelPlayerPawn>(id)?.Controller;
            if (controller != null) Server.Kick(controller.Slot);
            BotOwnership.Remove(id);
        }
        _owned.Clear();
        if(LeashAiGuard.NativeAim)LeashAiGuard.Restore();
        else if (_previousAi is { } previous)
        {
            bool result = Bots.SetAiEnabled(previous);
            Log("ai-restored", new { requested = previous, result, observed = Bots.AiEnabled });
        }
        _previousAi = null;
    }
    protected override void OnUnloadCore()
    {
        try { RecordOnlyControl.Stop(); Cleanup(); }
        finally { _hostServices.Dispose(); }
    }    public sealed override void OnAbilityAttempt(AbilityAttemptEvent e)
    {
        if(NativeBridgeSeats.YieldEnabled&&e.Controller?.GetHeroPawn() is{} seat&&NativeBridgeSeats.FirstBotYields(seat.EntityHandle))return;   // the native bridge drives this seat
        LeashingNativeController.ObserveNativeZipline(e);LeashingNativeController.ApplyLevelUpButtons(e);LeashingNativeController.ApplyHoldMantleBlock(e);LeashingNativeController.ApplyRuneMeleePort(e);LeashingNativeController.ApplyAbilityPort(e);LeashingNativeController.ApplyMidBossFirePort(e);LeashingNativeController.ApplyZiplineTravelPort(e);
        if(!LeashingNativeController.OwnArrivalDiagnosticsEnabled)return;
        using var cost=PluginFrameCosts.Measure(Name,"OnAbilityAttempt");
        LeashingNativeController.ObserveOwnArrivalAttempt(e);
    }

}
