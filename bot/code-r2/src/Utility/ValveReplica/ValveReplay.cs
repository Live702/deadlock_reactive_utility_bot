using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Bot.Utility.ValveReplica;
// OFFLINE REPLAY (n1 14:1x): feed recorded per-bot frames from an existing run log into the replica's think
// (ValveShadow.Think, the same call the live observer makes) and emit rows in the comparator's N5_NATIVE_BRAIN_OBSERVE
// shape, so valvecmp / ValveShadowScore can score the replica before a live reference run. Re-selection instants use
// the live observer's own rule (NativeBrainObserveSampler.Reselected), so offline and live rows are scored alike.
// A frame is one bot at one sample: Valve's native schedule (and task, when recorded) plus the observation inputs.
public sealed record ValveReplayFrame
{
    public uint Actor{get;init;}
    public int Tick{get;init;}
    public double Time{get;init;}
    public int? Team{get;init;}
    public int? Lane{get;init;}
    public bool Alive{get;init;}
    public float Health{get;init;}
    public float MaxHealth{get;init;}
    public string? Schedule{get;init;}           // Valve's native schedule name, e.g. SCHED_BOT_PUSH_LANE
    public int? Task{get;init;}                  // null when the log did not record it (older runs)
    public uint? Enemy{get;init;}                // Valve's current enemy handle
    public bool EnemyAlive{get;init;}
    public bool EnemyIsPlayer{get;init;}
    public float[]? EnemyPosition{get;init;}
    public float[]? Position{get;init;}
    public float[]? OwnBase{get;init;}
    public float[]? OwnFront{get;init;}
    public bool? UsingZipline{get;init;}
    public bool? InFountain{get;init;}
    public bool? HoldingIdol{get;init;}
    public int? GameState{get;init;}
    public float? DistanceToHome2D{get;init;}
    public string? Source{get;init;}             // provenance note from the extractor
    // DEFEND_BASE hosting (n6): our team's heroes and the enemy units (heroes + troopers) from the nearest snapshot.
    // Offline logs carry no sight, so the census is Valve's OMNISCIENT read (labelled in the row).
    public ValveReplayUnit[]? OwnHeroes{get;init;}
    public ValveReplayUnit[]? EnemyUnits{get;init;}
    public bool? LaneGoal{get;init;}             // n7's lane-goal hosting, when present
    public int? LaneMode{get;init;}
}
public sealed record ValveReplayUnit{public ulong Id{get;init;}public float X{get;init;}public float Y{get;init;}public float Z{get;init;}public bool Alive{get;init;}}
public sealed record ValveReplayRow
{
    public uint Actor{get;init;} public uint Life{get;init;} public int Tick{get;init;} public double Time{get;init;}
    public int? Team{get;init;} public int? Lane{get;init;} public bool Alive{get;init;}
    public string? Schedule{get;init;} public int? Task{get;init;} public uint? Enemy{get;init;}
    public float Hp{get;init;} public float MaxHp{get;init;}
    public bool Reselect{get;init;}
    public string? ReplicaSchedule{get;init;} public string? ReplicaRule{get;init;} public IReadOnlyList<string>? ReplicaUnknown{get;init;}
    public string? ReplicaScheduleAssumed{get;init;} public string? ReplicaRuleAssumed{get;init;}
    public string? ReplicaScheduleThink{get;init;} public string? ReplicaScheduleAssumedThink{get;init;}
    public uint? ReplicaEnemy{get;init;} public string? ReplicaEnemyReason{get;init;}
    public bool? ReplicaRetreat{get;init;} public string? ReplicaRetreatReason{get;init;}
    public bool Excluded{get;init;} public string? ExcludedReason{get;init;}
    public int? DefendThreats{get;init;} public int? DefendRank{get;init;} public string? DefendCensus{get;init;}
    public bool Replay{get;init;}=true; public bool ObserveOnly{get;init;}=true; public int Commands{get;init;}
    public string? Source{get;init;}
}
public static class ValveReplay
{
    // Native schedules that are not Valve's own choice in our logs: FORCED_GO is OUR forcing (leash / run plans), so the
    // replica is never scored against it (n9 / n2: score only Valve-chosen schedules).
    public static readonly IReadOnlySet<string> NotValveChoice=new HashSet<string>{"SCHED_FORCED_GO"};
    static Vector3? V(float[]? a)=>a is{Length:>=3}?new Vector3(a[0],a[1],a[2]):null;
    public static IEnumerable<ValveReplayRow> Run(IEnumerable<ValveReplayFrame> frames,ValveDifficulty d)
    {
        var sampler=new NativeBrainObserveSampler();
        foreach(var f in frames)
        {
            uint life=sampler.Life(f.Actor,f.Alive);
            bool excluded=f.Schedule is not null&&NotValveChoice.Contains(f.Schedule);
            // Re-selection follows the live rule; an excluded schedule still updates the sampler so the next Valve pick counts.
            bool reselect=sampler.Reselected(f.Actor,life,f.Schedule,f.Task)&&!excluded;
            var defend=DefendBase(f);
            var o=new ValveShadowObservation(f.Alive,f.Health,f.MaxHealth,f.GameState,f.InFountain,f.UsingZipline,f.HoldingIdol,f.DistanceToHome2D,
                f.Enemy is not null,f.Enemy is not null&&f.EnemyAlive,f.EnemyIsPlayer,V(f.EnemyPosition),V(f.OwnBase),V(f.OwnFront))
                {DefendBase=defend?.Defends,LaneGoal=f.LaneGoal,LaneMode=f.LaneMode};
            var sh=ValveShadow.Think(d,o);
            string strict=ValveSchedules.NativeName(sh.Strict.Schedule),assumed=ValveSchedules.NativeName(sh.Assumed.Schedule);
            yield return new ValveReplayRow
            {
                Actor=f.Actor,Life=life,Tick=f.Tick,Time=f.Time,Team=f.Team,Lane=f.Lane,Alive=f.Alive,Schedule=f.Schedule,Task=f.Task,Enemy=f.Enemy,
                Hp=f.Alive?f.Health:0,MaxHp=f.MaxHealth,Reselect=reselect,
                ReplicaSchedule=reselect?strict:null,ReplicaRule=reselect?sh.Strict.Rule:null,ReplicaUnknown=reselect?sh.Strict.UnknownSkipped:null,
                ReplicaScheduleAssumed=reselect?assumed:null,ReplicaRuleAssumed=reselect?sh.Assumed.Rule:null,
                ReplicaScheduleThink=strict,ReplicaScheduleAssumedThink=excluded?null:assumed,
                ReplicaEnemy=sh.ReplicaEnemy,ReplicaEnemyReason=sh.ReplicaEnemyReason,
                ReplicaRetreat=sh.Retreat.Retreat,ReplicaRetreatReason=sh.Retreat.Reason,
                Excluded=excluded,ExcludedReason=excluded?"NotValveChoice:"+f.Schedule:null,Source=f.Source,
                DefendThreats=defend?.Threats,DefendRank=defend?.Rank,DefendCensus=defend is null?null:"omniscient-offline (no sight in logs)",
            };
        }
    }
    // DEFEND_BASE from the frame (null when the frame lacks the census, so rule 10 stays Unknown / assumed). The angle draw
    // uses a fixed stream (only Defends / Threats / Rank are consumed here). SafeSpot is identity offline.
    sealed class Zero:IValveRandom{public float Float(float lo,float hi)=>lo;public int Int(int lo,int hi)=>lo;}
    public static ValveDefendDispatch? DefendBase(ValveReplayFrame f)
    {
        if(f.OwnHeroes is null||f.EnemyUnits is null||V(f.OwnBase) is not{} b)return null;
        var enemies=f.EnemyUnits.Select(u=>new ValveEnemyUnit(new(u.X,u.Y,u.Z),u.Alive,null)).ToList();
        var ours=f.OwnHeroes.Select(h=>new ValveAlly(h.Id,new(h.X,h.Y,h.Z),h.Alive)).ToList();
        return ValveDefendDispatcher.Dispatch(b,enemies,ours,f.Actor,new Zero(),p=>p,valveOmniscient:true,reading:ValveDispatchReading.LiteralZeroBasedIndexLeK); // the faithful default (n2 14:06), explicit
    }
    public static ValveShadowRow ToScoreRow(ValveReplayRow r)
        =>new(r.Actor,r.Life,r.Excluded?null:r.Schedule,r.Task,r.Reselect,r.ReplicaSchedule,r.ReplicaRule,r.ReplicaScheduleAssumed,r.ReplicaRuleAssumed,r.ReplicaScheduleAssumedThink);

    static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,DefaultIgnoreCondition=JsonIgnoreCondition.Never};
    // One diagnostics-log line in the live receipt's shape: "N5_NATIVE_BRAIN_OBSERVE {json}" with replay=true.
    public static string ToLogLine(ValveReplayRow r)=>"N5_NATIVE_BRAIN_OBSERVE "+JsonSerializer.Serialize(r,Json);
    public static ValveReplayFrame ParseFrame(string jsonLine)=>JsonSerializer.Deserialize<ValveReplayFrame>(jsonLine,Json)!;
}
