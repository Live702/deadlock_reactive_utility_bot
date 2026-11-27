using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision.Trace;

int checks=0;void Check(bool value,string message){checks++;if(!value)throw new Exception(message);}
JsonElement Stats(object value)=>JsonSerializer.SerializeToElement(value);
foreach(string? invalid in new string?[]{null,"","all","2:6,2:6","4:6","2:8","2:1,2:4,3:6"})
    Check(!UtilityBoundaryScope.Parse(invalid).Valid,"invalid scope admitted: "+invalid);
var scope=UtilityBoundaryScope.Parse("3:6, 2:6");
Check(scope.Valid&&scope.Declaration=="2:6,3:6","scope canonical declaration");
Check(scope.Selects(2,6)&&scope.Selects(3,6)&&!scope.Selects(2,1)&&!scope.Selects(3,4),"scope leaked to excluded actor");
string root=Path.Combine(Path.GetTempPath(),"n8-boundary-transport-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
// Keep artifacts for inspection. No game/plugin/native calls.
Environment.SetEnvironmentVariable("N5_EVIDENCE_COMPLETIONS_FILE",Path.Combine(root,"main-completion.jsonl"));EvidenceJournalWorker.Attach();
var boundary=new UtilityBoundaryJournal(Path.Combine(root,"boundary-completion.jsonl"),capacity:1);
Check(boundary.TryEnqueue(Path.Combine(root,"boundary.jsonl"),new{schema="synthetic-transport-test",sequence=1},"boundary-test"),"bounded admission");
Check(!boundary.TryEnqueue(Path.Combine(root,"boundary.jsonl"),new{sequence=2},"boundary-test"),"full boundary queue did not reject");
var header=default(TraceHeader)with{Type=TraceRowType.End,Actor=1,Life=1,Tick=64,Decision=1};
var trace=new DecisionTraceWriter(new MainSink(Path.Combine(root,"trace.jsonl")));
Check(trace.Append(in header,[]),"trace append failed while boundary queue full");trace.Flush();
Check(EvidenceJournalWorker.EnqueueTraceSummary(Path.Combine(root,"trace.jsonl"),trace.Counters,true),"trace summary rejected by boundary overflow");
boundary.Start();Check(!boundary.Drain(),"boundary loss falsely complete");
Check(EvidenceJournalWorker.DrainForQuit(),"independent main stream failed after boundary loss");EvidenceJournalWorker.Detach();
var b=Stats(boundary.Summary());var m=Stats(EvidenceJournalWorker.LossSummary());
Check(b.GetProperty("attempted").GetInt64()==2&&b.GetProperty("accepted").GetInt64()==1&&b.GetProperty("written").GetInt64()==1&&b.GetProperty("queueFull").GetInt64()==1,"boundary accounting");
Check(m.GetProperty("dropped").GetInt64()==0&&m.GetProperty("accepted").GetInt64()==m.GetProperty("written").GetInt64(),"boundary loss contaminated main counters");
Check(trace.Counters.Attempted==1&&trace.Counters.Queued==1&&trace.Counters.PoolEmpty==0&&trace.Counters.QueueRejected==0,"trace pool/queue priority lost");
Check(File.ReadLines(Path.Combine(root,"trace.jsonl")).Count()==2,"main trace packet/summary missing");
var successful=new UtilityBoundaryJournal(Path.Combine(root,"clean-boundary-completion.jsonl"));successful.Start();
var session=new UtilityBoundaryCapture.Session("Apply.End",1);session.Add("known",new{health=0,alive=true});
Check(successful.TryEnqueue(Path.Combine(root,"clean-boundary.jsonl"),session.Finish(1,1,1,64,1),"N5_UTILITY_BOUNDARY"),"boundary packet enqueue");
Check(successful.Drain()&&successful.Drain(),"clean/idempotent boundary drain");
using(var packet=JsonDocument.Parse(File.ReadLines(Path.Combine(root,"clean-boundary.jsonl")).Single()))Check(packet.RootElement.GetProperty("complete").GetBoolean(),"packet formatter not used");
var bad=new UtilityBoundaryJournal(root);Check(bad.TryEnqueue(Path.Combine(root,"never-written.jsonl"),new{sequence=1},"bad"),"prestart transfer");bad.Start();
Check(!bad.Drain()&&Stats(bad.Summary()).GetProperty("error").ValueKind==JsonValueKind.String,"boundary file failure hidden");
Check(Stats(EvidenceJournalWorker.LossSummary()).GetProperty("dropped").GetInt64()==0,"boundary disk failure contaminated main state");
Check(!successful.TryEnqueue("unused",new{},"closing"),"closed boundary producer did not reject");
var capped=new UtilityBoundaryJournal(Path.Combine(root,"capped-completion.jsonl"),maximumBytes:16);
Check(capped.TryEnqueue(Path.Combine(root,"capped-data.jsonl"),new{padding="exceeds declared data cap"},"cap"),"cap test enqueue");capped.Start();
Check(!capped.Drain()&&Stats(capped.Summary()).GetProperty("diskCapHit").GetBoolean(),"data cap falsely complete");
Check(Stats(EvidenceJournalWorker.LossSummary()).GetProperty("dropped").GetInt64()==0,"boundary cap contaminated main state");
Console.WriteLine(JsonSerializer.Serialize(new{verdict="PASS",checks,root,main=m,boundary=b,gameLoaded=false,
    scope="actual independent queue/drain/loss tests; does not establish shared CPU,GC,disk or native frame bars"}));

sealed class MainSink(string path):ITraceBatchSink
{public bool TrySend(in DecisionTracePacket packet)=>EvidenceJournalWorker.EnqueueTrace(path,in packet);}
