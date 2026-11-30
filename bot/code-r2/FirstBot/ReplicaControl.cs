using System.Numerics;
using Bot.Utility.ValveReplica;
namespace MetaBot;
// N5_REPLICA_CONTROL (n6; design 2026.11.30-05.33_plan_replica-control-design.md). Default OFF. When on, the replica's own
// schedule, goal point and enemy drive the bot through our movement executor and the existing native-aim path, in place of the
// utility policy's. Valve's brain keeps running underneath and still owns path finding, steering, view, aim and fire.
internal static class ReplicaControlFlag
{
    internal static readonly bool Requested=Environment.GetEnvironmentVariable("N5_REPLICA_CONTROL")=="1";
    // It reads values Valve's brain wrote (EXACT_INPUTS, CAPTURED_STAND) that a controlling replica no longer has, and it needs the
    // shadow's input gathering. Fail closed: refuse, and say why once.
    internal static readonly string? Refusal=!Requested?null:!ValveReplicaFlag.Enabled?"needs N5_VALVE_REPLICA=1"
        :ValveReplicaFlag.ExactInputs?"refuses N5_VALVE_REPLICA_EXACT_INPUTS=1":ValveReplicaFlag.CapturedStand?"refuses N5_VALVE_REPLICA_CAPTURED_STAND=1":!NativePickLos.Enabled?"needs N7_VALVE_PICK_LOS=1 (the replica ranks enemies through its own LOS probe)":null;
    internal static readonly bool Enabled=Requested&&Refusal is null;
}
// Demo switches (both default OFF) for a run-105-style replica demo: our own purchases and our own ability planning and level-up are
// switched off at the source of each existing gate. They do NOT stop Valve's native brain from casting an ability it schedules
// (the replica yields ability schedules to it) or from buying natively if the game does so; stopping that needs a native hook.
internal static class ReplicaDisable
{
    internal static readonly bool Buy=Environment.GetEnvironmentVariable("REPLICA_DISABLE_BUY")=="1";
    internal static readonly bool Abilities=Environment.GetEnvironmentVariable("REPLICA_DISABLE_ABILITIES")=="1";
}
internal static class ReplicaControl
{
    // Control-only timings the decode does not give (declared, logged on every order row as `assumptions`):
    // a hold or yielded stretch re-selects after this many seconds; a leg counts as arrived inside Valve's own 100 u.
    internal const double HoldRecheckSeconds=2.0;
    // n2 R5: a MOVE that neither arrives nor is refused ends as Failed after this long (declared, not decoded).
    internal const double MoveTimeoutSeconds=120.0;
    // A running PUSH_LANE MOVE re-reads the replica's own lane goal this often (declared, not decoded). Without it the goal stays the point
    // chosen at the first selection (about 6 s in, creeps not out, spawn-side), the bot arrives there, the movement executor holds, and
    // Valve's native schedule walks the lane. The goal moves with the lane front; the executor re-requests when it moves GoalChange or more.
    internal const double GoalRefreshSeconds=1.0;
    // n2 R6: a "held" actor that travels farther than this from where the hold began was moved by Valve, not held.
    internal const float HoldDisplacementLimit=100f;
    // n2 R3: Valve's +0x1898 re-evaluate flag is a Valve-brain output; under control the replica declares it false and never reads it.
    internal const string Assumptions="HoldRecheck=2.0s;RetreatArrival=100u(as PUSH_LANE);RetreatHome=substitute;PathBuilt=unknown;MoveTimeout=120s;GoalRefresh=1.0s(declared);Reevaluate=false(declared)";
    sealed class State
    {
        public uint Life;public ValveScheduler Scheduler=new(ValveScheduleLadder.Decoded());
        public ValveControlOrder? Order;public double OrderAt;public string? NativeScheduleAtOrder;
        public int Selections,Yields,Holds,Moves,MoveFailures,MoveTimeouts,Refusals;
        public ReplicaEnemyState? EnemyState;public uint? EnemyNow;public bool? WasAlive;public readonly Dictionary<uint,float> Seen=new();public int EnemySteps,EnemyRepicks;
        public bool Refused;public Vector3 OrderPos;public int FramesHold,FramesHoldMoved;public float HoldMaxDisplacement;
        public int FramesControlled,FramesYielded,FramesNoOrder,FramesEnemyAgrees,FramesEnemyCompared,NativeScheduleChanges;
        public string? LastNativeSchedule;public int PeekDisagreements;public bool NotDelegationNoted;public double GoalAt;public int GoalRefreshes,GoalMoves;
    }
    static readonly Dictionary<uint,State> Actors=new();
    static State Of(uint handle,uint life)
    {
        if(!Actors.TryGetValue(handle,out var s)||s.Life!=life)Actors[handle]=s=new State{Life=life};
        return s;
    }
    // The order the controller should apply this frame, null when none is in force (flag off, dead, nothing selected yet).
    internal static bool TryOrder(uint handle,uint life,out ValveControlOrder order)
    {
        order=default;
        if(!ReplicaControlFlag.Enabled||!Actors.TryGetValue(handle,out var s)||s.Life!=life||s.Order is not{} o)return false;
        order=o with{Enemy=s.EnemyNow};return true;
    }
    // n2 condition C3, measured per actor every frame: frames the replica controlled versus yielded, how often Valve's own schedule
    // changed while we held an order (an ownership signal, not yet proven to be a loss), and how often m_hEnemy equals the replica pick.
    internal static void Tally(uint handle,uint life,Vector3 pawn,string? nativeSchedule,uint? nativeEnemy)
    {
        var s=Of(handle,life);
        if(s.Order is not{} o){s.FramesNoOrder++;return;}
        if(o.Action==ValveControlAction.Yield)s.FramesYielded++;
        else if(o.Action==ValveControlAction.Hold)
        {
            // n2 R6: a HOLD asks for no travel, so Valve moves the bot; it is its own column, and a hold that wandered is native.
            s.FramesHold++;float d=Vector3.Distance(pawn,s.OrderPos);s.HoldMaxDisplacement=MathF.Max(s.HoldMaxDisplacement,d);
            if(d>HoldDisplacementLimit)s.FramesHoldMoved++;
        }
        else s.FramesControlled++;
        if(nativeSchedule!=s.LastNativeSchedule){if(s.LastNativeSchedule is not null)s.NativeScheduleChanges++;s.LastNativeSchedule=nativeSchedule;}
        if(s.EnemyNow is{} want&&want!=0){s.FramesEnemyCompared++;if(nativeEnemy==want)s.FramesEnemyAgrees++;}
    }
    // n2 R3/R4 (05:49, 05:53): the replica OWNS its enemy retention. ReplicaEnemyState holds its own last pick, its own seeded deadline
    // and its own dirty events; its memory is built by the host from public entity state and our own LOS probe, never Valve's list.
    // n6 audit of NativeBrainObserver's hosted-think inputs (read from the code, not run): the Valve-brain fields that STILL reach the replica's
    // schedule or goal under control. Each is a read of Valve's brain or bot-manager state, listed so none is silent. n2 decides whether any must go.
    internal const string ValveBrainInputsStillRead="PendingAbility(+0x1890: yield trigger for BotUseAbility);Takeover(SupportAlly gate);BrainDisabled gate(convars+native);LastAbilityTime(carried on the native fields for row logging only; no replica code reads it)";
    internal const string EnemyAssumptions="EnemyMemory=public census+own LOS probe;SeenSampledAtRepick;SeenGrace=ValveBrainData.SeenGracePeriod(declared);RepickInterval=0.2s(declared,n8 unconfirmed);Jitter=0;Dirty=EnemyDied(resolve)+OwnDeath+OwnRespawn only;PickRange=brain VData constant";
    static object EnemyRow(State s)
    {
        if(s.EnemyState is not{} e)return new{steps=s.EnemySteps};
        var n=e.Snapshot;
        return ReplicaRowJson.Enemy(n,s.EnemySteps,s.EnemyRepicks,EnemyAssumptions);
    }
    // Called every think frame the actor is observed (cheap between deadlines: resolveHeld + Keep only; `perception` runs only at a re-pick).
    internal static void StepEnemy(uint handle,uint life,float now,bool alive,Vector3 eye,int team,ValveDifficulty difficulty,bool? obscured,
        Func<IReadOnlyList<ValveMemoryEntry>?> perception,Func<uint,ValveMemoryEntry?> resolveHeld,Func<uint,bool?>? los,Vector3 origin)
    {
        var s=Of(handle,life);
        s.EnemyState??=new ReplicaEnemyState(ValveRngStreams.Seed(0,handle,ValveSubsystem.Perturb));
        if(s.WasAlive is{} was&&was!=alive)s.EnemyState.Notify(alive?ReplicaDirtyEvent.OwnRespawn:ReplicaDirtyEvent.OwnDeath);
        s.WasAlive=alive;
        if(!alive){s.EnemyNow=null;return;}
        s.EnemySteps++;
        int before=s.EnemyState.Snapshot.DrawCount;
        s.EnemyState.Step(now,eye,team,perception,difficulty,resolveHeld,obscured,los,origin);
        if(s.EnemyState.Snapshot.DrawCount!=before)s.EnemyRepicks++;
        s.EnemyNow=s.EnemyState.Enemy;
    }
    // The replica's own sightings: a candidate the LOS probe sees now is stamped now; the map is the replica's memory, never Valve's.
    internal static Dictionary<uint,float> Sightings(uint handle,uint life,float now)
    {
        var m=Of(handle,life).Seen;
        foreach(var h in m.Where(kv=>now-kv.Value>2*(float)ValveBrainData.SeenGracePeriod).Select(kv=>kv.Key).ToList())m.Remove(h);
        return m;
    }
    // The per-actor totals as of each order row (frames after the last selection are not yet counted in the last row).
    static object Totals(State s)=>new{framesControlled=s.FramesControlled,framesYielded=s.FramesYielded,framesHold=s.FramesHold,framesHoldMoved=s.FramesHoldMoved,holdMaxDisplacement=ReplicaRowJson.Fin(s.HoldMaxDisplacement),moveFailures=s.MoveFailures,moveTimeouts=s.MoveTimeouts,nativeRefusals=s.Refusals,framesNoOrder=s.FramesNoOrder,nativeScheduleChanges=s.NativeScheduleChanges,
        enemyCompared=s.FramesEnemyCompared,enemyAgrees=s.FramesEnemyAgrees,peekDisagreements=s.PeekDisagreements};
    // One cheap test per frame: does the replica's scheduler end its schedule now? Called before the observer's emit gate.
    internal static bool Due(uint handle,uint life,double now,Vector3 pawn,bool alive,bool? zipUsable,bool? holdingIdol,string? nativeSchedule)
    {
        var s=Of(handle,life);
        if(!alive)return false;                                          // a dead bot has no order; the first frame alive selects
        return Ends(s,now,pawn,nativeSchedule,zipUsable,holdingIdol)||GoalRefreshDue(s,now);
    }
    static bool Ends(State s,double now,Vector3 pawn,string? nativeSchedule,bool? zipUsable,bool? holdingIdol)
        =>s.Scheduler.WouldEnd(now,Status(s,now,pawn,nativeSchedule),Conditions(zipUsable,holdingIdol),TaskInputs(s,pawn));
    // A running PUSH_LANE MOVE whose goal has not been re-read for GoalRefreshSeconds: the host thinks again, the schedule is NOT re-selected.
    static bool GoalRefreshDue(State s,double now)
        =>s.Order is{Action:ValveControlAction.Move,Schedule:ValveSchedule.BotPushLane}&&now-s.GoalAt>=GoalRefreshSeconds;
    // The ONE place the interrupt conditions are built, so the per-frame peek (Due) and the selection (Select) cannot disagree about
    // whether a schedule ends; a disagreement would run the full think every frame without ever selecting.
    static ValveCondition Conditions(bool? zipUsable,bool? holdingIdol)
        =>ValveConditions.Gather(new ValveConditionFacts(false,false,false,zipUsable,null,holdingIdol),out _);
    static ValveTaskInputs? TaskInputs(State s,Vector3 pawn)
        =>s.Order is{Action:ValveControlAction.Move,Goal:{} g}?new ValveTaskInputs(g,pawn,null):null;
    // The current task's status from what we observe. MOVE: ValveTaskSemantics (arrival inside 100 u) via TaskInputs; HOLD and
    // YIELD complete after the declared recheck, and a YIELD also when Valve's own native schedule moves on.
    static ValveTaskStatus Status(State s,double now,Vector3 pawn,string? nativeSchedule)
    {
        if(s.Order is not{} o)return ValveTaskStatus.Running;
        if(o.Action==ValveControlAction.Move)
        {
            // PUSH_LANE is decoded by ValveTaskSemantics through TaskInputs. Any other travelling schedule (RETREAT_WALK) is declared:
            // arrival inside the same 100 u completes the task, nothing else does (never a guessed completion).
            bool arrived=o.Goal is{} g&&Vector3.Distance(pawn,g)<ValveTaskSemantics.PushLaneTolerance;
            if(arrived)return o.Schedule==ValveSchedule.BotPushLane?ValveTaskStatus.Running:ValveTaskStatus.Complete;   // PUSH_LANE arrival is decoded in TaskInputs
            // n2 R5: an unreachable goal must not hold one schedule for the match. The adapter's NativeRefused or the declared timeout fails it.
            return s.Refused||now-s.OrderAt>=MoveTimeoutSeconds?ValveTaskStatus.Failed:ValveTaskStatus.Running;
        }
        bool nativeMoved=o.Action==ValveControlAction.Yield&&nativeSchedule is not null&&s.NativeScheduleAtOrder is not null&&nativeSchedule!=s.NativeScheduleAtOrder;
        return nativeMoved||now-s.OrderAt>=HoldRecheckSeconds?ValveTaskStatus.Complete:ValveTaskStatus.Running;
    }
    // Called on a Due frame, after the hosted think ran on the same inputs: re-select with the replica's own facts and store the order.
    internal static ValveControlOrder? Select(uint handle,uint life,int tick,double now,Vector3 pawn,ValveShadowResult shadow,ValveReplayHosted? hosted,Vector3? retreatHome,string? nativeSchedule,bool? zipUsable,bool? holdingIdol)
    {
        if(shadow.AssumedFacts is not{} shadowFacts)return null;
        var facts=shadowFacts with{ReevaluateFlag=false};                  // R3: never Valve's +0x1898                 // fail closed: no facts, no order
        var s=Of(handle,life);
        var executor=LeashingNativeController.ExecutorOf(handle)?.ToString();   // the observer may not name the controller; the row says applied or computed only
        var ending=s.Order is{Action:ValveControlAction.Move}?Status(s,now,pawn,nativeSchedule):ValveTaskStatus.Running;
        if(ending==ValveTaskStatus.Failed){s.MoveFailures++;if(!s.Refused)s.MoveTimeouts++;}
        if(GoalRefreshDue(s,now)&&!Ends(s,now,pawn,nativeSchedule,zipUsable,holdingIdol))return RefreshGoal(s,handle,life,tick,now,hosted,retreatHome);
        var step=s.Scheduler.Tick(now,Status(s,now,pawn,nativeSchedule),Conditions(zipUsable,holdingIdol),facts,TaskInputs(s,pawn));
        if(step.Ended==ValveScheduleEnd.None&&s.Order is not null){s.PeekDisagreements++;return null;}   // Due said yes, Tick said no: counted, never silent
        var order=ValveControlPlan.Plan(s.Scheduler.Current,s.Scheduler.Rule,new ValveControlGoals(hosted?.GoalPreSnap,retreatHome),s.EnemyNow);
        s.Order=order;s.OrderAt=now;s.GoalAt=now;s.OrderPos=pawn;s.Refused=false;s.NativeScheduleAtOrder=nativeSchedule;s.Selections++;
        switch(order.Action){case ValveControlAction.Move:s.Moves++;break;case ValveControlAction.Hold:s.Holds++;break;default:s.Yields++;break;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_ORDER",new{actor=handle,life,tick,time=ReplicaRowJson.Fin(now),cause=step.Cause,schedule=ValveSchedules.NativeName(order.Schedule),rule=order.Rule,
            action=order.Action.ToString(),why=order.Cause,goal=order.Goal is{} g?ReplicaRowJson.Fin3(g.X,g.Y,g.Z):null,enemy=order.Enemy,enemyState=EnemyRow(s),shadowEnemyForComparisonOnly=shadow.ReplicaEnemy,shadowEnemyReason=shadow.ReplicaEnemyReason,
            assumedInputs=shadow.Assumptions,controlAssumptions=Assumptions,valveBrainInputsStillRead=ValveBrainInputsStillRead,selections=s.Selections,moves=s.Moves,holds=s.Holds,yields=s.Yields,totals=Totals(s),nativeSchedule,
            executor,applied=executor==nameof(MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation)});   // applied: the order is applied only on the Delegation executor; any other actor's row is computed, not applied (n2 06:35)
        return order;
    }
    // Keeps the schedule and the order's identity; only the goal point is re-read from the replica's own hosted lane goal. A MOVE with no goal keeps the old one.
    static ValveControlOrder? RefreshGoal(State s,uint handle,uint life,int tick,double now,ValveReplayHosted? hosted,Vector3? retreatHome)
    {
        s.GoalAt=now;s.GoalRefreshes++;
        if(s.Order is not{Goal:{} old}o0)return null;
        var next=ValveControlPlan.Plan(s.Scheduler.Current,s.Scheduler.Rule,new ValveControlGoals(hosted?.GoalPreSnap,retreatHome),s.EnemyNow);
        if(next.Action!=ValveControlAction.Move||next.Goal is not{} g||!float.IsFinite(g.X+g.Y+g.Z))return null;
        float moved=Vector3.Distance(old,g);
        s.Order=next;s.Refused=false;
        if(moved<GoalLogMinimum)return next;
        s.GoalMoves++;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_GOAL",new{actor=handle,life,tick,time=ReplicaRowJson.Fin(now),from=ReplicaRowJson.Fin3(old.X,old.Y,old.Z),to=ReplicaRowJson.Fin3(g.X,g.Y,g.Z),moved=ReplicaRowJson.Fin(moved),
            refreshes=s.GoalRefreshes,goalMoves=s.GoalMoves,schedule=ValveSchedules.NativeName(next.Schedule),assumption="GoalRefresh=1.0s(declared)"});
        return next;
    }
    const float GoalLogMinimum=50f;
    // n2 R5: the movement executor reported NativeRefused for the goal we handed it; the MOVE fails at the next peek.
    internal static void NoteRefused(uint handle,uint life)
    {
        var s=Of(handle,life);
        if(s.Order is{Action:ValveControlAction.Move}&&!s.Refused){s.Refused=true;s.Refusals++;}
    }
    // Control is applied to Delegation-executor actors only (a HOLD or YIELD means "release to Valve", which only that executor does).
    // A controlled-flag actor on another executor is told once per life, never silently left uncontrolled.
    internal static void NoteNotDelegation(uint handle,uint life,string executor)
    {
        var s=Of(handle,life);if(s.NotDelegationNoted)return;s.NotDelegationNoted=true;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_SKIPPED",new{actor=handle,life,executor,why="REPLICA_CONTROL drives the Delegation executor only"});
    }
    // The command the delegation executor receives. MOVE hands it the replica's goal point; HOLD and YIELD ask for no travel, so the
    // delegation releases its request and Valve's brain moves the bot natively. Everything else in the command is left as it was.
    internal static MetaBot.Decision.Activities.LeashCommand Command(in MetaBot.Decision.Activities.LeashCommand c,in ValveControlOrder o)
        =>o.Action==ValveControlAction.Move&&o.Goal is{} g
            ?c with{Stand=MetaBot.Decision.PositionEstimate.From(g,MetaBot.Decision.SourceId.Replica),MoveRequested=true,HoldOnly=false}
            :c with{Stand=default,MoveRequested=false,HoldOnly=false};
}
