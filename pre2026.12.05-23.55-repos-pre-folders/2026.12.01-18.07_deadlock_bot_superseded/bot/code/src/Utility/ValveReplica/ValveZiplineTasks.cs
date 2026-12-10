using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Zipline use in schedules (coverage rows 12-14), from n8's 04.16 doc section (b) and mails 04:30 / 04:37 (6882 bodies SAME
// as 6875). Prose only, no code copied. Pure: the host supplies the node (0xc3f1a0 finder result), the ability readiness
// (vfunc 293 0x3c6930), node admission, m_eAttachState and modifier state 89. Completion / failure of these tasks is
// pending n8 (n7 13:39 ask), so each body returns what it WROTE and the observable state, never an invented status.
public static class ValveZiplineData
{
    public const ulong ZiplineBit=1UL<<56,MantleBit=1UL<<48;
    public const float MinButtonHold=.175f;              // m_flMinButtonHoldTimeToActivate (only for Zipline+Mantle, 04:37)
    public const float RestrictedLookTolerance=80;       // read as "view within ~80 deg of the line", not decoded
    public const float MaxMountDistance2DMetres=15;      // "15m": unit conversion Unknown; ~590 u at 39.37 is an UPPER bound
    public const float LatchSpeed=1500,LatchSpeedInitial=600,LatchSpeedEnd=750,LatchMaxTime=.5f;
    public const float ZipSpeedInner=693,ZipSpeedOuter=810,ZipAcc=1000,ExitSpeedMax=1300,ExitSpeedMaxBrawl=800,ExitVertical=300;
    public const int UsingZiplineState=89;
    // n8 spec 13 (15:07; schema-confirmed 15:1x): COND_ZIPLINE_USABLE = the slot-9 ability's time remaining == 0. In the
    // fountain: now >= m_flCooldownEnd; elsewhere: m_flDamagedTime unset (<= 0) or now >= m_flDamagedTime + DamageCooldown (3 s).
    public const float DamageCooldown=3;
    public static bool? UsableFair(bool? inFountain,float now,float cooldownEnd,float damagedTime)
        =>inFountain is null?null:inFountain.Value?now>=cooldownEnd:damagedTime<=0||now>=damagedTime+DamageCooldown;
    // Authored paths (map unchanged on 6882): lane -> (node count, Amber-to-Sapphire by index?)
    public static readonly IReadOnlyDictionary<int,(int Nodes,bool AmberToSapphireByIndex)> Paths=new Dictionary<int,(int,bool)>{[4]=(37,true),[6]=(46,true),[1]=(46,false)};
}
public enum ValveAttachState : byte { None=0, AwaitingTether=1, Latched=2, Attached=3 }

