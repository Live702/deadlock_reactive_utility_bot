using Bot.Utility.ValveReplica;
// valve-replay: frames JSONL (from extract_frames.py) -> replica rows in N5_NATIVE_BRAIN_OBSERVE shape + a score summary.
// Usage: valve-replay <frames.jsonl> <rows.log> [--difficulty Easy|Medium|Hard|Guided]
if(args.Length<2){Console.Error.WriteLine("usage: valve-replay <frames.jsonl> <rows.log> [--difficulty Medium]");return 2;}
var level=ValveDifficultyLevel.Medium;
for(int i=2;i+1<args.Length;i++)if(args[i]=="--difficulty")level=Enum.Parse<ValveDifficultyLevel>(args[i+1],true);
var frames=File.ReadLines(args[0]).Where(l=>l.Length>0).Select(ValveReplay.ParseFrame);
var rows=ValveReplay.Run(frames,ValveDifficulty.For(level)).ToList();
File.WriteAllLines(args[1],rows.Select(ValveReplay.ToLogLine));
var s=ValveShadowScore.Score(rows.Select(ValveReplay.ToScoreRow));
Console.WriteLine($"rows {s.Rows}  excluded(not Valve's choice) {rows.Count(r=>r.Excluded)}  difficulty {level}");
Console.WriteLine($"strict  agree {s.Strict.Agree}/{s.Strict.Instants} = {s.Strict.Rate:P1}");
Console.WriteLine($"assumed agree {s.Assumed.Agree}/{s.Assumed.Instants} = {s.Assumed.Rate:P1}");
Console.WriteLine($"think (info) agree {s.Think.Agree}/{s.Think.Instants} = {s.Think.Rate:P1}");
foreach(var (k,t) in s.AssumedByNative.OrderByDescending(x=>x.Value.Instants))Console.WriteLine($"  native {k,-36} {t.Agree}/{t.Instants}");
return 0;
