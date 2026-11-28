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
// n6 replay hosting: DEFEND_BASE from the frame census through the dispatcher; hosted facts replace assumptions.
public class ValveReplayHostingTests
{
 static ValveReplayUnit U(ulong id,float x,float y,bool alive=true)=>new(){Id=id,X=x,Y=y,Alive=alive};
 static ValveReplayFrame F(uint actor,ValveReplayUnit[] ours,ValveReplayUnit[] enemies)=>new(){Actor=actor,Alive=true,Health=1000,MaxHealth=1000,
  Schedule="SCHED_BOT_PUSH_LANE",OwnBase=new float[]{0,0,0},OwnHeroes=ours,EnemyUnits=enemies,Team=2};
 [Fact] public void DefendBaseIsDispatchedFromTheFrameCensus()
 {
  var ours=new[]{U(1,100,0),U(2,200,0),U(3,300,0)};var enemies=new[]{U(9,0,1500),U(8,0,5000)};
  Assert.True(ValveReplay.DefendBase(F(1,ours,enemies))!.Value.Defends);Assert.True(ValveReplay.DefendBase(F(2,ours,enemies))!.Value.Defends);  // k=1 -> 2 (literal)
  Assert.False(ValveReplay.DefendBase(F(3,ours,enemies))!.Value.Defends);Assert.Equal(1,ValveReplay.DefendBase(F(3,ours,enemies))!.Value.Threats);
  Assert.Null(ValveReplay.DefendBase(F(1,ours,enemies) with{EnemyUnits=null}));                                                        // no census: Unknown
 }
 [Fact] public void AHostedDefendBaseReplacesTheAssumptionAndDrivesRule10()
 {
  var ours=new[]{U(1,100,0)};var row=ValveReplay.Run(new[]{F(1,ours,new[]{U(9,0,1500)})},ValveDifficulty.Medium).Single();
  Assert.Equal("SCHED_BOT_DEFEND_BASE",row.ReplicaScheduleAssumed);Assert.Equal("SCHED_BOT_DEFEND_BASE",row.ReplicaSchedule);   // decided in STRICT too
  Assert.Equal((int?)1,row.DefendThreats);Assert.StartsWith("omniscient-offline",row.DefendCensus);
 }
 [Fact] public void HostedFactsAreNotListedAsAssumptions()
 {
  var o=new ValveShadowObservation(true,1000,1000,4,false,false,false,null,false,false,false,null,null,null){DefendBase=false,LaneGoal=true,LaneMode=0};
  var r=ValveShadow.Think(ValveDifficulty.Medium,o);
  Assert.DoesNotContain(r.Assumptions,a=>a.Contains(":DefendBase=")||a.Contains(":LaneGoal=")||a.Contains(":LaneMode="));
  Assert.Equal(ValveSchedule.BotPushLane,r.Strict.Schedule);                                                                      // no longer Unknown in STRICT
 }
}
