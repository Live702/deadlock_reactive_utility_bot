using MetaBot.Model;
if(args.Length==3&&args[0]=="--replay"){Replay.Run(args[1],args[2]);return;}
void Check(bool ok,string name){if(!ok)throw new Exception(name);}
var sampler=new NativeTargetReceiptSampler();var signature=new NativeTargetReceiptSampler.Signature(1,10,10,10,"known");
Check(sampler.ShouldEmit(1,"frame",0,signature,false,out var skipped)&&skipped==0,"first");
for(int t=1;t<64;t++)Check(!sampler.ShouldEmit(1,"frame",t,signature,false,out _),"unchanged suppressed");
Check(sampler.ShouldEmit(1,"frame",64,signature,false,out skipped)&&skipped==63,"periodic aggregate");
Check(sampler.ShouldEmit(1,"command",64,signature,false,out _),"phase separate");
Check(sampler.ShouldEmit(1,"frame",65,signature with {Chosen=20},false,out _),"target immediate");
Check(sampler.ShouldEmit(1,"frame",66,signature with {Life=2},false,out _),"life immediate");
Check(sampler.ShouldEmit(1,"frame",67,signature with {Before=30},false,out _),"enemy immediate");
Check(sampler.ShouldEmit(1,"frame",68,signature,true,out _)&&sampler.ShouldEmit(1,"frame",69,signature,true,out _),"every disagreement immediate");
Check(sampler.ShouldEmit(1,"frame",1,signature,false,out _),"clock rewind");
Check(sampler.ShouldEmit(1,"frame",2,signature with {Status="changed"},false,out _),"status immediate");
var summary=sampler.TakeSummary()!.Value;Check(summary.Attempts==summary.Emitted+summary.Coalesced,"exact accounting");Check(summary.Coalesced==63,"coalesced explicit");Check(sampler.TakeSummary()==null,"summary once");
for(uint a=2;a<140;a++)sampler.ShouldEmit(a,"frame",1,signature,false,out _);
Check(summary.CapacityResets==0&&summary.PendingCounts.Length==2,"summary owns copied values");
var capacity=new NativeTargetReceiptSampler();for(uint a=1;a<140;a++)capacity.ShouldEmit(a,"frame",1,signature,false,out _);Check(capacity.TakeSummary()!.Value.CapacityResets==1,"bounded key state");
Console.WriteLine("PASS receipt sampling: first,64tick periodic, phase/life/target/enemy/status changes, every disagreement, rewind, exact accounting, immutable summary, bounded keys.");

var positionSampler=new PositionReceiptSampler();var emittedByActor=new Dictionary<uint,List<(int Tick,int Purpose)>>();long skippedTotal=0;
for(int tick=0;tick<640;tick++)for(uint actor=1;actor<=6;actor++)for(int purpose=0;purpose<3;purpose++){
 if(!positionSampler.ShouldEmit(actor,1,tick,purpose,out var omitted))continue;
 skippedTotal+=omitted;if(!emittedByActor.TryGetValue(actor,out var list))emittedByActor[actor]=list=new();list.Add((tick,purpose));
}
foreach(var list in emittedByActor.Values){
 Check(list.Count==20&&list.Zip(list.Skip(1)).All(x=>x.Second.Tick-x.First.Tick>=32),"position rows bounded2Hz per actor, not per purpose");
 Check(list.Select(x=>x.Purpose).Distinct().Count()==3,"purpose rotation retains all activity views");
}
var summaryJson=System.Text.Json.JsonSerializer.SerializeToElement(positionSampler.TakeSummary());
Check(summaryJson.GetProperty("attempts").GetInt64()==summaryJson.GetProperty("emitted").GetInt64()+summaryJson.GetProperty("omitted").GetInt64(),"position receipt exact omitted accounting");
Check(summaryJson.GetProperty("omitted").GetInt64()==skippedTotal+summaryJson.GetProperty("pending").EnumerateArray().Sum(x=>x.GetProperty("omitted").GetInt64()),"tail omissions retained in final summary");
Check(positionSampler.TakeSummary()==null,"position sampling summary once");
Check(positionSampler.ShouldEmit(1,2,641,0,out _),"new life restarts diagnostic cadence");
Check(positionSampler.ShouldEmit(1,2,1,0,out _),"clock rewind restarts diagnostic cadence");
Console.WriteLine("PASS position receipts:2Hz actor bound, fair purpose rotation, exact omission/tail accounting, life/clock reset.");
