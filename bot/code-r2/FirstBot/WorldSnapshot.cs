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

    private string? _journal;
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

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    protected override void OnGameFrameCore(bool simulating, bool firstTick, bool lastTick)
    {
        if(simulating && GlobalVars.IsValid)FrontObserver.AdvancePolicies();
        if (!simulating || !GameRules.IsValid || GlobalVars.CurTime < _next) return;
        float time = GlobalVars.CurTime;
        _next = PeriodicWorkSchedule.Next(time,1,0);
        var timer = Stopwatch.StartNew();
        var startedUTC=DateTime.UtcNow;
        double catalogMs=0,captureMs=0,serializeMs=0,hashMs=0,envelopeMs=0,writeMs=0,markerMs=0,journalMs=0,frontMs=0,perceptionMs=0,classifierMs=0;int payloadBytes=0,envelopeBytes=0;
        try
        {
            long section=Stopwatch.GetTimestamp();
            LaneGeometryCatalog.Update();
            catalogMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            section=Stopwatch.GetTimestamp();
            var heroes = Entities.ByClass<CCitadelPlayerPawn>()
                .Where(p => p.IsValid)
                .Select(p => {
                    var position=p.Position;var controller=p.Controller;
                    return new {
                        handle=p.EntityHandle,team=p.TeamNum,
                        assignedLane=NativeBotLane.Read(p),controllerAssignedLane=controller==null?(int?)null:(int)controller.AssignedLane,
                        laneSource="native pawn.BotLane, controller fallback only if valid; pinned API warns controller can remain0",
                        ownedProbe=BotOwnership.Contains(p.EntityHandle),phase=PhaseController.PhaseOf(p.EntityHandle)??"uninitialized",
                        position=new {x=position.X,y=position.Y,z=position.Z},
                        health=p.Health,alive=p.IsAlive,souls=p.GetCurrency(ECurrencyType.EGold)
                    };
                }).ToArray();
            var liveTroopers = Entities.ByClass<CNPC_Trooper>()
                .Where(p => p.IsValid && p.IsAlive && p.Health > 0 && !p.IsDormant)
                .ToArray();
            var trooperEntities = liveTroopers.Select(p => {
                var position=p.Position;
                return new {
                    handle=p.EntityHandle,team=p.TeamNum,lane=p.Lane,
                    position=new {x=position.X,y=position.Y,z=position.Z},
                    health=p.Health,dormant=p.IsDormant
                };
            }).ToArray();
            var troopers = trooperEntities
                .GroupBy(p => (lane: p.lane, team: p.team))
                .Select(g => new { g.Key.lane, g.Key.team, count = g.Count() }).ToArray();
            var structures=Enumerable.Range(0,4).SelectMany(StructureIdentityInventory.For)
                .Concat(Entities.ByDesignerName("destroyable_building")).DistinctBy(e=>e.EntityHandle)
                .Where(e=>e.IsValid && e.TeamNum is 2 or 3).Select(e=>
                {
                    var fact=NativeTargetFacts.Observe(e,2);var position=e.Position;
                    float? convar=fact.StructureRole=="guardian"?StructureSafetyObserver.RuntimeGuardianRange():null;
                    float range=fact.StructureRole=="guardian"?MathF.Max(1300,MathF.Max(convar??0,fact.StructureRange??0)):fact.StructureRange??1300;
                    return new{handle=e.EntityHandle,team=e.TeamNum,alive=e.IsAlive,health=e.Health,position=new{x=position.X,y=position.Y,z=position.Z},
                        role=fact.StructureRole,type=fact.StructureType,sourcedRange=fact.StructureRange,guardianConVar=convar,actualAttackRange=range,
                        rangeSource=NativeTargetFacts.Source+"; guardian=max(runtime ConVar/entity,1300), others=sourced else1300",policyInput=false};
                }).ToArray();
            captureMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            section=Stopwatch.GetTimestamp();
            string snapshot = JsonSerializer.Serialize(new {
                time, sequence = ++_sequence, source = "full-server-state",
                matchState = GameRules.GameState.ToString(), heroes, troopers, trooperEntities,structures,
                captureMs
            });
            serializeMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;payloadBytes=Encoding.UTF8.GetByteCount(snapshot);
            if(_journal==null) throw new InvalidOperationException("N5_SNAPSHOT_FILE is required for complete snapshot evidence.");
            section=Stopwatch.GetTimestamp();
            string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(snapshot))).ToLowerInvariant();
            hashMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
            section=Stopwatch.GetTimestamp();
            string envelope=JsonSerializer.Serialize(new {sequence=_sequence,sha256,payload=snapshot});
            envelopeMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;envelopeBytes=Encoding.UTF8.GetByteCount(envelope);section=Stopwatch.GetTimestamp();
            EvidenceJournalWorker.Enqueue(_journal,envelope,"N5_SNAPSHOT_MARKER "+JsonSerializer.Serialize(new {time,sequence=_sequence,sha256}));
            writeMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;section=Stopwatch.GetTimestamp();
            markerMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;journalMs=envelopeMs+writeMs+markerMs;
            section=Stopwatch.GetTimestamp();
            perceptionMs=FrontObserver.Record(liveTroopers);
            frontMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds-perceptionMs;
            section=Stopwatch.GetTimestamp();
            // Reuse captured values rather than reparsing our own serialized full snapshot.
            TrooperObservation[]? classifiedTroops=null;
            foreach(var hero in heroes)
            {
                int? lane=hero.assignedLane is null or 0?null:hero.assignedLane;
                WaveClassification classification;
                if(lane==null) classification=new("unknown","assigned-lane-not-recorded");
                else
                {
                    LaneGeometryCatalog.Current.TryGetValue(lane.Value,out var geometry);
                    if(geometry!=null) classifiedTroops ??= trooperEntities.Select(t=>new TrooperObservation(
                        t.handle,t.team,t.lane,new Vector3(t.position.x,t.position.y,t.position.z),t.health>0,t.dormant)).ToArray();
                    classification=WaveClassifier.Classify(geometry,lane.Value,hero.team,
                        new Vector3(hero.position.x,hero.position.y,hero.position.z),classifiedTroops,new(),ApprovedGroundMovement.ClassifierReference);
                }
                Console.WriteLine("N5_WAVE "+JsonSerializer.Serialize(new ClassifiedHero(time,hero.handle,lane,classification)));
            }
            classifierMs=Stopwatch.GetElapsedTime(section).TotalMilliseconds;
        }
        catch (Exception ex)
        {
            // Missing fields remain a failure, never emitted as a zero-valued snapshot.
            Console.WriteLine("N5_SNAPSHOT_ERROR " + JsonSerializer.Serialize(new {
                time, error = ex.GetType().Name, ex.Message
            }));
        }
        finally
        {
            Console.WriteLine("N5_OBSERVATION_COMPONENT_COST "+JsonSerializer.Serialize(new {
                time,sequence=_sequence,catalogMs,captureMs,serializeMs,hashMs,envelopeMs,writeMs,markerMs,journalMs,frontMs,perceptionMs,classifierMs,payloadBytes,envelopeBytes,
                journalScope="envelope serialization, bounded worker enqueue; durable completion marker in worker journal; front excludes perception"
            }));
            Console.WriteLine("N5_OBSERVATION_PASS_COST " + JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,sequence=_sequence,startedUTC,endedUTC=DateTime.UtcNow,elapsedMs=timer.Elapsed.TotalMilliseconds,
                scope="entire world snapshot, lane/front classification and front policy-choice callback; excludes this timing line"
            }));
        }
    }
}
