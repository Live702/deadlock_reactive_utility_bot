using System.Runtime.CompilerServices;
using System.Diagnostics;
using System.Numerics;
using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using DeadworksManaged.Api;
using MetaBot.Model;

// Diagnostic full server state. This stream is not a team-visible policy input.
public sealed class WorldSnapshot : N5PluginBase
{
    public override string Name => "WorldSnapshot";
    private float _next;
    private long _sequence;
    private static readonly int[] StructureCategories=[NativeCandidateInventory.Guardian,NativeCandidateInventory.Walker,NativeCandidateInventory.Barrack,NativeCandidateInventory.Patron,NativeCandidateInventory.Building];

    private string? _journal;
    private static readonly List<CNPC_Trooper> LiveTroopers=new(16384);
    private static readonly List<TrooperObservation> ClassifiedTroops=new(16384);
    protected override void OnLoadCore(bool isReload)
    {
        string? path=Environment.GetEnvironmentVariable("N5_SNAPSHOT_FILE");
        if(!string.IsNullOrWhiteSpace(path))
        {
            // Harness supplies a unique project-local log path; never overwrite evidence.
            _journal=path;
        }
        Console.WriteLine("N5_SNAPSHOT_LOAD "+JsonSerializer.Serialize(new {
            candidate="world-snapshot-journal-2",source="full-server-state",isReload,
            journal=path,protocol="UTF8 JSONL envelope(sequence,sha256,payload); hash exact UTF8 payload; authoritative durable markers in worker completion journal",
            enabled=_journal!=null
        }));
    }
    protected override void OnUnloadCore() { _journal=null; }

