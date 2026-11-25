using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DeadworksManaged.Api;
using DeadworksManaged.Game;

// Opt-in, read-only native nav diagnosis. Never moves entities or grants policy perception.
public sealed class LaneRouteDiagnostic : N5PluginBase
{
    public override string Name=>"LaneRouteDiagnostic";
    private readonly Queue<Action> _queries=new();
    private StreamWriter? _journal;
    private bool _started;
    private long _sequence;
    private static object Point(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    protected override void OnLoadCore(bool isReload)
    {
        if(Environment.GetEnvironmentVariable("N5_LANE_DIAGNOSTIC")!="1") return;
        string path=Environment.GetEnvironmentVariable("N5_LANE_DIAGNOSTIC_FILE")??throw new InvalidOperationException("Diagnostic journal required");
        _journal=new(new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.Read),new UTF8Encoding(false)){AutoFlush=true};
    }
    protected override void OnUnloadCore(){_journal?.Dispose();_journal=null;}
    private void Record(string kind,object data)
    {
        string payload=JsonSerializer.Serialize(new{sequence=++_sequence,kind,time=GlobalVars.CurTime,data});
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        _journal!.WriteLine(JsonSerializer.Serialize(new{sequence=_sequence,sha256,payload}));
        Console.WriteLine("N5_LANE_DIAG_MARKER "+JsonSerializer.Serialize(new{sequence=_sequence,kind,sha256}));
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !firstTick || _journal==null || !GameRules.IsValid) return;
        if(!_started)
        {
            _started=true;
            var spawns=GameEntities.OfType<Schema.CInfoTrooperSpawn>().Where(s=>s.Entity is{IsValid:true} && s.m_iLane is 1 or 4 or 6)
                .Select(s=>(Entity:s.Entity!,Lane:s.m_iLane)).ToArray();
            Record("begin",new{map=Server.MapName,spawns=spawns.Length,maximumPathPoints=Nav.MaxPathPoints,queryBudget="one queued hull-snap pair or path query per simulation frame"});
            foreach(var group in spawns.GroupBy(s=>s.Lane))
            foreach(var from in group.Where(s=>s.Entity.TeamNum==2))
            foreach(var to in group.Where(s=>s.Entity.TeamNum==3))
            foreach(int hull in new[]{0,1,2})
            {
                int lane=group.Key;uint fromHandle=from.Entity.EntityHandle,toHandle=to.Entity.EntityHandle;
                Vector3 fromPosition=from.Entity.Position,toPosition=to.Entity.Position;
                _queries.Enqueue(()=>{
                    var a=Nav.GetNearestPoint(fromPosition,maxDistance:2000,hull:hull);
                    var b=Nav.GetNearestPoint(toPosition,maxDistance:2000,hull:hull);
                    var fromArea=Nav.GetArea(fromPosition,maxDistance:2000,hull:hull);
                    var toArea=Nav.GetArea(toPosition,maxDistance:2000,hull:hull);
                    Record("snap",new{lane,fromHandle,toHandle,hull,maxDistance=2000,
                        fromPosition=Point(fromPosition),toPosition=Point(toPosition),
                        observedFromHull=fromArea?.Hull,observedToHull=toArea?.Hull,
                        hullAuthority="requested hull; pinned native ClampHull falls back to0 for unsupported indices; NavArea.Hull records observed area identity",
                        snappedFrom=a.HasValue?Point(a.Value):null,snappedTo=b.HasValue?Point(b.Value):null,
                        fromSnapDistance=a.HasValue?(float?)Vector3.Distance(fromPosition,a.Value):null,
                        toSnapDistance=b.HasValue?(float?)Vector3.Distance(toPosition,b.Value):null});
                    if(a==null || b==null) return;
                    foreach(bool partial in new[]{false,true})
                    foreach(bool simplify in new[]{false,true})
                        _queries.Enqueue(()=>{
                            var path=GlobalNav.FindPath(a.Value,b.Value,hull:hull,allowPartial:partial,simplify:simplify);
                            float? endDistance=path==null?null:Vector3.Distance(path.End,b.Value);
                            Record("path",new{lane,fromHandle,toHandle,hull,observedFromHull=fromArea?.Hull,observedToHull=toArea?.Hull,allowPartial=partial,simplify,
                                found=path!=null,complete=endDistance<=40f,routeLength=path?.Length,
                                endDistance,waypointCount=path?.Waypoints.Count,maximumPathPoints=Nav.MaxPathPoints,
                                capacityReached=path?.Waypoints.Count==Nav.MaxPathPoints,
                                capacityAuthority="managed API clamps count to256; pinned native bridge rejects count>256 as null; null does not distinguish no route from internal limit rejection; returned256 means possible truncation",
                                points=path?.Waypoints.Select(w=>new{position=Point(w.Position),traverse=w.Traverse.ToString()}).ToArray()});
                        });
                });
            }
        }
        if(_queries.TryDequeue(out var query))
        {
            try{query();}catch(Exception ex){Record("error",new{error=ex.GetType().Name,ex.Message});}
            if(_queries.Count==0)Record("complete",new{queriesFinished=true});
        }
    }
}
