using System.Diagnostics;
using System.Text.Json;
using System.Text;
using System.Security.Cryptography;
using DeadworksManaged.Api;
using MetaBot.Model;

// Diagnostic full server state. This stream is not a team-visible policy input.
public sealed class WorldSnapshot : DeadworksPluginBase
{
    public override string Name => "WorldSnapshot";
    private float _next;
    private long _sequence;

    private StreamWriter? _journal;
    public override void OnLoad(bool isReload)
    {
        string? path=Environment.GetEnvironmentVariable("N5_SNAPSHOT_FILE");
        if(!string.IsNullOrWhiteSpace(path))
        {
            // Harness supplies a unique project-local log path; never overwrite evidence.
            _journal=new StreamWriter(new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false)) { AutoFlush=true };
        }
        Console.WriteLine("N5_SNAPSHOT_LOAD "+JsonSerializer.Serialize(new {
            candidate="world-snapshot-journal-2",source="full-server-state",isReload,
            journal=path,protocol="UTF8 JSONL envelope(sequence,sha256,payload); hash exact UTF8 payload; short console marker",
            enabled=_journal!=null
        }));
    }
    public override void OnUnload() { _journal?.Dispose(); _journal=null; }

    public override void OnStartupServer() { _next = 0; _sequence = 0; LaneGeometryCatalog.Reset(); }

    public override void OnGameFrame(bool simulating, bool firstTick, bool lastTick)
    {
        if (!simulating || !GameRules.IsValid || GlobalVars.CurTime < _next) return;
        float time = GlobalVars.CurTime;
        _next = time + 1f;
        var timer = Stopwatch.StartNew();
        try
        {
            LaneGeometryCatalog.Update();
            var heroes = Entities.ByClass<CCitadelPlayerPawn>()
                .Where(p => p.IsValid)
                .Select(p => new {
                    handle = p.EntityHandle, team = p.TeamNum,
                    assignedLane = p.Controller == null ? (int?)null : (int)p.Controller.AssignedLane,
                    position = new { x = p.Position.X, y = p.Position.Y, z = p.Position.Z },
                    health = p.Health, souls = p.GetCurrency(ECurrencyType.EGold)
                }).ToArray();
            var liveTroopers = Entities.ByClass<CNPC_Trooper>()
                .Where(p => p.IsValid && p.IsAlive && p.Health > 0 && !p.IsDormant)
                .ToArray();
            var trooperEntities = liveTroopers.Select(p => new {
                handle = p.EntityHandle, team = p.TeamNum, lane = p.Lane,
                position = new { x = p.Position.X, y = p.Position.Y, z = p.Position.Z },
                health = p.Health, dormant = p.IsDormant
            }).ToArray();
            var troopers = liveTroopers
                .GroupBy(p => (lane: p.Lane, team: p.TeamNum))
                .Select(g => new { g.Key.lane, g.Key.team, count = g.Count() }).ToArray();
            string snapshot = JsonSerializer.Serialize(new {
                time, sequence = ++_sequence, source = "full-server-state",
                matchState = GameRules.GameState.ToString(), heroes, troopers, trooperEntities,
                captureMs = timer.Elapsed.TotalMilliseconds
            });
            if(_journal==null) throw new InvalidOperationException("N5_SNAPSHOT_FILE is required for complete snapshot evidence.");
            string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(snapshot))).ToLowerInvariant();
            _journal.WriteLine(JsonSerializer.Serialize(new {sequence=_sequence,sha256,payload=snapshot}));
            Console.WriteLine("N5_SNAPSHOT_MARKER "+JsonSerializer.Serialize(new {time,sequence=_sequence,sha256}));
            FrontObserver.Record(liveTroopers);
            using var frame = JsonDocument.Parse(snapshot);
            foreach (var classification in SnapshotClassifier.Classify(frame.RootElement,LaneGeometryCatalog.Current,new()))
                Console.WriteLine("N5_WAVE " + JsonSerializer.Serialize(classification));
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
            Console.WriteLine("N5_OBSERVATION_PASS_COST " + JsonSerializer.Serialize(new {
                time=GlobalVars.CurTime,sequence=_sequence,elapsedMs=timer.Elapsed.TotalMilliseconds,
                scope="entire world snapshot, lane/front classification and front policy-choice callback; excludes this timing line"
            }));
        }
    }
}
