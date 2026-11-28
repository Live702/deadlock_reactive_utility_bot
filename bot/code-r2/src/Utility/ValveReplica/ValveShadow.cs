using System.Numerics;
namespace Bot.Utility.ValveReplica;
// N5_VALVE_REPLICA SHADOW (n1 13:31 GO; log only). Each think, in observe mode (Valve's brain drives), the replica
// computes the schedule ITS ladder would pick from the same observed inputs, and the host logs it beside Valve's native
// row (N5_NATIVE_BRAIN_OBSERVE). Nothing here issues or feeds a command.
// COMPARISON INSTANTS (n2 13:38): Valve's ladder runs only at event re-selections (completion, task failure, interrupt;
// n8 13:29, no timer). So the replica pick is SCORED only at Valve's re-selection instants: the rows where the native
// schedule changes or its task index resets to 0 (NativeBrainObserveSampler.Reselected). The every-think pick is logged
// separately, as information only.
// Two readings, both logged:
//  - STRICT: every input the host cannot observe is null, so its row fails closed and is listed in replicaUnknown.
//  - ASSUMED: the same, but each unobservable input takes a DECLARED value from AssumptionTable (named, listed in
//    replicaAssumptions). This is what a per-tick comparison is scored on; STRICT shows how much rests on assumptions.
// Target: the replica's own enemy choice needs ValvePriority.Score, which is null while engage_last_hit_threshold and the
// inaccuracy fields are Unknown, so replicaEnemy is null with a reason. The ATTACK row is therefore evaluated on Valve's
// own CAI enemy (an observation of Valve, tagged), which isolates schedule-layer fidelity from targeting fidelity.
public readonly record struct ValveShadowObservation(
    bool Alive,float Health,float MaxHealth,int? GameState,bool? InFountain,bool? UsingZipline,bool? HoldingIdol,
    float? DistanceToHome2D,bool NativeEnemy,bool NativeEnemyAlive,bool NativeEnemyIsPlayer,Vector3? NativeEnemyPosition,
    Vector3? OwnBase,Vector3? OwnFront)
{
    // Hosted facts (replay / live host). When present they REPLACE the declared assumption for their rule; null keeps
    // the rule Unknown in STRICT and assumed in ASSUMED (and only then is it listed in Assumptions).
    public bool? DefendBase{get;init;}   // rule 10, e.g. ValveDefendDispatcher.Dispatch(...).Defends
    public bool? LaneGoal{get;init;}     // rules 16 / 18 (ValveLaneGoal)
    public int? LaneMode{get;init;}      // rule 16 (controller +0x4998)
}
public readonly record struct ValveShadowAssumption(string Rule,string Input,string Value,string Why);
public readonly record struct ValveShadowResult(ValveSelection Strict,ValveSelection Assumed,IReadOnlyList<string> Assumptions,
    ValveRetreatDecision Retreat,uint? ReplicaEnemy,string ReplicaEnemyReason);
public static class ValveShadow
{
    public static readonly IReadOnlyList<ValveShadowAssumption> AssumptionTable=new ValveShadowAssumption[]
    {
        new("05 Reevaluate","ReevaluateFlag","false","brain +0x1898 writer not decoded; a re-evaluate pulse is brief"),
        new("08 Retreat","Zipline capability/node/reachability","false (walk)","node finder and reachability test not hosted"),
        new("09 PendingAbility","PendingAbility","false","brain +0x1890 not observable; spec 6 chooser not hosted"),
        new("10 DefendBase","DefendBase","false","team-sight enemy census near base not hosted yet"),
        new("12 ZiplineFromBase","ZiplineFromBase","false","lane zip boarding point not hosted"),
        new("13 ReturnIdol","ReturnIdol","= HoldingIdol","return sites not hosted; a holder is assumed to have one"),
        new("15 Attack","NPC validity test 0xc6f8e0","true","test not decoded"),
        new("16 DefendObjective","LaneMode","not 2","controller +0x4998 meaning not decoded"),
        new("18 PushLane","LaneGoal","true","spec 3's StandPoint falls back to the enemy base, so a lane goal always exists unless Arrived; lane fronts not hosted"),
    };
    public static ValveShadowResult Think(ValveDifficulty d,in ValveShadowObservation o)
    {
        float hp=ValveRetreat.HealthPercent(o.Health,o.MaxHealth);
        var retreat=ValveRetreat.Decide(d,new(o.Health,o.MaxHealth,ValveLaneFlag.NotModeled,o.DistanceToHome2D??float.NaN,false,false,false));
        bool? attackStrict=ValveAttackGate.Test(Gate(o,npc:null,phase:false));   // training-mode test: decoded, false in matches
        bool? attackAssumed=ValveAttackGate.Test(Gate(o,npc:true,phase:false));
        var strict=new ValveBrainFacts
        {
            TestModeConVar=-1,      // our launcher never sets the test ConVar
            BrainDisabled=false,    // observe mode: Valve's brain is on; our bots are never takeover bots
            GameState=o.GameState,Alive=o.Alive,ReevaluateFlag=null,InFountain=o.InFountain,HealthPercent=hp,
            Retreat=retreat,PendingAbility=null,DefendBase=o.DefendBase,UsingZipline=o.UsingZipline,ZiplineFromBase=null,
            ReturnIdol=o.HoldingIdol==false?false:null,
            SupportAlly=false,      // TAKEOVER_SUPPORT_ALLY applies only to takeover bots
            Attack=attackStrict,LaneMode=o.LaneMode,LaneGoal=o.LaneGoal,
            RetrieveIdol=false,     // out of scope (n4: ValveObjectives.RetrieveIdol -> No)
        };
        var assumed=strict with
        {
            ReevaluateFlag=false,PendingAbility=false,DefendBase=o.DefendBase??false,ZiplineFromBase=false,ReturnIdol=o.HoldingIdol??false,
            Attack=attackAssumed,LaneMode=o.LaneMode??0,LaneGoal=o.LaneGoal??true,
        };
        var L=ValveScheduleLadder.Decoded();
        var hosted=new HashSet<string>();
        if(o.DefendBase is not null)hosted.Add("DefendBase");if(o.LaneGoal is not null)hosted.Add("LaneGoal");if(o.LaneMode is not null)hosted.Add("LaneMode");
        return new(L.Select(strict),L.Select(assumed),AssumptionTable.Where(a=>!hosted.Contains(a.Input)).Select(a=>a.Rule+":"+a.Input+"="+a.Value).ToArray(),retreat,
            null,"PriorityUnknown: engage_last_hit_threshold / attack_enemies_inaccuracy_* not decoded; ATTACK row uses Valve's CAI enemy");
    }
    static ValveAttackGateInput Gate(in ValveShadowObservation o,bool? npc,bool? phase)
        =>new(o.NativeEnemy,o.NativeEnemyAlive,o.NativeEnemyIsPlayer,npc,phase,true,o.NativeEnemyPosition??Vector3.Zero,o.OwnBase??Vector3.Zero,o.OwnBase is null?null:o.OwnFront);
}