// Input handler 0x4999e0 + hold gate 0x4b7a60 (04:37 correction): the first held tick stamps the press time and sets
// NoDelay = TRUE unless a fresh Mantle AND a fresh Zipline arrive on the same tick (the rope combo); the gate blocks only
// while the press time is set AND elapsed <= 0.175 AND NoDelay is false. Any tick without Zipline held resets it.
public sealed class ValveZiplineHoldGate
{
    float pressAt=float.NaN;bool noDelay;   // float32 game time (numeric audit)
    public bool Tick(double nowIn,bool ziplineHeld,bool ziplineFresh,bool mantleFresh)
    {
        float now=(float)nowIn;
        if(!ziplineHeld){pressAt=float.NaN;noDelay=false;return false;}
        if(float.IsNaN(pressAt)){pressAt=now;noDelay=!(ziplineFresh&&mantleFresh);}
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

    // TASK_BOT_EXECUTE_ZIPLINE_ABILITY: see ValveZiplineTaskStatus.Execute (spec 10, the one definition).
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

    // TASK_BOT_STOP_ZIPLINING (0x7d9220), first task of DEFEND_BASE (n8 spec 10, 13:47): while riding, OR Mantle into the
    // PRESSED mask every run tick (Running); not riding = Complete. (Corrects my 13:42 alternate-tick inference.)
    public static ValveTaskStatus StopZiplining(ref ReplicaCommand cmd,bool riding)
    {
        if(!riding)return ValveTaskStatus.Complete;
        cmd.Pressed|=ReplicaKeys.Mantle;return ValveTaskStatus.Running;
    }
    public static bool Detached(ValveAttachState attach,bool usingZipline)=>attach==ValveAttachState.None&&!usingZipline;

    // Ride direction is NOT decoded (n8 04:37 item 2): the host reads it from the next-node handle. Data only here.
    public static bool? AuthoredDirectionAmberToSapphire(int lane)=>ValveZiplineData.Paths.TryGetValue(lane,out var p)?p.AmberToSapphireByIndex:null;
}

// n8 spec 10 (_scratch/valve-replica/spec/2026.11.28-13.47_spec_valve-zipline-tasks.md): completion and failure of the
// zipline tasks. Fail codes: 1 = no zipline node; 30 = zipline unusable (Citadel code, name Unknown).
public readonly record struct ValveZipTaskResult(ValveTaskStatus Status,int? FailCode,string Step);
public static class ValveZiplineTaskStatus
{
    public const int FailNoNode=1,FailZiplineUnusable=30;
    public static float RideAttackRange=>ValveLaneData.MetresDivided(30);   // 0x856a0a -> 0x3d75e0 = x / 0.0254 (n8 19:43; n2 19:59 audit)
    // WAIT_FOR_MOVEMENT_TO_USE_ZIPLINE (0x8566a0), per run tick. canBoard = 0x3bf8b0(pawn,node) (read: mount distance + LOS).
    // follower = the standard wait-for-movement body's status (complete on path arrival, fail on path failure).
    public static ValveZipTaskResult WaitToUse(ref ReplicaCommand cmd,bool riding,Vector3? node,Vector3 eye,bool hasAbility,bool abilityReady,bool canBoard,ValveTaskStatus follower)
    {
        if(riding)return new(ValveTaskStatus.Complete,null,"AlreadyRiding");
        if(node is not{} n)return new(ValveTaskStatus.Failed,FailNoNode,"NoNode");
        ValveZiplineTasks.FaceNode(ref cmd,eye,n);                                   // the look happens before arrival
        if(!hasAbility)return new(ValveTaskStatus.Failed,FailZiplineUnusable,"NoAbility");
        if(abilityReady&&canBoard)return new(ValveTaskStatus.Complete,null,"CanBoard");
        return new(follower,null,"Walking");
    }
    // EXECUTE_ZIPLINE_ABILITY (0x81fb90), every tick (no phase check). cooldown = 0x3bfbc0; attachedOrLatched = 0x3bfc20.
    public static ValveZipTaskResult Execute(ref ReplicaCommand cmd,float cooldownRemaining,bool attachedOrLatched,Vector3? node,bool riding,bool hasAbility,bool abilityReady)
    {
        if(cooldownRemaining>0)return new(ValveTaskStatus.Failed,FailZiplineUnusable,"Cooldown");
        if(attachedOrLatched)return new(ValveTaskStatus.Complete,null,"Attached");
        if(node is null)return new(ValveTaskStatus.Failed,FailNoNode,"NoNode");
        if(riding)return new(ValveTaskStatus.Running,null,"RidingNotYetAttached");
        if(hasAbility&&abilityReady){cmd.Held|=ReplicaKeys.Zipline;return new(ValveTaskStatus.Running,null,"HoldZipline");}   // every tick
        return new(ValveTaskStatus.Failed,FailZiplineUnusable,"NotReady");
    }
    // WAIT_ZIPLINING_ATTACK (0x856910), inside SCHED_BOT_ZIPLINING: not riding = Complete; else attack a live current enemy
    // within ~1181 u while riding (0x856420, internals Unknown: the host's attack runs), Running.
    // I-8 CONFIRMED (n8 16:58): strict, 2-D: (30 x scale) > distance, x and y only.
    public static (ValveZipTaskResult Result,bool Attack) Ride(bool riding,bool enemyAlive,Vector3 pawn,Vector3 enemy)
        =>Ride(riding,enemyAlive,MathF.Sqrt((enemy.X-pawn.X)*(enemy.X-pawn.X)+(enemy.Y-pawn.Y)*(enemy.Y-pawn.Y)));
    public static (ValveZipTaskResult Result,bool Attack) Ride(bool riding,bool enemyAlive,float enemyDistance2D)
    {
        if(!riding)return (new(ValveTaskStatus.Complete,null,"RideOver"),false);
        bool attack=enemyAlive&&RideAttackRange>enemyDistance2D;
        return (new(ValveTaskStatus.Running,null,attack?"RideAttack":"Ride"),attack);
    }
    // There is NO explicit dismount rule: the ride ends by itself (line end, knocked off); the only deliberate detach is
    // STOP_ZIPLINING inside DEFEND_BASE.
    public static readonly ValveSchedule[] DeliberateDetachSchedules=[ValveSchedule.BotDefendBase];
}

// The replica's substitute for Valve's major-escape teleport (coverage row 26: N/A, no setters). n7 design, behind the
// same flag and named as a departure: a MajorEscape verdict fails the running movement task, so the scheduler goes to
// SCHED_FAIL and reselects, and the next path task builds a fresh path (n8 13:13 B.3: a fresh path at every task start).
public static class ValveStuckTaskBridge
{
    public static ValveTaskStatus? StatusFor(ReplicaStuck.Verdict v)=>v==ReplicaStuck.Verdict.MajorEscape?ValveTaskStatus.Failed:null;   // null = no override
}
