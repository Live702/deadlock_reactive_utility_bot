using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Travel;
using MetaBot.Decision.Assessments;
using MetaBot.Decision.Scheduling;
using MetaBot.Decision.Selection;
using MetaBot.Decision.Activities;
using MetaBot.Decision.Positioning;
using MetaBot.Decision.Parameters;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Trace;
using System.Buffers.Binary;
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
Require(memory.Observe(10,100,3,LifeWitness.SeenDeath,witnessLife:memory.Entries[0].Identity.Life)&&!memory.Entries[0].LastHealth.HasValue,"death clears life health");
uint deadLife=memory.Entries[0].Identity.Life;memory.Observe(10,100,3,LifeWitness.PublicDeath,witnessLife:memory.Entries[0].Identity.Life);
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
var scheduler=new WorkScheduler(3);
scheduler.MarkDirty(1,DirtyReason.Scheduled,1);scheduler.MarkDirty(1,DirtyReason.Damage,1);scheduler.MarkDirty(2,DirtyReason.Admission,1);scheduler.MarkDirty(3,DirtyReason.Scheduled,1);
Require(!scheduler.TryRun(1,false,out _),"budget deferral keeps scheduled work");
Require(scheduler.TryRun(1,true,out var work)&&work.Actor==1&&work.Reasons.HasFlag(DirtyReason.Damage)&&work.Reasons.HasFlag(DirtyReason.Scheduled),"coalesced dirty reasons retained");
Require(!scheduler.TryRun(1,true,out _),"at most one actor decision per tick");
scheduler.MarkDirty(1,DirtyReason.Damage,1);
Require(scheduler.TryRun(2,true,out work)&&work.Actor==2&&scheduler.TryRun(3,true,out work)&&work.Actor==3,"interrupt storm does not starve other actors");
Require(!scheduler.MarkDirty(4,DirtyReason.Scheduled,3),"scheduler capacity explicit");scheduler.Remove(2);
Require(scheduler.MarkDirty(4,DirtyReason.Scheduled,4),"removed actor releases capacity");
Estimate Known(float x)=>Estimate.From(x,SourceId.Admission);
Combatant[] fighters=[new(1,2,PositionEstimate.From(Vector3.Zero,SourceId.Admission),Known(100),Known(20),Known(100),Known(1),Known(1)),new(2,3,PositionEstimate.From(Vector3.Zero,SourceId.Admission),Known(100),Known(10),Known(100),Known(1),Known(1))];
var field=Fields.At(Vector3.Zero,2,fighters,2,100);
Require(field.ExpectedDamage.TryValue(out var damage)&&damage==20&&field.Safety.TryValue(out var support)&&support==20,"physical horizon damage and allied support computed separately");
Require(Fields.RelativeTtk(Known(100),Known(20),Known(100),Known(10)).TryValue(out var ttk)&&ttk==.5f,"relative TTK orientation matches architecture");
fighters[1]=fighters[1] with {Dps=default};Require(!Fields.At(Vector3.Zero,2,fighters,2,100).ExpectedDamage.HasValue,"unknown enemy DPS never zero damage");
var assessmentCache=new AssessmentCache(2);var key=new AssessmentKey(1,1,10,1,Vector3.Zero);assessmentCache.Store(key,field);
Require(assessmentCache.TryRead(key,out _)&&!assessmentCache.TryRead(key with {Observer=2},out _),"assessment cache cannot cross observer authority");
Require(!assessmentCache.TryRead(key with {BeliefRevision=2},out _)&&!assessmentCache.TryRead(key with {Tick=11},out _),"assessment cache expires on belief revision/tick");
int builds=graph.DistanceBuilds;for(int i=0;i<100;i++)graph.Distance(0,1,5+i);
Require(graph.DistanceBuilds==builds,"same-source graph queries are cached until an edge changes");
var sampledEstimate=graph.Distance(0,1,5);var fallbackEstimate=graph.Distance(1,0,5);
Require(sampledEstimate.Spread<2500*.5f && sampledEstimate.Age==1,"sampled route narrower than fallback, retaining sample age");
graph.SampleIdle(6,6,false,sampler);graph.SampleIdle(7,7,false,sampler);graph.SampleIdle(8,8,false,sampler);graph.Distance(0,1,9);
Require(graph.DistanceBuilds==builds+1,"new edge invalidates source cache only once on the next query");
var failedGraph=new TravelGraph(two);failedGraph.SampleIdle(1,1,false,new FailedSampler());
Require(failedGraph.FailuresFor(0,EdgeFailure.EndMismatch)==1 && failedGraph.Distance(0,1,2).Source==SourceId.DeveloperPrior,"failed intermediate sample disclosed per edge without declaring unreachable");
var selector=new UtilitySelector();OptionKey laneKey=new(ActivityKind.LanePresence,0,0),campKey=new(ActivityKind.FarmCamp,2,0);
var choices=new[]{new ScoredOption(laneKey,Known(1)),new ScoredOption(campKey,Known(1)),new ScoredOption(campKey with {Target=3},Known(1)),new ScoredOption(campKey with {Target=4},Known(1))};
Require(selector.Select(choices,new OptionAssessment[choices.Length]).Key==laneKey,"three equal camps do not bias kind choice against one equal lane");
Array.Reverse(choices);Require(selector.Select(choices,new OptionAssessment[choices.Length]).Key==laneKey,"S0 tie resolution independent of candidate order");
Consideration[] desirability=[new(Known(0),1,.02f,UncertainPolicy.Neutral,.02f,.5f,1)];
PhysicalCost[] lowDanger=[new(Known(10),1,UncertainPolicy.Pessimistic,100,50,10)],highDanger=[new(Known(100),1,UncertainPolicy.Pessimistic,100,50,10)];
var low=UtilityScoring.Score(desirability,lowDanger,0,laneKey,null,default);var high=UtilityScoring.Score(desirability,highDanger,0,laneKey,null,default);
Require(low.TryValue(out float lowV)&&high.TryValue(out float highV)&&lowV>highV,"floored desirability remains soft while unbounded danger keeps ranking");
var incumbentScore=UtilityScoring.Score([],[],0,laneKey,laneKey,Known(5));var switchingScore=UtilityScoring.Score([],[],0,campKey,laneKey,Known(5));
Require(incumbentScore.TryValue(out float keep)&&keep==0&&switchingScore.TryValue(out float change)&&change==-5,"switching cost penalizes nonincumbent only");
Consideration[] unknownTerm=[new(default,1,.02f,UncertainPolicy.Neutral,.1f,.5f,.9f)];
Require(UtilityScoring.Score(unknownTerm,[],0,laneKey,null,default).Status==EstimateStatus.Estimated,"uncertain prior resolution explicit in result");
var unscored=new OptionAssessment[1];var fallbackChoice=selector.Select([new(laneKey,default)],unscored);
Require(fallbackChoice.HasChoice&&fallbackChoice.Degraded&&!fallbackChoice.ScoreKnown&&fallbackChoice.Key==laneKey&&unscored[0].Reason==UnscoredReason.MissingInputOrPrior,"all-unscored decision retains a labelled degraded lane fallback");
Require(selector.Select([new(laneKey,default)],unscored,campKey).Key==campKey,"all-unscored decision keeps incumbent");
var tiedDiagnostics=new OptionAssessment[choices.Length];var tiedChoice=selector.Select(choices,tiedDiagnostics,campKey);
Require(tiedChoice.Key==campKey&&tiedChoice.KindTieCount==2&&tiedDiagnostics.Any(x=>x.CrossKindTie),"cross-kind tie recorded and resolved incumbent-first");
Combatant[] partialActors=[fighters[0],fighters[1] with {Dps=Known(10)},fighters[1] with {Handle=3,Dps=default}];
var partial=Fields.At(Vector3.Zero,2,partialActors,2,100);
Require(partial.ExpectedDamage.TryValue(out float knownDamage)&&knownDamage==20&&partial.KnownThreats==1&&partial.UnknownThreats==1,"known damage preserved alongside unknown admitted contributors");
Require(partial.ExpectedDamage.Status==EstimateStatus.Estimated&&partial.ExpectedDamage.Source==SourceId.Assessment&&partial.NearestUnknownThreatReach.TryValue(out float missingReach)&&missingReach==100,"partial field carries derived provenance and nearest unknown reach");
var beforeLate=memory.Entries[0];Require(!memory.Observe(10,100,20,LifeWitness.PublicDeath,witnessLife:0)&&memory.Entries[0]==beforeLate,"old-pawn death cannot overwrite current life");
Require(!memory.Observe(10,102,20,LifeWitness.PublicDeath,witnessLife:0)&&memory.Entries[0]==beforeLate,"same-handle stale-life receipt rejected");
var timed=new Belief();timed.Capture(new(10,own,new[]{remote with {EvidenceAt=9.8f}},"timed"),1,default).TryEntities(1,out var timedFacts);
Require(MathF.Abs(timedFacts[0].Position.Age-.2f)<.0001f,"copied belief preserves evidence age");
timed.Capture(new(10,own,new[]{remote with {EvidenceAt=11}},"future"),2,default).TryEntities(2,out timedFacts);
Require(!timedFacts[0].Position.HasValue,"future target timestamp never becomes fresh pose");
Combatant[] uncertainRange=[new(2,3,PositionEstimate.From(Vector3.Zero,SourceId.Admission),Known(100),Known(20),Estimate.From(100,SourceId.Admission,50,age:10),Known(1),Known(1))];
var ranged=Fields.At(new(120,0,0),2,uncertainRange,2,10);
Require(ranged.ExpectedDamage.HasValue&&ranged.ExpectedDamage.Spread>0&&ranged.ExpectedDamage.Age==10,"uncertain range cannot become certain zero damage or fresh age");
var runner=new ActivityRunner();var activity=new FakeActivity(ActivityKind.LanePresence,Channel.Move|Channel.Fire);var second=new FakeActivity(ActivityKind.RetreatHeal,Channel.Move|Channel.Ability);
var context=new ActivityContext(1,1,1,0,default,Channel.None);runner.Select(activity,laneKey,context,Channel.None);runner.Tick(context,Channel.None);
Require(activity.Enters==1&&activity.LastGranted.HasFlag(Channel.Fire),"activity enters and claims channels");
runner.Select(second,new(ActivityKind.RetreatHeal,0,0),context,Channel.Melee);runner.Tick(context,Channel.Melee);
Require(activity.Exits==1&&second.LastGranted.HasFlag(Channel.Move)&&!second.LastGranted.HasFlag(Channel.Ability),"switch releases compatible channels while atomic weapon mechanism defers incompatible channel only");
runner.Tick(context,Channel.None);Require(second.LastGranted.HasFlag(Channel.Ability),"native completion releases latched channel");
runner.Viability(context,Channel.None);Require(runner.Running,"low viability does not forcibly exit");
runner.Yield(context);Require(!runner.Running&&second.Exits==1,"yield runs exit and clears ownership");
var switchingPrior=new SwitchingPrior(UncertainPolicy.Pessimistic,2,1,0);
var challenger=UtilityScoring.Score([],[],100,campKey,laneKey,default,switchingPrior);
Require(challenger.TryValue(out float challenge)&&challenge==98&&challenger.Status==EstimateStatus.Estimated,"unknown switching cost uses a declared defeasible prior");
Require(selector.Select([new(laneKey,Known(0)),new(campKey,challenger)],new OptionAssessment[2],laneKey).Key==campKey,"better challenger defeats unknown commitment cost");
var switchingResolution=UtilityScoring.ResolveSwitchingCost(default,switchingPrior);
Require(switchingResolution.UsedPrior&&switchingResolution.Policy==UncertainPolicy.Pessimistic&&switchingResolution.Cost.Source==SourceId.DeveloperPrior,"switching prior policy and source available to trace");
var futureGraph=new TravelGraph([new(0,"a","f",Vector3.Zero,"f"),new(1,"b","f",new(100,0,0),"f"),new(2,"c","f",new(200,0,0),"f")],2);
for(int t=10;t<=60;t+=10)futureGraph.SampleIdle(t,t,false,new LongDirectSampler());
Require(futureGraph.Distance(0,2,25).Source!=SourceId.NativeRouteSample,"mixed-age multi-hop path cannot expose a future edge through its oldest timestamp");
Require(futureGraph.Distance(0,1,5).Source!=SourceId.NativeRouteSample,"rewound query never consumes a future sampled edge");
foreach(var call in Enum.GetValues<ActivityCall>())
{
    var broken=new ThrowActivity(call);var guarded=new ActivityRunner(new ThrowFaultSink());
    guarded.Select(broken,laneKey,context,Channel.None);
    if(call==ActivityCall.Tick)Require(guarded.Tick(context,Channel.None).Kind==OutcomeKind.Failed,"tick exception becomes typed failure");
    else if(call==ActivityCall.Viability)guarded.Viability(context,Channel.None);
    else if(call==ActivityCall.Exit)guarded.Yield(context);
    Require(guarded.FaultCount==1&&guarded.LostFaultRecords==1&&!guarded.Running,"activity and sink exceptions contained, channels released");
}
var proposals=new Vector3[8];Require(PositionAttractors.Ring(Vector3.Zero,100,proposals)==8,"bounded8-point proposal ring");
var positionCandidates=new PositionCandidate[8];var positionTrace=new PositionScore[8];
for(int i=0;i<8;i++)positionCandidates[i]=new(i,PositionEstimate.From(proposals[i],SourceId.Admission),true,new(Known(0),Known(1)),PositionAttractors.NearWave(proposals[i],PositionEstimate.From(Vector3.Zero,SourceId.Admission),100,1),Known(0));
var positionWeights=new PositionWeights(1,1,1,.01f,.1f);var unknownDamage=new UnknownContributionPrior(UncertainPolicy.Neutral,20,10,0);var unknownSupport=new UnknownContributionPrior(UncertainPolicy.Neutral,0,1,2);
Require(PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport).Id==0,"near-wave attractor favors wave center without hard boundary");
positionCandidates[0]=positionCandidates[0] with {Fields=new(Known(50),Known(1))};
Require(PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport).Id!=0,"large physical damage cost defeats wave attractor");
positionCandidates[0]=positionCandidates[0] with {Fields=new(Known(0),Known(1),UnknownThreats:2)};
PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport);
Require(positionTrace[0].UsedPrior&&positionTrace[0].DamageTerm==-20,"unknown admitted contributors resolved by declared physical contribution prior");
positionCandidates[0]=positionCandidates[0] with {NativeSnapConfirmed=false};PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport);
Require(positionTrace[0].Reason==PositionReason.SnapUnready&&!positionTrace[0].Score.HasValue,"unsnapped proposal never masquerades as a usable goal");
for(int i=0;i<8;i++)positionCandidates[i]=positionCandidates[i] with {NativeSnapConfirmed=true,Fields=new(Known(0),Known(1)),Attractor=Known(i==1?1.05f:1)};
Require(PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport,0).KeptIncumbent,"small position improvement absorbed by finite hysteresis");
positionCandidates[1]=positionCandidates[1] with {Attractor=Known(10)};
Require(PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport,0).Id==1,"large improvement defeats positional hysteresis");
var budgetSpec=new ParameterSpec(1,ParamKind.Budget,ParamTiming.FrozenAtEnter,ParamUnit.HealthDamage,2);
var liveSpec=new ParameterSpec(2,ParamKind.Stateless,ParamTiming.Live,ParamUnit.WorldUnits,0);
var elapsedSpec=new ParameterSpec(3,ParamKind.Elapsed,ParamTiming.FrozenAtEnter,ParamUnit.Seconds,1);
var model=new LinearParameterModel(budgetSpec,10,0,0,0);var inputs=new ParameterInputs();var preview=model.Evaluate(in inputs);var parameters=new ParameterState(receiptCapacity:2);
Require(parameters.Enter(5,100,10,[new(budgetSpec,preview),new(liveSpec,Known(200)),new(elapsedSpec,Known(3))]),"all three parameter kinds enter with declared timing and units");
Require(parameters.TryRead(1,10,out var reading)&&reading.Value==preview,"L3 preview and committed value use same model");
Require(!parameters.UpdateLive(1,Known(1000),11)&&parameters.UpdateLive(2,Known(300),11),"frozen-at-enter stable, live parameter refreshed");
var receipt=new AppliedDamageReceipt(1,5,100,Known(12),DamageAttribution.UniqueCompatible);
Require(parameters.Consume(receipt)==ReceiptStatus.Accepted&&parameters.Consume(receipt)==ReceiptStatus.Duplicate,"applied damage budget consumed once per compatible event");
parameters.TryRead(1,11,out reading);Require(reading.Spent.TryValue(out float consumed)&&consumed==12&&reading.OverrunCost.TryValue(out float penalty)&&penalty==4&&reading.SuggestRethink,"damage exhaustion creates growing cost and rethink, never an exit outcome");
Require(parameters.Consume(receipt with {ReceiptId=2,Attribution=DamageAttribution.Ambiguous})==ReceiptStatus.Ambiguous&&parameters.Consume(receipt with {ReceiptId=2,BudgetEpoch=4})==ReceiptStatus.WrongEpochOrVictim,"ambiguous and wrong-epoch outcomes cannot spend current budget");
parameters.TryRead(3,15,out reading);Require(reading.OverrunCost.TryValue(out float elapsedCost)&&elapsedCost==2,"elapsed limit also yields a soft overrun cost");
parameters.Consume(receipt with {ReceiptId=2});Require(parameters.Consume(receipt with {ReceiptId=3})==ReceiptStatus.CapacityExhausted,"bounded receipt store cannot silently forget dedup identities");
parameters.TryRead(1,16,out reading);Require(!reading.Spent.HasValue&&!reading.OverrunCost.HasValue&&parameters.LostReceipts==1,"receipt capacity loss leaves budget uncertainty explicit");
Require(parameters.TryRead(2,16,out reading)&&reading.Value.TryValue(out float liveValue)&&liveValue==300,"live standoff independent of budget accumulation");
Require(LeashParameterSpecs.Standoff.Timing==ParamTiming.Live&&LeashParameterSpecs.StepForwardDepth.Timing==ParamTiming.Live&&LeashParameterSpecs.Aggression.Timing==ParamTiming.Live&&LeashParameterSpecs.DamageBudget(2).Timing==ParamTiming.FrozenAtEnter,"named leash parameters declare live versus committed timing");
foreach(var terminal in new[]{OutcomeKind.Abandoned,OutcomeKind.Interrupted})
{
    var terminalActivity=new TerminalActivity(terminal);var terminalRunner=new ActivityRunner();terminalRunner.Select(terminalActivity,laneKey,context,Channel.None);terminalRunner.Tick(context,Channel.None);
    Require(!terminalRunner.Running&&terminalActivity.Exits==1,"abandoned/interrupted are explicit terminal cleanup, not silent running");
}
var unavailableOptions=new[]{new ScoredOption(campKey,Estimate.Missing(EstimateStatus.Unavailable))};
var viableFallback=selector.Select(unavailableOptions,new OptionAssessment[1],campKey);
Require(viableFallback.Key==laneKey&&viableFallback.Degraded,"mechanically unavailable incumbent cannot be resurrected by fallback");
var invalidLane=new[]{new ScoredOption(laneKey,Estimate.Missing(EstimateStatus.Unavailable)),new ScoredOption(campKey,default)};
Require(selector.Select(invalidLane,new OptionAssessment[2],laneKey).Key==campKey,"fallback also respects an unavailable default lane");
var getter=new GetterActivity();var getterRunner=new ActivityRunner();getterRunner.Select(getter,laneKey,context,Channel.None);
Require(getterRunner.FaultCount==1&&!getterRunner.Running&&getter.Exits==1,"throwing capability getter contained inside context preparation");
var leashLane=new LaneGeometry(4,2,[Vector3.Zero,new Vector3(1000,0,0)],"synthetic leash lane");
var behindReference=PositionAttractors.BehindFront(leashLane,2,Known(500),Known(100));
var aheadValue=PositionAttractors.NearWave(new(600,0,0),behindReference,100,1);var behindValue=PositionAttractors.NearWave(new(400,0,0),behindReference,100,1);
Require(behindReference.Value.X==400&&aheadValue.TryValue(out float aheadAttractor)&&behindValue.TryValue(out float behindAttractor)&&behindAttractor>aheadAttractor,"behind-front reference makes ahead worse than behind without a hard wall");
var ownSide3=PositionAttractors.BehindFront(leashLane,3,Known(500),Known(100));Require(ownSide3.Value.X==600,"behind-front reverses correctly for team3");
Require(PositionAttractors.LaneCandidates(leashLane,2,Known(500),new(900,0,0),100,proposals)==8&&proposals[0].X==900&&proposals.Any(p=>p.X<=200),"candidates include current position and lane retreat beyond one ring radius");
for(int i=0;i<positionCandidates.Length;i++)positionCandidates[i]=positionCandidates[i] with {NativeSnapConfirmed=false};
var holdChoice=PositionalScorer.Choose(positionCandidates,positionTrace,positionWeights,unknownDamage,unknownSupport,currentPosition:PositionEstimate.From(new(50,0,0),SourceId.OwnNative));
Require(holdChoice.HasChoice&&holdChoice.Degraded&&holdChoice.HoldOnly&&!holdChoice.Score.HasValue&&holdChoice.Point.Value.X==50,"all-unscored positions request labelled current hold, never an unsnapped route");
var uncertainPoint=new PositionCandidate(1,PositionEstimate.From(Vector3.Zero,SourceId.Admission),true,new(Estimate.From(10,SourceId.Assessment,100),Known(1)),Known(0),Known(0));
var uncertainScores=new PositionScore[1];PositionalScorer.Choose([uncertainPoint],uncertainScores,new(1,0,0,.01f,0),unknownDamage,unknownSupport);
Require(uncertainScores[0].Score.TryValue(out float uncertainValue)&&uncertainValue==-10&&uncertainScores[0].Score.Spread==100,"positional score retains field uncertainty instead of precise center only");
var badWeights=PositionalScorer.Choose([uncertainPoint],uncertainScores,new(float.NaN,0,0,.01f,0),unknownDamage,unknownSupport);
Require(badWeights.Status==EstimateStatus.Unavailable&&badWeights.Cause==PositionReason.InvalidConfiguration&&badWeights.HoldOnly,"invalid configuration is not misreported as postponed budget work");
var unknownPosition=PositionalScorer.Choose([uncertainPoint with {Fields=default}],uncertainScores,positionWeights,unknownDamage,unknownSupport);
Require(unknownPosition.HasChoice&&!unknownPosition.HoldOnly&&uncertainScores[0].UsedPrior,"missing aggregate field uses declared prior instead of freezing");
var noFrontProposals=new Vector3[8];
Require(PositionAttractors.LaneCandidates(leashLane,2,default,new(500,0,0),100,noFrontProposals)==8,"missing friendly front still generates current/lane retreat/lateral proposals");
var noFrontCandidates=new PositionCandidate[8];
Combatant[] earlyEnemy=[new(99,3,PositionEstimate.From(new(600,0,0),SourceId.Admission),Known(100),Known(20),Known(200),Known(1),Known(1))];
for(int i=0;i<8;i++)noFrontCandidates[i]=new(i,PositionEstimate.From(noFrontProposals[i],SourceId.Admission),true,Fields.At(noFrontProposals[i],2,earlyEnemy,1,100),default,Known(0));
var earlyChoice=PositionalScorer.Choose(noFrontCandidates,new PositionScore[8],new(1,0,0,.01f,0),unknownDamage,unknownSupport,currentPosition:PositionEstimate.From(new(500,0,0),SourceId.OwnNative));
Require(earlyChoice.HasChoice&&!earlyChoice.HoldOnly&&earlyChoice.Point.Value.X<500,"unknown friendly front plus admitted enemy chooses own-side retreat, never frozen hold");
var ambiguousBudget=new ParameterState();ambiguousBudget.Enter(1,10,0,[new(budgetSpec,Known(10))]);
ambiguousBudget.Consume(new(1,1,10,Known(12),DamageAttribution.Ambiguous));ambiguousBudget.TryRead(1,1,out var ambiguousReading);
Require(!ambiguousReading.Spent.HasValue&&!ambiguousReading.OverrunCost.HasValue&&!ambiguousReading.SpendComplete&&ambiguousReading.ConfirmedSpendLowerBound.TryValue(out float lower)&&lower==0,"ambiguous applied receipt preserves confirmed lower bound without false completeness");
Require(!parameters.UpdateLive(2,Known(-50),17)&&parameters.TryRead(2,17,out reading)&&!reading.Value.HasValue,"negative live standoff becomes unknown, not usable geometry");
parameters.UpdateLive(2,Known(300),18);
var leashScene=new LeashScene(){Actor=1,Tick=1,Alive=true,Self=PositionEstimate.From(new(200,0,0),SourceId.OwnNative),Health=Known(100),MaximumHealth=Known(100),WeaponDamage=Known(20),Threat=Known(0),TargetWeights=new(1,1,2,10,0),
    LanePoint=new(true,0,PositionEstimate.From(new(300,0,0),SourceId.Assessment),Known(1),false,EstimateStatus.Estimated),
    TowerPoint=new(true,1,PositionEstimate.From(new(400,0,0),SourceId.Assessment),Known(1),false,EstimateStatus.Estimated),
    RetreatPoint=new(true,2,PositionEstimate.From(Vector3.Zero,SourceId.Assessment),Known(1),false,EstimateStatus.Estimated)};
