using Bot.Contracts;

namespace Bot.Utility.ValveReplica;

// USER 12:52 ruling (root 2026.11.28-12.52_user-thinking_valve-brain-replica.md): a faithful homebrew replica of Valve's
// bot brain, re-implemented from n8's written description (no code copied). This file is the movement executor, from
// n8's 2026.11.28-04.16_research_valve-movement-zipline-aim-fire-6882.md section (a). Pure and deterministic: the host
// supplies the clock, positions, view, probe scores and the random draws, and maps keys onto its input bits.
// Every value here is cited to that doc; anything the doc marks Unknown is a parameter, never a guess baked in.
public static class ReplicaMovementConstants
{
    // Brain constructor defaults read on 6882 (doc: "Stuck detection").
    public const float StuckDistance=32,StuckTime=1.5f,StuckTimeAir=3,MajorStuckTime=30,VerticalAttachOffset=16;
    public const int MajorStuckAttemptCount=30;
    // Recovery (doc: "Recovery").
    public const int ProbeCount=4;public const float ProbeLength=400,ProbeStepDegrees=90,DashScoreMin=.2f,DashRandomMin=.3f,MantleRetrySeconds=.3f,AttemptWindowSeconds=30;
    // npc_player_bot_brain nav VData on 6882 (consumers are nav; not decoded).
    public const float JumpMaxRise=350,AirJumpMin=200,JumpMaxDrop=1024,JumpMaxDist=200,JumpMinDist=50,NavGoalTolerance=ValveBrainData.NavGoalTolerance,MaxPathDistance=ValveBrainData.MaxPathDistance,MinLanePathDistance=ValveBrainData.MinLanePathDistance,FaceTargetDistance=ValveBrainData.FaceTargetDistance;   // defined once: ValveBrainData
    public const float BrainTurnRate=ValveBrainData.TurnRate;   // defined once: ValveBrainData (units not decoded)
}

// Held/pressed key bits as the doc names them (the host maps these onto its own InputButton values).
[Flags]public enum ReplicaKeys : ulong { None=0, Forward=0x8, Back=0x10, MoveLeft=0x200, MoveRight=0x400, Innate1=1UL<<44, Mantle=0x0001000000000000, Zipline=1UL<<56 }

// The per-tick scratch: zeroed after every submit, so every axis and button is re-decided every tick (doc: "The
// per-tick order"). Order of writers: combat, aim, movement, nav bookkeeping, then the builder (stuck evaluator, then
// possibly recovery: the LAST writer, which may overwrite view, axes and buttons).
public struct ReplicaCommand
{
    public float Forward,Left;public ReplicaKeys Held,Pressed;public float? ViewYaw,ViewPitch;public bool FaceOverride;
    public static ReplicaCommand Fresh=>default;
}

public enum ReplicaMotorKind : byte { Ordinary, Zipline, MoveWithoutGoal }

public static class ReplicaSteering
{
    // Doc "Ordinary steering": desired direction by task kind.
    //   Zipline: toward the chosen zipline node. Ordinary: the path follower's direction.
    //   MOVE_WITHOUT_GOAL: own velocity; if zero, toward the enemy; else facing forward.
    public static WorldPoint DesiredDirection(ReplicaMotorKind kind,WorldPoint pathDirection,WorldPoint zipNodeDirection,WorldPoint velocity,WorldPoint? towardEnemy,WorldPoint viewForward)
        =>kind switch
        {
            ReplicaMotorKind.Zipline=>zipNodeDirection,
            ReplicaMotorKind.MoveWithoutGoal=>!IsZero(velocity)?velocity:towardEnemy is{} e&&!IsZero(e)?e:viewForward,
            _=>pathDirection,
        };
    public static bool IsZero(WorldPoint d)=>d.X==0&&d.Y==0&&d.Z==0;

    // Axes are the flattened direction projected on the flattened view forward/left at FULL magnitude: no slow-down
    // near the goal and no deadzone. The view is NOT turned by movement.
    public static void Apply(ref ReplicaCommand cmd,WorldPoint dir,float viewYawDegrees,bool movementDisabled,bool innate1Held,bool dead,bool taskIsMovement)
    {
        if(movementDisabled||innate1Held||dead||!taskIsMovement)return;
        if(IsZero(dir))return;
        float h=MathF.Sqrt(dir.X*dir.X+dir.Y*dir.Y);
        float fx=0,fy=0;if(h>0){fx=dir.X/h;fy=dir.Y/h;}      // vertical-only direction: zero axes (traversal may still mantle)
        float yaw=viewYawDegrees*(MathF.PI/180);float vx=MathF.Cos(yaw),vy=MathF.Sin(yaw);   // float32 (numeric audit)
        float F=fx*vx+fy*vy,L=fx*-vy+fy*vx;                  // left = forward rotated +90 degrees (Source: +y is left of +x)
        cmd.Forward=F;cmd.Left=L;
        if(F>0)cmd.Held|=ReplicaKeys.Forward;else if(F<0)cmd.Held|=ReplicaKeys.Back;
        if(L>0)cmd.Held|=ReplicaKeys.MoveLeft;else if(L<0)cmd.Held|=ReplicaKeys.MoveRight;
    }
}

