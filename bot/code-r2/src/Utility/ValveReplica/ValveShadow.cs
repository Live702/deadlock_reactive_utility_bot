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
    // The zipline usable fact (n8 spec 13: slot-9 ability; in the fountain now >= m_flCooldownEnd, else m_flDamagedTime + 3 s)
    // for the RETREAT_ZIPLINE upgrade. Run 150: Valve chose RETREAT_ZIPLINE in 65 of 65 retreats with zipUsable true and
    // RETREAT_WALK in 46 of 46 with it false. null = not observed.
    public bool? ZiplineUsable{get;init;}
    // D2: the bot's eye position, for the replica's own enemy pick (ValveEnemyPicker) over Units. null = not hosted.
    public Vector3? Eye{get;init;}
    public int? Team{get;init;}
    // Host unit facts (troopers; n4 per n8's 14:40 checklist). Empty = not hosted. Consumers: the candidate set (12, 32)
    // and the DEFEND_BASE census (41); ValveUnits.EnemyUnits gives the census shape.
    public IReadOnlyList<ValveUnitFact> Units {get;init;}=[];
    // n8 16:41 native fields (read-only, version-guarded; null when not read). n6 consumes them in tip14 hosting.
    public ValveNativeFields? Native {get;init;}
    // N5_VALVE_REPLICA_EXACT_INPUTS: which input set this row used (logged as inputMode).
    public ValveInputMode InputMode {get;init;}=ValveInputMode.Fair;
}
public readonly record struct ValveShadowAssumption(string Rule,string Input,string Value,string Why);
public readonly record struct ValveShadowResult(ValveSelection Strict,ValveSelection Assumed,IReadOnlyList<string> Assumptions,
    ValveRetreatDecision Retreat,uint? ReplicaEnemy,string ReplicaEnemyReason)
{
    // The EXACT facts each ladder reading evaluated (after hosting), so a run can log the captured inputs beside both
    // decisions (USER 16:38 differential method: native and replica compared on the SAME captured inputs).
    public ValveBrainFacts? StrictFacts{get;init;}
    public ValveBrainFacts? AssumedFacts{get;init;}
}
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
        new("16 DefendObjective","LaneMode","not 2","controller +0x4998 meaning not decoded"),
        new("18 PushLane","LaneGoal","true","spec 3's StandPoint falls back to the enemy base, so a lane goal always exists unless Arrived; lane fronts not hosted"),
    };
    // host: optional HOSTED facts (the offline replay adapter, n7 14:4x) applied to both readings after the defaults, so a
    // fact the host can compute (LaneGoal, DefendBase, ...) replaces the strict null / assumed constant. null = unchanged.
    static bool NativeOk(in ValveShadowObservation o)=>o.Native is{Skipped:null};
    public static ValveShadowResult Think(ValveDifficulty d,in ValveShadowObservation o,Func<ValveBrainFacts,ValveBrainFacts>? host=null)
    {
        float hp=ValveRetreat.HealthPercent(o.Health,o.MaxHealth);
        var retreat=ValveRetreat.Decide(d,ValveRetreat.Input(o.Health,o.MaxHealth,ValveLaneFlag.NotModeled,o.DistanceToHome2D,o.ZiplineUsable));
        bool? attackStrict=ValveAttackGate.Test(Gate(o,npc:null,phase:false));   // training-mode test: decoded, false in matches
        bool? attackAssumed=ValveAttackGate.Test(Gate(o,npc:true,phase:false));
        var strict=new ValveBrainFacts
        {
            TestModeConVar=-1,      // our launcher never sets the test ConVar
            BrainDisabled=false,    // observe mode: Valve's brain is on; our bots are never takeover bots
            GameState=o.GameState,Alive=o.Alive,ReevaluateFlag=NativeOk(o)?o.Native!.Reevaluate:null,   // rule 05 = Valve's own +0x1898 when read
            InFountain=o.InFountain,HealthPercent=hp,
            Retreat=retreat,PendingAbility=NativeOk(o)?o.Native!.PendingAbilitySet:null,DefendBase=null,UsingZipline=o.UsingZipline,ZiplineFromBase=null,
            ReturnIdol=o.HoldingIdol==false?false:null,
            SupportAlly=false,      // TAKEOVER_SUPPORT_ALLY applies only to takeover bots
            Attack=attackStrict,LaneMode=null,LaneGoal=null,
            RetrieveIdol=false,     // out of scope (n4: ValveObjectives.RetrieveIdol -> No)
        };
        var assumed=strict with
        {
            ReevaluateFlag=NativeOk(o)?o.Native!.Reevaluate??false:false,PendingAbility=NativeOk(o)?o.Native!.PendingAbilitySet??false:false,DefendBase=false,ZiplineFromBase=false,ReturnIdol=o.HoldingIdol??false,
            Attack=attackAssumed,LaneMode=0,LaneGoal=true,
        };
        if(host is not null){strict=host(strict);assumed=host(assumed);}
        // D1: the ASSUMED reading takes the declared walk assumption ("08 Retreat: zipline ... = false (walk)"); STRICT keeps Unknown.
        if(assumed.Retreat is{} ar&&ar.VariantUnknown)assumed=assumed with{Retreat=ar with{VariantUnknown=false}};
        var L=ValveScheduleLadder.Decoded();
        // D2: the replica's own pick (nearest-first, n8 14:04), from the hosted units and the eye. The ATTACK row is dead on 6882.
        var pick=o.Eye is{} eye&&o.Team is{} team&&o.Units.Count>0?ValveEnemyPicker.Choose(eye,team,o.Units,d):new ValveEnemyPick(null,o.Eye is null?"EyeNotHosted":o.Units.Count==0?"UnitsNotHosted":"TeamNotHosted",0);
        return new(L.Select(strict),L.Select(assumed),AssumptionTable.Select(a=>a.Rule+":"+a.Input+"="+a.Value).ToArray(),retreat,
            pick.Handle,pick.Reason)
            {StrictFacts=strict,AssumedFacts=assumed};
    }
    static ValveAttackGateInput Gate(in ValveShadowObservation o,bool? npc,bool? phase)
        =>new(o.NativeEnemy,o.NativeEnemyAlive,o.NativeEnemyIsPlayer,npc,phase,true,o.NativeEnemyPosition??Vector3.Zero,o.OwnBase??Vector3.Zero,o.OwnBase is null?null:o.OwnFront);
}
