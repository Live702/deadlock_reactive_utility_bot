using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Bot.Utility.ValveReplica;
// OFFLINE REPLAY (n1 14:1x): feed recorded per-bot frames from an existing run log into the replica's think
// (ValveShadow.Think, the same call the live observer makes) and emit rows in the comparator's N5_NATIVE_BRAIN_OBSERVE
// shape, so valvecmp / ValveShadowScore can score the replica before a live reference run. Re-selection instants use
// the live observer's own rule (NativeBrainObserveSampler.Reselected), so offline and live rows are scored alike.
// A frame is one bot at one sample: Valve's native schedule (and task, when recorded) plus the observation inputs.
public sealed record ValveReplayTrooperJson
{
    public uint Handle{get;init;}
    public int Team{get;init;}
    public int? Lane{get;init;}
    public float[]? Position{get;init;}
    public float Health{get;init;}
    public bool Dormant{get;init;}
}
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
    // Observe fields requested from n2 (15:09): Valve's own brain lane (controller +0x4990) and Director lane objective (+0x4998),
    // the pawn's zipline attach state, and a pending ability. Absent in runs <= 146; used when present.
    public int? BrainLane{get;init;}
    public int? WorkingLane{get;init;}            // m_pBot+0x4990 from nativeFields (n2 17:32: the replica lane, first)
    public int? LaneObjective{get;init;}
    public int? ZipAttachState{get;init;}
    public bool? PendingAbility{get;init;}
    public bool? ZipUsable{get;init;}
    // Hosting inputs (optional): the snapshot's structures [team, role, alive, x, y, z] and heroes [handle, team, alive, x, y, z].
    public List<object[]>? Structures{get;init;}
    public List<object[]>? Heroes{get;init;}
    public ValveReplayTrooperJson[]? Troopers{get;init;} // snapshot trooperEntities (n4 shape; n6's census converts it below)
}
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
    // The previous native schedule of this actor was not Valve's choice (FORCED_GO): the re-selection follows OUR forcing.
    public bool AfterNotValveChoice{get;init;}
    public bool? HostedLaneGoal{get;init;} public string? HostedLaneVerdict{get;init;} public bool? HostedDefendBase{get;init;} public string? HostNote{get;init;} public float? HostedStandDistance2D{get;init;} public float[]? HostedOwnFront{get;init;} public bool? HostedFlagF{get;init;} public bool? HostedDefendLane{get;init;} public float[]? HostedLaneFrontP{get;init;} public float[]? ReplicaGoalPreSnap{get;init;} public float[]? HostedEnemyFront{get;init;} public int? HostedLane{get;init;} public float[]? HostedPosition{get;init;} public float[]? HostedFrontS{get;init;} public float[]? HostedFrontO{get;init;} public bool? HostedFrontBlend{get;init;} public float? HostedFrontR{get;init;}
    public bool Replay{get;init;}=true; public bool ObserveOnly{get;init;}=true; public int Commands{get;init;}
    public string? Source{get;init;}
}
// READ ORDER (n2 19:04): for an instant at row t, class B / C inputs (ValveInputClasses) belong to the actor's row at t-1 and
// class A to row t; frames built from single rows mix them. The live shadow already applies the split (readOrder field).
public static class ValveReplay
{
    public static float LiveTimeOffset=0;   // experiment: seconds added to the frame time before it reaches the front blend weight r (n7 06:2x)
    // Native schedules that are not Valve's own choice in our logs: FORCED_GO is OUR forcing (leash / run plans), so the
    // replica is never scored against it (n9 / n2: score only Valve-chosen schedules).
    public static readonly IReadOnlySet<string> NotValveChoice=new HashSet<string>{"SCHED_FORCED_GO"};
    static Vector3? V(float[]? a)=>a is{Length:>=3}?new Vector3(a[0],a[1],a[2]):null;
    static float F(object o)=>o is JsonElement e?e.GetSingle():Convert.ToSingle(o);
    static int I(object o)=>o is JsonElement e?e.GetInt32():Convert.ToInt32(o);
    static bool B(object o)=>o is JsonElement e?e.GetBoolean():Convert.ToBoolean(o);
    static string S(object o)=>o is JsonElement e?e.GetString()!:Convert.ToString(o)!;
    static uint U(object o)=>o is JsonElement e?e.GetUInt32():Convert.ToUInt32(o);
    public static IReadOnlyList<ValveReplayStructure>? Structures(ValveReplayFrame f)=>f.Structures?.Select(a=>new ValveReplayStructure(I(a[0]),S(a[1]),B(a[2]),new(F(a[3]),F(a[4]),F(a[5])))).ToList();
    // n6's DEFEND_BASE census shape from the one 'troopers' field: live, non-dormant troopers (team, alive, position).
    public static IReadOnlyList<ValveReplayTrooper>? Troopers(ValveReplayFrame f)
        =>f.Troopers?.Where(t=>!t.Dormant&&V(t.Position) is not null).Select(t=>new ValveReplayTrooper(t.Team,t.Health>0,V(t.Position)!.Value)).ToList();
    public static IReadOnlyList<ValveReplayHero>? Heroes(ValveReplayFrame f)=>f.Heroes?.Where(a=>a[3] is not null&&!(a[3] is JsonElement j&&j.ValueKind==JsonValueKind.Null)).Select(a=>new ValveReplayHero(U(a[0]),I(a[1]),B(a[2]),new(F(a[3]),F(a[4]),F(a[5])),a.Length>6&&a[6] is not null&&!(a[6] is JsonElement k&&k.ValueKind==JsonValueKind.Null)?I(a[6]):null)).ToList();
    // host: optional hosting (ValveReplayHost); each actor gets its own seeded lane stream (seed = actor handle).
    // lifeCountsAsReselect: the live rule (NativeBrainObserveSampler) scores the first row of a new life as a re-selection.
    // Run 145: 111 of 187 IDLE disagreements are respawns where Valve's death-time IDLE just carries on (same schedule,
    // task 0, full HP), so Valve did not re-select. false = a new life counts only with a schedule change or task reset
    // (INTERPRETED; for n2 to rule on the shared sampler).
    public static IEnumerable<ValveReplayRow> Run(IEnumerable<ValveReplayFrame> frames,ValveDifficulty d,ValveReplayHost? host=null,bool lifeCountsAsReselect=true,bool exactStand=false)
    {
        var last=new Dictionary<uint,(uint Life,string? Schedule,int? Task)>();
        var sampler=new NativeBrainObserveSampler();var rngs=new Dictionary<uint,ValveRandom>();var prevSched=new Dictionary<uint,string?>();
        foreach(var f in frames)
        {
            uint life=sampler.Life(f.Actor,f.Alive);
            bool excluded=f.Schedule is not null&&NotValveChoice.Contains(f.Schedule);
            bool afterForced=prevSched.TryGetValue(f.Actor,out var ps)&&ps is not null&&NotValveChoice.Contains(ps)&&f.Schedule!=ps;
            if(f.Schedule!=(prevSched.TryGetValue(f.Actor,out var q)?q:null))prevSched[f.Actor]=f.Schedule;
            // Re-selection follows the live rule; an excluded schedule still updates the sampler so the next Valve pick counts.
            bool reselect=sampler.Reselected(f.Actor,life,f.Schedule,f.Task)&&!excluded;
            if(!lifeCountsAsReselect&&reselect&&last.TryGetValue(f.Actor,out var lp)&&lp.Life!=life&&lp.Schedule==f.Schedule&&!(f.Task==0&&lp.Task is>0))reselect=false;
            last[f.Actor]=(life,f.Schedule,f.Task);
            var pawnV=V(f.Position);
            bool? riding=f.UsingZipline??(f.ZipAttachState is{} zs?zs==(int)ValveAttachState.Attached:null);
            var o=new ValveShadowObservation(f.Alive,f.Health,f.MaxHealth,f.GameState,f.InFountain??host?.InFountain(f.Team,pawnV),riding,f.HoldingIdol,
                host is not null?ValveReplayHost.HomeDistance(f.Team,pawnV)??f.DistanceToHome2D:f.DistanceToHome2D,
                f.Enemy is not null,f.Enemy is not null&&f.EnemyAlive,f.EnemyIsPlayer,V(f.EnemyPosition),V(f.OwnBase),V(f.OwnFront))
                {Units=Units(f),ZiplineUsable=f.ZipUsable,Eye=V(f.Position) is{} pe?pe+new System.Numerics.Vector3(0,0,ValveReplayEye.EyeHeight):null,Team=f.Team};
            ValveRandom? rng=null;
            if(host is not null&&!rngs.TryGetValue(f.Actor,out rng))rngs[f.Actor]=rng=new ValveRandom(unchecked((int)f.Actor));
            var sh=ValveHostedThink.Think(d,o,host,rng,new(f.Team,f.WorkingLane??f.BrainLane??f.Lane,V(f.Position),(float)f.Time+LiveTimeOffset,Structures(f),Heroes(f),f.Actor,Troopers(f)){ExactStand=exactStand,LaneObjective=f.LaneObjective,PendingAbility=f.PendingAbility},out var hosted);   // brain lane first (n7)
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
                Excluded=excluded,ExcludedReason=excluded?"NotValveChoice:"+f.Schedule:null,AfterNotValveChoice=afterForced,Source=f.Source,
                HostedFrontS=hosted is not null&&ValveReplayHost.DiagOwnForRow is{S:{} ds}?[ds.X,ds.Y,ds.Z]:null,HostedFrontO=hosted is not null&&ValveReplayHost.DiagOwnForRow is{} dO?[dO.O.X,dO.O.Y,dO.O.Z]:null,HostedFrontBlend=hosted is not null?ValveReplayHost.DiagOwnForRow?.Blend:null,HostedFrontR=hosted is not null?ValveReplayHost.DiagOwnForRow?.R:null,
                HostedLaneGoal=hosted?.LaneGoal,HostedLaneVerdict=hosted?.Verdict?.ToString(),HostedDefendBase=hosted?.DefendBase,HostNote=hosted?.Note,HostedStandDistance2D=hosted?.StandDistance2D,HostedFlagF=hosted?.FlagF,HostedDefendLane=hosted?.DefendLane,HostedLaneFrontP=hosted?.LaneFrontP is{} lfp?[lfp.X,lfp.Y,lfp.Z]:null,ReplicaGoalPreSnap=reselect&&hosted?.GoalPreSnap is{} gps?[gps.X,gps.Y,gps.Z]:null,HostedEnemyFront=hosted?.EnemyFront is{} ef?[ef.X,ef.Y,ef.Z]:null,HostedLane=hosted?.Lane,HostedPosition=f.Position,HostedOwnFront=hosted?.OwnFront is{} hf?[hf.X,hf.Y,hf.Z]:null,
            };
        }
    }
    // Confusion at Valve's re-selection instants: (Valve chose, replica chose) -> count.
    public static Dictionary<(string Valve,string Replica),int> Confusion(IEnumerable<ValveReplayRow> rows,bool assumed,bool clean=false)
    {
        var c=new Dictionary<(string,string),int>();
        foreach(var r in rows)
        {
            if(!r.Reselect||r.Excluded||r.Schedule is null||clean&&r.AfterNotValveChoice)continue;
            var y=assumed?r.ReplicaScheduleAssumed:r.ReplicaSchedule;if(y is null)continue;
            var k=(r.Schedule,y);c[k]=c.TryGetValue(k,out var n)?n+1:1;
        }
        return c;
    }
    public static ValveShadowRow ToScoreRow(ValveReplayRow r)
        =>new(r.Actor,r.Life,r.Excluded?null:r.Schedule,r.Task,r.Reselect,r.ReplicaSchedule,r.ReplicaRule,r.ReplicaScheduleAssumed,r.ReplicaRuleAssumed,r.ReplicaScheduleAssumedThink);

    static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,DefaultIgnoreCondition=JsonIgnoreCondition.Never};
    // One diagnostics-log line in the live receipt's shape: "N5_NATIVE_BRAIN_OBSERVE {json}" with replay=true.
    public static string ToLogLine(ValveReplayRow r)=>"N5_NATIVE_BRAIN_OBSERVE "+JsonSerializer.Serialize(r,Json);
    public static ValveReplayFrame ParseFrame(string jsonLine)=>JsonSerializer.Deserialize<ValveReplayFrame>(jsonLine,Json)!;
    public static IReadOnlyList<ValveUnitFact> Units(ValveReplayFrame f)
    {
        var u=f.Troopers is null?new List<ValveUnitFact>():f.Troopers.Where(t=>V(t.Position) is not null).Select(t=>ValveUnits.Trooper(t.Handle,t.Team,t.Lane,V(t.Position)!.Value,t.Health,t.Dormant)).ToList();
        if(Heroes(f) is{} hs)foreach(var h in hs)if(h.Handle!=f.Actor)u.Add(ValveUnits.Hero(h.Handle,h.Team,h.Lane,h.Position,h.Alive?1:0));   // D2: heroes are candidates too
        return u;
    }
}

// INTERPRETED: the bot's eye = its origin + 64 u (the observe row carries the origin only; Valve measures from the eye).
public static class ValveReplayEye{public const float EyeHeight=64;}
