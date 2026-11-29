using System.Numerics;
namespace Bot.Utility.ValveReplica;
// ONE hosting step for the replica's think, shared by the OFFLINE replay (ValveReplay.Run) and the LIVE shadow
// (NativeBrainObserver), n2 15:41 / 16:29 tip14: the live shadow must see the same hosted facts as the replay, so the
// live-vs-replay gap measures inputs, not two copies of the glue. Host the facts with ValveReplayHost (LaneGoal / front,
// DEFEND_BASE dispatch, flag F, defend-lane D), apply them over the defaults, and think.
// Hosted facts: rule 15 ATTACK_ENEMY is DEAD on 6882 (Priority >= 1, always 0), so it is forced false; rule 16 objective 2
// = D; the retreat threshold comes from F. A null host (or null inputs) leaves the shadow's own defaults.
public readonly record struct ValveHostInputs(int? Team,int? Lane,Vector3? Pawn,float GameTime,IReadOnlyList<ValveReplayStructure>? Structures,
    IReadOnlyList<ValveReplayHero>? Heroes,uint Self,IReadOnlyList<ValveReplayTrooper>? Troopers)
{
    // n7 822b4bd, folded into the SHARED think so live and replay stay identical (n4 tip15): Valve's logged lane objective
    // (C+0x4998) and pending ability (B+0x1890) take precedence when observed. The Lane argument is the BRAIN lane first.
    public int? LaneObjective {get;init;}
    public bool? PendingAbility {get;init;}
    // Valve's exact team base points (GameRules +0x100 / +0x104 entity) when read; null / missing team -> the host's Patron.
    public IReadOnlyDictionary<int,Vector3>? BasePoints{get;init;}
    // Rule 12 (n4, n8 18:19): the node table, InFriendlyBase and the nav projection (null = not hosted -> rule 12 Unknown).
    public IReadOnlyList<ValveZipNode>? ZiplineNodes{get;init;}
    public bool? InFriendlyBase{get;init;}
    public Func<Vector3,bool?>? NavProjects{get;init;}
    public int? ActiveLaneConVar{get;init;}   // citadel_active_lane (rule 12 lane gate)
    public bool? ZiplineIntro{get;init;}      // modifier 108, OR-mask (rule 12 lane gate)
    // Split (a): Valve's captured stand G1 (brain +0x1714) as the stand input; null = the replica's own StandPoint.
    public Vector3? CapturedStand{get;init;}
}
public static class ValveHostedThink
{
    public static ValveShadowResult Think(ValveDifficulty d,ValveShadowObservation o,ValveReplayHost? host,IValveRandom? rng,in ValveHostInputs x,out ValveReplayHosted? hosted)
    {
        hosted=null;
        if(host is not null&&rng is not null)
        {
            hosted=host.Host(x.Team,x.Lane,x.Pawn,x.GameTime,x.Structures,x.Heroes,d,rng,x.Self,x.Troopers,x.BasePoints,x.CapturedStand);
            if(hosted.Value.OwnFront is{} of)o=o with{OwnFront=of};   // the attack leash gets the hosted front too
        }
        var hv=hosted;var obs=o;var xin=x;
        return ValveShadow.Think(d,o,hv is null?null:f=>f with
        {
            LaneGoal=hv.Value.LaneGoal??f.LaneGoal,DefendBase=hv.Value.DefendBase??f.DefendBase,Attack=false,
            LaneMode=xin.LaneObjective??(hv.Value.DefendLane is{} dl?(dl?(int)ValveLaneObjective.DefendLane:0):f.LaneMode),   // Valve's logged objective first
            PendingAbility=xin.PendingAbility??f.PendingAbility,
            ZiplineFromBase=xin.Pawn is{} zp?ValveZiplineFinder.ZipFromBase(xin.InFriendlyBase,hv.Value.FlagF,zp,obs.NativeEnemy?obs.NativeEnemyAlive:false,obs.NativeEnemyPosition,
                xin.ZiplineNodes,xin.Team,xin.Lane,xin.NavProjects??(_=>null),xin.ActiveLaneConVar,xin.ZiplineIntro,laneGate:true).Fires:f.ZiplineFromBase,   // rule 12 (n8 18:19), n4
            Retreat=hv.Value.FlagF is{} ff?ValveRetreat.Decide(d,ValveRetreat.Input(obs.Health,obs.MaxHealth,ValveLaneFlags.RetreatFlag(ff),obs.DistanceToHome2D,obs.ZiplineUsable,obs.ZiplineNodeFound,obs.ZiplineReachable)):f.Retreat,
        });
    }
    // Lane nodes for the host from any polyline source, ordered from team 2's side (the replay reads
    // config/lane-selected.json; live reads the same selected geometry through LaneGeometryCatalog).
    public static IReadOnlyDictionary<int,Vector3[]> Lanes(IEnumerable<(int Lane,IEnumerable<Vector3> FromTeam2)> lanes)
        =>lanes.ToDictionary(l=>l.Lane,l=>l.FromTeam2.ToArray());
}
