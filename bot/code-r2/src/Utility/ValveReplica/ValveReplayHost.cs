using System.Numerics;
namespace Bot.Utility.ValveReplica;
// Offline replay HOSTING (n1 14:4x): facts the live shadow assumes, computed from recorded snapshots with the replica's own
// rules, so the replay scores Valve's ladder on hosted inputs instead of assumptions.
//   LaneGoal (rules 16/18): ValveDirectorFront (spec 9) for both teams -> ValveLaneGoal (spec 3) from the pawn.
//   DefendBase (rule 10): n6's ValveDefendDispatcher (threats < 2000 u of our base, k nearest responders), omniscient.
// INTERPRETED inputs (no native read offline), each marked:
//   lane path nodes = the recorded lane centerlines (config/lane-selected.json), ordered from team 2's base;
//   a structure's lane = the nearest centerline (2-D); lane structures = guardian, walker, barrack;
//   S and O per n8 spec 12 (ValveFrontPoints): our outermost standing Guardian/Walker; the enemy outermost's sight-range point;
//   the live-minute clock = the logged game clock (INTERPRETED: assumed to start at 0 when the match goes live);
//   base point (0xa1e7f0) = the team's Patron position; SafeSpot tests = all pass (the safety test is CORE);
//   DefendBase threats = enemy heroes + troopers (snapshot trooperEntities), dispatched to the k+1 nearest responders (n6).
public readonly record struct ValveReplayStructure(int Team,string Role,bool Alive,Vector3 Position);
public readonly record struct ValveReplayHero(uint Handle,int Team,bool Alive,Vector3 Position,int? Lane=null);
public readonly record struct ValveReplayTrooper(int Team,bool Alive,Vector3 Position);
public readonly record struct ValveReplayHosted(bool? LaneGoal,ValveLaneGoal.Verdict? Verdict,Vector3? OwnFront,Vector3? EnemyFront,bool? DefendBase,string Note,float? StandDistance2D=null,Vector3? Stand=null,bool? FlagF=null,bool? DefendLane=null,Vector3? LaneFrontP=null,int? Lane=null,Vector3? Leg=null,Vector3? GoalPreSnap=null);
public sealed class ValveReplayHost
{
    readonly IReadOnlyDictionary<int,Vector3[]> lanes;   // lane -> nodes ordered from team 2's side
    public ValveReplayHost(IReadOnlyDictionary<int,Vector3[]> lanes)=>this.lanes=lanes;
    // n8 19:28: with the EXACT lane table every lane has four paths; the front walk uses the path holding the node nearest E
    // (the enemy's outermost lane tower), and LaneOf searches every node of the lane. All paths are ordered from team 2's side
    // (authored index 0 is at team 2's end: y ~ -7400 vs team 2 home y -10016).
    readonly IReadOnlyDictionary<int,Vector3[][]>? lanePaths;
    public string LaneProvenance{get;}="SUBSTITUTE:lane-selected centerlines";
    public ValveReplayHost(IReadOnlyDictionary<int,Vector3[][]> lanePaths,string provenance)
    {
        this.lanePaths=lanePaths;LaneProvenance=provenance;
        lanes=lanePaths.ToDictionary(kv=>kv.Key,kv=>kv.Value[0]);   // default order only (no E): path 0 (INTERPRETED)
    }
    public static ValveReplayHost FromExactLaneTable(float fountainRadius=600)
        =>new(ValveLanePathTable.Paths.GroupBy(p=>p.Lane).ToDictionary(g=>g.Key,g=>g.OrderBy(p=>p.PathIndex).Select(p=>ValveLanePathTable.Resampled(p.Lane,p.PathIndex)).ToArray()),
            ValveLanePathTable.Provenance){FountainRadius=fountainRadius};
    public static int PathNearest(IReadOnlyList<Vector3[]> paths,Vector3 e)
    {
        int best=0;float bd=float.MaxValue;
        for(int k=0;k<paths.Count;k++)foreach(var v in paths[k]){float d=Vector3.DistanceSquared(v,e);if(d<bd){bd=d;best=k;}}
        return best;
    }
    // n8 spec 13 (15:07): HOME = the centroid of the team's info_team_spawn entities (dl_midtown values below) [PUBLIC];
    // retreat arrival = 2-D < 250 u from it. IN_FOUNTAIN (state 52) is not logged: INTERPRETED as 2-D <= FountainRadius from
    // home (the fountain volume's extent is not decoded; run 145's fountain-heal IDLE picks sit at a median 99 u, p90 512 u).
    public static readonly IReadOnlyDictionary<int,Vector3> Home=new Dictionary<int,Vector3>{[2]=new(-1280,-10016,1231),[3]=new(1280,10208,1218)};
    public float FountainRadius{get;init;}=600;
    public bool? InFountain(int? team,Vector3? pawn)=>team is{} t&&Home.TryGetValue(t,out var h)&&pawn is{} p?H(p,h)<=FountainRadius:null;
    public static float? HomeDistance(int? team,Vector3? pawn)=>team is{} t&&Home.TryGetValue(t,out var h)&&pawn is{} p?H(p,h):null;
    sealed class AllPass:IValveSpotTests{public bool IsSafe(Vector3 p,float r)=>true;public bool Reachable(Vector3 p)=>true;}
    static readonly AllPass Pass=new();
    static float H(Vector3 a,Vector3 b){float x=a.X-b.X,y=a.Y-b.Y;return MathF.Sqrt(x*x+y*y);}
    Vector3[] Path(int lane,int team){var n=lanes[lane];return team==2?n:n.Reverse().ToArray();}
    static int Nearest(Vector3[] nodes,Vector3 p){int b=0;float bd=float.MaxValue;for(int i=0;i<nodes.Length;i++){float d=H(nodes[i],p);if(d<bd){bd=d;b=i;}}return b;}
    public int? LaneOf(Vector3 p)
    {
        int? best=null;float bd=float.MaxValue;
        if(lanePaths is not null){foreach(var (l,ps) in lanePaths){float d=ps.Min(n=>n.Min(x=>H(x,p)));if(d<bd){bd=d;best=l;}}return best;}
        foreach(var (l,n) in lanes){float d=n.Min(x=>H(x,p));if(d<bd){bd=d;best=l;}}
        return best;
    }
    static bool LaneRole(string r)=>r is "guardian" or "walker" or "barrack";
    Vector3? Base(IReadOnlyList<ValveReplayStructure> s,int team)=>s.Where(x=>x.Team==team&&x.Role=="patron").Select(x=>(Vector3?)x.Position).FirstOrDefault();
    // Spec 12 (n8 14:59): S = our outermost standing Guardian/Walker; O = the sight-range point outside the enemy's outermost.
    public Vector3? Front(IReadOnlyList<ValveReplayStructure> s,int team,int lane,float gameTime,IReadOnlyDictionary<int,Vector3>? basePoints=null)
    {
        if(!lanes.ContainsKey(lane)||(basePoints is not null&&basePoints.TryGetValue(team,out var bpt)?bpt:Base(s,team)) is not{} b)return null;
        int enemy=team==2?3:2;var eb=(basePoints is not null&&basePoints.TryGetValue(enemy,out var bpe)?bpe:Base(s,enemy))??b;var path=Path(lane,team);
        var towers=s.Where(x=>ValveFrontPoints.LaneTower(x.Role)).Select(x=>new ValveLaneTower(x.Team,LaneOf(x.Position)??0,x.Role,x.Alive,x.Position)).ToList();
        if(lanePaths is not null&&lanePaths.TryGetValue(lane,out var ps)&&ValveFrontPoints.Outermost(towers,enemy,lane,eb) is{} E)
        {var chosen=ps[PathNearest(ps,E.Position)];path=team==2?chosen:chosen.Reverse().ToArray();}
        var S=ValveFrontPoints.S(towers,team,lane,b);var O=ValveFrontPoints.O(towers,team,lane,b,eb,path);
        // I-5: the front is raised 128 u and dropped to ground; offline the ground is the nearest lane-centerline node's z (INTERPRETED).
        return ValveDirectorFront.Compute(S,b,O,gameTime,p=>ValveFrontPoints.Flow(path,p),p=>new Vector3(p.X,p.Y,path[Nearest(path,p)].Z)).Front;
    }
    // DEFEND_BASE (n6, GAP 11): threats = enemy heroes + live troopers (when the frame has them) < 2000 u of our base,
    // RESPONDERS = our heroes ranked by distance to base, through ValveDefendDispatcher (literal k+1). Offline there is no
    // sight, so the census is omniscient. Without the bot's own id (actor 0) the dispatch cannot rank, so the pre-dispatch
    // "any threat" read is kept, noted as NoSelfId.
    public const bool CensusCountsTroopers=false;   // INTERPRETED (run 150); see DefendBase
    sealed class Zero:IValveRandom{public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>lo;}
    public static bool? DefendBase(Vector3? basePoint,int team,uint actor,IReadOnlyList<ValveReplayHero>? heroes,IReadOnlyList<ValveReplayTrooper>? troopers)
    {
        if(basePoint is not{} b||heroes is null)return null;
        int enemy=team==2?3:2;
        // n4 18:0x (run 150, 311 Valve PUSH_LANE vs replica DEFEND_BASE rows): Valve's census counts enemy HEROES only.
        // Troopers alone never made Valve defend (171 of the 311 rows had troopers and no hero near the base); a heroes-only
        // count reproduces 1109 of Valve's 1133 DEFEND_BASE re-selections and removes 282 of the 311 false fires (the rest
        // within the 1 Hz snapshot alignment). INTERPRETED from runtime evidence, pending n8's static read of 0x81c350's
        // unit filter; the trooper list stays an input so the census can be switched back by this one constant.
        var threats=heroes.Where(h=>h.Team==enemy).Select(h=>new ValveEnemyUnit(h.Position,h.Alive,null))
            .Concat(CensusCountsTroopers?(troopers??[]).Where(x=>x.Team==enemy).Select(x=>new ValveEnemyUnit(x.Position,x.Alive,null)):[]).ToList();
        if(actor==0)return threats.Any(u=>u.Alive&&H(u.Position,b)<ValveDefendBase.Radius);
        var ours=heroes.Where(h=>h.Team==team).Select(h=>new ValveAlly(h.Handle,h.Position,h.Alive)).ToList();
        return ValveDefendDispatcher.Dispatch(b,threats,ours,actor,new Zero(),p=>p,valveOmniscient:true,reading:ValveDispatchReading.LiteralZeroBasedIndexLeK).Defends;
    }
    public ValveReplayHosted Host(int? team,int? lane,Vector3? pawn,float gameTime,IReadOnlyList<ValveReplayStructure>? s,IReadOnlyList<ValveReplayHero>? heroes,ValveDifficulty d,IValveRandom rng,
        uint self=0,IReadOnlyList<ValveReplayTrooper>? troopers=null,IReadOnlyDictionary<int,Vector3>? basePoints=null)
    {
        if(team is not(2 or 3)||s is null||s.Count==0)return new(null,null,null,null,null,"NoStructures");
        int t=team.Value,enemy=t==2?3:2;
        // Valve's exact base (GameRules handle +0x100 / +0x104) when the host is given it; else the Patron (INTERPRETED).
        Vector3? BaseOf(int team)=>basePoints is not null&&basePoints.TryGetValue(team,out var bp)?bp:Base(s,team);
        var b=BaseOf(t);
        bool? defend=DefendBase(b,t,self,heroes,troopers);
        // INTERPRETED (run 145): the logged lane is the controller's AssignedLane, which turns 0 for every bot after about
        // 6-10 min while Valve keeps pushing; the brain lane (+0x4990) is not logged. Fallback: the nearest centerline.
        string note="Hosted";
        if((lane is not{} l0||!lanes.ContainsKey(l0))&&pawn is{} pp&&LaneOf(pp) is{} nl){lane=nl;note="Hosted:LaneFromPosition";}
        if(lane is not{} l||!lanes.ContainsKey(l)||pawn is not{} p||b is null)return new(null,null,null,null,defend,"NoLaneOrPawn");
        var own=Front(s,t,l,gameTime,basePoints);var foe=Front(s,enemy,l,gameTime,basePoints);
        var path=Path(l,t);int i=Nearest(path,p);
        var facts=new ValveLaneFacts(p,b.Value,path[i],i>0?path[i-1]:path[i],own,foe,null,BaseOf(enemy));
        var g=ValveLaneGoal.Evaluate(facts,d,rng,Pass);
        // Flag F and D (n8 14:56): our units within 787 u of the ENEMY front for this lane; outnumbered by lane heroes.
        // INTERPRETED: "our units" = our heroes (troopers are not in the logs: under-counts F); the Director's per-lane
        // enemy count map is not hosted (null), so D is Unknown when no ally hero is in the lane.
        bool? fF=null,dL=null;
        if(heroes is not null)
        {
            fF=ValveLaneFlags.F(foe,heroes.Where(h=>h.Team==t&&h.Alive).Select(h=>h.Position));
            int a=heroes.Count(h=>h.Team==t&&h.Alive&&h.Lane==l),e=heroes.Count(h=>h.Team==enemy&&h.Alive&&h.Lane==l);
            dL=ValveLaneFlags.DefendLane(fF,a,e,null);
        }
        // The replica's deterministic stand centre P (LaneFront, before the random lateral and SafeSpot) and the leg, for the
        // stand-arrival audit: Valve's own path goal must lie within the random envelope of P (or be the 1300 u leg).
        ValveLaneFront.TryGet(facts,d.SafetyDistanceBehindAllyCreeps,out var lp,out _);
        return new(g.Verdict is ValveLaneGoal.Verdict.Push or ValveLaneGoal.Verdict.PushLeg,g.Verdict,own,foe,defend,note,g.Distance2D,g.Stand.Point,fF,dL,own is null?null:lp,l,
            g.Verdict==ValveLaneGoal.Verdict.PushLeg?g.Target:null,ValveLaneGoal.PreSnapGoal(g));
    }
}
