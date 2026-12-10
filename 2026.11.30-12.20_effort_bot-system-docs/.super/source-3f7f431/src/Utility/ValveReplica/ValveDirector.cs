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
    public readonly record struct Result(Vector3 Front,Vector3 P0,float R,bool Blended);
    // n8 spec 12 (14:59): front[T][L] for lane L, team T.
    //   S = our OUTERMOST standing lane tower (type 1/2: Guardian / Walker) = the farthest from our base point; none -> base.
    //   O = E's sight-range point: E = the ENEMY's outermost standing tower in L; step our lane path from near E back toward
    //       our side; O = the first node >= E's m_flSightRangePlayers (Guardian 1338.58, Walker 944) from E (3-D). No E ->
    //       our base point (literal); no qualifying node -> E's position. (ValveFrontPoints computes S and O.)
    //   r = clamp(whole minutes since the match went LIVE / 8, 0, 1) (8 = citadel_trooper_laning_gold_rules_end_time).
    //   P0 = S - d x 5 x r (C2 = citadel_bot_safety_distance_behind_ally_creeps, RAW units).
    //   flow = the lane-flow direction at the node nearest P0 (0x8a6590): dot(flow, d) > 0 -> (1-r) P0 + r O; else P0.
    // No trooper or wave term anywhere.
    public const string C1Name="citadel_trooper_laning_gold_rules_end_time",C2Name="citadel_bot_safety_distance_behind_ally_creeps";
    public const float C1LaningEndMinutes=8,C2PullbackUnits=5;   // C1 in MINUTES (r uses floor(live minutes), never seconds)
    // liveSeconds: seconds since the match went live (game-rules state >= 6, minus the start time); 0 before.
    public static float R(float liveSeconds)=>float.IsFinite(liveSeconds)&&liveSeconds>0?MathF.Min(MathF.Floor(liveSeconds/60)/C1LaningEndMinutes,1):0;
    // I-5 CORRECTED (n8 17:21): both branches produce (x, y, z); then z += 128 and the point is DROPPED TO GROUND (0xc66160, a
    // trace down) before it is stored. dropToGround is the host's trace (null = not hosted: the raised point is returned).
    public const float FrontGroundProbeRaise=128;
    public static Result Compute(Vector3? s,Vector3 basePoint,Vector3 o,float liveSeconds,Func<Vector3,Vector3> flowAt,Func<Vector3,Vector3>? dropToGround=null)
        =>ComputeWith(s,basePoint,o,R(liveSeconds),C2PullbackUnits,flowAt,dropToGround);
    public static Result ComputeWith(Vector3? structure,Vector3 basePoint,Vector3 objective,float r,float c2,Func<Vector3,Vector3> flowAt,Func<Vector3,Vector3>? dropToGround=null)
    {
        var s=structure??basePoint;var dv=objective-s;
        var d=dv.LengthSquared()>0?Vector3.Normalize(dv):Vector3.Zero;
        r=Math.Clamp(r,0,1);
        var p0=s-d*c2*r;
        bool blend=Vector3.Dot(flowAt(p0),d)>0;
        var f=blend?(1-r)*p0+r*objective:p0;
        f=new Vector3(f.X,f.Y,f.Z+FrontGroundProbeRaise);
        return new(dropToGround is null?f:dropToGround(f),p0,r,blend);
    }
}
// Spec 12 S and O from structures and the team's lane path (nodes ordered from the team's own base toward the enemy).
public readonly record struct ValveLaneTower(int Team,int Lane,string Role,bool Alive,Vector3 Position);
public static class ValveFrontPoints
{
    public const float GuardianSightRangePlayers=1338.58f,WalkerSightRangePlayers=944f,BaseGuardianSightRangePlayers=1100f;
    public static bool LaneTower(string role)=>role is "guardian" or "walker";    // type byte 1/2 (read as tiers 1/2)
    public static float? SightRange(string role)=>role switch{"guardian"=>GuardianSightRangePlayers,"walker"=>WalkerSightRangePlayers,_=>null};
    public static ValveLaneTower? Outermost(IEnumerable<ValveLaneTower> towers,int team,int lane,Vector3 teamBase)
    {
        // N-21 DECODED (n8 17:21): walk the team's structure list in index order; keep the max 3-D distance^2, replacing only on
        // STRICTLY greater (best starts at 0): ties keep the earlier list entry, and a structure at distance 0 is never chosen.
        // The caller must pass the towers in Valve's structure-registration order (not exposed at runtime: INTERPRETED order).
        ValveLaneTower? best=null;float bd=0;
        foreach(var x in towers){if(x.Team!=team||x.Lane!=lane||!x.Alive||!LaneTower(x.Role))continue;float d=Vector3.DistanceSquared(x.Position,teamBase);if(d>bd){bd=d;best=x;}}
        return best;
    }
    public static Vector3? S(IEnumerable<ValveLaneTower> towers,int team,int lane,Vector3 ownBase)=>Outermost(towers,team,lane,ownBase)?.Position;
    // ownPath: our lane nodes, ordered from our base toward the enemy. The step direction "back from E toward our side" is an
    // inference (n8: node order not decoded).
    public static Vector3 O(IEnumerable<ValveLaneTower> towers,int team,int lane,Vector3 ownBase,Vector3 enemyBase,IReadOnlyList<Vector3> ownPath)
    {
        int enemy=team==2?3:2;
        if(Outermost(towers,enemy,lane,enemyBase) is not{} e)return ownBase;                    // no E: our base point (literal)
        if(SightRange(e.Role) is not{} range||ownPath.Count==0)return e.Position;
        int start=0;float bd=float.MaxValue;
        for(int i=0;i<ownPath.Count;i++){float dd=Vector3.DistanceSquared(ownPath[i],e.Position);if(dd<bd){bd=dd;start=i;}}
        for(int i=start;i>=0;i--)if(Vector3.Distance(ownPath[i],e.Position)>=range)return ownPath[i];
        return e.Position;
    }
    // Lane-flow direction for the team at the node nearest p (toward the enemy along the team's path).
    public static Vector3 Flow(IReadOnlyList<Vector3> ownPath,Vector3 p)
    {
        if(ownPath.Count<2)return Vector3.Zero;
        int i=0;float bd=float.MaxValue;for(int k=0;k<ownPath.Count;k++){float dd=Vector3.DistanceSquared(ownPath[k],p);if(dd<bd){bd=dd;i=k;}}
        var v=i+1<ownPath.Count?ownPath[i+1]-ownPath[i]:ownPath[i]-ownPath[i-1];
        return v.LengthSquared()>0?Vector3.Normalize(v):Vector3.Zero;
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
    public float LastChangeAt{get;private set;}=float.NegativeInfinity;   // controller +0x4988 (float32 game time)
    float notifyAt=float.NaN;public int Notifications{get;private set;}
    public readonly record struct Manager(int Lane,ValveLaneObjective Objective);   // the lane manager 0x80bb00 (host)
    // forcedLane: the forced-lane ConVar (0 = off). training: 0xa378d0. assigned: the match-assigned lane (0xa1bb00).
    // activeLanes: the active-lane list. pickNew: 0x867ac0 (not decoded). manager: 0x80bb00 (outline; host).
    public void PrePass(double nowIn,int forcedLane,bool training,int assigned,IReadOnlyCollection<int> activeLanes,Func<int> pickNew,Func<int,Manager> manager)
    {
        float now=(float)nowIn;   // float32 game time
        if(forcedLane!=0){Set(now,forcedLane,ValveLaneObjective.None);return;}
        if(training){Set(now,assigned,ValveLaneObjective.None);return;}
        if(Lane is null)Set(now,assigned,Objective);   // the first lane counts as a change (stamped; inference: "on change" from unset)
        if(!activeLanes.Contains(Lane!.Value))Set(now,pickNew(),Objective);
        var m=manager(Lane!.Value);
        int lane=ChangeLane(now,m.Lane);
        Set(now,lane,m.Objective);
        if(Objective!=ValveLaneObjective.None)
        {
            if(float.IsNaN(notifyAt))notifyAt=now+ValveDirectorData.ObjectiveNotifySeconds;
            else if(now>=notifyAt){Notifications++;notifyAt=now+ValveDirectorData.ObjectiveNotifySeconds;}   // 0x846280 (not decoded)
        }
        else notifyAt=float.NaN;
    }
    // ChangeLane: keep the current lane if the last change was less than 40 s ago.
    public int ChangeLane(double nowIn,int wanted)
        =>Lane is{} cur&&wanted!=cur&&(float)nowIn-LastChangeAt<ValveDirectorData.ChangeLaneKeepSeconds?cur:wanted;
    void Set(float now,int lane,ValveLaneObjective o){if(Lane!=lane){Lane=lane;LastChangeAt=now;}Objective=o;}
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
    public static float TeamsensePushedRange=>ValveLaneData.MetresDivided(TeamsensePushedRangeMetres);   // 787.4 u: Valve divides by 0.0254 (N-22, n8 17:21; n2 19:59 audit)
    public static bool? F(Vector3? enemyFront,IEnumerable<Vector3> ourUnits)
    {
        if(enemyFront is not{} e)return null;
        // N-22 CORRECTED (n8 18:47): the unit query system's per-unit distance is 2-D (dx^2 + dy^2), strict < 787 u.
        foreach(var u in ourUnits){float dx=u.X-e.X,dy=u.Y-e.Y;if(MathF.Sqrt(dx*dx+dy*dy)<TeamsensePushedRange)return true;}
        return false;
    }
    // Type mask 0xc (n8 14:56; bits 0x4 / 0x8 UNNAMED): whether it counts troopers is not decoded. F is decided only when
    // the heroes-only and heroes+troopers readings AGREE; otherwise Unknown (no guess). troopers null = not hosted -> Unknown
    // unless the heroes-only reading is already true (a hero alone satisfies both readings).
    // CORRECTION (n8 19:53, 0x84f340): F's query is types 0xc = BOSS_FRIENDLY | BUILDING_FRIENDLY (flags 0xc), centred on
    // the ENEMY front, 787 u 2-D: F = one of OUR bosses or buildings (towers) is within 787 u of the enemy front. Not units.
    public static bool? FExact(Vector3? enemyFront,IEnumerable<Vector3> ourBossesAndBuildings)=>F(enemyFront,ourBossesAndBuildings);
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
    // I-7 CORRECTED (n8 16:58): 2-D and STRICT (radius > distance), with the radius Director +0x48 = 0 (zeroed, never
    // written; base_threat_distance 3000 is unread): always false on 6882. The radius stays a parameter for tests only.
    public const float DirectorThreatRadius=0;
    public static bool BaseThreat(Vector3 position,Vector3 ownBase,float radius=DirectorThreatRadius)
    {float dx=position.X-ownBase.X,dy=position.Y-ownBase.Y;return radius>MathF.Sqrt(dx*dx+dy*dy);}
    // The lane manager's bot count: the team's bots per lane, excluding self; a hero respawning within 10 s counts.
    public readonly record struct TeamBot(ulong Id,int Lane,bool Alive,float? RespawnIn);
    public static int BotsInLane(int lane,ulong self,IEnumerable<TeamBot> bots)
        =>bots.Count(b=>b.Id!=self&&b.Lane==lane&&(b.Alive||b.RespawnIn is{} t&&t<=ValveDirectorData.RespawnWindow));
}