LeashTarget[] leashTargets=[new(10,LeashTargetClass.Minion,PositionEstimate.From(new(350,0,0),SourceId.Admission),Known(10),1,true,default,Alive:true),new(11,LeashTargetClass.Hero,PositionEstimate.From(new(500,0,0),SourceId.Admission),Known(100),1,true,default,Alive:true),new(12,LeashTargetClass.Tower,PositionEstimate.From(new(600,0,0),SourceId.Admission),Known(1000),1,true,Known(1),Alive:true)];
using var targetProfileDoc=System.Text.Json.JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json"));
leashScene.TargetUtility=TargetUtilityProfile.Read(targetProfileDoc.RootElement.GetProperty("targetUtility"));
leashScene.SetTargets(leashTargets);
LinearParameterModel[] leashModels=[new(LeashParameterSpecs.Standoff,100,0,0,0),new(LeashParameterSpecs.StepForwardDepth,50,0,0,0),new(LeashParameterSpecs.Aggression,1,0,0,0),new(LeashParameterSpecs.DamageBudget(2),10,0,0,0)];
var leashPort=new LeashExecutionPort(leashScene,leashModels);var leashRunner=new ActivityRunner();var laneActivity=new LanePresence(leashPort);
leashRunner.Select(laneActivity,laneKey,context,Channel.None);leashRunner.Tick(context,Channel.None);
Require(leashPort.Command.Target==10&&leashPort.Command.FireRequested&&leashPort.Command.MoveRequested,"lane activity favors admitted last hit and emits movement/fire intent through granted channels");
leashScene.TargetWeights=new(1,1,100,10,0);leashRunner.Tick(context,Channel.None);Require(leashPort.Command.Target==11,"lane target choice also supports hero harass");
leashScene.TargetWeights=leashScene.TargetWeights with {Tower=10};
leashRunner.Select(new PressureStructure(leashPort),new(ActivityKind.PressureStructure,12,0),context,Channel.None);leashRunner.Tick(context,Channel.None);
Require(leashPort.Command.Target==12,"pressure activity targets tower through same execution port");
leashPort.Parameters.Consume(new(1,leashPort.Command.Epoch,1,Known(20),DamageAttribution.UniqueCompatible));leashRunner.Tick(context,Channel.None);
Require(leashRunner.Running&&leashPort.OverBudgetCost.TryValue(out float leashCost)&&leashCost==20,"structure damage-budget overrun remains continuation cost, not activity exit");
leashRunner.Select(new RetreatHeal(leashPort),new(ActivityKind.RetreatHeal,0,0),context,Channel.None);leashRunner.Tick(context,Channel.None);
Require(leashPort.Command.MoveRequested&&!leashPort.Command.FireRequested&&leashPort.Command.Face.Value.X>leashScene.Self.Value.X,"retreat moves toward own safety while facing admitted threat, no attack");
Require(Enum.GetValues<ActivityKind>().Count(LeashingScope.Generated)==3&&LeashingScope.Exclusion(ActivityKind.MidBoss).Contains("scope"),"only three USER-confirmed activities generated; other kinds explicitly scoped out");
using var personaDoc=System.Text.Json.JsonDocument.Parse(File.ReadAllText("config/personas/leash-cautious.json"));
using var motorJson=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(personaDoc.RootElement.GetProperty("motor").GetRawText()));var motorProfile=MotorProfile.Read(motorJson);var motor=new CoupledMotor(motorProfile,1);
var motorFrame=new MotorFrame(1,10,1,1,.015625f,new(200,0,0),new(200,0,0),0,0,PositionEstimate.From(Vector3.Zero,SourceId.Assessment),PositionEstimate.From(new(500,0,0),SourceId.Admission),true,true);
var reaction=motor.Apply(motorFrame);Require(!reaction.ReactionReady&&reaction.Forward<0,"motor reaction delay independent of backpedal movement");
var aimed=motor.Apply(motorFrame with {Now=2,Tick=65});Require(aimed.ReactionReady&&aimed.AimAligned&&aimed.Forward<0,"coupled motor uses native alignment and preserves retreat relative to view");
var turn=motor.Apply(motorFrame with {Now=2.01f,Focus=11,Face=PositionEstimate.From(new(200,500,0),SourceId.Admission)});Require(!turn.ReactionReady,"new target reacquires with reaction latency");
var leaseFire=new FiringLease(1,10,5,Vector3.Zero,Vector3.One,true,true,true);
Require(leaseFire.Allows(1,10,5,Vector3.Zero,Vector3.One)&&!leaseFire.Allows(1,10,6,Vector3.Zero,Vector3.One)&&!leaseFire.Allows(1,10,5,Vector3.One,Vector3.One),"firing proof binds current tick and full query origin/endpoint");
var fireIntent=new ScalarCommandIntent(5,7,true,1,0,0,0,0,3,1,1,CurrentFireOnly:true);
Require(fireIntent.Fresh(6)&&fireIntent.Buttons1At(5)==3&&fireIntent.Buttons1At(6)==2&&fireIntent.Buttons2At(6)==0,"movement TTL cannot extend primary-fire authority");
var fireBudget=new SharedTraceBudget();fireBudget.BeginTick(1,new uint[]{1,2,3,4,5,6});for(uint a=1;a<=6;a++)while(fireBudget.Spend(a,"leash-plan",1)){}
Require(Enumerable.Range(1,6).All(a=>fireBudget.Spend((uint)a,"leash-firing",1)),"all six actors retain a dedicated firing trace after planning exhausts its own quota");
var unavailableRoute=PositionalScorer.Choose([uncertainPoint with {Travel=Estimate.Missing(EstimateStatus.Unavailable)}],uncertainScores,positionWeights,unknownDamage,unknownSupport);
Require(unavailableRoute.HoldOnly&&!uncertainScores[0].Score.HasValue&&uncertainScores[0].Reason==PositionReason.MechanicallyUnavailable,"mechanically unavailable route cannot acquire unknown travel prior");
Require(PositionAttractors.BehindFront(leashLane,2,Estimate.From(500,SourceId.Admission,100),Known(100)).Precision==100,"behind-front reference preserves friendly-front spread");
leashScene.Tick=1;leashRunner.Select(laneActivity,laneKey,context,Channel.None);leashRunner.Tick(context,Channel.None);
leashRunner.Tick(context with {Tick=2},Channel.None);Require(!leashPort.Command.FireRequested&&leashPort.Command.Tick==0&&!leashPort.TargetChoice.HasTarget,"deferred stale scene clears target/fire intent");
leashScene.TargetWeights=new(0,0,5,0,0);leashScene.Aggression=Known(1);leashScene.Threat=Known(0);
leashScene.SetTargets([leashTargets[1] with {RelativeTtk=Known(100)}]);var badTrade=LeashTargetSelection.Choose(leashScene,ActivityKind.LanePresence);
leashScene.SetTargets([leashTargets[1] with {RelativeTtk=Known(.5f)}]);var goodTrade=LeashTargetSelection.Choose(leashScene,ActivityKind.LanePresence);
Require(!badTrade.HasTarget&&badTrade.Score==0&&badTrade.RunnerUpScore<0&&goodTrade.HasTarget&&goodTrade.Score>badTrade.Score,"bad hero trade loses to neutral NoOverride while positive hero utility wins");
Require(goodTrade.Top1.Contribution!=0||goodTrade.Top2.Contribution!=0,"target choice retains top utility terms");
var traceBytes=new byte[256];var traceHeader=new TraceHeader() with {Type=TraceRowType.Context,Tick=12,Actor=42,Valid=3,Goal=new(1,2,3)};
DecisionRowCodec.Write(traceBytes,in traceHeader,7,[1,float.NaN]);
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes)==0x354e4454&&BinaryPrimitives.ReadUInt64LittleEndian(traceBytes.AsSpan(8))==7&&BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(36))==42,"256-byte trace offsets pinned independently");
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(80))==1,"nonfinite feature cannot retain known-valid bit");
var maskHeader=traceHeader with {Valid=uint.MaxValue,Approximate=uint.MaxValue};
DecisionRowCodec.Write(traceBytes,in maskHeader,8,[42]);
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(80))==1&&BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(84))==1,"omitted features cannot retain valid or approximate bits");
DecisionRowCodec.Write(traceBytes,in maskHeader,9,[]);
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(80))==0&&BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(84))==0,"empty feature vector has no known zero slots");
DecisionRowCodec.Write(traceBytes,in maskHeader,10,new float[32]);
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(80))==uint.MaxValue,"all32 supplied features retain the high valid bit");
DecisionRowCodec.Write(traceBytes,in maskHeader,11,[42,float.NaN]);
Require(BinaryPrimitives.ReadUInt32LittleEndian(traceBytes.AsSpan(84))==1,"nonfinite feature cannot retain approximate bit either");
var traceSink=new CollectTraceSink();var traceWriter=new DecisionTraceWriter(traceSink);
bool allTraceRows=true;for(int i=0;i<64;i++)allTraceRows&=traceWriter.Append(traceHeader,[i]);Require(allTraceRows,"bounded native trace copy accepted");
Require(!traceWriter.Append(traceHeader,[65])&&traceWriter.Counters.RowCap==1&&traceWriter.Counters.Queued==64,"per-tick global writer row cap disclosed");
traceWriter.Append(traceHeader with {Tick=13},[1]);traceWriter.Flush();
Require(traceWriter.Counters.Queued==65,"next tick row capacity resets");foreach(var packet in traceSink.Packets)packet.FormatOnWorker();
var resourceRaw=new DiagnosticFrame(1,new[]{own,remote with {VisibleHealth=500,VisibleMaximumHealth=1000,VisibleHealthFraction=.5f,StructureTargetsSelf=true}});
var privateScoped=PerceptionBoundary.Project(resourceRaw,1,new Dictionary<uint,VisibilityEvidence>{{2,new(Visibility.Visible,1,"team-known",PolicyFields.TeamKnown)}},0);
Require(privateScoped.AdmittedEntities[0].VisibleHealth==null&&privateScoped.AdmittedEntities[0].VisibleHealthFraction==null&&privateScoped.AdmittedEntities[0].StructureTargetsSelf==null,"team-known spatial data does not grant health or aggro");
var visibleScoped=PerceptionBoundary.Project(resourceRaw,1,new Dictionary<uint,VisibilityEvidence>{{2,new(Visibility.Visible,1,"seen",PolicyFields.Seen)}},0);
Require(visibleScoped.AdmittedEntities[0].VisibleHealth==null&&visibleScoped.AdmittedEntities[0].VisibleMaximumHealth==null&&visibleScoped.AdmittedEntities[0].VisibleHealthFraction==.5f,"enemy hero admission never grants exact health/max, only quantized fraction producer");
Console.WriteLine($"PASS {checks} shared decision checks; synthetic only, no native queries.");
// Run16: target ranking includes a neutral option without a class ban.
leashScene.Tick=1;leashScene.TargetWeights=new(1,1,1.5f,1.3f,.0002f);
leashScene.TargetUtility=TargetUtilityProfile.Read(System.Text.Json.JsonDocument.Parse(File.ReadAllText("config/personas/leash-aggressive.json")).RootElement.GetProperty("targetUtility"));
leashScene.SetTargets([leashTargets[2] with {Position=PositionEstimate.From(new(2200,0,0),SourceId.PublicMap),Health=default,FriendlyTankProbability=default}]);
var negativeGuardian=LeashTargetSelection.Choose(leashScene,ActivityKind.LanePresence);
Require(!negativeGuardian.HasTarget&&negativeGuardian.Score==0&&negativeGuardian.RunnerUpTarget==12&&negativeGuardian.RunnerUpScore<0,"map-known negative Guardian loses to native-free0 with retained negative runner-up");
leashScene.TargetWeights=leashScene.TargetWeights with {Tower=100};
var positiveGuardian=LeashTargetSelection.Choose(leashScene,ActivityKind.PressureStructure);
Require(positiveGuardian.HasTarget&&positiveGuardian.Target.Handle==12&&positiveGuardian.RunnerUpTarget==0&&positiveGuardian.RunnerUpScore==0,"positive Guardian can win: NoOverride is soft, not a class ban");
leashScene.TargetUtility=leashScene.TargetUtility with {OtherOutcomeWeight=0,AggressionWeight=0,DamageWeight=0,TowerExposureWeight=0,RelativeTtkWeight=0};
leashScene.TargetWeights=new(0,0,0,0,0);
Require(!LeashTargetSelection.Choose(leashScene,ActivityKind.LanePresence).HasTarget,"exact utility0 tie preserves native freedom");
leashScene.SetTargets([]);var emptyTargetChoice=LeashTargetSelection.Choose(leashScene,ActivityKind.LanePresence);
Require(!emptyTargetChoice.HasTarget&&emptyTargetChoice.Score==0&&emptyTargetChoice.RunnerUpScore==null,"empty target set has no invented runner-up");
var targetRefreshBudget=new SharedTraceBudget();targetRefreshBudget.BeginTick(1,new uint[]{1,2,3,4,5,6});
for(uint actor=1;actor<=6;actor++){
 while(targetRefreshBudget.Spend(actor,"leash-plan",1)){}
 Require(targetRefreshBudget.Spend(actor,"native-aim-utility-target",1),"fresh native target checks retain their own registered share after plan exhaustion");
}
Require(targetRefreshBudget.GlobalUsed<=96,"new target consumer preserves global trace ceiling");
var ownSeen=new ObservedEntity(99,3,new(200,0,0),"Trooper",Alive:true,Fields:PolicyFields.Seen|PolicyField.SelfLineOfFire,SelfLineOfFire:true,Observer:1,EvidenceAt:5){VisibleHealth=10};
Require(CurrentShotAdmission.Own(ownSeen,1,5),"exact-current own LOS and scoped resources allow modeled shot");
Require(!CurrentShotAdmission.Own(ownSeen,2,5)&&!CurrentShotAdmission.Own(ownSeen,1,6),"other observer and prior tick cannot supply a current own shot");
Require(!CurrentShotAdmission.Own(ownSeen with {Fields=PolicyFields.MapPublic},1,5)&&!CurrentShotAdmission.Own(ownSeen with {SelfLineOfFire=false},1,5),"map knowledge and an uncleared LOS cannot supply shot opportunity");
Require(SightRules.Line(float.NaN,false,SightHit.None)==Visibility.Unknown&&SightRules.Line(1,true,SightHit.None)==Visibility.Hidden,"invalid physics and start-solid never admit visible enemies");
Require(SightRules.Line(.9999f,false,SightHit.Other)==Visibility.Hidden&&SightRules.Line(.3f,false,SightHit.Target)==Visibility.Visible,"near-end wall remains blocking; exact target hit is visible");
Require(AimGeometry.TryBodyCenter(new(10,20,30),Vector3.Zero,2,new(-10,-10,0),new(10,10,80),out var bodyPoint)&&bodyPoint==new Vector3(10,20,110),"producer endpoint uses scaled body centre above feet");
Require(!AimGeometry.TryBodyCenter(Vector3.Zero,Vector3.Zero,float.NaN,Vector3.Zero,Vector3.One,out _),"missing body scale yields unknown geometry, not a fabricated endpoint");
Console.WriteLine("PASS run16 neutral targeting, fresh own shot admission, bounded native target share and body/trace geometry.");

