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
    // n1 178 (1): default OFF. The Assumed20 retreat keeps the zipline upgrade when usable, node found and reachable all read true (no loop).
    public bool Assumed20Zipline{get;init;}
    // D1 hosted (n8 17:58): the node finder's result and the nearest-nav projection of that node (null = Unknown).
    // Rule 13 hosted (ValveReturnIdol.Decide); null = not hosted (then holding -> Unknown as before).
    public bool? ReturnIdolHosted{get;init;}
    // Rule 12 hosted inputs (ValveZipFromBase): InFriendlyBase (54), enemy clear (30 m), the gated node and its projection
    // at the pawn's z. Flag F joins in the hosted think. null = not observed.
    public bool? InFriendlyBase{get;init;}
    public bool? ZipFromBaseEnemyClear{get;init;}
    public bool? ZipFromBaseNodeFound{get;init;}
    public bool? ZipFromBaseProjects{get;init;}
    public bool? ZiplineNodeFound{get;init;}
    public bool? ZiplineReachable{get;init;}
    // D2: the bot's eye position, for the replica's own enemy pick (ValveEnemyPicker) over Units. null = not hosted.
    public Vector3? Eye{get;init;}
    public int? Team{get;init;}
    // n8 17:57: the picker has NO LOS test (COND_SEE_ENEMY stays a logged field only). Gate 9 needs the bot's own Obscured.
    public bool? BotObscured{get;init;}
    // The CAPTURED enemy memory (brain +0xd40, n2 17:59), resolved by the host. null = not captured (never reconstructed).
    public IReadOnlyList<ValveMemoryEntry>? EnemyMemory{get;init;}
    // The final pick's LOS-within-R per candidate (DERIVED trace once n8 decodes its parameters). null = Unknown -> BNE.
    public Func<uint,bool?>? PickLos{get;init;}
    public Vector3? BotOrigin{get;init;}
    // Retention inputs (n8 18:33): Valve's CURRENT enemy (state carried between picks), its facts, the deadline, the dirty flag, now.
    public uint? CurrentEnemy{get;init;}
    // n9 20:32: false = the previous frame's retention inputs are not available (gap / new life) -> BNE. null = not hosted (replay).
    public bool? RetentionPrevFrame{get;init;}
    public ValveMemoryEntry? CurrentEnemyFacts{get;init;}
    public float? RepickDeadline{get;init;}
    public bool? EnemyChoiceDirty{get;init;}
    public float? Now{get;init;}         // n8 18:27: the sort key's dist^2 is from the bot (pawn abs origin)
    // Host unit facts (troopers; n4 per n8's 14:40 checklist). Empty = not hosted. Consumers: the candidate set (12, 32)
    // and the DEFEND_BASE census (41: enemy HERO pawns only per n8 18:07 - ValveUnits.DefendBaseCensus).
    public IReadOnlyList<ValveUnitFact> Units {get;init;}=[];
    // n8 16:41 native fields (read-only, version-guarded; null when not read). n6 consumes them in tip14 hosting.
    public ValveNativeFields? Native {get;init;}
    // N5_VALVE_REPLICA_EXACT_INPUTS: which input set this row used (logged as inputMode).
    public ValveInputMode InputMode {get;init;}=ValveInputMode.Fair;
    // LITERAL AUDIT (n2 17:39): facts that were hard-coded are now HOSTED inputs, null = Unknown (rule fails closed in STRICT;
    // the old value survives only as a declared ASSUMPTION).
    public int? TestModeConVar {get;init;}      // rule 01: the test ConVar (name unresolved, n8) -> Unknown until read with ConVar.Find
    public bool? BrainDisabled {get;init;}      // rule 02: 0x841270 (reads the takeover pair, m_pBot +0x4ba0 / +0x4ba4)
    public bool? SupportAlly {get;init;}        // rule 14: TAKEOVER_SUPPORT_ALLY (the same takeover state)
    public bool? RetrieveIdol {get;init;}       // rule 17: idol assignment COND (n8 audit), not hosted
    public bool? Hostile {get;init;}            // rule 15 gate: relationship vfunc 0x1058 (moot: the gate is dead on Priority first)
}
public readonly record struct ValveShadowAssumption(string Rule,string Input,string Value,string Why);
public readonly record struct ValveShadowResult(ValveSelection Strict,ValveSelection Assumed,IReadOnlyList<string> Assumptions,
    ValveRetreatDecision Retreat,uint? ReplicaEnemy,string ReplicaEnemyReason)
{
    public IReadOnlyList<ValveSortKey>? EnemyOrder{get;init;}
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
        new("08 Retreat","Home distance / lane flag F","walk; F not modelled -> threshold 20","home point or F unread: the retreat (15-20 %) or its variant is otherwise Unknown"),
        new("01 TestOverride","TestModeConVar","-1 (off)","ConVar name unresolved; our launcher sets no test ConVar"),
        new("02 BrainDisabled","BrainDisabled","false","takeover state (m_pBot +0x4ba0) not read; our bots are never takeover bots"),
        new("14 SupportAlly","SupportAlly","false","TAKEOVER_SUPPORT_ALLY: takeover state not read"),
        new("17 RetrieveIdol","RetrieveIdol","false","idol-assignment COND not hosted"),
        new("09 PendingAbility","PendingAbility","false","brain +0x1890 not observable; spec 6 chooser not hosted"),
        new("10 DefendBase","DefendBase","false","team-sight enemy census near base not hosted yet"),
        new("12 ZiplineFromBase","ZiplineFromBase","false when Unknown","hosted (ValveZipFromBase); Unknown only while F or an input is unread"),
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
        var retreat=ValveRetreat.Decide(d,ValveRetreat.Input(o.Health,o.MaxHealth,ValveLaneFlag.NotModeled,o.DistanceToHome2D,o.ZiplineUsable,o.ZiplineNodeFound,o.ZiplineReachable));
        bool? attackStrict=ValveAttackGate.Test(Gate(o,npc:null,phase:false));   // training-mode test: decoded, false in matches
        bool? attackAssumed=ValveAttackGate.Test(Gate(o with{Hostile=o.Hostile??true},npc:true,phase:false));
        var strict=new ValveBrainFacts
        {
            TestModeConVar=o.TestModeConVar,   // LITERAL AUDIT: was -1
            BrainDisabled=o.BrainDisabled,     // LITERAL AUDIT: was false
            GameState=o.GameState,Alive=o.Alive,ReevaluateFlag=NativeOk(o)?o.Native!.Reevaluate:null,   // rule 05 = Valve's own +0x1898 when read
            InFountain=o.InFountain,HealthPercent=hp,
            Retreat=retreat,PendingAbility=NativeOk(o)?o.Native!.PendingAbilitySet:null,DefendBase=null,UsingZipline=o.UsingZipline,ZiplineFromBase=ValveZipFromBase.Decide(o.InFriendlyBase,null,o.ZipFromBaseEnemyClear,o.ZipFromBaseNodeFound,o.ZipFromBaseProjects),   // F joins in the hosted think
            ReturnIdol=o.ReturnIdolHosted??(o.HoldingIdol==false?false:null),
            SupportAlly=o.SupportAlly,         // LITERAL AUDIT: was false
            Attack=attackStrict,LaneMode=null,LaneGoal=null,
            RetrieveIdol=o.RetrieveIdol,       // LITERAL AUDIT: was false
        };
        var assumed=strict with
        {
            ReevaluateFlag=NativeOk(o)?o.Native!.Reevaluate??false:false,PendingAbility=NativeOk(o)?o.Native!.PendingAbilitySet??false:false,DefendBase=false,ZiplineFromBase=ValveZipFromBase.Decide(o.InFriendlyBase,null,o.ZipFromBaseEnemyClear,o.ZipFromBaseNodeFound,o.ZipFromBaseProjects)??false,ReturnIdol=o.HoldingIdol??false,
            Attack=attackAssumed,LaneMode=0,LaneGoal=true,
            // LITERAL AUDIT: the former hard-coded values, now declared assumptions (AssumptionTable) in ASSUMED only.
            TestModeConVar=o.TestModeConVar??-1,BrainDisabled=o.BrainDisabled??false,SupportAlly=o.SupportAlly??false,RetrieveIdol=o.RetrieveIdol??false,
        };
        if(host is not null){strict=host(strict);assumed=host(assumed);}
        // D1: the ASSUMED reading takes the declared walk assumption ("08 Retreat: zipline ... = false (walk)"); STRICT keeps Unknown.
        if(assumed.Retreat is{} ar&&ar.VariantUnknown)assumed=assumed with{Retreat=ar with{VariantUnknown=false}};
        // RetreatUnknown (F not modelled, 15-20 %): ASSUMED takes the declared threshold 20 -> retreat (walk).
        if(assumed.Retreat is{} au&&au.RetreatUnknown)assumed=assumed with{Retreat=au with{Retreat=true,Schedule=o.Assumed20Zipline&&o.ZiplineUsable==true&&o.ZiplineNodeFound==true&&o.ZiplineReachable==true&&!(float.IsFinite(o.DistanceToHome2D??float.NaN)&&o.DistanceToHome2D<ValveRetreat.HomeRadius)?ValveSchedule.BotRetreatZipline:ValveSchedule.BotRetreatWalk,RetreatUnknown=false,Reason=au.Reason+";Assumed20"}};
        var L=ValveScheduleLadder.Decoded();
        // D2: the replica's own pick (nearest-first, n8 14:04), from the hosted units and the eye. The ATTACK row is dead on 6882.
        var keep=o.RetentionPrevFrame==false?new ValveEnemyPick(null,ValveEnemyRetention.PrevFrameMissing,0,false):o.Team is{} kt&&o.Now is{} now?ValveEnemyRetention.Keep(o.CurrentEnemy,o.CurrentEnemyFacts,kt,o.BotObscured,o.EnemyChoiceDirty,o.RepickDeadline,now)
            :o.CurrentEnemy is null?null:new ValveEnemyPick(null,ValveEnemyRetention.RetentionUnknown,0,false);
        var pick=keep is{} kp?kp:o.Eye is{} eye&&o.Team is{} team?ValveEnemyPicker.Choose(eye,team,o.EnemyMemory,d,o.BotObscured,o.PickLos,o.BotOrigin):new ValveEnemyPick(null,o.Eye is null?"EyeNotHosted":"TeamNotHosted",0,false);
        return new(L.Select(strict),L.Select(assumed),AssumptionTable.Select(a=>a.Rule+":"+a.Input+"="+a.Value).ToArray(),retreat,
            pick.Handle,pick.Reason)
            {StrictFacts=strict,AssumedFacts=assumed,EnemyOrder=pick.Order};
    }
    static ValveAttackGateInput Gate(in ValveShadowObservation o,bool? npc,bool? phase)
        =>new(o.NativeEnemy,o.NativeEnemyAlive,o.NativeEnemyIsPlayer,npc,phase,o.Hostile,o.NativeEnemyPosition??Vector3.Zero,o.OwnBase??Vector3.Zero,o.OwnBase is null?null:o.OwnFront);
}
