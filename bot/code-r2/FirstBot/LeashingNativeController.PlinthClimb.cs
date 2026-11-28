using Bot.Contracts;
using Bot.Utility;
using DeadworksManaged.Api;
using MetaBot.Model;
using MetaBot.Decision;
using System.Numerics;
// R2 (n1 07:4x; USER "jump onto the plinth"): N5_PLINTH_CLIMB, default OFF, AI-off path. (a) The mover library's own
// traversal Mantle bit (n8: Valve traverses with Mantle) is no longer stripped from ApplyMovement's buttons (never on
// a zipline). (b) Our own climb (PlinthClimbPolicy) toward a goal on a ledge above us within 450 u, near an enemy shrine
// (positions snapshotted INSIDE the plan lease): face the goal, walk at it, Jump then Mantle edges. Receipts: every
// attempt start and its judged outcome with z before and after (N5_PLINTH_CLIMB).
internal static partial class LeashingNativeController
{
    internal static readonly bool PlinthClimbEnabled=Environment.GetEnvironmentVariable("N5_PLINTH_CLIMB")=="1";
    internal const float PlinthShrineRadius=500;
    private sealed class PlinthClimbState{internal readonly PlinthClimbPolicy Policy=new();internal uint Life;internal Vector3[] Shrines=new Vector3[8];internal int Count;internal float At=float.NegativeInfinity;internal int Climbed,Failed;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Actor,PlinthClimbState> PlinthClimbs=new();

    // INSIDE the plan lease: enemy shrine positions as plain values.
    private static void CapturePlinthFacts(Actor a)
    {
        if(!PlinthClimbEnabled)return;
        var s=PlinthClimbs.GetValue(a,_=>new());int n=0;
        foreach(var e in a.Admitted.Values)
            if(e.Kind=="Structure"&&e.Team!=a.Team&&e.Alive==true&&e.Fields.HasFlag(PolicyField.StructureIdentity)&&e.StructureRole=="shrine"&&n<s.Shrines.Length)s.Shrines[n++]=e.Position;
        s.Count=n;s.At=GlobalVars.CurTime;
    }
    // usercmd: returns the extra buttons; may override the axes and view yaw during an attempt.
    private static ulong OwnPlinthClimb(Actor a,CCitadelPlayerPawn pawn,Vector3 goal,bool moveWanted,bool onZipline,CBaseUserCmdPB b,out bool climbing)
    {
        climbing=false;
        if(!PlinthClimbEnabled||!PlinthClimbs.TryGetValue(a,out var s))return 0;
        if(s.Life!=a.Life){s.Life=a.Life;}
        bool near=false;float age=GlobalVars.CurTime-s.At;
        if(moveWanted&&age>=0&&age<=.5f)for(int i=0;i<s.Count;i++)
            if(MathF.Sqrt((goal.X-s.Shrines[i].X)*(goal.X-s.Shrines[i].X)+(goal.Y-s.Shrines[i].Y)*(goal.Y-s.Shrines[i].Y))<=PlinthShrineRadius){near=true;break;}
        var act=s.Policy.Observe(GlobalVars.CurTime,World(pawn.Position),World(goal),near,onZipline);
        if(act.Started||act.Judged)
        {
            if(act.Judged){if(act.Climbed)s.Climbed++;else s.Failed++;}
            EvidenceJournalWorker.EnqueueDiagnostic("N5_PLINTH_CLIMB",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,evt=act.Started?"AttemptStarted":"Judged",
                attempt=act.Attempt,climbed=act.Judged?act.Climbed:(bool?)null,zBefore=act.ZBefore,zNow=pawn.Position.Z,goalZ=goal.Z,
                horizontal=Vector2.Distance(new(pawn.Position.X,pawn.Position.Y),new(goal.X,goal.Y)),climbedTotal=s.Climbed,failedTotal=s.Failed,
                scope="our plinth climb: Jump then Mantle edges while walking at a ledge goal near an enemy shrine; climbed = z within 60 u of the goal 1 s later"});
        }
        if(!act.Active)return 0;
        climbing=true;
        // Face and walk at the goal for the attempt (view yaw only; pitch level).
        var d=goal-pawn.Position;
        if(b.Viewangles is{} v&&d.X*d.X+d.Y*d.Y>1){v.Y=MathF.Atan2(d.Y,d.X)*180/MathF.PI;v.X=0;}
        b.Forwardmove=1;b.Leftmove=0;
        return act.Press==PlinthClimbPolicy.Press.Jump?(ulong)InputButton.Jump:act.Press==PlinthClimbPolicy.Press.Mantle?MantleBit:0;
    }
}