var producerRaw=new DiagnosticFrame(5,new[]{new ObservedEntity(1,2,Vector3.Zero,"Self",Alive:true),ownSeen with {Dormant=false,Lane=4},ownSeen with {Handle=100,Kind="EnemyHero",VisibleHealth=null,VisibleHealthFraction=.5f}});
var producerEvidence=new Dictionary<uint,VisibilityEvidence>{
 [99]=new(Visibility.Visible,5,"self-LOS fixture",PolicyFields.Seen|PolicyField.SelfLineOfFire,1,true),
 [100]=new(Visibility.Visible,5,"self-LOS fixture",PolicyFields.Seen|PolicyField.SelfLineOfFire,1,true)};
var producerFrame=PerceptionBoundary.Project(producerRaw,1,producerEvidence,0);var producerBelief=new Belief();
var producerLease=producerBelief.Capture(producerFrame,320,default);Require(producerLease.TryEntities(320,out var producerFacts),"producer consumes current actor belief lease");
LeashTarget? producedTrooper=null,producedHero=null;
foreach(ref readonly var fact in producerFacts){var candidate=LeashTargetProducer.Create(fact,2,new(new(true,true),new(true,true)),320);if(fact.Handle==99)producedTrooper=candidate;else producedHero=candidate;}
Require(producedTrooper is{Class:LeashTargetClass.Minion,InPrimaryRange:true,Alive:true}&&producedTrooper.Value.Health.HasValue,"admitted self-seen in-range trooper enters combat targets independently of wave/rail classifier");
Require(producedHero is{Class:LeashTargetClass.Hero,InPrimaryRange:true,Alive:true}&&!producedHero.Value.Health.HasValue,"admitted self-seen hero enters targets without inventing exact private HP");
var hiddenProducerFrame=PerceptionBoundary.Project(producerRaw,1,new Dictionary<uint,VisibilityEvidence>{[99]=producerEvidence[99] with {State=Visibility.Hidden},[100]=producerEvidence[100] with {State=Visibility.Unknown}},0);
Require(hiddenProducerFrame.AdmittedEntities.Count==0,"blocked or unknown raw enemies cannot enter producer by candidate identity");
var productiveShots=producerFrame.AdmittedEntities.Select(e=>new MetaBot.Decision.Positioning.PositionShot(e.Handle,e.Position,e.VisibleHealth is{} hp?Known(hp):default,CurrentShotAdmission.Own(e,1,5))).ToArray();
var productiveProfile=new MetaBot.Decision.Positioning.PositionNetProfile(3,.035f,320,50,.25f,50,5,30,32,.5f,100,64,30,4,2);
var productive=MetaBot.Decision.Positioning.PositionNetValue.Score(Vector3.Zero,Vector3.Zero,productiveShots,1000,80,Known(0),0,productiveProfile);
Require(productive.ShotAvailable&&productive.Outgoing>0,"full scoped admission-to-position-shot pipeline can exercise outgoing value");
Console.WriteLine("PASS run16 scoped hero/trooper producer and positive outgoing opportunity; hidden/unknown rejection preserved.");

