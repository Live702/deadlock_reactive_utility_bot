using System.Reflection;
using Bot.Utility.ValveReplica;
using Xunit;
// Offline replay harness (n1 14:1x): recorded frames -> replica rows in the comparator's shape, scored like the live shadow.
public class ValveReplayTests
{
 static List<ValveReplayFrame> Fixture()
 {
  using var s=typeof(ValveReplayTests).Assembly.GetManifestResourceStream("Fixture.ReplayFrames")!;using var r=new StreamReader(s);
  return r.ReadToEnd().Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(ValveReplay.ParseFrame).ToList();
 }
 static List<ValveReplayRow> Rows()=>ValveReplay.Run(Fixture(),ValveDifficulty.Medium).ToList();
 [Fact]public void OneRowPerFrameInOrder()
 {var r=Rows();Assert.Equal(6,r.Count);Assert.Equal(new[]{100,164,228,292,356,420},r.Select(x=>x.Tick));Assert.All(r,x=>Assert.True(x.Replay&&x.ObserveOnly&&x.Commands==0));}
 [Fact]public void ReselectionUsesTheLiveRule()
 {
  var r=Rows();
  Assert.True(r[0].Reselect);     // first observation of the life
  Assert.False(r[1].Reselect);    // same schedule, task advanced: mid-leg
  Assert.True(r[2].Reselect);     // schedule changed
  Assert.False(r[3].Reselect);    // FORCED_GO: excluded, never scored
  Assert.False(r[4].Reselect);    // dead, no schedule
  Assert.True(r[5].Reselect);Assert.Equal(2u,r[5].Life);   // respawn: a new life
 }
 [Fact]public void ScoredFieldsArePresentOnlyAtReselections()
 {
  foreach(var x in Rows()){Assert.Equal(x.Reselect,x.ReplicaSchedule is not null);Assert.Equal(x.Reselect,x.ReplicaScheduleAssumed is not null);Assert.NotNull(x.ReplicaScheduleThink);}
 }
 [Fact]public void ForcedGoIsExcludedAsNotValvesChoice()
 {var f=Rows()[3];Assert.True(f.Excluded);Assert.Equal("NotValveChoice:SCHED_FORCED_GO",f.ExcludedReason);Assert.Null(ValveReplay.ToScoreRow(f).NativeSchedule);}
 [Fact]public void TheReplicaRetreatsAt15PercentHealth()
 {
  // LITERAL AUDIT (n2 17:39): at 15 % with flag F unread, Valve's threshold is 20 (F set) or 15 (F clear), so WHETHER it
  // retreats is Unknown in STRICT (no hidden "20"); ASSUMED takes the declared threshold 20 and retreats.
  var r=Rows()[2];Assert.False(r.ReplicaRetreat);Assert.StartsWith("RetreatUnknown",r.ReplicaRetreatReason);
  Assert.StartsWith("SCHED_BOT_RETREAT",r.ReplicaScheduleAssumed);
 }
 [Fact]public void TheScoreCountsOnlyValveChosenReselections()
 {
  var s=ValveShadowScore.Score(Rows().Select(ValveReplay.ToScoreRow));
  Assert.Equal(6,s.Rows);Assert.Equal(3,s.Assumed.Instants);Assert.Equal(3,s.Strict.Instants);
  Assert.Equal(s.AssumedByNative.Values.Sum(t=>t.Instants),s.Assumed.Instants);Assert.DoesNotContain("SCHED_FORCED_GO",s.AssumedByNative.Keys);
 }
 [Fact]public void ARespawnIntoTheSameScheduleIsNotAReselectionWhenLifeChangesAreNotCounted()
 {
  ValveReplayFrame F(int tick,bool alive,string s)=>new(){Actor=5,Tick=tick,Alive=alive,Health=alive?1000:0,MaxHealth=1000,Schedule=s,Task=0};
  var fs=new[]{F(1,true,"SCHED_BOT_PUSH_LANE"),F(2,false,"SCHED_BOT_IDLE"),F(3,true,"SCHED_BOT_IDLE"),F(4,true,"SCHED_BOT_PUSH_LANE")};
  Assert.False(ValveReplay.Run(fs,ValveDifficulty.Medium).ToList()[2].Reselect);                              // n8 18:23: a respawn does NOT re-select (live rule now)
  var r=ValveReplay.Run(fs,ValveDifficulty.Medium,lifeCountsAsReselect:false).ToList();
  Assert.True(r[1].Reselect);Assert.False(r[2].Reselect);Assert.True(r[3].Reselect);
 }
 [Fact]public void ObservedBrainLaneObjectiveAndAttachStateAreUsedWhenPresent()
 {
  var lanes=new Dictionary<int,System.Numerics.Vector3[]>{[1]=Enumerable.Range(-10,21).Select(i=>new System.Numerics.Vector3(0,i*1000,0)).ToArray(),[6]=Enumerable.Range(-10,21).Select(i=>new System.Numerics.Vector3(6000,i*1000,0)).ToArray()};
  List<object[]> s=[[2,"patron",true,0f,-9500f,0f],[3,"patron",true,0f,9500f,0f],[2,"guardian",true,6000f,-3000f,0f],[3,"guardian",true,6000f,3000f,0f],[2,"guardian",true,0f,-3000f,0f],[3,"guardian",true,0f,3000f,0f]];
  ValveReplayFrame F(int? brainLane,int? objective,int? attach)=>new(){Actor=5,Tick=1,Team=2,Lane=1,BrainLane=brainLane,LaneObjective=objective,ZipAttachState=attach,Alive=true,Health=900,MaxHealth=1000,
   Schedule="SCHED_BOT_PUSH_LANE",Task=0,Position=[6000,-8000,0],Structures=s,Heroes=[]};
  var host=new ValveReplayHost(lanes);
  Assert.Equal("Hosted",ValveReplay.Run([F(6,null,null)],ValveDifficulty.Medium,host).Single().HostNote);   // brain lane 6 overrides the logged lane 1
  Assert.Equal("SCHED_BOT_DEFEND_OBJECTIVE",ValveReplay.Run([F(6,2,null)],ValveDifficulty.Medium,host).Single().ReplicaSchedule);   // Valve's objective 2
  Assert.Equal("SCHED_BOT_ZIPLINING",ValveReplay.Run([F(6,null,3)],ValveDifficulty.Medium,host).Single().ReplicaSchedule);            // attach state 3 = riding
 }
 [Fact]public void ReplayIsDeterministic()
 {
  var a=Rows().Select(ValveReplay.ToLogLine).ToList();var b=Rows().Select(ValveReplay.ToLogLine).ToList();Assert.Equal(a,b);
 }
 [Fact]public void LogLinesUseTheLiveReceiptNameAndFieldNames()
 {
  var line=ValveReplay.ToLogLine(Rows()[0]);
  Assert.StartsWith("N5_NATIVE_BRAIN_OBSERVE {",line);
  foreach(var k in new[]{"\"actor\":","\"life\":","\"tick\":","\"schedule\":","\"task\":","\"enemy\":","\"reselect\":","\"replicaSchedule\":","\"replicaRule\":","\"replicaScheduleAssumed\":","\"replicaRuleAssumed\":","\"replicaScheduleThink\":","\"replicaScheduleAssumedThink\":","\"replay\":true","\"observeOnly\":true"})
   Assert.Contains(k,line);
 }
 [Fact]public void AFrameRoundTripsThroughJson()
 {var f=Fixture()[2];Assert.Equal("SCHED_BOT_RETREAT_WALK",f.Schedule);Assert.Equal(5000f,f.DistanceToHome2D);Assert.Equal(1000f,f.MaxHealth);}
}
// n6: the replay host's DEFEND_BASE runs the GAP 11 dispatcher on enemy heroes + troopers (literal k+1).
public class ValveReplayHostDefendTests
{
 static System.Numerics.Vector3 V(float x,float y)=>new(x,y,0);
 static readonly ValveReplayHero[] H={new(1,2,true,V(100,0)),new(2,2,true,V(200,0)),new(3,2,true,V(300,0)),new(9,3,true,V(0,9000))};
 // n8 18:07 decode (0x81c350): the census is enemy HERO pawns only, alive, 2-D distance < 2000 (strict).
 static ValveReplayHero[] WithThreat=>[..H,new(8,3,true,V(0,1500))];
 [Fact] public void OneHeroThreatDispatchesTwoOfThreeResponders()
 {
  Assert.Equal(new[]{true,true,false},new uint[]{1,2,3}.Select(a=>ValveReplayHost.DefendBase(V(0,0),2,a,WithThreat,null)==true).ToArray());
 }
 [Fact] public void TroopersAloneNeverTriggerDefendBase()
 {
  var t=new[]{new ValveReplayTrooper(3,true,V(0,1500)),new ValveReplayTrooper(3,true,V(0,200))};
  Assert.Equal(new[]{false,false,false},new uint[]{1,2,3}.Select(a=>ValveReplayHost.DefendBase(V(0,0),2,a,H,t)==true).ToArray());
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,0,H,t));
  Assert.Equal(new[]{true,true,false},new uint[]{1,2,3}.Select(a=>ValveReplayHost.DefendBase(V(0,0),2,a,WithThreat,t)==true).ToArray()); // troopers do not raise k
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,H,null));
 }
 [Fact] public void CensusIsAliveAndStrictTwoDimensional2000()
 {
  ValveReplayHero[] At(float y,bool alive=true,float z=0)=>[..H,new(8,3,alive,new(0,y,z))];
  Assert.Equal(true,ValveReplayHost.DefendBase(V(0,0),2,1,At(1999.9f),null));
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,At(2000f),null));                                    // strictly less than 2000
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,At(500f,alive:false),null));                         // dead heroes do not count
  Assert.Equal(true,ValveReplayHost.DefendBase(V(0,0),2,1,At(1500f,z:5000),null));                              // height is ignored (2-D)
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,[..H,new(8,2,true,V(0,100))],null));                // own team's heroes are not threats
 }
 [Fact] public void NoSelfIdKeepsTheAnyThreatReadAndNoBaseIsUnknown()
 {
  Assert.Equal(true,ValveReplayHost.DefendBase(V(0,0),2,0,WithThreat,null));Assert.Null(ValveReplayHost.DefendBase(null,2,1,WithThreat,null));
 }
}

