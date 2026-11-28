using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using System.Numerics;
// Option B R3 (n2 04:26 mandatory; n1 04:16 library ruling): our own stall and unstick recovery on the AI-off path.
// N5_OWN_UNSTICK, default OFF. The decision is the pure UnstickPolicy; the physics stay the native mover's: a detour
// is a new MoveTo goal (snapped by the existing Nav.GetNearestPoint, no FindPath), a maneuver overwrites this command's
// move axes (relative to our own view yaw) and adds one Jump press. Receipts are outcome-judged: every step start and
// every recovery, with how long we were stuck and how far the step got us toward the goal.
internal static partial class LeashingNativeController
{
    internal static readonly bool OwnUnstickEnabled=Environment.GetEnvironmentVariable("N5_OWN_UNSTICK")=="1";
    private sealed class OwnUnstickState{internal readonly UnstickPolicy Policy=new();internal uint Life;internal UnstickPolicy.Action Last;internal int DetourSnapFailed;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,OwnUnstickState> OwnUnstickStates=new();

    // Before the MoveTo block: may replace the goal with a snapped detour point.
    private static UnstickPolicy.Action OwnUnstickPlan(Actor a,CCitadelPlayerPawn pawn,bool moveWanted,ref Vector3 move)
    {
        if(!OwnUnstickEnabled)return default;
        var s=OwnUnstickStates.GetValue(a,_=>new());
        if(s.Life!=a.Life){s.Policy.Reset();s.Life=a.Life;}
        var act=s.Policy.Observe(GlobalVars.CurTime,World(pawn.Position),World(move),moveWanted&&PositionEstimate.Finite(pawn.Position)&&PositionEstimate.Finite(move));
        if(act.Kind==UnstickPolicy.Kind.Detour&&act.Detour is{} d)
        {
            if(act.StageStarted)a.Snaps++;
            var snap=Nav.GetNearestPoint(Vector(d),maxDistance:250,hull:0);
            if(snap is{} snapped&&PositionEstimate.Finite(snapped))move=snapped;
            else if(act.StageStarted)s.DetourSnapFailed++;
        }
        if(act.StageStarted||act.Recovered)OwnUnstickReceipt(a,pawn,s,act);
        s.Last=act;return act;
    }
    // After ApplyMovement: a maneuver overwrites the move axes (world direction -> our view yaw) and presses Jump once.
    private static ulong OwnUnstickAxes(in UnstickPolicy.Action act,float yawDegrees,ref float forward,ref float left)
    {
        if(act.Kind!=UnstickPolicy.Kind.Maneuver||!float.IsFinite(yawDegrees))return 0;
        float r=yawDegrees*MathF.PI/180,fx=MathF.Cos(r),fy=MathF.Sin(r);
        forward=act.DirX*fx+act.DirY*fy;left=-act.DirX*fy+act.DirY*fx;
        return act.Jump?(ulong)InputButton.Jump:0;
    }
    private static void OwnUnstickReceipt(Actor a,CCitadelPlayerPawn pawn,OwnUnstickState s,in UnstickPolicy.Action act)
        =>EvidenceJournalWorker.EnqueueDiagnostic("N5_OWN_UNSTICK",new{actor=a.Handle,life=a.Life,team=a.Team,lane=a.Lane,tick=GlobalVars.TickCount,time=GlobalVars.CurTime,
            evt=act.Recovered?"Recovered":"StepStarted",kind=act.Kind.ToString(),stage=act.Stage,stalledSeconds=act.StalledSeconds,gainedTowardGoal=act.Recovered?act.Moved:(float?)null,
            position=new{pawn.Position.X,pawn.Position.Y,pawn.Position.Z},detour=act.Detour is{} d?new{d.X,d.Y,d.Z}:null,
            stalls=s.Policy.Stalls,recoveries=s.Policy.Recoveries,cycles=s.Policy.Cycles,detourSnapFailed=s.DetourSnapFailed,
            scope="our stall recovery (no progress 100 u in 2 s toward a goal >120 u away): 1 back-off+strafe left+jump, 2 right, 3 snapped side detour 350 u; Recovered = 100 u gained toward the goal after a step"});
}
