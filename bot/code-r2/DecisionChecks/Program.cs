using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Travel;
int checks=0;
void Require(bool result,string message){checks++;if(!result)throw new Exception(message);}
Require(!Estimate.From(float.NaN,SourceId.OwnNative).HasValue,"NaN stays unknown");
Require(!Estimate.Divide(Estimate.From(1,SourceId.OwnNative),Estimate.From(0,SourceId.OwnNative)).HasValue,"zero DPS unknown");
Require(!default(Estimate).TryValue(out _),"default is unknown, not a known zero");
var b=new Belief(2);var own=new ObservedEntity(1,2,Vector3.Zero,"Self",Alive:true);
var remote=new ObservedEntity(2,3,Vector3.One,"EnemyHero",Alive:true);
var lease=b.Capture(new(1,own,new[]{remote},"admitted",Sensing:SensingStatus.Ready),64,default);
Require(lease.TryEntities(64,out var entities)&&entities.Length==1&&entities[0].Health.Status==EstimateStatus.Unknown,"remote HP unavailable in main admission contract");
Require(!lease.IsCurrent(65),"fast lease expires next tick");
b.Capture(new(2,own,Array.Empty<ObservedEntity>(),"admitted"),64,default);
Require(!lease.IsCurrent(64),"rebuild invalidates previous lease even on same tick");
var memory=new Memory(2);var p=PositionEstimate.From(Vector3.One,SourceId.Admission);
Require(memory.Observe(10,100,1,LifeWitness.AdmittedSighting,p,Estimate.From(100,SourceId.Admission),Estimate.From(4000,SourceId.Admission)),"admitted sighting stored");
Require(!memory.Observe(10,100,2,LifeWitness.None),"unseen raw lifecycle not accepted");
Require(memory.Observe(10,100,3,LifeWitness.SeenDeath)&&!memory.Entries[0].LastHealth.HasValue,"death clears life health");
uint deadLife=memory.Entries[0].Identity.Life;memory.Observe(10,100,3,LifeWitness.PublicDeath);
Require(memory.Entries[0].Identity.Life==deadLife,"duplicate death not double counted");
memory.Observe(10,101,4,LifeWitness.AdmittedRespawn,p);
Require(!memory.Entries[0].LastHealth.HasValue&&memory.Entries[0].PersistentNetWorth.HasValue,"life state reset, player observations persist");
memory.Observe(10,102,5,LifeWitness.AdmittedSighting,p);
Require(!memory.Entries[0].Identity.LifeKnown,"unwitnessed changed pawn does not invent life continuity");
using var source=File.OpenRead("config/travel-reference-inputs.json");
const string fingerprint="d9acd9a1ec94904bf62503a2f87e78d24f4002e376069bcf2026387817498073";
var catalogue=TravelCatalogue.Load(source,"dl_midtown",fingerprint);
Require(catalogue.Nodes.Length==117&&MathF.Abs(catalogue.UnitsPerMetre-39.37f)<.001f,"all117 sourced/derived static nodes retained");
Require(MathF.Abs(catalogue.InfernusBaseSpeed-263.779f)<.001f,"authored running prior, not reach bound");
using var laneSource=File.OpenRead("config/lane-selected.json");
var withLanes=catalogue.WithLanePoints(laneSource);
Require(withLanes.Nodes.Length==273&&withLanes.Nodes.Select(n=>n.Key).Distinct().Count()==273,"117 catalogue nodes plus156 lane samples; static keys unique");
Require(memory.TryRead(10,10,out var aged)&&aged.PersistentNetWorth.Age==9,"persisting player data never refreshes observed age");
TravelNode[] two=[new(0,"a","fixture",Vector3.Zero,"fixture"),new(1,"b","fixture",new(2500,0,0),"fixture")];
var graph=new TravelGraph(two);var sampler=new FakeSampler();
Require(graph.Distance(0,1,0).Source==SourceId.DeveloperPrior,"unsampled distance explicitly approximate");
Require(graph.SampleIdle(1,1,true,sampler)==LegStatus.Deferred&&sampler.Calls==0,"bot nav takes precedence");
for(int tick=2;tick<=4;tick++){graph.SampleIdle(tick,tick,false,sampler);graph.SampleIdle(tick,tick,false,sampler);}
Require(sampler.Calls==3&&sampler.Longest<=1000,"multi-leg samples use at most one bounded leg per tick");
Require(graph.Distance(0,1,5).Source==SourceId.NativeRouteSample,"complete sampled chain used");
Require(graph.Distance(1,0,5).Source==SourceId.DeveloperPrior,"directed edge never mirrored");
Require(!graph.ArrivalSeconds(0,1,default,5).HasValue,"unknown speed never zero travel time");
Console.WriteLine($"PASS {checks} layered L1/travel checks; synthetic only, no native queries.");
sealed class FakeSampler:ILegSampler
{
 public int Calls;public float Longest;
 public LegSample Sample(Vector3 a,Vector3 b,int tick){Calls++;float d=Vector3.Distance(a,b);Longest=MathF.Max(Longest,d);return new(LegStatus.Complete,d,a,b);}
}