// LITERAL AUDIT (n2 17:39): no fact reaches the STRICT ladder as a hard-coded value.
public class ValveLiteralAuditTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveShadowObservation O(float hp=100,float? home=5000)=>new(true,hp,100,4,false,false,false,home,false,false,false,null,null,null);
 [Fact] public void FormerLiteralsAreUnknownInStrictAndAssumedOnlyInAssumed()
 {
  var r=ValveShadow.Think(D,O());
  Assert.Null(r.StrictFacts!.TestModeConVar);Assert.Null(r.StrictFacts.BrainDisabled);Assert.Null(r.StrictFacts.SupportAlly);Assert.Null(r.StrictFacts.RetrieveIdol);
  foreach(var rule in new[]{"01 TestOverride","02 BrainDisabled","14 SupportAlly","17 RetrieveIdol"})Assert.Contains(rule,r.Strict.UnknownSkipped);
  Assert.Equal((-1,false,false,false),(r.AssumedFacts!.TestModeConVar,r.AssumedFacts.BrainDisabled,r.AssumedFacts.SupportAlly,r.AssumedFacts.RetrieveIdol));
 }
 [Fact] public void HostedValuesReplaceTheUnknowns()
 {
  var r=ValveShadow.Think(D,O() with{TestModeConVar=-1,BrainDisabled=false,SupportAlly=false,RetrieveIdol=false});
  foreach(var rule in new[]{"01 TestOverride","02 BrainDisabled","14 SupportAlly","17 RetrieveIdol"})Assert.DoesNotContain(rule,r.Strict.UnknownSkipped);
 }
 [Theory][InlineData(15f,true)][InlineData(19.9f,true)][InlineData(14.9f,false)][InlineData(20f,false)]
 public void UnmodelledFlagFLeavesOnlyThe15To20BandUnknown(float hp,bool unknown)
  =>Assert.Equal(unknown,ValveRetreat.Decide(D,new(hp,100,ValveLaneFlag.NotModeled,5000,false,false,false)).RetreatUnknown);
 [Fact] public void AnUnknownHomeDistanceIsNotSilentlyNotHome()
 {
  var r=ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,float.NaN,true,true,true));
  Assert.True(r.VariantUnknown);Assert.EndsWith(";HomeUnknown",r.Reason);
 }
 [Fact] public void TheAttackGateNoLongerAssumesHostile()
 {
  Assert.Equal(false,ValveAttackGate.Test(new(true,true,true,true,false,null,new(1,0,0),default,null)));          // hostile Unknown, Priority 0 -> false
  Assert.Null(ValveAttackGate.Test(new(true,true,true,true,false,null,new(1,0,0),default,null){Priority=1}));      // with Priority, Unknown hostility is Unknown
 }
}