public enum ReplicaNavType : byte { Ground=0, Jump=1, Drop=2, Climb=3 }

public static class ReplicaTraversal
{
    // Doc "Jump and mantle traversal": Valve traverses with Mantle, never an ordinary Jump. For a Jump or Climb waypoint
    // above step height: face it (aim yields that tick), and press Mantle if airborne, or the motor timer elapsed, or
    // the Mantle ability is usable; then the motor timer resets. Mantle may fire with zero horizontal axes.
    public readonly record struct Result(bool Face,bool PressMantle,bool ResetMotorTimer);
    public static Result Evaluate(bool stateLowBit,ReplicaNavType waypointType,float waypointZ,float ownZ,float stepHeight,bool airborne,bool motorTimerElapsed,bool mantleUsable)
    {
        if(stateLowBit)return default;
        if(waypointType is not(ReplicaNavType.Jump or ReplicaNavType.Climb)||!(waypointZ>ownZ+stepHeight))return default;
        bool press=airborne||motorTimerElapsed||mantleUsable;
        return new(true,press,press);
    }
    public static void Apply(ref ReplicaCommand cmd,in Result r,float faceYaw)
    {
        if(r.Face){cmd.ViewYaw=faceYaw;cmd.FaceOverride=true;}
        if(r.PressMantle)cmd.Pressed|=ReplicaKeys.Mantle;
    }
}

// Doc "Stuck detection" (inside the builder) and "Recovery". Numeric audit (n1 rule A): Valve's game time is float32
// (GlobalVars.CurTime), so the timers, the attempt window and every comparison are float32 here too.
public sealed class ReplicaStuck
{
    public enum Verdict : byte { None, Progress, Suppressed, Waiting, Recover, MajorEscape }
    WorldPoint anchor;float longTimer=float.NaN,shortTimer=float.NaN;readonly Queue<float> attempts=new();
    public int RecentAttempts=>attempts.Count;public float ShortTimer=>shortTimer;public float LongTimer=>longTimer;
    static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
    public void Reset(double nowIn,WorldPoint own){float now=(float)nowIn;anchor=own;longTimer=now;shortTimer=now;}
    // Progress is HORIZONTAL only. The major escape (Valve: teleport to a GameRules point) is reported, never performed:
    // our executor has no setters, so the host abandons the goal and re-paths instead.
    public Verdict Evaluate(double nowIn,WorldPoint own,bool airborne,bool holdingIdol,bool busy,bool taskDisallows,bool stunned,bool commandRestricted)
    {
        float now=(float)nowIn;   // the host clock enters as float32 game time
        Prune(now);
        if(float.IsNaN(longTimer)||H(own,anchor)>ReplicaMovementConstants.StuckDistance){Reset(now,own);return Verdict.Progress;}
        if(!holdingIdol&&(now-longTimer>ReplicaMovementConstants.MajorStuckTime||attempts.Count>ReplicaMovementConstants.MajorStuckAttemptCount))return Verdict.MajorEscape;
        if(busy||taskDisallows||stunned||commandRestricted)return Verdict.Suppressed;
        float threshold=airborne?ReplicaMovementConstants.StuckTimeAir:ReplicaMovementConstants.StuckTime;
        return now-shortTimer>threshold?Verdict.Recover:Verdict.Waiting;
    }
    public readonly record struct Recovery(bool Dash,float Yaw,int BestProbe,float BestScore);
    // yaw0 and the two random draws come from the host. probeScores[k] scores the 400 u probe at yaw0 + 90k (the probe
    // scoring itself is Unknown in the doc; the host supplies it). First best wins ties (strictly-greater keeps the earlier).
    public Recovery Recover(ref ReplicaCommand cmd,double nowIn,float yaw0,ReadOnlySpan<float> probeScores,float random)
    {
        float now=(float)nowIn;
        // I-9 CONFIRMED (n8 17:21): score = the 400 u trace fraction; the best starts at 0 and is replaced only on STRICTLY greater
        // (ties: the first probe); all zero -> the start angle stays and the >= 0.2 test fails (mantle). Angles normalised to
        // [-180, 180]. The start angle is Valve's RandomFloat(0, 360) (RecoverDraw draws it).
        int best=0;float bestScore=0;
        for(int k=0;k<ReplicaMovementConstants.ProbeCount&&k<probeScores.Length;k++)if(probeScores[k]>bestScore){bestScore=probeScores[k];best=k;}
        float yaw=Normalize180(yaw0+ReplicaMovementConstants.ProbeStepDegrees*best);
        cmd.ViewYaw=yaw;cmd.ViewPitch=0;cmd.FaceOverride=true;      // overrides aim this tick
        bool dash=bestScore>=ReplicaMovementConstants.DashScoreMin&&random>=ReplicaMovementConstants.DashRandomMin;
        if(dash)
        {
            cmd.Forward=1;cmd.Left=0;
            cmd.Held&=~(ReplicaKeys.Back|ReplicaKeys.MoveLeft|ReplicaKeys.MoveRight|ReplicaKeys.Mantle);
            cmd.Held|=ReplicaKeys.Forward|ReplicaKeys.Innate1;
            shortTimer=now;                                              // next try after a full StuckTime
        }
        else
        {
            cmd.Pressed|=ReplicaKeys.Mantle;
            shortTimer=now-ReplicaMovementConstants.StuckTime+ReplicaMovementConstants.MantleRetrySeconds;   // next try in 0.3 s
        }
        Prune(now);attempts.Enqueue(now);
        return new(dash,yaw,best,bestScore);
    }
    void Prune(float now){while(attempts.Count>0&&now-attempts.Peek()>ReplicaMovementConstants.AttemptWindowSeconds)attempts.Dequeue();}
    static float Normalize180(float d){d%=360;if(d>180)d-=360;else if(d<-180)d+=360;return d;}
    // The full draw order: the start angle RandomFloat(0, 360), then (after the probes) the dash roll.
    public Recovery RecoverDraw(ref ReplicaCommand cmd,double now,ReadOnlySpan<float> probeScores,Bot.Utility.ValveReplica.IValveRandom rng)
    {float yaw0=rng.Float(0,360);return Recover(ref cmd,now,yaw0,probeScores,rng.Float(0,1));}
}

