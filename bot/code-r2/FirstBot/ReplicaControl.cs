using System.Numerics;
using Bot.Utility.ValveReplica;
namespace MetaBot;
// REPLICA_CONTROL host side (design 2026.11.30-05.33_plan_replica-control-design.md). Everything here is inert unless N5_REPLICA_CONTROL=1.
// When on, the replica of Valve's bot brain (src/Utility/ValveReplica: schedule ladder, scheduler, goal point, enemy pick) chooses what
// each team-2 bot does, and our Delegation movement executor and the native-aim path carry it out in place of the utility policy.
// Valve's own brain keeps running underneath and still owns path finding, steering, view, aim and fire.
// Rule C4: nothing Valve's brain WROTE (its schedule, goal, enemy, re-evaluate flag) feeds an order; the replica reads game state and
// its own memory only. ValveBrainInputsStillRead lists the few brain-side reads that remain, so none is silent.
// This file holds: the flags below, per-actor state (State), the per-frame peek (Due), the selection (Select) that runs the replica's
// scheduler and stores one ValveControlOrder, the tallies and rows that make control auditable, the seating guard and the command builders.
internal static class ReplicaControlFlag
{
    internal static readonly bool Requested=Environment.GetEnvironmentVariable("N5_REPLICA_CONTROL")=="1";
    // Refusal: why a requested control cannot run, or null. The replica needs the shadow's input gathering (N5_VALVE_REPLICA) and its own LOS
    // probe (N7_VALVE_PICK_LOS), and it refuses the two shadow modes that read values Valve's brain wrote (EXACT_INPUTS, CAPTURED_STAND).
    // Fail closed: the flag stays off and the reason is stated once.
    internal static readonly string? Refusal=!Requested?null:!ValveReplicaFlag.Enabled?"needs N5_VALVE_REPLICA=1"
        :ValveReplicaFlag.ExactInputs?"refuses N5_VALVE_REPLICA_EXACT_INPUTS=1":ValveReplicaFlag.CapturedStand?"refuses N5_VALVE_REPLICA_CAPTURED_STAND=1":!NativePickLos.Enabled?"needs N7_VALVE_PICK_LOS=1 (the replica ranks enemies through its own LOS probe)":null;
    internal static readonly bool Enabled=Requested&&Refusal is null;
    // The flags below are each default OFF, need control Enabled, and change one declared behaviour (none mirrors a Valve behaviour; each is a host choice).
    // N5_REPLICA_ARRIVE_RELEASE (n2 08:32:39): arrival sends no Stop, and a same-goal Resume is suppressed inside the declared 250 u (2D).
    internal static readonly bool ArriveRelease=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_ARRIVE_RELEASE")=="1";
    // N5_REPLICA_SAME_GOAL_NO_RESEND (n7 10:28, run180): a changed utility goal identity on the destination already travelled to sends no new MoveTo. Host choice.
    internal static readonly bool SameGoalNoResend=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_SAME_GOAL_NO_RESEND")=="1";
    // N5_REPLICA_ARRIVAL_COMPLETES (n2 08:41:49): the adapter's Arrived completes the replica's Move (and the remaining tasks of a two-task schedule such as
    // PUSH_LANE), so OUR ladder reselects. Without it arrival never ended a PUSH_LANE.
    internal static readonly bool ArrivalCompletes=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_ARRIVAL_COMPLETES")=="1";
    // N5_REPLICA_WORKING_LANE (n1; n8: native reads the working lane m_pBot+0x4990, n9: it differs from AssignedLane on 1,151 rows): the stand's lane input is the
    // observer's already-read, plausibility-checked working lane (the controller's lane when unread). No new hook, no native write. See ValveLaneInput.
    internal static readonly bool NativeLaneInput=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_WORKING_LANE")=="1";
    // N5_REPLICA_ZIPLINE_CONDITION_ALIGN (n2 09:56:39), OURS, default OFF: the ZiplineUsable interrupt is raised only when usable AND node AND reachable (Valve: usable alone, level; n8 09:55:35).
    internal static readonly bool ZipInterruptGate=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_ZIPLINE_CONDITION_ALIGN")=="1";
    // N5_REPLICA_YIELD_ENDS (n2 09:14:02): a Yield that has run its wait ends its whole (possibly multi-task) schedule, so the ladder reselects. See ValveScheduler.HostCompleteEndsSchedule.
    internal static readonly bool YieldEnds=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_YIELD_ENDS")=="1";
    // N5_REPLICA_GOAL_NAV_SNAP, DIAGNOSTIC (n2 07:43:44): snaps only the goal handed to RequestValveMove with the nav query FirstBot already uses (Nav.GetNearestPoint, 500 u, hull 0).
    // Not accepted as Valve's own snap until n8 shows PUSH_LANE uses the same query; the replica's schedule, goal and enemy are untouched.
    internal static readonly bool GoalNavSnap=Enabled&&Environment.GetEnvironmentVariable("N5_REPLICA_GOAL_NAV_SNAP")=="1";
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
    // Control-only timings the decode does not give (declared; the order row logs them as controlAssumptions):
    // HoldRecheckSeconds: a Hold or Yield stretch is complete, and the schedule reselects, after this many seconds (MOVE_WITHOUT_GOAL uses its own RandomFloat(1,2) wait).
    // StateRowSeconds: cadence of the per-actor N5_REPLICA_CONTROL_STATE row. Arrival of a Move uses Valve's own 100 u (ValveTaskSemantics.PushLaneTolerance).
    internal const double HoldRecheckSeconds=2.0,StateRowSeconds=10.0;
    // n2 R5: a MOVE that neither arrives nor is refused ends as Failed after this long (declared, not decoded).
    internal const double MoveTimeoutSeconds=120.0;
    // n2 R6: a "held" actor that travels farther than this from where the hold began was moved by Valve, not held.
    internal const float HoldDisplacementLimit=100f;
    // n2 R3: Valve's +0x1898 re-evaluate flag is a Valve-brain output; under control the replica declares it false and never reads it.
    internal const string Assumptions="HoldRecheck=2.0s;RetreatArrival=100u(as PUSH_LANE);RetreatHome=substitute;PathBuilt=unknown;MoveTimeout=120s(declared,not native);MwgWait=RandomFloat(1,2)(seeded,n8 06:53);GoalRefresh=event-driven(selection only,n8 06:53);Reevaluate=false(declared)";
    sealed class State
    {
        public bool? ZipUsableRaw,ZipNode,ZipReach;public float? ZipCooldownEnd;public uint Life;public ValveScheduler Scheduler=new(ValveScheduleLadder.Decoded()){CollapseCompletedTasks=MetaBot.ReplicaControlFlag.ArrivalCompletes};public bool Arrived;
        public ValveControlOrder? Order;public double OrderAt;public string? NativeScheduleAtOrder;
        public int Selections,Yields,Holds,Moves,MoveFailures,MoveTimeouts,Refusals;
        public ReplicaEnemyState? EnemyState;public uint? EnemyNow;public bool? WasAlive;public readonly Dictionary<uint,float> Seen=new();public int EnemySteps,EnemyRepicks;
        public bool Refused;public Vector3 OrderPos;public int FramesHold,FramesHoldMoved;public float HoldMaxDisplacement;
        public int FramesControlled,FramesControlledMoved,FramesYielded,FramesNoOrder,FramesEnemyAgrees,FramesEnemyCompared,NativeScheduleChanges;
        public string? LastNativeSchedule;public int PeekDisagreements;public bool NotDelegationNoted;public double YieldWait=HoldRecheckSeconds;public int YieldWaits;public int FramesComputedNotApplied;public float GoalDistance,GoalDistanceMax;public double StateRowAt;public string? Executor;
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
    // Per-frame tally. n2 condition C3, measured per actor every frame: frames the replica controlled versus yielded, how often Valve's own schedule
    // changed while we held an order (an ownership signal, not yet proven to be a loss), and how often m_hEnemy equals the replica pick.
    // n2 06:47: a frame counts as CONTROLLED only when the order was applicable (a Delegation executor), so a computed order on another executor is never
    // read as control; those frames are framesComputedNotApplied. Distance to the current goal is kept for every MOVE frame, and a state row is written about
    // every 10 s so a held-but-unfollowed MOVE is visible: goalDistance, its maximum, the native schedule and the executor.
    internal static void Tally(uint handle,uint life,double now,Vector3 pawn,string? nativeSchedule,uint? nativeEnemy)
    {
        var s=Of(handle,life);
        if(s.Order is not{} o){s.FramesNoOrder++;return;}
        s.Executor=LeashingNativeController.ExecutorOf(handle)?.ToString();
        bool applied=s.Executor==nameof(MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation);
        if(o.Action==ValveControlAction.Yield)s.FramesYielded++;
        else if(o.Action==ValveControlAction.Hold)
        {
            // n2 R6: a HOLD asks for no travel, so Valve moves the bot; it is its own column, and a hold that wandered is native.
            s.FramesHold++;float d=Vector3.Distance(pawn,s.OrderPos);s.HoldMaxDisplacement=MathF.Max(s.HoldMaxDisplacement,d);
            if(d>HoldDisplacementLimit)s.FramesHoldMoved++;
        }
        else if(!applied)s.FramesComputedNotApplied++;
        else
        {
            s.FramesControlled++;
            if(o.Goal is{} g)
            {
                float d=Vector3.Distance(pawn,g);s.GoalDistance=d;s.GoalDistanceMax=MathF.Max(s.GoalDistanceMax,d);
                if(d<ValveTaskSemantics.PushLaneTolerance)s.FramesControlledMoved++;   // within the arrival tolerance of the current goal
                if(now-s.StateRowAt>=StateRowSeconds)
                {
                    s.StateRowAt=now;
                    EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_STATE",new{actor=handle,life,t=ReplicaRowJson.Fin(now),executor=s.Executor,schedule=o.Schedule.ToString(),goal=ReplicaRowJson.Fin3(g.X,g.Y,g.Z),pawn=ReplicaRowJson.Fin3(pawn.X,pawn.Y,pawn.Z),goalDistance=ReplicaRowJson.Fin(d),goalDistanceMax=ReplicaRowJson.Fin(s.GoalDistanceMax),nativeSchedule,orderAge=ReplicaRowJson.Fin(now-s.OrderAt),totals=Totals(s)});
                }
            }
        }
        if(nativeSchedule!=s.LastNativeSchedule){if(s.LastNativeSchedule is not null)s.NativeScheduleChanges++;s.LastNativeSchedule=nativeSchedule;}
        if(s.EnemyNow is{} want&&want!=0){s.FramesEnemyCompared++;if(nativeEnemy==want)s.FramesEnemyAgrees++;}
    }
    // n6 audit of NativeBrainObserver's hosted-think inputs (read from the code, not run): the Valve-brain fields that STILL reach the replica's
    // schedule or goal under control. Each is a read of Valve's brain or bot-manager state, listed so none is silent. n2 decides whether any must go.
    internal const string ValveBrainInputsStillRead="PendingAbility(+0x1890: yield trigger for BotUseAbility);Takeover(SupportAlly gate);BrainDisabled gate(convars+native);LastAbilityTime(carried on the native fields for row logging only; no replica code reads it)";
    internal const string EnemyAssumptions="EnemyMemory=public census+own LOS probe;SeenSampledAtRepick;SeenGrace=ValveBrainData.SeenGracePeriod(declared);RepickInterval=0.2s(declared,n8 unconfirmed);Jitter=0;Dirty=EnemyDied(resolve)+OwnDeath+OwnRespawn only;PickRange=brain VData constant";
    // n2 R3/R4 (05:49, 05:53): the replica OWNS its enemy retention. ReplicaEnemyState holds its own last pick, its own seeded deadline
    // and its own dirty events; its memory is built by the host from public entity state and our own LOS probe, never Valve's list.
    static object EnemyRow(State s)
    {
        if(s.EnemyState is not{} e)return new{steps=s.EnemySteps};
        var n=e.Snapshot;
        return ReplicaRowJson.Enemy(n,s.EnemySteps,s.EnemyRepicks,EnemyAssumptions);
    }
    // Advances the replica's enemy pick (Valve: UpdateEnemies, then ChooseEnemy, per think). Called every think frame the actor is observed (cheap between deadlines: resolveHeld + Keep only; `perception` runs only at a re-pick).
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
    static object Totals(State s)=>new{framesControlled=s.FramesControlled,framesWithinGoal=s.FramesControlledMoved,framesComputedNotApplied=s.FramesComputedNotApplied,goalDistance=ReplicaRowJson.Fin(s.GoalDistance),goalDistanceMax=ReplicaRowJson.Fin(s.GoalDistanceMax),framesYielded=s.FramesYielded,framesHold=s.FramesHold,framesHoldMoved=s.FramesHoldMoved,holdMaxDisplacement=ReplicaRowJson.Fin(s.HoldMaxDisplacement),moveFailures=s.MoveFailures,moveTimeouts=s.MoveTimeouts,nativeRefusals=s.Refusals,framesNoOrder=s.FramesNoOrder,nativeScheduleChanges=s.NativeScheduleChanges,
        enemyCompared=s.FramesEnemyCompared,enemyAgrees=s.FramesEnemyAgrees,peekDisagreements=s.PeekDisagreements};
    // One cheap test per frame: does the replica's scheduler end its schedule now (Valve: the CAI re-selects only when a schedule ends)? Called before the observer's emit gate.
    internal static bool Due(uint handle,uint life,double now,Vector3 pawn,bool alive,bool? zipUsable,bool? holdingIdol,string? nativeSchedule)
    {
        var s=Of(handle,life);
        if(!alive)return false;                                          // a dead bot has no order; the first frame alive selects
        return Ends(s,now,pawn,nativeSchedule,zipUsable,holdingIdol);
    }
    // Sets the scheduler's YIELD_ENDS switch for the next peek or tick: on only while the flag is on AND the current order is a Yield. Returns s for chaining.
    static State YieldEnds(State s){s.Scheduler.HostCompleteEndsSchedule=MetaBot.ReplicaControlFlag.YieldEnds&&s.Order is{Action:ValveControlAction.Yield};return s;}
    static bool Ends(State s,double now,Vector3 pawn,string? nativeSchedule,bool? zipUsable,bool? holdingIdol,bool? zipNode=null,bool? zipReach=null,float? zipCooldownEnd=null)
        =>YieldEnds(s).Scheduler.WouldEnd(now,Status(s,now,pawn,nativeSchedule),Conditions(Gate(s,zipUsable),holdingIdol),TaskInputs(s,pawn));
    // The facts the gate uses are the ones stored at the last think (Due peeks every frame, before the finder runs).
    static bool? Gate(State s,bool? zipUsable)=>MetaBot.ReplicaControlFlag.ZipInterruptGate?ValveConditions.GatedZiplineUsable(zipUsable,s.ZipNode,s.ZipReach):zipUsable;
    // The ONE place the interrupt conditions are built, so the per-frame peek (Due) and the selection (Select) cannot disagree about
    // whether a schedule ends; a disagreement would run the full think every frame without ever selecting.
    static ValveCondition Conditions(bool? zipUsable,bool? holdingIdol)
        =>ValveConditions.Gather(new ValveConditionFacts(false,false,false,zipUsable,null,holdingIdol),out _);
    static ValveTaskInputs? TaskInputs(State s,Vector3 pawn)
        =>s.Order is{Action:ValveControlAction.Move,Goal:{} g}?new ValveTaskInputs(g,s.Arrived?g:pawn,null):null;   // Arrived (flag ON only): the adapter reached the goal it SENT, so the pawn counts as at g
    // The current task's status from what we observe (the host's half of the CAI task loop). MOVE: Complete on arrival inside 100 u (PUSH_LANE decoded in
    // ValveTaskSemantics through TaskInputs, others declared here), Failed on a refusal or the declared timeout, else Running. HOLD and YIELD complete after
    // the declared recheck or wait, and a YIELD also when Valve's own native schedule moves on.
    static ValveTaskStatus Status(State s,double now,Vector3 pawn,string? nativeSchedule)
    {
        if(s.Order is not{} o)return ValveTaskStatus.Running;
        if(o.Action==ValveControlAction.Move)
        {
            // PUSH_LANE is decoded by ValveTaskSemantics through TaskInputs. Any other travelling schedule (RETREAT_WALK) is declared:
            // arrival inside the same 100 u completes the task, nothing else does (never a guessed completion).
            bool arrived=o.Goal is{} g&&Vector3.Distance(pawn,g)<ValveTaskSemantics.PushLaneTolerance;
            if(s.Arrived)return ValveTaskStatus.Complete;
            if(arrived)return o.Schedule==ValveSchedule.BotPushLane?ValveTaskStatus.Running:ValveTaskStatus.Complete;   // PUSH_LANE arrival is decoded in TaskInputs
            // n2 R5: an unreachable goal must not hold one schedule for the match. The adapter's NativeRefused or the declared timeout fails it.
            return s.Refused||now-s.OrderAt>=MoveTimeoutSeconds?ValveTaskStatus.Failed:ValveTaskStatus.Running;
        }
        bool nativeMoved=o.Action==ValveControlAction.Yield&&nativeSchedule is not null&&s.NativeScheduleAtOrder is not null&&nativeSchedule!=s.NativeScheduleAtOrder;
        return nativeMoved||now-s.OrderAt>=s.YieldWait?ValveTaskStatus.Complete:ValveTaskStatus.Running;
    }
    // Called on a Due frame, after the hosted think ran on the same inputs: ticks the scheduler (which re-selects through the ladder), maps the new schedule to one
    // order with ValveControlPlan, stores it, and writes the N5_REPLICA_CONTROL_ORDER row. Returns null when the facts are missing (fail closed) or the peek and tick disagreed.
    internal static ValveControlOrder? Select(uint handle,uint life,int tick,double now,Vector3 pawn,ValveShadowResult shadow,ValveReplayHosted? hosted,Vector3? retreatHome,string? nativeSchedule,bool? zipUsable,bool? holdingIdol,bool? zipNode=null,bool? zipReach=null,float? zipCooldownEnd=null)
    {
        if(shadow.AssumedFacts is not{} shadowFacts)return null;
        var facts=shadowFacts with{ReevaluateFlag=false};                  // R3: never Valve's +0x1898 (a Valve-brain output)
        var s=Of(handle,life);
        s.ZipUsableRaw=zipUsable;s.ZipNode=zipNode;s.ZipReach=zipReach;s.ZipCooldownEnd=zipCooldownEnd;
        var executor=LeashingNativeController.ExecutorOf(handle)?.ToString();   // the observer may not name the controller; the row says applied or computed only
        var ending=s.Order is{Action:ValveControlAction.Move}?Status(s,now,pawn,nativeSchedule):ValveTaskStatus.Running;
        if(ending==ValveTaskStatus.Failed){s.MoveFailures++;if(!s.Refused)s.MoveTimeouts++;}
        var step=YieldEnds(s).Scheduler.Tick(now,Status(s,now,pawn,nativeSchedule),Conditions(Gate(s,zipUsable),holdingIdol),facts,TaskInputs(s,pawn));
        if(step.Ended==ValveScheduleEnd.None&&s.Order is not null){s.PeekDisagreements++;return null;}   // Due said yes, Tick said no: counted, never silent
        var order=ValveControlPlan.Plan(s.Scheduler.Current,s.Scheduler.Rule,new ValveControlGoals(hosted?.GoalPreSnap,retreatHome),s.EnemyNow);
        s.Order=order;s.OrderAt=now;s.YieldWait=order.Schedule==ValveSchedule.MoveWithoutGoal?ReplicaWait.MoveWithoutGoal(handle,life,s.YieldWaits++):HoldRecheckSeconds;   // n8 06:53: MOVE_WITHOUT_GOAL waits RandomFloat(1,2) s, no interrupts
        bool byArrival=s.Arrived;s.Arrived=false;
        s.OrderPos=pawn;s.Refused=false;s.NativeScheduleAtOrder=nativeSchedule;s.Selections++;
        switch(order.Action){case ValveControlAction.Move:s.Moves++;break;case ValveControlAction.Hold:s.Holds++;break;default:s.Yields++;break;}
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_ORDER",new{actor=handle,life,tick,time=ReplicaRowJson.Fin(now),cause=step.Cause,schedule=ValveSchedules.NativeName(order.Schedule),rule=order.Rule,
            action=order.Action.ToString(),why=order.Cause,goal=order.Goal is{} g?ReplicaRowJson.Fin3(g.X,g.Y,g.Z):null,enemy=order.Enemy,enemyState=EnemyRow(s),shadowEnemyForComparisonOnly=shadow.ReplicaEnemy,shadowEnemyReason=shadow.ReplicaEnemyReason,
            assumedInputs=shadow.Assumptions,controlAssumptions=Assumptions,valveBrainInputsStillRead=ValveBrainInputsStillRead,yieldWait=ReplicaRowJson.Fin(s.YieldWait),selections=s.Selections,moves=s.Moves,holds=s.Holds,yields=s.Yields,totals=Totals(s),nativeSchedule,
            arrivalCompletes=byArrival,zipFacts=new{usable=s.ZipUsableRaw,node=s.ZipNode,reachable=s.ZipReach,cooldownEnd=ReplicaRowJson.Fin(s.ZipCooldownEnd??float.NaN),gatedRaise=Gate(s,s.ZipUsableRaw),align=MetaBot.ReplicaControlFlag.ZipInterruptGate},executor,applied=executor==nameof(MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation)});   // applied: the order is applied only on the Delegation executor; any other actor's row is computed, not applied (n2 06:35)
        return order;
    }
    // N5_REPLICA_ARRIVAL_COMPLETES: the movement executor reached the goal it was handed; the replica's Move completes on the next peek.
    internal static void NoteArrived(uint handle,uint life)
    {
        if(!MetaBot.ReplicaControlFlag.ArrivalCompletes)return;
        var s=Of(handle,life);
        if(s.Order is{Action:ValveControlAction.Move})s.Arrived=true;
    }
    // n2 R5: the movement executor reported NativeRefused for the goal we handed it; the MOVE fails at the next peek.
    internal static void NoteRefused(uint handle,uint life)
    {
        var s=Of(handle,life);
        if(s.Order is{Action:ValveControlAction.Move}&&!s.Refused){s.Refused=true;s.Refusals++;}
    }
    // n2 06:57 / n1 06:59: the seating guard. Launch: the fixture refuses to add anything while the configuration cannot seat team 2 on Delegation
    // (ReplicaBypassEnv and ReplicaSeating.LaunchRefusal give the reason, null when seatable).
    // Runtime (CheckSeating): a seated-actors receipt once every expected team-2 actor is registered on Delegation, and N5_REPLICA_CONTROL_SKIPPED when the grace passes with none (or only some).
    internal static string? SeatingRefusal()
        =>ReplicaBypassEnv.Refusal(Environment.GetEnvironmentVariable)??ReplicaSeating.LaunchRefusal(LeashingNativeController.Enabled,LeashAiGuard.NativeAim,ReplicaSeating.Team2Executor(Environment.GetEnvironmentVariable("N5_LEASH_TEAM2_EXECUTOR")),!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("N5_LEASH_TRACE_FILE")));
    static double _seatStart=double.NaN,_rosterAt=double.NaN,_seatSkipNext;static bool _seatReceipted;
    // The fixture reports its roster complete: the seating grace starts here, not at plugin load.
    internal static void NoteRoster(double now){if(double.IsNaN(_rosterAt))_rosterAt=now;}
    internal static void CheckSeating(double now)
    {
        if(!ReplicaControlFlag.Enabled||_seatReceipted)return;
        if(double.IsNaN(_seatStart))_seatStart=now;
        int expected=0;foreach(var seat in MetaBot.Decision.Fixtures.LeashingFixture.Seats)if(seat.Team==2)expected++;
        var (seated,rows)=LeashingNativeController.SeatedReceipt();
        var v=ReplicaSeating.Check(seated,expected,double.IsNaN(_rosterAt)?null:now-_rosterAt,now-_seatStart);
        if(v==ReplicaSeating.Verdict.Seated)
        {
            _seatReceipted=true;
            EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_SEATED",new{t=ReplicaRowJson.Fin(now),delegation=seated,expected,actors=rows,team3="native, unseated (Valve reference)",nativeAi="ON for everyone"});
            Console.WriteLine("N5_REPLICA_CONTROL_SEATED delegation="+seated+" expected="+expected+" "+string.Join(",",rows));
        }
        else if((v==ReplicaSeating.Verdict.ZeroSeated||v==ReplicaSeating.Verdict.Partial||v==ReplicaSeating.Verdict.NoFixture)&&now>=_seatSkipNext)
        {
            _seatSkipNext=now+30;
            var why=v==ReplicaSeating.Verdict.NoFixture?"the leash fixture never completed its roster (is N5_PROBE_AUTOSTART=1 or the CONTROL autostart running?)":v==ReplicaSeating.Verdict.ZeroSeated?"zero actors on Delegation":"only "+seated+" of "+expected+" team-2 actors on Delegation";
            EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_SKIPPED",new{t=ReplicaRowJson.Fin(now),why,delegation=seated,expected,actors=rows,scope="CONTROL is not applied; stop the run"});
            Console.WriteLine("N5_REPLICA_CONTROL_SKIPPED "+why);
        }
    }
    // Control is applied to Delegation-executor actors only (a HOLD or YIELD means "release to Valve", which only that executor does).
    // A controlled-flag actor on another executor is told once per life, never silently left uncontrolled.
    internal static void NoteNotDelegation(uint handle,uint life,string executor)
    {
        var s=Of(handle,life);if(s.NotDelegationNoted)return;s.NotDelegationNoted=true;
        EvidenceJournalWorker.EnqueueDiagnostic("N5_REPLICA_CONTROL_SKIPPED",new{actor=handle,life,executor,why="REPLICA_CONTROL drives the Delegation executor only"});
    }
    // The two command builders below feed the Delegation executor. Both STAMP the command with this frame's actor, tick and epoch: the utility activity writes
    // default(Actor 0, Tick 0) on every Deferred or Invalidated frame, and the executor accepts a request only when intent.Actor and intent.Tick match
    // (ApplyDelegatedMovement), so an unstamped replica MOVE was silently turned into a Stop and the bot was handed back to Valve (n6 06:5x).
    // NoOrderCommand (n2 B2): a Delegation actor with no order yet (before the first selection, or at a new life) takes the Yield form, so the persona's Stand never reaches the executor.
    internal static MetaBot.Decision.Activities.LeashCommand NoOrderCommand(in MetaBot.Decision.Activities.LeashCommand c,uint actor,int tick,ulong epoch)
        =>c with{Actor=actor,Tick=tick,Epoch=epoch,Stand=default,MoveRequested=false,HoldOnly=false};
    // Command: MOVE hands the executor the replica's goal point; HOLD and YIELD ask for no travel, so the delegation releases its request and Valve's brain moves
    // the bot natively. Everything else in the command is left as it was.
    internal static MetaBot.Decision.Activities.LeashCommand Command(in MetaBot.Decision.Activities.LeashCommand c,in ValveControlOrder o,uint actor,int tick,ulong epoch)
        =>o.Action==ValveControlAction.Move&&o.Goal is{} g
            ?c with{Actor=actor,Tick=tick,Epoch=epoch,Stand=MetaBot.Decision.PositionEstimate.From(g,MetaBot.Decision.SourceId.Replica),MoveRequested=true,HoldOnly=false}
            :c with{Actor=actor,Tick=tick,Epoch=epoch,Stand=default,MoveRequested=false,HoldOnly=false};
}
