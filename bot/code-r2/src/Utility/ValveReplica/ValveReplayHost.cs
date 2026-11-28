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
//   DefendBase threats = enemy HEROES only (troopers are not in the snapshots), so it under-counts.
public readonly record struct ValveReplayStructure(int Team,string Role,bool Alive,Vector3 Position);
public readonly record struct ValveReplayHero(uint Handle,int Team,bool Alive,Vector3 Position,int? Lane=null);
public readonly record struct ValveReplayHosted(bool? LaneGoal,ValveLaneGoal.Verdict? Verdict,Vector3? OwnFront,Vector3? EnemyFront,bool? DefendBase,string Note,float? StandDistance2D=null,Vector3? Stand=null,bool? FlagF=null,bool? DefendLane=null);
public sealed class ValveReplayHost
{
    readonly IReadOnlyDictionary<int,Vector3[]> lanes;   // lane -> nodes ordered from team 2's side
    public ValveReplayHost(IReadOnlyDictionary<int,Vector3[]> lanes)=>this.lanes=lanes;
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
        foreach(var (l,n) in lanes){float d=n.Min(x=>H(x,p));if(d<bd){bd=d;best=l;}}
        return best;
    }
    static bool LaneRole(string r)=>r is "guardian" or "walker" or "barrack";
    Vector3? Base(IReadOnlyList<ValveReplayStructure> s,int team)=>s.Where(x=>x.Team==team&&x.Role=="patron").Select(x=>(Vector3?)x.Position).FirstOrDefault();
    // Spec 12 (n8 14:59): S = our outermost standing Guardian/Walker; O = the sight-range point outside the enemy's outermost.
    public Vector3? Front(IReadOnlyList<ValveReplayStructure> s,int team,int lane,float gameTime)
    {
        if(!lanes.ContainsKey(lane)||Base(s,team) is not{} b)return null;
        int enemy=team==2?3:2;var eb=Base(s,enemy)??b;var path=Path(lane,team);
        var towers=s.Where(x=>ValveFrontPoints.LaneTower(x.Role)).Select(x=>new ValveLaneTower(x.Team,LaneOf(x.Position)??0,x.Role,x.Alive,x.Position)).ToList();
        var S=ValveFrontPoints.S(towers,team,lane,b);var O=ValveFrontPoints.O(towers,team,lane,b,eb,path);
        return ValveDirectorFront.Compute(S,b,O,gameTime,p=>ValveFrontPoints.Flow(path,p)).Front;
    }
    public ValveReplayHosted Host(int? team,int? lane,Vector3? pawn,float gameTime,IReadOnlyList<ValveReplayStructure>? s,IReadOnlyList<ValveReplayHero>? heroes,ValveDifficulty d,IValveRandom rng,uint? self=null)
    {
        if(team is not(2 or 3)||s is null||s.Count==0)return new(null,null,null,null,null,"NoStructures");
        int t=team.Value,enemy=t==2?3:2;var b=Base(s,t);
        // DEFEND_BASE through n6's dispatcher (gap 11): threats = alive enemy heroes < 2000 u of our base (omniscient, as Valve),
        // responders = our heroes; only the k nearest the base defend. self is needed: see HostFor.
        bool? defend=null;
        if(b is{} bp&&heroes is not null&&self is{} me)
        {
            var units=heroes.Where(h=>h.Team==enemy).Select(h=>new ValveEnemyUnit(h.Position,h.Alive,null)).ToList();
            var allies=heroes.Where(h=>h.Team==t).Select(h=>new ValveAlly(h.Handle,h.Position,h.Alive)).ToList();
            defend=ValveDefendDispatcher.Dispatch(bp,units,allies,me,rng,x=>x,valveOmniscient:true).Defends;
        }
        // INTERPRETED (run 145): the logged lane is the controller's AssignedLane, which turns 0 for every bot after about
        // 6-10 min while Valve keeps pushing; the brain lane (+0x4990) is not logged. Fallback: the nearest centerline.
        string note="Hosted";
        if((lane is not{} l0||!lanes.ContainsKey(l0))&&pawn is{} pp&&LaneOf(pp) is{} nl){lane=nl;note="Hosted:LaneFromPosition";}
        if(lane is not{} l||!lanes.ContainsKey(l)||pawn is not{} p||b is null)return new(null,null,null,null,defend,"NoLaneOrPawn");
        var own=Front(s,t,l,gameTime);var foe=Front(s,enemy,l,gameTime);
        var path=Path(l,t);int i=Nearest(path,p);
        var facts=new ValveLaneFacts(p,b.Value,path[i],i>0?path[i-1]:path[i],own,foe,null,Base(s,enemy));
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
        return new(g.Verdict is ValveLaneGoal.Verdict.Push or ValveLaneGoal.Verdict.PushLeg,g.Verdict,own,foe,defend,note,g.Distance2D,g.Stand.Point,fF,dL);
    }
}
