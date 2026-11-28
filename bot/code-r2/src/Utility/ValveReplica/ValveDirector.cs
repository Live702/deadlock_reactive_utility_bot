using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Coverage elements 6 (lane FRONT points) and 7 (lane assignment, lane change, lane objectives), from n8 spec 9
// (_scratch/valve-replica/spec/2026.11.28-13.38_spec_valve-bot-director.md). Prose only, no code copied. The Director is a
// TEAM-level planner: it writes each team's per-lane front and objective, and each bot's (lane, objective); the brain's
// ladder reads them. Pure: undecoded helpers and the unnamed ConVars (C1, C2) are host parameters, never guessed.
public enum ValveLaneObjective { None=0, AttackT1=1, DefendLane=2, DefendZipline=3, DefendBase=4, AttackT1b=5, AttackT2=6, PushZipline=7, AttackLane=8 }
public static class ValveDirectorData
{
    // 6882 ConVar defaults (cv2.py).
    public const float BaseThreatDistance=3000,IdolCareDistance=4500,LaneMinDuration=10,LateGameTimeMinutes=18,RespawnWindow=10,ZiplineMin=.1f,ZiplineStable=.4f;
    public const float ChangeLaneKeepSeconds=40;     // ChangeLane 0x807260 literal (lane_min_duration 10 is read elsewhere)
    public const float LateGameMultiplier=360;       // observed: minutes x 360, not x 60 (spec 9 step 1; units as observed)
    public const float ObjectiveNotifySeconds=20;
}

// FRONT writer (0x84d880), per active lane and team. C1 (the r divisor ConVar behind 0x183cec320) and C2 (the offset ConVar
// behind 0x183c9a490) are unnamed: the host passes them (calibrate on reference run 135).
public static class ValveDirectorFront
{
    public readonly record struct Result(Vector3 Front,Vector3 P0,float R,bool NodeBehind);
    // structure: the next lane structure for (lane, team) from 0x829470, or null -> the team's base point.
    // objective: the lane objective point from 0x82e4e0. nearestNode: the nearest lane-path node to P0 for the team.
    public static Result Compute(Vector3? structure,Vector3 basePoint,Vector3 objective,float gameTime,float c1,float c2,Func<Vector3,Vector3> nearestNode)
    {
        var s=structure??basePoint;var dv=objective-s;
        var d=dv.LengthSquared()>0?Vector3.Normalize(dv):Vector3.Zero;
        float r=c1>0&&float.IsFinite(gameTime)?Math.Clamp(gameTime/c1,0,1):0;     // clamped to 1 where used as a blend
        var p0=s-d*c2*r;
        var node=nearestNode(p0);
        bool behind=Vector3.Dot(node-p0,d)<=0;
        // "front = P0 in the horizontal plane": P0 kept, its height taken from the structure (inference: the plane through S).
        var front=behind?new Vector3(p0.X,p0.Y,s.Z):(1-r)*p0+r*objective;
        return new(front,p0,r,behind);
    }
}

// Lane OBJECTIVE planner (0x817090), per active lane L and team T. Steps 1-5 decoded; objectives 4-8 come from the lane
// manager (not fully read), so step 6 returns null = "left to the lane manager".
public static class ValveObjectivePlanner
{
    public static bool LateGame(float gameTime,float lateMinutes=ValveDirectorData.LateGameTimeMinutes)=>gameTime>lateMinutes*ValveDirectorData.LateGameMultiplier;
    // ownStructures = S(L,T), enemyStructures = S(L,enemy) (0x82a2f0; which side it counts is Unknown); flagF = 0x807740;
    // ziplineValue = the lane's zipline value; a38150 = the unresolved game-rules predicate in step 5.
    public static ValveLaneObjective? Plan(float gameTime,bool flagF,int ownStructures,int enemyStructures,float ziplineValue,bool a38150)
    {
        bool late=LateGame(gameTime);
        if(!late&&flagF)return ValveLaneObjective.DefendLane;                     // the DEFEND_OBJECTIVE trigger (element 17)
        if(ownStructures==0)return ValveLaneObjective.AttackT1;
        if(enemyStructures==0&&ziplineValue<ValveDirectorData.ZiplineStable&&a38150)return ValveLaneObjective.DefendZipline;
        return null;
    }
}

// Lane assignment pre-pass (0x865b30, ladder step 6) and ChangeLane (0x807260).
public sealed class ValveLaneAssigner
{
    public int? Lane{get;private set;}
    public ValveLaneObjective Objective{get;private set;}
    public double LastChangeAt{get;private set;}=double.NegativeInfinity;   // controller +0x4988
    double notifyAt=double.NaN;public int Notifications{get;private set;}
    public readonly record struct Manager(int Lane,ValveLaneObjective Objective);   // the lane manager 0x80bb00 (host)
    // forcedLane: the forced-lane ConVar (0 = off). training: 0xa378d0. assigned: the match-assigned lane (0xa1bb00).
    // activeLanes: the active-lane list. pickNew: 0x867ac0 (not decoded). manager: 0x80bb00 (outline; host).
    public void PrePass(double now,int forcedLane,bool training,int assigned,IReadOnlyCollection<int> activeLanes,Func<int> pickNew,Func<int,Manager> manager)
    {
        if(forcedLane!=0){Set(now,forcedLane,ValveLaneObjective.None);return;}
        if(training){Set(now,assigned,ValveLaneObjective.None);return;}
        if(Lane is null)Set(now,assigned,Objective);   // the first lane counts as a change (stamped; inference: "on change" from unset)
        if(!activeLanes.Contains(Lane!.Value))Set(now,pickNew(),Objective);
        var m=manager(Lane!.Value);
        int lane=ChangeLane(now,m.Lane);
        Set(now,lane,m.Objective);
        if(Objective!=ValveLaneObjective.None)
        {
            if(double.IsNaN(notifyAt))notifyAt=now+ValveDirectorData.ObjectiveNotifySeconds;
            else if(now>=notifyAt){Notifications++;notifyAt=now+ValveDirectorData.ObjectiveNotifySeconds;}   // 0x846280 (not decoded)
        }
        else notifyAt=double.NaN;
    }
    // ChangeLane: keep the current lane if the last change was less than 40 s ago.
    public int ChangeLane(double now,int wanted)
        =>Lane is{} cur&&wanted!=cur&&now-LastChangeAt<ValveDirectorData.ChangeLaneKeepSeconds?cur:wanted;
    void Set(double now,int lane,ValveLaneObjective o){if(Lane!=lane){Lane=lane;LastChangeAt=now;}Objective=o;}
}

public static class ValveDirectorHelpers
{
    // 0x807ad0: a position within the Director's base-threat radius (3000) of our base: feeds defend_base (4).
    public static bool BaseThreat(Vector3 position,Vector3 ownBase,float radius=ValveDirectorData.BaseThreatDistance)
    {float dx=position.X-ownBase.X,dy=position.Y-ownBase.Y;return MathF.Sqrt(dx*dx+dy*dy)<=radius;}   // 2-D (inference)
    // The lane manager's bot count: the team's bots per lane, excluding self; a hero respawning within 10 s counts.
    public readonly record struct TeamBot(ulong Id,int Lane,bool Alive,float? RespawnIn);
    public static int BotsInLane(int lane,ulong self,IEnumerable<TeamBot> bots)
        =>bots.Count(b=>b.Id!=self&&b.Lane==lane&&(b.Alive||b.RespawnIn is{} t&&t<=ValveDirectorData.RespawnWindow));
}
