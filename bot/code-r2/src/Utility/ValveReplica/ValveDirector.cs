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
    public const float LateGameMultiplier=360;       // n8 13:48 RE-READ: CONFIRMED literal 360.0 against game seconds: late = 6480 s (108 min), in practice NEVER. A Valve
    // unit bug (60 intended). The faithful replica keeps 360; "use 60" is a candidate improvement only.
    public const float ObjectiveNotifySeconds=20;
}

// FRONT writer (0x84d880), per active lane and team (coverage element 6: DECODED as of n8 13:48).
public static class ValveDirectorFront
{
    public readonly record struct Result(Vector3 Front,Vector3 P0,float R,bool NodeBehind);
    // structure: the next lane structure for (lane, team) from 0x829470, or null -> the team's base point.
    // objective: the lane objective point from 0x82e4e0. nearestNode: the nearest lane-path node to P0 for the team.
    // n8 13:48 (spec 9 RESOLVED): C1 = citadel_trooper_laning_gold_rules_end_time = 8 (minutes); r = floor(match minutes) / 8,
    // clamped to 1: the front walks from our structure to the lane objective over the 8-minute laning phase in whole-minute
    // steps. C2 = citadel_bot_safety_distance_behind_ally_creeps = 5, used WITHOUT the metre factor (a 5 x r unit pull-back).
    public const string C1Name="citadel_trooper_laning_gold_rules_end_time",C2Name="citadel_bot_safety_distance_behind_ally_creeps";
    public const float C1LaningEndMinutes=8,C2PullbackUnits=5;   // C1 in MINUTES (r uses floor(game minutes), never seconds)
    public static float R(float gameTimeSeconds)=>float.IsFinite(gameTimeSeconds)&&gameTimeSeconds>0?MathF.Min(MathF.Floor(gameTimeSeconds/60)/C1LaningEndMinutes,1):0;
    public static Result Compute(Vector3? structure,Vector3 basePoint,Vector3 objective,float gameTimeSeconds,Func<Vector3,Vector3> nearestNode)
        =>ComputeWith(structure,basePoint,objective,R(gameTimeSeconds),C2PullbackUnits,nearestNode);
    public static Result ComputeWith(Vector3? structure,Vector3 basePoint,Vector3 objective,float r,float c2,Func<Vector3,Vector3> nearestNode)
    {
        var s=structure??basePoint;var dv=objective-s;
        var d=dv.LengthSquared()>0?Vector3.Normalize(dv):Vector3.Zero;
        r=Math.Clamp(r,0,1);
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
    // ownStructures = S(L,T), enemyStructures = S(L,enemy) (0x82a2f0; which side it counts is Unknown);
    // defendLane = D(L,T), the defend-lane test 0x807740 (ValveLaneFlags.DefendLane: F AND outnumbered; n8 14:56);
    // ziplineValue = the lane's zipline value; a38150 = the unresolved game-rules predicate in step 5.
    public static ValveLaneObjective? Plan(float gameTime,bool defendLane,int ownStructures,int enemyStructures,float ziplineValue,bool a38150)
    {
        bool late=LateGame(gameTime);
        if(!late&&defendLane)return ValveLaneObjective.DefendLane;               // objective 2 -> rule 16 DEFEND_OBJECTIVE (LIVE-COND)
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

// Lane flag F (0x84f340) and the defend-lane test D (0x807740), n8 14:56 (REFERENCE 5.1 items 4-5, DECODED).
//  F(L,T) = (a) the enemy front E within Director +0x48 of our base [DEAD: +0x48 is zeroed and never written; the 3000 u
//           ConVar has no reader], OR (b) team T has a unit (type mask 0xc) within citadel_bot_teamsense_pushed_range
//           20 m = 787 u of E. No enemy front -> F not written (null).
//  D(L,T) = F AND outnumbered: ally heroes in L (a) > 0 -> enemy heroes in L (e) > a; a == 0 -> the Director's per-lane enemy
//           count (map +0x140/+0x190, written by 0x84d880) > 5 AND > 2a. F also sets the retreat threshold (set 20%, clear 15%).
public static class ValveLaneFlags
{
    public const float TeamsensePushedRangeMetres=20;
    public static float TeamsensePushedRange=>TeamsensePushedRangeMetres*ValveDifficulty.MetresToUnits;   // 787.4 u
    public static bool? F(Vector3? enemyFront,IEnumerable<Vector3> ourUnits)
    {
        if(enemyFront is not{} e)return null;
        foreach(var u in ourUnits){float dx=u.X-e.X,dy=u.Y-e.Y,dz=u.Z-e.Z;if(MathF.Sqrt(dx*dx+dy*dy+dz*dz)<=TeamsensePushedRange)return true;}   // 3-D (inference)
        return false;
    }
    // enemyLaneMapCount: null when the host cannot supply the Director map; then D is Unknown when a == 0.
    public static bool? DefendLane(bool? f,int allyHeroesInLane,int enemyHeroesInLane,int? enemyLaneMapCount)
    {
        if(f is not true)return f is null?null:false;
        if(allyHeroesInLane>0)return enemyHeroesInLane>allyHeroesInLane;
        return enemyLaneMapCount is{} m?m>5&&m>2*allyHeroesInLane:null;
    }
    public static ValveLaneFlag RetreatFlag(bool? f)=>f switch{true=>ValveLaneFlag.Set,false=>ValveLaneFlag.Clear,_=>ValveLaneFlag.EntryMissing};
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