// n8 13:13 answers to n7 (part B.3, "Navigation use"), folded in here. How a schedule's goal reaches the path follower:
//  - each chooser writes the brain's target slot (+0x1714);
//  - the schedule's FIRST task (GET_PATH_TO_LOCATION / _TO_TARGET / _TO_ENEMY / GET_PATH_TO_LAST_POSITION) builds a FRESH
//    path from the slot at every task start (every reselection), then WAIT_FOR_MOVEMENT (or WAIT_MOVEMENT_RETREAT /
//    WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE) follows it through the steering above;
//  - a failed path task fails the schedule (SCHED_FAIL), and the ladder reselects (ValveScheduler);
//  - the follower's arrival is NavGoalTolerance 32 u, separate from LaneGoal's 250 u "already at the stand";
//  - MaxPathDistance 1300 TRUNCATES, and only inside LaneGoal (push, defend objective): no other goal is capped here.
// The host's builder and follower do the nav work; the arrival metric (2-D vs 3-D) is not stated: 2-D here (inference).
public sealed class ValveNavigationUse
{
    public System.Numerics.Vector3? TargetSlot{get;private set;}
    public IReadOnlyList<System.Numerics.Vector3>? Path{get;private set;}
    public int PathsBuilt{get;private set;}
    public static bool IsPathTask(ValveTask t)=>t is ValveTask.BotGetPathToLocation or ValveTask.BotGetPathToTarget or ValveTask.BotGetPathToEnemy or ValveTask.GetPathToLastPosition;
    public static bool IsFollowTask(ValveTask t)=>t is ValveTask.WaitForMovement or ValveTask.BotWaitMovementRetreat or ValveTask.BotWaitForMovementToUseZipline;
    // The chooser that claimed the step fills the slot (spec 4 ValveClaim.Target / LaneGoal target). null clears it.
    public void Fill(System.Numerics.Vector3? target)=>TargetSlot=target;
    // Task start of a path task: a fresh path from the slot, uncapped. No slot or no path = Failed.
    public ValveTaskStatus StartPathTask(System.Numerics.Vector3 pawn,Func<System.Numerics.Vector3,System.Numerics.Vector3,IReadOnlyList<System.Numerics.Vector3>?> build)
    {
        Path=null;
        if(TargetSlot is not{} goal)return ValveTaskStatus.Failed;
        var p=build(pawn,goal);PathsBuilt++;
        if(p is null||p.Count==0)return ValveTaskStatus.Failed;
        Path=p;return ValveTaskStatus.Complete;
    }
    // A follow tick: Complete inside NavGoalTolerance (2-D) of the path end; Failed when the follower reports failure or
    // there is no path; else Running.
    public ValveTaskStatus Follow(System.Numerics.Vector3 pawn,bool followerFailed)
    {
        if(followerFailed||Path is not{Count:>0} p)return ValveTaskStatus.Failed;
        var end=p[^1];float dx=end.X-pawn.X,dy=end.Y-pawn.Y;
        return MathF.Sqrt(dx*dx+dy*dy)<=ValveBrainData.NavGoalTolerance?ValveTaskStatus.Complete:ValveTaskStatus.Running;
    }
}
// n8 13:13 B.2: the lane (controller +0x4990) writer is NOT decoded; the replica keeps the lane the host assigns. The lane
// knobs (choose_lane_on_interval 3, lane_change_duration 10, choose_balanced_lanes true; ValveDifficulty) are data only.
// There is NO roaming schedule: Valve's bots "roam" only by lane change; SCHED_BOT_MOVE_TO_LOCATION has no loader
// registration (6872) and is never selected.
public static class ValveLaneAssignment
{
    public static int Lane(int hostLane)=>hostLane;
    public static readonly ValveSchedule[] NeverSelected=[ValveSchedule.BotMoveToLocation];
}
