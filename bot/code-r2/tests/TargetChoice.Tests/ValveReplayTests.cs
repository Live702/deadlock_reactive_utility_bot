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
 {var r=Rows()[2];Assert.True(r.ReplicaRetreat);Assert.StartsWith("SCHED_BOT_RETREAT",r.ReplicaScheduleAssumed);}
 [Fact]public void TheScoreCountsOnlyValveChosenReselections()
 {
  var s=ValveShadowScore.Score(Rows().Select(ValveReplay.ToScoreRow));
  Assert.Equal(6,s.Rows);Assert.Equal(3,s.Assumed.Instants);Assert.Equal(3,s.Strict.Instants);
  Assert.Equal(s.AssumedByNative.Values.Sum(t=>t.Instants),s.Assumed.Instants);Assert.DoesNotContain("SCHED_FORCED_GO",s.AssumedByNative.Keys);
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
 [Fact] public void OneTrooperThreatDispatchesTwoOfThreeResponders()
 {
  var t=new[]{new ValveReplayTrooper(3,true,V(0,1500))};
  Assert.Equal(new[]{true,true,false},new uint[]{1,2,3}.Select(a=>ValveReplayHost.DefendBase(V(0,0),2,a,H,t)==true).ToArray());
 }
 [Fact] public void TroopersCountAsThreatsAndOwnTroopersDoNot()
 {
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,H,new[]{new ValveReplayTrooper(2,true,V(0,1500))}));
  Assert.Equal(false,ValveReplayHost.DefendBase(V(0,0),2,1,H,null));                                             // the far enemy hero is not a threat
 }
 [Fact] public void NoSelfIdKeepsTheAnyThreatReadAndNoBaseIsUnknown()
 {
  var t=new[]{new ValveReplayTrooper(3,true,V(0,1500))};
  Assert.Equal(true,ValveReplayHost.DefendBase(V(0,0),2,0,H,t));Assert.Null(ValveReplayHost.DefendBase(null,2,1,H,t));
 }
}
