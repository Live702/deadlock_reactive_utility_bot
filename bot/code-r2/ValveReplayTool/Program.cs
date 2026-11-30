using System.Numerics;
using System.Text.Json;
using Bot.Utility.ValveReplica;
// valve-replay: frames JSONL (from extract_frames.py) -> replica rows in N5_NATIVE_BRAIN_OBSERVE shape + a score summary.
// Usage: valve-replay <frames.jsonl> <rows.log> [--difficulty Medium] [--lanes config/lane-selected.json] [--confusion 25]
//        [--life-reselect true|false] [--fountain-radius 600] [--exact-stand true|false]
if(args.Length<2){Console.Error.WriteLine("usage: valve-replay <frames.jsonl> <rows.log> [--difficulty Medium] [--lanes lane-selected.json] [--confusion N]");return 2;}
var level=ValveDifficultyLevel.Medium;bool exactLanes=false;string? lanesPath=null;string? markersLog=null;int confusion=25;bool lifeReselect=true;float fountain=600;bool exactStand=false;
for(int i=2;i+1<args.Length;i++)
{
    if(args[i]=="--difficulty")level=Enum.Parse<ValveDifficultyLevel>(args[i+1],true);
    if(args[i]=="--lanes")lanesPath=args[i+1];
    if(args[i]=="--exact-lane-paths")exactLanes=bool.Parse(args[i+1]);   // n7: the EXACT lane_marker_path table (6883 map copy)
    if(args[i]=="--native-lanes")markersLog=args[i+1];   // a diagnostics log with N5_NATIVE_LANE_MARKERS: Valve's map markers, not the recorded centerlines
    if(args[i]=="--confusion")confusion=int.Parse(args[i+1]);
    if(args[i]=="--exact-stand")exactStand=bool.Parse(args[i+1]);   // n7: n8 05.34 StandPoint / LaneFront relation (ValveStandPoint.ChooseExact)
    if(args[i]=="--live-offset")Bot.Utility.ValveReplica.ValveReplay.LiveTimeOffset=float.Parse(args[i+1],System.Globalization.CultureInfo.InvariantCulture);
    if(args[i]=="--life-reselect")lifeReselect=bool.Parse(args[i+1]);
    if(args[i]=="--fountain-radius")fountain=float.Parse(args[i+1],System.Globalization.CultureInfo.InvariantCulture);
}
ValveReplayHost? host=null;
if(exactLanes){host=ValveReplayHost.FromExactLaneTable(fountain);Console.WriteLine($"laneNodes: {host.LaneProvenance}");}
else if(markersLog is not null)
{
    var line=File.ReadLines(markersLog).FirstOrDefault(l=>l.StartsWith("N5_NATIVE_LANE_MARKERS ",StringComparison.Ordinal))
        ??throw new InvalidOperationException("no N5_NATIVE_LANE_MARKERS row in "+markersLog);
    using var doc=JsonDocument.Parse(line[(line.IndexOf(' ')+1)..]);
    var markers=doc.RootElement.GetProperty("markers").EnumerateArray().Select(m=>new ValveLaneMarker(m.GetProperty("index").GetInt32(),m.GetProperty("lane").GetInt32(),
        m.GetProperty("path").GetInt32(),new(m.GetProperty("x").GetSingle(),m.GetProperty("y").GetSingle(),m.GetProperty("z").GetSingle()))).ToList();
    host=new ValveReplayHost(ValveLaneNodes.FromMarkers(markers,ValveReplayHost.Home[2])){FountainRadius=fountain};
    Console.WriteLine($"laneNodes: {ValveLaneNodes.Provenance} ({markers.Count} markers)");
}
else if(lanesPath is not null)
{
    using var doc=JsonDocument.Parse(File.ReadAllText(lanesPath));
    var lanes=new Dictionary<int,Vector3[]>();
    foreach(var l in doc.RootElement.GetProperty("lanes").EnumerateArray())
    {
        var pts=l.GetProperty("points").EnumerateArray().Select(p=>new Vector3(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle())).ToArray();
        if(l.GetProperty("teamAtStart").GetInt32()!=2)Array.Reverse(pts);   // nodes ordered from team 2's side
        lanes[l.GetProperty("lane").GetInt32()]=pts;
    }
    host=new ValveReplayHost(lanes){FountainRadius=fountain};
}
var frames=File.ReadLines(args[0]).Where(l=>l.Length>0).Select(ValveReplay.ParseFrame);
var rows=ValveReplay.Run(frames,ValveDifficulty.For(level),host,lifeReselect,exactStand).ToList();
File.WriteAllLines(args[1],rows.Select(ValveReplay.ToLogLine));
var s=ValveShadowScore.Score(rows.Select(ValveReplay.ToScoreRow));
Console.WriteLine($"rows {s.Rows}  excluded(not Valve's choice) {rows.Count(r=>r.Excluded)}  difficulty {level}  hosted {(host is null?"no":"LaneGoal+DefendBase")}");
Console.WriteLine($"strict  agree {s.Strict.Agree}/{s.Strict.Instants} = {s.Strict.Rate:P1}");
Console.WriteLine($"assumed agree {s.Assumed.Agree}/{s.Assumed.Instants} = {s.Assumed.Rate:P1}");
Console.WriteLine($"think (info) agree {s.Think.Agree}/{s.Think.Instants} = {s.Think.Rate:P1}");
var reselect=rows.Where(r=>r.Reselect&&!r.Excluded&&r.Schedule is not null).ToList();
var top=reselect.GroupBy(r=>r.Schedule).OrderByDescending(g=>g.Count()).First();
Console.WriteLine($"constant floor: always '{top.Key}' agrees {top.Count()}/{reselect.Count} = {(double)top.Count()/reselect.Count:P1}");
if(host is not null)Console.WriteLine($"hosted LaneGoal: true {rows.Count(r=>r.HostedLaneGoal==true)} false {rows.Count(r=>r.HostedLaneGoal==false)} null {rows.Count(r=>r.HostedLaneGoal is null)}; DefendBase true {rows.Count(r=>r.HostedDefendBase==true)}");
var clean=reselect.Where(r=>!r.AfterNotValveChoice).ToList();
if(clean.Count>0)
{
    var ct=clean.GroupBy(r=>r.Schedule).OrderByDescending(g=>g.Count()).First();
    Console.WriteLine($"CLEAN (re-selections not straight after our FORCED_GO): {clean.Count}  strict {clean.Count(r=>r.ReplicaSchedule==r.Schedule)/(double)clean.Count:P1}  assumed {clean.Count(r=>r.ReplicaScheduleAssumed==r.Schedule)/(double)clean.Count:P1}  floor '{ct.Key}' {ct.Count()/(double)clean.Count:P1}");
}
foreach(var (name,assumed,cl) in new[]{("strict",false,false),("assumed",true,false),("strict, clean",false,true)})
{
    Console.WriteLine($"confusion ({name}) at Valve re-selections: Valve chose -> replica chose : count");
    foreach(var ((v,y),n) in ValveReplay.Confusion(rows,assumed,cl).OrderByDescending(x=>x.Value).Take(confusion))
        Console.WriteLine($"  {v,-34} -> {y,-34} {n,6}{(v==y?"  =":"")}");
}
return 0;
