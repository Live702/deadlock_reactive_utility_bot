using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Zipline use in schedules (coverage rows 12-14), from n8's 04.16 doc section (b) and mails 04:30 / 04:37 (6882 bodies SAME
// as 6875). Prose only, no code copied. Pure: the host supplies the node (0xc3f1a0 finder result), the ability readiness
// (vfunc 293 0x3c6930), node admission, m_eAttachState and modifier state 89. Completion / failure of these tasks is
// pending n8 (n7 13:39 ask), so each body returns what it WROTE and the observable state, never an invented status.
public static class ValveZiplineData
{
    public const ulong ZiplineBit=1UL<<56,MantleBit=1UL<<48;
    public const double MinButtonHold=.175;              // m_flMinButtonHoldTimeToActivate (only for Zipline+Mantle, 04:37)
    public const float RestrictedLookTolerance=80;       // read as "view within ~80 deg of the line", not decoded
    public const float MaxMountDistance2DMetres=15;      // "15m": unit conversion Unknown; ~590 u at 39.37 is an UPPER bound
    public const float LatchSpeed=1500,LatchSpeedInitial=600,LatchSpeedEnd=750,LatchMaxTime=.5f;
    public const float ZipSpeedInner=693,ZipSpeedOuter=810,ZipAcc=1000,ExitSpeedMax=1300,ExitSpeedMaxBrawl=800,ExitVertical=300;
    public const int UsingZiplineState=89;
    // Authored paths (map unchanged on 6882): lane -> (node count, Amber-to-Sapphire by index?)
    public static readonly IReadOnlyDictionary<int,(int Nodes,bool AmberToSapphireByIndex)> Paths=new Dictionary<int,(int,bool)>{[4]=(37,true),[6]=(46,true),[1]=(46,false)};
}
public enum ValveAttachState : byte { None=0, AwaitingTether=1, Latched=2, Attached=3 }

// Input handler 0x4999e0 + hold gate 0x4b7a60 (04:37 correction): the first held tick stamps the press time and sets
// NoDelay = TRUE unless a fresh Mantle AND a fresh Zipline arrive on the same tick (the rope combo); the gate blocks only
// while the press time is set AND elapsed <= 0.175 AND NoDelay is false. Any tick without Zipline held resets it.
public sealed class ValveZiplineHoldGate
{
    double pressAt=double.NaN;bool noDelay;
    public bool Tick(double now,bool ziplineHeld,bool ziplineFresh,bool mantleFresh)
    {
        if(!ziplineHeld){pressAt=double.NaN;noDelay=false;return false;}
        if(double.IsNaN(pressAt)){pressAt=now;noDelay=!(ziplineFresh&&mantleFresh);}
        bool blocked=!noDelay&&now-pressAt<=ValveZiplineData.MinButtonHold;
        return !blocked;
    }
}

// A press is HELD plus CHANGED (the edge trap): only a not-held -> held transition is fresh.
public static class ValveKeyEdges
{
    public static ReplicaKeys Fresh(ReplicaKeys previousHeld,ReplicaKeys held)=>held&~previousHeld;
}

public static class ValveZiplineTasks
{
    // TASK_BOT_WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE (0x8566a0): face the node chosen by the finder (view written, override set
    // so aim yields). Valve faces the BOARD node, not the exit, while boarding.
    public static void FaceNode(ref ReplicaCommand cmd,Vector3 eye,Vector3 node)
    {cmd.ViewYaw=ValveAim.YawTo(eye,node);cmd.ViewPitch=ValveAim.PitchTo(eye,node);cmd.FaceOverride=true;}

    // TASK_BOT_EXECUTE_ZIPLINE_ABILITY (0x81fb90): with the ability ready and the node admitted, HOLD Zipline (bit 56) in
    // the held mask. Mount uses the Zipline key, not Use. Returns whether it held.
    public static bool Execute(ref ReplicaCommand cmd,bool abilityReady,bool nodeAdmitted)
    {
        if(!abilityReady||!nodeAdmitted)return false;
        cmd.Held|=ReplicaKeys.Zipline;return true;
    }

    // Riding: modifier state 89, or attach state 3 (run 72 showed Attached with 89 false: accept either).
    public static bool Riding(bool usingZipline,ValveAttachState attach)=>usingZipline||attach==ValveAttachState.Attached;

    // TASK_BOT_WAIT_ZIPLINING_ATTACK (0x856910): the engine moves the rider; the ordinary attack still runs (the bot shoots
    // while riding). Our executor must never knock itself off: while riding, the traversal / stuck Mantle is removed and
    // Zipline stays HELD (never re-pressed), unless a dismount is wanted this tick.
    public static void RideGuard(ref ReplicaCommand cmd,bool riding,bool dismountWanted,bool ziplineWasHeld)
    {
        if(!riding||dismountWanted)return;
        cmd.Pressed&=~(ReplicaKeys.Mantle|ReplicaKeys.Zipline);cmd.Held&=~ReplicaKeys.Mantle;
        if(ziplineWasHeld)cmd.Held|=ReplicaKeys.Zipline;    // keep the hold continuous: no release-then-press edge
    }

    // TASK_BOT_STOP_ZIPLINING (0x7d9220): press Mantle while UsingZipline. A fresh Mantle (or a fresh Zipline) calls
    // detach 0x3cf490 (flag 1); detach is refused until m_flDetachDisallowedTime (default Unknown), so the press is
    // retried as a fresh edge: pressed this tick only if Mantle was not held last tick. Confirm by attach state 0.
    public static bool StopZiplining(ref ReplicaCommand cmd,bool usingZipline,ValveAttachState attach,bool mantleWasHeld)
    {
        if(!Riding(usingZipline,attach))return false;
        if(mantleWasHeld)return false;                        // release one tick so the next press is fresh
        cmd.Pressed|=ReplicaKeys.Mantle;cmd.Held|=ReplicaKeys.Mantle;return true;
    }
    public static bool Detached(ValveAttachState attach,bool usingZipline)=>attach==ValveAttachState.None&&!usingZipline;

    // Ride direction is NOT decoded (n8 04:37 item 2): the host reads it from the next-node handle. Data only here.
    public static bool? AuthoredDirectionAmberToSapphire(int lane)=>ValveZiplineData.Paths.TryGetValue(lane,out var p)?p.AmberToSapphireByIndex:null;
}

// The replica's substitute for Valve's major-escape teleport (coverage row 26: N/A, no setters). n7 design, behind the
// same flag and named as a departure: a MajorEscape verdict fails the running movement task, so the scheduler goes to
// SCHED_FAIL and reselects, and the next path task builds a fresh path (n8 13:13 B.3: a fresh path at every task start).
public static class ValveStuckTaskBridge
{
    public static ValveTaskStatus? StatusFor(ReplicaStuck.Verdict v)=>v==ReplicaStuck.Verdict.MajorEscape?ValveTaskStatus.Failed:null;   // null = no override
}