    protected override void OnStartupServerCore() { _next = 0; _sequence = 0; LaneGeometryCatalog.Reset(); }
    private static readonly bool SkipFrontDiagnostic=Environment.GetEnvironmentVariable("N5_PERF_SKIP_FRONT_DIAGNOSTIC")=="1";

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    protected override void OnGameFrameCore(bool simulating, bool firstTick, bool lastTick)
    {
        long perfSnap=PerfStages.Start();
        // Perf S4 (corrected; flag N5_PERF_SKIP_FRONT_DIAGNOSTIC, default OFF): the snapshot's serialize/hash/write
        // already run on the evidence worker (run 103: the whole 1 Hz pass is ~0.008 ms/frame). The 0.43 ms/frame is
        // this per-frame DIAGNOSTIC farm-choice capture (one actor per tick, every live trooper as a candidate, consumer
        // front-farm-choice). No decision reads it; the flag skips it in leash mode (drops N5_FRONT_POLICY_CHOICE and
        // frees its shared trace budget).
        if(simulating && GlobalVars.IsValid&&!(SkipFrontDiagnostic&&LeashingNativeController.Enabled))FrontObserver.AdvancePolicies();
        PerfStages.Mark(PerfStages.Stage.SnapshotFront,ref perfSnap);
        if (!simulating || !GameRules.IsValid || GlobalVars.CurTime < _next) return;
        try{SnapshotPass();}finally{PerfStages.Mark(PerfStages.Stage.SnapshotPass,ref perfSnap);}
    }
    private void SnapshotPass()
    {
        float time = GlobalVars.CurTime;
        _next = PeriodicWorkSchedule.Next(time,1,0);
        var timer = Stopwatch.StartNew();
        var startedUTC=DateTime.UtcNow;
        double catalogMs=0,captureMs=0,serializeMs=0,hashMs=0,envelopeMs=0,writeMs=0,markerMs=0,journalMs=0,frontMs=0,perceptionMs=0,classifierMs=0;int payloadBytes=0,envelopeBytes=0;
        SnapshotBuffer? buffer=null;
        try
        {
            buffer=SnapshotBuffer.Rent();
            long section=Stopwatch.GetTimestamp();
            LaneGeometryCatalog.Update();
            catalogMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            section=Stopwatch.GetTimestamp();
            if(Environment.GetEnvironmentVariable("N5_RUN60_OBSERVATIONS")=="1")EvidenceJournalWorker.EnqueueDiagnostic("N5_CLOCK_READBACK",new{tick=GlobalVars.TickCount,time,gameTime=GameRules.GameClock,wallUTC=DateTime.UtcNow,hostTimescale=ConVar.Find("host_timescale")?.GetFloat(),policyInput=false});
            var heroes=buffer.Heroes;var trooperEntities=buffer.Troopers;var structures=buffer.Structures;
            LiveTroopers.Clear();ClassifiedTroops.Clear();
            foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Hero))
            {
                var pawn=CBaseEntity.FromHandle<CCitadelPlayerPawn>(identity.EntityHandle);if(pawn is not{IsValid:true})continue;
                if(heroes.Count==heroes.Capacity)throw new InvalidOperationException("Snapshot hero capture overflow");
                var controller=pawn.Controller;
                heroes.Add(new(pawn.EntityHandle,pawn.TeamNum,NativeBotLane.Read(pawn),controller==null?null:(int)controller.AssignedLane,
                    "native pawn.BotLane, controller fallback only if valid; pinned API warns controller can remain0",BotOwnership.Contains(pawn.EntityHandle),PhaseController.PhaseOf(pawn.EntityHandle)??"uninitialized",
                    new(pawn.Position),pawn.Health,pawn.IsAlive,pawn.GetCurrency(ECurrencyType.EGold)));
            }
            foreach(var identity in NativeCandidateInventory.For(NativeCandidateInventory.Trooper))
            {
                var pawn=CBaseEntity.FromHandle<CNPC_Trooper>(identity.EntityHandle);if(pawn is not{IsValid:true} || !pawn.IsAlive || pawn.Health<=0 || pawn.IsDormant)continue;
                if(trooperEntities.Count==trooperEntities.Capacity)throw new InvalidOperationException("Snapshot troop capture overflow");
                var troop=new SnapshotTrooper(pawn.EntityHandle,pawn.TeamNum,pawn.Lane,new(pawn.Position),pawn.Health,pawn.IsDormant);
                trooperEntities.Add(troop);LiveTroopers.Add(pawn);ClassifiedTroops.Add(new(troop.handle,troop.team,troop.lane,troop.position.Vector,troop.health>0,troop.dormant));
                int count=-1;
                for(int i=0;i<buffer.Counts.Count;i++)if(buffer.Counts[i].lane==troop.lane && buffer.Counts[i].team==troop.team){count=i;break;}
                if(count<0){if(buffer.Counts.Count==buffer.Counts.Capacity)throw new InvalidOperationException("Snapshot troop group overflow");buffer.Counts.Add(new(troop.lane,troop.team,1));}
                else buffer.Counts[count]=buffer.Counts[count] with {count=buffer.Counts[count].count+1};
            }
            // The same structure classes/designer as before, with fresh fields and no policy lease.
            foreach(int category in StructureCategories)
            foreach(var entity in category==NativeCandidateInventory.Guardian
                ? NativeCandidateInventory.For(category).Concat(NativeCandidateInventory.For(NativeCandidateInventory.Trooper).Where(e=>e.Schema is DeadworksManaged.Game.Schema.CNPC_TrooperBoss)).DistinctBy(e=>e.EntityHandle)
                : NativeCandidateInventory.For(category))
            {
                if(!entity.IsValid || entity.TeamNum is not(2 or 3))continue;
                if(structures.Count==structures.Capacity)throw new InvalidOperationException("Snapshot structure capture overflow");
                var fact=NativeTargetFacts.Observe(entity,2);float? convar=fact.StructureRole=="guardian"?StructureSafetyObserver.RuntimeGuardianRange():null;
                float range=fact.StructureRole=="guardian"?MathF.Max(1300,MathF.Max(convar??0,fact.StructureRange??0)):fact.StructureRange??1300;
                if(Environment.GetEnvironmentVariable("N5_RUN60_OBSERVATIONS")=="1")EvidenceJournalWorker.EnqueueDiagnostic("N5_STRUCTURE_STATE",new{tick=GlobalVars.TickCount,time,gameTime=GameRules.GameClock,wallUTC=DateTime.UtcNow,handle=entity.EntityHandle,team=entity.TeamNum,lane=fact.Lane,role=fact.StructureRole,type=fact.StructureType,alive=entity.IsAlive,health=entity.Health,policyInput=false});
                structures.Add(new(entity.EntityHandle,entity.TeamNum,entity.IsAlive,entity.Health,new(entity.Position),fact.StructureRole,fact.StructureType,fact.StructureRange,convar,range,
                    NativeTargetFacts.Source+"; guardian=max(runtime ConVar/entity,1300), others=sourced else1300",false));
            }
            captureMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            if(_journal==null)throw new InvalidOperationException("N5_SNAPSHOT_FILE is required for complete snapshot evidence");
            ++_sequence;
            section=Stopwatch.GetTimestamp();
            perceptionMs=FrontObserver.Record(LiveTroopers);
            frontMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds-perceptionMs;
            section=Stopwatch.GetTimestamp();
            // Reuse captured values rather than reparsing our own serialized full snapshot.
            foreach(var hero in heroes)
            {
                int? lane=hero.assignedLane is null or 0?null:hero.assignedLane;
                WaveClassification classification;
                if(lane==null) classification=new("unknown","assigned-lane-not-recorded");
                else
                {
                    LaneGeometryCatalog.Current.TryGetValue(lane.Value,out var geometry);
                    classification=WaveClassifier.Classify(geometry,lane.Value,hero.team,
                        hero.position.Vector,ClassifiedTroops,new(),ApprovedGroundMovement.ClassifierReference);
                }
                EvidenceJournalWorker.EnqueueDiagnostic("N5_WAVE",new ClassifiedHero(time,hero.handle,lane,classification));
            }
            classifierMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            section=Stopwatch.GetTimestamp();
            var packet=new WorldSnapshotPacket(time,_sequence,GameRules.GameState.ToString(),captureMs,buffer);
            EvidenceJournalWorker.EnqueueSnapshot(_journal,in packet);buffer=null; // ownership transferred after final game-thread read
            writeMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;journalMs=writeMs;
        }
        catch (Exception ex)
        {
            // Missing fields remain a failure, never emitted as a zero-valued snapshot.
            EvidenceJournalWorker.EnqueueDiagnostic("N5_SNAPSHOT_ERROR",new {
                time, error = ex.GetType().Name, ex.Message
            });
        }
        finally
        {
            buffer?.Release();LiveTroopers.Clear();ClassifiedTroops.Clear();
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OBSERVATION_COMPONENT_COST",new {
                time,sequence=_sequence,catalogMs,captureMs,serializeMs,hashMs,envelopeMs,writeMs,markerMs,journalMs,frontMs,perceptionMs,classifierMs,payloadBytes,envelopeBytes,
                journalScope="game-thread capture and bounded typed enqueue; payload/envelope serialization/hash on worker; durable completion marker in worker journal; byte counts unavailable here, exact bytes in journal; front excludes perception"
            });
            EvidenceJournalWorker.EnqueueDiagnostic("N5_OBSERVATION_PASS_COST",new {
                time=GlobalVars.CurTime,sequence=_sequence,startedUTC,endedUTC=DateTime.UtcNow,elapsedMs=timer.Elapsed.TotalMilliseconds,
                scope="entire world snapshot, lane/front classification and front policy-choice callback; excludes this timing line"
            });
        }
    }
}
