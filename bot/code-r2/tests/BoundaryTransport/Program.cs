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
var session=new UtilityBoundaryCapture.WorkerSession("Apply.End",1);session.Add("known",new{health=0,alive=true});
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
// An auxiliary oversize must neither terminate the worker nor masquerade as
// captured input. Queue before Start so the following packet is in the same batch.
var oversized=new UtilityBoundaryJournal(Path.Combine(root,"oversized-completion.jsonl"),maximumBytes:8192);
string oversizedPath=Path.Combine(root,"oversized-auxiliary.jsonl"),continuedPath=Path.Combine(root,"continued-boundary.jsonl");
var auxiliary=new{schema="synthetic-oversized-auxiliary",padding=new string('x',UtilityBoundaryCapture.MaximumPayloadBytes+1)};
int originalBytes=System.Text.Encoding.UTF8.GetByteCount(JsonSerializer.Serialize(auxiliary));
Check(oversized.TryEnqueue(continuedPath,new{schema="before-oversize"},"before"),"before oversize enqueue");
Check(oversized.TryEnqueue(oversizedPath,auxiliary,"oversized-profile"),"oversized auxiliary enqueue");
var afterOversize=new UtilityBoundaryCapture.WorkerSession("Apply.End",2);afterOversize.Add("known",new{health=1});
Check(oversized.TryEnqueue(continuedPath,afterOversize.Finish(1,1,2,65,2),"N5_UTILITY_BOUNDARY"),"after oversize enqueue");
oversized.Start();Check(!oversized.Drain(),"auxiliary skip falsely complete");
var oversizeStats=Stats(oversized.Summary());
Check(oversizeStats.GetProperty("attempted").GetInt64()==3&&oversizeStats.GetProperty("accepted").GetInt64()==3,"oversize transfer accounting");
Check(oversizeStats.GetProperty("written").GetInt64()==2&&oversizeStats.GetProperty("auxiliarySkipped").GetInt64()==1&&oversizeStats.GetProperty("lostAccepted").GetInt64()==1,"skipped input counted as written");
Check(oversizeStats.GetProperty("workerFailed").GetInt64()==0&&oversizeStats.GetProperty("error").ValueKind==JsonValueKind.Null,"auxiliary oversize terminated worker");
Check(oversizeStats.GetProperty("queueDepth").GetInt64()==0&&!oversizeStats.GetProperty("diskCapHit").GetBoolean(),"original oversized bytes charged against data cap");
using(var skipped=JsonDocument.Parse(File.ReadLines(oversizedPath).Single()))
{
    Check(skipped.RootElement.GetProperty("kind").GetString()=="skip"&&skipped.RootElement.GetProperty("reason").GetString()=="AuxiliaryPayloadTooLarge","explicit skip missing");
    Check(skipped.RootElement.GetProperty("originalUtf8Bytes").GetInt32()==originalBytes&&skipped.RootElement.GetProperty("marker").GetString()=="oversized-profile","skip identity/measurement missing");
}
Check(new FileInfo(oversizedPath).Length<1024,"oversize placeholder not small");
var continuedLines=File.ReadLines(continuedPath).ToArray();Check(continuedLines.Length==2,"oversize lost adjoining records");
using(var continued=JsonDocument.Parse(continuedLines[1]))Check(continued.RootElement.GetProperty("captureSequence").GetInt64()==2&&continued.RootElement.GetProperty("complete").GetBoolean(),"later packet not formatted");
var completionRows=File.ReadLines(Path.Combine(root,"oversized-completion.jsonl")).Select(x=>JsonSerializer.Deserialize<JsonElement>(x)).ToArray();
Check(completionRows.Count(x=>x.GetProperty("kind").GetString()=="record")==2&&completionRows.Count(x=>x.GetProperty("kind").GetString()=="skip")==1,"skip completion accounting");
Check(completionRows.Last().GetProperty("kind").GetString()=="shutdown"&&!completionRows.Last().GetProperty("summary").GetProperty("drainComplete").GetBoolean(),"skip final receipt falsely complete");
Check(Stats(EvidenceJournalWorker.LossSummary()).GetProperty("dropped").GetInt64()==0,"auxiliary skip contaminated main stream");
var burst=new UtilityBoundaryJournal(Path.Combine(root,"burst-completion.jsonl"));
bool allAdmitted=true;for(int i=0;i<128;i++)allAdmitted&=burst.TryEnqueue(Path.Combine(root,"burst-data.jsonl"),new{index=i},"burst");
Check(allAdmitted,"approved default capacity did not absorb128-record burst");
Check(!burst.TryEnqueue(Path.Combine(root,"burst-data.jsonl"),new{index=128},"overflow"),"default capacity exceeded128");
burst.Start();Check(!burst.Drain(),"burst overflow falsely complete");
var burstStats=Stats(burst.Summary());
Check(burstStats.GetProperty("capacity").GetInt32()==128&&burstStats.GetProperty("queueMaximum").GetInt64()==128,"declared default capacity/depth differs");
Check(burstStats.GetProperty("written").GetInt64()==128&&burstStats.GetProperty("queueFull").GetInt64()==1,"burst loss/written accounting");
Console.WriteLine(JsonSerializer.Serialize(new{verdict="PASS",checks,root,main=m,boundary=b,gameLoaded=false,
    scope="actual independent queue/drain/loss tests; does not establish shared CPU,GC,disk or native frame bars"}));

sealed class MainSink(string path):ITraceBatchSink
{public bool TrySend(in DecisionTracePacket packet)=>EvidenceJournalWorker.EnqueueTrace(path,in packet);}
