using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using DeadworksManaged.Api;
using MetaBot.Model;

// n2 04.29.02: one bounded read-only probe, never an actor producer or movement controller.
public sealed class GuardianNavProbe:N5PluginBase
{
    public override string Name=>"GuardianNavProbe";
    private readonly Queue<Action> Queries=new();
    private readonly Dictionary<int,Lane> Lanes=new();
    private string? Journal;private bool Started;private long Sequence;private int Calls;private int LastQueryTick=-1;
    private sealed class Candidate(int id,NavArea area)
    {
        internal int Id=id;internal NavArea Area=area;internal bool Complete;internal float? Length,EndGap;
        internal readonly List<(int SnapId,float Offset)> Seeds=new();
    }
    private sealed class Lane(int id,Vector3 guardian,LaneGeometry geometry,JsonElement proposal)
    {
        internal int Id=id;internal Vector3 Guardian=guardian;internal LaneGeometry Geometry=geometry;internal JsonElement Proposal=proposal;
        internal NavArea? GuardianArea;internal readonly Dictionary<string,Candidate> Candidates=new();
    }
    private static readonly JsonSerializerOptions Json=new(){IncludeFields=true};
    private static Vector3 Vector(JsonElement p)=>new(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle());
    private static Vector3 ArrayVector(JsonElement p)=>new(p[0].GetSingle(),p[1].GetSingle(),p[2].GetSingle());
    private static object Point(Vector3 p)=>new{x=p.X,y=p.Y,z=p.Z};
    protected override void OnLoadCore(bool isReload)
    {
        if(Environment.GetEnvironmentVariable("N5_GUARDIAN_NAV_PROBE")!="1")return;
        if(Environment.GetEnvironmentVariable("N5_PROBE_AUTOSTART")!="0" || Environment.GetEnvironmentVariable("N5_LANE_DIAGNOSTIC")=="1")
            throw new InvalidOperationException("Guardian nav probe requires no-actor startup and no other nav diagnostic");
        Journal=Environment.GetEnvironmentVariable("N5_GUARDIAN_NAV_PROBE_FILE")??throw new InvalidOperationException("Probe journal required");
    }
    private void Record(string kind,object data)
    {
        string payload=JsonSerializer.Serialize(new{sequence=++Sequence,kind,time=GlobalVars.CurTime,tick=GlobalVars.TickCount,data},Json);
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        EvidenceJournalWorker.Enqueue(Journal!,JsonSerializer.Serialize(new{sequence=Sequence,sha256,payload}),
            "N5_GUARDIAN_NAV_PROBE_MARKER "+JsonSerializer.Serialize(new{sequence=Sequence,kind,sha256}));
    }
    private static float RailDistance(Lane lane,Vector3 point)
    {
        float best=float.PositiveInfinity;
        foreach(var path in lane.Proposal.GetProperty("nativePaths").EnumerateArray())
        {
            Vector3? previous=null;
            foreach(var node in path.GetProperty("nodes").EnumerateArray())
            {
                Vector3 next=ArrayVector(node.GetProperty("position"));
                if(previous is{} start)
                {Vector3 d=next-start;float t=d.LengthSquared()>0?Math.Clamp(Vector3.Dot(point-start,d)/d.LengthSquared(),0,1):0;best=MathF.Min(best,Vector3.Distance(point,start+t*d));}
                previous=next;
            }
        }
        if(!float.IsFinite(best))throw new InvalidOperationException("Native rail chords missing");
        return best;
    }
    private void Begin()
    {
        if(Server.MapName!="dl_midtown")throw new InvalidOperationException("Probe authorized only on sourced dl_midtown");
        var geometry=SelectedLaneGeometry.Load()??throw new InvalidOperationException("Classifier geometry required");
        long warmStart=Stopwatch.GetTimestamp();LaneModelWarmup.Run(geometry);double syntheticWarmupMs=Stopwatch.GetElapsedTime(warmStart).TotalMilliseconds;
        using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.MovementProposal")??throw new InvalidOperationException("Proposal resource missing");
        using var buffer=new MemoryStream();stream.CopyTo(buffer);byte[] bytes=buffer.ToArray();using var document=JsonDocument.Parse(bytes);
        foreach(var value in document.RootElement.GetProperty("lanes").EnumerateArray())
        {
            int id=value.GetProperty("lane").GetInt32();Lanes.Add(id,new(id,Vector(value.GetProperty("guardian").GetProperty("position")),geometry[id],value.Clone()));
        }
        if(Lanes.Count!=3 || !new[]{1,4,6}.All(Lanes.ContainsKey))throw new InvalidOperationException("Exactly three native lanes required");
        Record("begin",new{map=Server.MapName,syntheticWarmupMs,warmupScope="pure synthetic model initialization only; no issued admissions or actor decisions",proposalSHA256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),authority="n2 2026.11.25-04.29.02; no-actor snap/connectivity probe ONLY",
            navBudget="one Nav.GetArea OR Nav.FindPath public API call per simulation frame; GetArea returns native nearest point and area identity in one call",
            snapSource="pinned Nav.cs:209-216 and NativeNav.cpp:211-228 use the same NearestArea snap as GetNearestPoint, returning area id/hull too",
            seedBehindStart=200,seedBehindEnd=1200,seedBehindStep=100,maxDistance=500,hull=0,allowPartial=false,
            acceptance="horizontal snap offset<=200; |snapZ-guardianSnapZ|<=300; rail chord distance>100; native non-partial path exists; path length<=2*straight distance. No additional filters.",
            pathScope="SDK wrapper latency includes native compute/interop/managed NavPath construction; native allowPartial=false establishes completeness, end gap independently reported",maximumPathPoints=Nav.MaxPathPoints});
        foreach(var lane in Lanes.Values.OrderBy(l=>l.Id))
            Queries.Enqueue(()=>{
                long start=Stopwatch.GetTimestamp();lane.GuardianArea=Nav.GetArea(lane.Guardian,maxDistance:500,hull:0);double cost=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                var area=lane.GuardianArea;
                Record("guardian-snap",new{navCall=++Calls,lane=lane.Id,guardian=Point(lane.Guardian),guardianProgress=lane.Geometry.Project(lane.Guardian,2).Progress,costMs=cost,
                    found=area!=null,snapped=area is{} a?Point(a.NearestPoint):null,areaId=area?.Id,observedHull=area?.Hull,blocked=area?.IsBlocked});
            });
        foreach(var lane in Lanes.Values.OrderBy(l=>l.Id))for(int behind=200;behind<=1200;behind+=100)
        {
            int distance=behind;float progress=lane.Geometry.Project(lane.Guardian,2).Progress-distance;Vector3 fit=lane.Geometry.AtProgress(progress,2);
            var seeds=new List<(string Kind,float Z)>{("guardian-z",lane.Guardian.Z),("fit-z",fit.Z)};
            int bin=(int)MathF.Floor(fit.Y/document.RootElement.GetProperty("defaults").GetProperty("yBinUnits").GetSingle());
            foreach(var entry in lane.Proposal.GetProperty("bins").EnumerateArray().Where(b=>b.GetProperty("bin").GetInt32()==bin))
            {
                int index=0;foreach(var cluster in entry.GetProperty("clusters").EnumerateArray())
                {if(!cluster.GetProperty("onNativeZiplineChord").GetBoolean())seeds.Add(("non-rail-cluster-"+index,cluster.GetProperty("median").GetProperty("z").GetSingle()));index++;}
            }
            foreach(var value in seeds)
            {
                string seedKind=value.Kind;Vector3 seed=new(fit.X,fit.Y,value.Z);
                Queries.Enqueue(()=>SnapCandidate(lane,distance,progress,fit,seedKind,seed));
            }
        }
    }
    private void SnapCandidate(Lane lane,int behind,float progress,Vector3 fit,string seedKind,Vector3 seed)
    {
        long start=Stopwatch.GetTimestamp();var area=Nav.GetArea(seed,maxDistance:500,hull:0);double cost=Stopwatch.GetElapsedTime(start).TotalMilliseconds;int snapId=++Calls;
        Candidate? candidate=null;float? horizontal=null;
        if(area is{} a)
        {
            string key=FormattableString.Invariant($"{a.Id}|{a.NearestPoint.X:R}|{a.NearestPoint.Y:R}|{a.NearestPoint.Z:R}");
            if(!lane.Candidates.TryGetValue(key,out candidate))
            {
                candidate=new(lane.Candidates.Count+1,a);lane.Candidates.Add(key,candidate);var captured=candidate;
                Queries.Enqueue(()=>PathToCandidate(lane,captured));
            }
            horizontal=Vector2.Distance(new(seed.X,seed.Y),new(a.NearestPoint.X,a.NearestPoint.Y));candidate.Seeds.Add((snapId,horizontal.Value));
        }
        Record("candidate-snap",new{navCall=snapId,lane=lane.Id,behindGuardian=behind,progress,fit=Point(fit),seedKind,seed=Point(seed),costMs=cost,found=area!=null,
            snapped=area is{} n?Point(n.NearestPoint):null,areaId=area?.Id,observedHull=area?.Hull,blocked=area?.IsBlocked,candidateId=candidate?.Id,horizontalOffset=horizontal,
            seedVerticalDelta=area is{} z?(float?)MathF.Abs(z.NearestPoint.Z-seed.Z):null});
    }
    private void PathToCandidate(Lane lane,Candidate candidate)
    {
        if(lane.GuardianArea is not{} guardian){Record("path-skipped",new{lane=lane.Id,candidateId=candidate.Id,reason="guardian snap unavailable"});return;}
        long start=Stopwatch.GetTimestamp();var path=GlobalNav.FindPath(guardian.NearestPoint,candidate.Area.NearestPoint,hull:0,allowPartial:false);double cost=Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        candidate.Complete=path!=null;candidate.Length=path?.Length;candidate.EndGap=path==null?null:Vector3.Distance(path.End,candidate.Area.NearestPoint);
        Record("path",new{navCall=++Calls,lane=lane.Id,candidateId=candidate.Id,from=Point(guardian.NearestPoint),to=Point(candidate.Area.NearestPoint),fromAreaId=guardian.Id,toAreaId=candidate.Area.Id,
            costMs=cost,complete=candidate.Complete,allowPartial=false,pointCount=path?.Waypoints.Count,pathLength=candidate.Length,endGap=candidate.EndGap,
            straightDistance=Vector3.Distance(guardian.NearestPoint,candidate.Area.NearestPoint),maximumPathPoints=Nav.MaxPathPoints,
            points=path?.Waypoints.Select(w=>new{position=Point(w.Position),traverse=w.Traverse.ToString()}).ToArray()});
    }
    private void Complete()
    {
        var results=Lanes.Values.OrderBy(l=>l.Id).Select(lane=>new{lane=lane.Id,guardian=Point(lane.Guardian),guardianSnap=lane.GuardianArea is{} g?Point(g.NearestPoint):null,
            candidates=lane.Candidates.Values.Select(candidate=>{
                float? dz=lane.GuardianArea is{} a?MathF.Abs(candidate.Area.NearestPoint.Z-a.NearestPoint.Z):(float?)null;
                float rail=RailDistance(lane,candidate.Area.NearestPoint);float? straight=lane.GuardianArea is{} b?Vector3.Distance(b.NearestPoint,candidate.Area.NearestPoint):(float?)null;
                bool shared=dz<=300 && rail>100 && candidate.Complete && candidate.Length<=2*straight;
                return new{candidateId=candidate.Id,point=Point(candidate.Area.NearestPoint),areaId=candidate.Area.Id,guardianVerticalDelta=dz,railChordDistance=rail,straightDistance=straight,
                    complete=candidate.Complete,pathLength=candidate.Length,endGap=candidate.EndGap,acceptedSnapIds=candidate.Seeds.Where(s=>s.Offset<=200 && shared).Select(s=>s.SnapId).ToArray()};
            }).ToArray()}).ToArray();
        Record("complete",new{queriesFinished=true,navCalls=Calls,results,noActorsAdded=true,noActuation=true,activation="NONE; n2 must approve mask and fixture after raw review"});
    }
    protected override void OnGameFrameCore(bool simulating,bool firstTick,bool lastTick)
    {
        if(!simulating || !firstTick || Journal==null || !GameRules.IsValid || GlobalVars.CurTime<2)return;
        if(!Started){Started=true;Begin();}
        if(LastQueryTick==GlobalVars.TickCount || !Queries.TryDequeue(out var query))return;
        LastQueryTick=GlobalVars.TickCount;
        try{query();}catch(Exception error){Record("error",new{error=error.GetType().Name,error.Message});}
        if(Queries.Count==0)Complete();
    }
}
