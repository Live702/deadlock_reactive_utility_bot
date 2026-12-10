using System.Numerics;
using System.Text.Json;
using MetaBot.Decision;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Selection;
using MetaBot.Model;
if(args.Length==2&&args[0]=="--bearing-fixture"){BearingFixture.Run(args[1]);return;}
if(args.Length==2&&args[0]=="--replay"){Replay.Run(args[1]);return;}
int count=0;void Check(bool value,string why){count++;if(!value)throw new Exception(why);}
Estimate K(float x)=>Estimate.From(x,SourceId.Assessment);
var goal=PositionEstimate.From(new(500,0,0),SourceId.NativeRouteSample);
float cost=GoalCommitment.Cost(Vector3.Zero,new(-200,0,0),goal,3);
Check(cost>0&&cost<=1.05f,"finite reversal cost in declared score units");
Check(GoalCommitment.Cost(Vector3.Zero,goal.Value,goal,3)==0,"same actual incumbent costs zero");
Check(GoalCommitment.Cost(Vector3.Zero,new(600,0,0),goal,3)<cost,"forward continuation cheaper than reversal");
Check(GoalCommitment.Cost(new(480,0,0),new(-200,0,0),goal,3)==0,"arrived goal has no ongoing braking cost");
var field=new FieldResult(K(0),K(1));var points=new[]{new PositionCandidate(0,PositionEstimate.From(new(-200,0,0),SourceId.NativeRouteSample),true,field,K(.5f-cost),K(0)),new PositionCandidate(8,goal,true,field,K(0),K(0))};
var trace=new PositionScore[2];var weights=new PositionWeights(0,0,0,.01f,.1f);var prior=new UnknownContributionPrior(UncertainPolicy.Neutral,0,0,0);
var chosen=PositionalScorer.Choose(points,trace,weights,prior,prior,incumbent:8);
Check(chosen.Id==8,"small noisy reversal loses to actual world-goal incumbent");
points[0]=points[0] with{Attractor=K(1000-cost)};
Check(PositionalScorer.Choose(points,trace,weights,prior,prior,incumbent:8).Id==0,"finite commitment cannot hard-lock against strong safety/utility improvement");
points[0]=points[0] with{Attractor=K(.05f)};Check(PositionalScorer.Choose(points,trace,weights,prior,prior,incumbent:8).KeptIncumbent,"configured hysteresis is now exercised on actual incumbent");
var sampler=new NativeTargetReceiptSampler();int emitted=0;long coalesced=0;
for(int tick=0;tick<640;tick++)if(sampler.ShouldEmit(1,"command-diagnostic",tick,new(1,null,null,null,"running:observed"),false,out var omitted)){emitted++;coalesced+=omitted;}
Check(emitted==10,"command receipts stable1Hz not64Hz");
Check(sampler.ShouldEmit(1,"command-diagnostic",640,new(1,null,null,null,"stopped"),false,out _),"running/status transition visible immediately");
var buffer=new BearingBuffer();var envelopes=new List<BearingEnvelope>();
for(int tick=0;tick<640;tick++){
 if(tick%12==0)buffer.Add(1,new{observedTick=tick,observedTime=tick/64f,ownYaw=0,enemies=Array.Empty<object>()},0,0);
 if(buffer.Flush(1,1,2,1,tick,tick/64f) is{} e)envelopes.Add(e);
}
Check(envelopes.Count==50&&envelopes.Zip(envelopes.Skip(1)).All(p=>p.Second.emittedTick-p.First.emittedTick>=13),"bearing envelopes actor bound <=5Hz independent of capture phase");
Check(envelopes.SelectMany(e=>e.observations).Count()==54,"12tick admission captures batched, not silently sampled to24ticks");
Check(envelopes.All(e=>e.observations.Length<=2&&e.omittedObservations==0),"pending observations bounded without ordinary cadence loss");
buffer.Add(1,new{test="a"},1,0);buffer.Add(1,new{test="b"},1,0);buffer.Add(1,new{test="c"},1,0);
var overflow=buffer.Flush(1,1,2,1,660,10.3125f)!;Check(overflow.continuityReset&&overflow.omittedObservations==1,"true-unknown-true overflow cannot manufacture continuity");
buffer.Rejected(overflow);var retry=buffer.Flush(1,1,2,1,673,10.515625f)!;Check(retry.continuityReset&&retry.omittedObservations==3,"rejected enqueue explicitly censors all lost observations");
var huge=new BearingEnvelope(1,1,2,1,1,0,0,[new{enemies=new string('x',10000)}],0,0,false,16);
var bytes=JsonSerializer.SerializeToUtf8Bytes((object)huge);var capped=JsonDocument.Parse(bytes).RootElement;
Check(bytes.Length<=4096&&capped.GetProperty("bytesOverflow").GetBoolean()&&capped.GetProperty("omittedEntries").GetInt32()==16&&capped.GetProperty("observations").GetArrayLength()==0,"worker byte cap emits declared omissions, never favourable subset");
Console.WriteLine($"PASS {count} run17 goal choice, safety escape, command thinning and bearing cadence/cap/omission checks.");

Span<float> wire=stackalloc float[NativeCommandRow.Features];NativeCommandRow.Encode(wire,null,1,2,2,179,-23,ulong.MaxValue,0x8000000000000000,0x123456789abcdef0,ulong.MaxValue,true);
Check(NativeCommandRow.Decode(wire,6,uint.MaxValue)==ulong.MaxValue&&NativeCommandRow.Decode(wire,10,uint.MaxValue)==0x8000000000000000&&NativeCommandRow.Decode(wire,14,uint.MaxValue)==0x123456789abcdef0&&NativeCommandRow.Decode(wire,18,uint.MaxValue)==ulong.MaxValue,"all masks/counter64bits exact through16bit float limbs");
NativeCommandRow.Encode(wire,null,0,0,2,null,null,null,null,null,0,false);Check(NativeCommandRow.Decode(wire,6,0)==null&&float.IsNaN(wire[4])&&float.IsNaN(wire[5]),"absent PB/view never becomes a fabricated zero mask/yaw/pitch");
Console.WriteLine($"PASS {count} total run17 checks including exact64bit limbs and unknown view/masks.");