Console.WriteLine($"PASS {checks} total decision checks including run16.");

sealed class FakeSampler:ILegSampler
{
 public int Calls;public float Longest;
 public LegSample Sample(Vector3 a,Vector3 b,int tick){Calls++;float d=Vector3.Distance(a,b);Longest=MathF.Max(Longest,d);return new(LegStatus.Complete,d,a,b);}
}

sealed class FailedSampler:ILegSampler
{
 public LegSample Sample(Vector3 a,Vector3 b,int tick)=>new(LegStatus.Complete,Vector3.Distance(a,b),a,b+new Vector3(100,0,0));
}

sealed class FakeActivity(ActivityKind kind,Channel channels):IActivity
{
 public ActivityKind Kind=>kind;public Channel Channels=>channels;public int Enters,Exits;public Channel LastGranted;
 public void Enter(in ActivityContext context){Enters++;LastGranted=context.Granted;}
 public ActivityOutcome Tick(in ActivityContext context){LastGranted=context.Granted;return new(OutcomeKind.Running);}
 public Estimate Viability(in ActivityContext context)=>Estimate.From(0,SourceId.Assessment);
 public void Exit(in ActivityContext context,ExitReason reason){Exits++;}
}

sealed class ThrowFaultSink:IActivityFaultSink { public bool TryRecord(in ActivityFault fault)=>throw new IOException(); }
sealed class ThrowActivity(ActivityCall call):IActivity
{
 public ActivityKind Kind=>ActivityKind.LanePresence;public Channel Channels=>Channel.Move;
 public void Enter(in ActivityContext c){if(call==ActivityCall.Enter)throw new InvalidOperationException();}
 public ActivityOutcome Tick(in ActivityContext c)=>call==ActivityCall.Tick?throw new ArgumentException():new(OutcomeKind.Running);
 public Estimate Viability(in ActivityContext c)=>call==ActivityCall.Viability?throw new NullReferenceException():default;
 public void Exit(in ActivityContext c,ExitReason r){if(call==ActivityCall.Exit)throw new OverflowException();}
}

