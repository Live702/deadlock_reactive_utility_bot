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
    // R2b (n1 07:5x, n8 07:52): dash-jump + air jump + mantle over the ~250 u plinth edge when no ramp route works.
    // N5_PLINTH_DASH_CLIMB=1 (needs N5_PLINTH_CLIMB=1). Movement inputs only: dash (Innate1), Jump, Mantle, Forward.
    internal static readonly bool PlinthDashClimbEnabled=PlinthClimbEnabled&&Environment.GetEnvironmentVariable("N5_PLINTH_DASH_CLIMB")=="1";
    internal const float PlinthShrineRadius=500;
    private sealed class PlinthClimbState{internal readonly PlinthClimbPolicy Policy=new();internal readonly Dictionary<ulong,DashClimbPolicy> Dash=new();internal int DashClimbed,DashFailed,DashAborted;internal uint Life;internal Vector3[] Shrines=new Vector3[8];internal int Count;internal float At=float.NegativeInfinity;internal int Climbed,Failed;}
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
        if(s.Life!=a.Life){s.Life=a.Life;s.Dash.Clear();}   // 2 attempts per edge per life
        bool near=false;float age=GlobalVars.CurTime-s.At;
        if(moveWanted&&age>=0&&age<=.5f)for(int i=0;i<s.Count;i++)
            if(MathF.Sqrt((goal.X-s.Shrines[i].X)*(goal.X-s.Shrines[i].X)+(goal.Y-s.Shrines[i].Y)*(goal.Y-s.Shrines[i].Y))<=PlinthShrineRadius){near=true;break;}
        // n2 07:5x gates: only when n4's route check found NO full nav path to the top (TopReachable==false); aims at that
        // TOP (n4 then routes the goal to a ground stand or withdraws it); at most 2 attempts per edge; HP above 30%.
        if(PlinthDashClimbEnabled&&PlinthRouteEnabled&&PlinthRoutes.TryGetValue(a,out var route)&&route.Life==a.Life&&route.TopReachable==false&&route.Top is{} top)
        {
            if(!s.Dash.TryGetValue(route.Shrine,out var edge))s.Dash[route.Shrine]=edge=new();
            float hpFraction=pawn.GetMaxHealth() is int mh&&mh>0?(float)pawn.Health/mh:0;
            bool nearTop=false;for(int i=0;i<s.Count;i++)if(MathF.Sqrt((top.X-s.Shrines[i].X)*(top.X-s.Shrines[i].X)+(top.Y-s.Shrines[i].Y)*(top.Y-s.Shrines[i].Y))<=PlinthShrineRadius){nearTop=true;break;}
            var dash=edge.Observe(GlobalVars.CurTime,World(pawn.Position),World(top),nearTop&&age>=0&&age<=.5f,onZipline,hpFraction);
            goal=top;
            if(dash.Started||dash.Judged)
            {
                if(dash.Judged){if(dash.Climbed)s.DashClimbed++;else if(dash.Aborted)s.DashAborted++;else s.DashFailed++;}
                EvidenceJournalWorker.EnqueueDiagnostic("N5_PLINTH_DASH_CLIMB",new{actor=a.Handle,life=a.Life,team=a.Team,tick=GlobalVars.TickCount,evt=dash.Started?"AttemptStarted":"Judged",
                    shrine=route.Shrine,hpFraction,attempt=dash.Attempt,climbed=dash.Judged?dash.Climbed:(bool?)null,aborted=dash.Judged?dash.Aborted:(bool?)null,zBefore=dash.ZBefore,zNow=pawn.Position.Z,goalZ=goal.Z,
                    horizontal=Vector2.Distance(new(pawn.Position.X,pawn.Position.Y),new(goal.X,goal.Y)),climbedTotal=s.DashClimbed,failedTotal=s.DashFailed,abortedTotal=s.DashAborted,
                    scope="only when N5_PLINTH_ROUTE found no full path to the top; HP > 30%; max 2 attempts per edge. dash (Innate1) + dash-jump at 0.40 s + air jump at 0.93 s + Mantle held 0.95-1.25 s toward the 135-300 u top after a 1.5 s stall; climbed = z within 60 u of the top at 2 s; untested (n8 margin ~28 u)"});
            }
            if(dash.Active)
            {
                climbing=true;var dd=goal-pawn.Position;
                if(b.Viewangles is{} vv&&dd.X*dd.X+dd.Y*dd.Y>1){vv.Y=MathF.Atan2(dd.Y,dd.X)*180/MathF.PI;vv.X=0;}
                b.Forwardmove=1;b.Leftmove=0;
                ulong bits=0;
                if((dash.Pressed&DashClimbPolicy.Buttons.Dash)!=0)bits|=(ulong)InputButton.Innate1;
                if((dash.Pressed&DashClimbPolicy.Buttons.Jump)!=0)bits|=(ulong)InputButton.Jump;
                if(((dash.Pressed|dash.Held)&DashClimbPolicy.Buttons.Mantle)!=0)bits|=MantleBit;
                return bits;
            }
        }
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
