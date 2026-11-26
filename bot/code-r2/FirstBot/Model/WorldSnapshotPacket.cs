using System.Numerics;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace MetaBot.Model;
public readonly record struct SnapshotPoint(float x,float y,float z)
{public SnapshotPoint(Vector3 v):this(v.X,v.Y,v.Z){} [System.Text.Json.Serialization.JsonIgnore] public Vector3 Vector=>new(x,y,z);}
public readonly record struct SnapshotHero(uint handle,int team,int? assignedLane,int? controllerAssignedLane,string laneSource,bool ownedProbe,string phase,SnapshotPoint position,int health,bool alive,int souls);
public readonly record struct SnapshotTrooper(uint handle,int team,int lane,SnapshotPoint position,int health,bool dormant);
public readonly record struct SnapshotTrooperCount(int lane,int team,int count);
public readonly record struct SnapshotStructure(uint handle,int team,bool alive,int health,SnapshotPoint position,string? role,string? type,float? sourcedRange,float? guardianConVar,float actualAttackRange,string rangeSource,bool policyInput);
// Fixed preallocated slots. Values only; no SDK entities/pointers or read sinks.
public sealed class SnapshotBuffer
{
    public readonly List<SnapshotHero> Heroes=new(64);
    public readonly List<SnapshotTrooper> Troopers=new(1024);
    public readonly List<SnapshotTrooperCount> Counts=new(32);
    public readonly List<SnapshotStructure> Structures=new(256);
    private int _owned;
    private static readonly SnapshotBuffer[] Pool=Enumerable.Range(0,16).Select(_=>new SnapshotBuffer()).ToArray();
    public static SnapshotBuffer Rent()
    {
        foreach(var buffer in Pool)if(Interlocked.CompareExchange(ref buffer._owned,1,0)==0)
        {buffer.Heroes.Clear();buffer.Troopers.Clear();buffer.Counts.Clear();buffer.Structures.Clear();return buffer;}
        throw new InvalidOperationException("Snapshot capture pool exhausted; no overwrite");
    }
    public void Release()=>Volatile.Write(ref _owned,0);
}
public readonly record struct WorldSnapshotPacket(float Time,long Sequence,string MatchState,double CaptureMs,SnapshotBuffer Buffer)
{
    public (string Line,string Marker) FormatOnWorker()
    {
        try
        {
            long started=Stopwatch.GetTimestamp();
            string payload=JsonSerializer.Serialize(new{time=Time,sequence=Sequence,source="full-server-state",policyInput=false,scope="raw diagnostics only; counts forbidden in policy and fit features",matchState=MatchState,
                heroes=Buffer.Heroes,troopers=Buffer.Counts,trooperEntities=Buffer.Troopers,structures=Buffer.Structures,captureMs=CaptureMs});
            double serializeMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;started=Stopwatch.GetTimestamp();
            string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
            double hashMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;started=Stopwatch.GetTimestamp();
            string line=JsonSerializer.Serialize(new{sequence=Sequence,sha256,payload});
            double envelopeMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            Console.WriteLine("N5_SNAPSHOT_WORKER_COST "+JsonSerializer.Serialize(new{time=Time,sequence=Sequence,serializeMs,hashMs,envelopeMs,payloadBytes=Encoding.UTF8.GetByteCount(payload),envelopeBytes=Encoding.UTF8.GetByteCount(line),scope="worker thread only; cumulative CPU included in worker-stats"}));
            return (line,"N5_SNAPSHOT_MARKER "+JsonSerializer.Serialize(new{time=Time,sequence=Sequence,sha256}));
        }
        finally{Buffer.Release();}
    }
}