sealed class LongDirectSampler:ILegSampler
{
 public LegSample Sample(Vector3 a,Vector3 b,int tick){float d=Vector3.Distance(a,b);return new(LegStatus.Complete,d>150?d*10:d,a,b);}
}

sealed class TerminalActivity(OutcomeKind outcome):IActivity
{
 public ActivityKind Kind=>ActivityKind.LanePresence;public Channel Channels=>Channel.Move;public int Exits;
 public void Enter(in ActivityContext c){}public ActivityOutcome Tick(in ActivityContext c)=>new(outcome);
 public Estimate Viability(in ActivityContext c)=>default;public void Exit(in ActivityContext c,ExitReason r){Exits++;}
}
sealed class GetterActivity:IActivity
{
 public ActivityKind Kind=>ActivityKind.LanePresence;public Channel Channels=>throw new InvalidOperationException();public int Exits;
 public void Enter(in ActivityContext c){}public ActivityOutcome Tick(in ActivityContext c)=>new(OutcomeKind.Running);
 public Estimate Viability(in ActivityContext c)=>default;public void Exit(in ActivityContext c,ExitReason r){Exits++;}
}

sealed class CollectTraceSink:ITraceBatchSink
{
 public readonly List<DecisionTracePacket> Packets=[];
 public bool TrySend(in DecisionTracePacket packet){Packets.Add(packet);return true;}
}
