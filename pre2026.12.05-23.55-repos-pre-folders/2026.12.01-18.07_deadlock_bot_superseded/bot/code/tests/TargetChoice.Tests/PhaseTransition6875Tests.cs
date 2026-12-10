using System.Numerics;
using System.Text.Json;
using Bot.Contracts;
using Bot.Utility;
using Bot.Perception;
using MetaBot.Model;
using Xunit;
public class PhaseTransition6875Tests
{
 static Stream Resource(string name)=>typeof(PhaseTransition6875Tests).Assembly.GetManifestResourceStream(name)??throw new InvalidDataException(name);
 static Fact<T> K<T>(T value,double time)=>new(KnowledgeState.Known,new(true,value),default,new(new(new(new((long)(time*64)),new(time),default),new((long)(time*64)+16),new(1)),EvidenceSource.SharedAssessment,new(new(1),new(1),new(1))));
 static PhaseGateObservation O(double time,PhaseRoamingFacts r,int walkers=0)=>new(new(new(new(1),new(1),new(1),new(1)),new(new((long)(time*64)),new(time),default),new((long)(time*64)+16),new(1),new(1),new(6875)),K(walkers,time),r,K(new Seconds(time),time),new(PhaseSafetyState.Safe,500,null,0,0,"fixture"),K(0,time),K(800,time),K(new Hp(1000),time),K(new Hp(0),time));
 [Fact] public void ActualProductionEmbeddedCampCatalogueLoadsAllFourExactCoordinates()
 {
  using var input=Resource("MetaBot.PhaseWeakCamps");var camps=WeakCampCatalogue.Load(input);Assert.Equal(4,camps.Length);
  WorldPoint[] expected=[new(-1296.946655f,928,384.010864f),new(1344,-992.000061f,432),new(6304,964,264.008179f),new(-7168,-1280,264.008179f)];
  for(int i=0;i<4;i++){Assert.Equal(expected[i],camps[i].Centre);Assert.Equal(3,camps[i].Slots.Count);Assert.Equal(3,camps[i].Subclasses.Count);}
 }
 [Fact] public void RealCatalogueCanRegisterASideCampAfterTwoMinutes()
 {
  using var input=Resource("MetaBot.PhaseWeakCamps");var camps=WeakCampCatalogue.Load(input);
  var policy=new PhaseGatePolicy(new(Enabled:true));var gate=policy.Choose(O(120,new()));
  var candidate=new RoamingCandidate(1,RoamingOptionKind.SideCamp,camps[0].Centre,9,4,true,true,0,1,100,true);
  var assessment=CampPolicy.Assess(new(true,false,120,1000,1000,[]),candidate);Assert.True(assessment.Eligible);
  var offers=new PhaseOfferSet<RoamingCandidate>();Assert.True(offers.TryAdd(gate,PhaseOption.SideCamp,assessment.Score,candidate));Assert.True(offers.Count>0);
  offers.Clear();Assert.False(offers.TryAdd(policy.Choose(O(119,new())),PhaseOption.SideCamp,assessment.Score,candidate));
 }
 [Fact] public void CoordinateParserRejectsMalformedNonfiniteAndUnsupportedCatalogue()
 {
  Assert.Equal(new WorldPoint(1,2,3),WeakCampCatalogue.ReadCoordinate("[ 1, 2, 3 ]"));
  Assert.Throws<InvalidDataException>(()=>WeakCampCatalogue.ReadCoordinate("1,2"));
  Assert.Throws<InvalidDataException>(()=>WeakCampCatalogue.ReadCoordinate("NaN 2 3"));
 }
 [Fact] public void ReplayAllThreeRun60GuardianDeathsAndRecordedOwnWavesProducesRoaming()
 {
  using var replayStream=Resource("Fixture.Run60GuardianPhase");using var replay=JsonDocument.Parse(replayStream);
  using var lanesStream=Resource("Fixture.SelectedLanes");using var lanes=JsonDocument.Parse(lanesStream);
  int count=0;
  foreach(var entry in replay.RootElement.GetProperty("events").EnumerateArray())
  {
   int lane=entry.GetProperty("lane").GetInt32(),team=entry.GetProperty("actorTeam").GetInt32();double deathAt=entry.GetProperty("deathAt").GetDouble();
   var line=lanes.RootElement.GetProperty("lanes").EnumerateArray().Single(x=>x.GetProperty("lane").GetInt32()==lane);
   Vector3 Point(JsonElement j)=>new(j.GetProperty("x").GetSingle(),j.GetProperty("y").GetSingle(),j.GetProperty("z").GetSingle());
   var geometry=new MetaBot.Model.LaneGeometry(lane,line.GetProperty("teamAtStart").GetInt32(),line.GetProperty("points").EnumerateArray().Select(Point),"actual selected native lane geometry fixture");
   var policy=new PhaseGatePolicy(new(Enabled:true,RetainQualifiedRoaming:true));
   Assert.Equal(GamePhase.LANING,policy.Choose(O(deathAt-.1,new(EnemyGuardianDefeated:false,WaveNearEnemyTowerOrConcerned:false))).Phase);
   // Public destruction alone does not discard USER's wave/concern condition.
   Assert.Equal(GamePhase.LANING,policy.Choose(O(deathAt,new(EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:false))).Phase);
   PhaseGateDecision? result=null;double last=0;
   foreach(var frame in entry.GetProperty("frames").EnumerateArray())
   {
    double now=frame.GetProperty("time").GetDouble();last=now;
    float front=geometry.ProjectXY(Point(frame.GetProperty("wave")),team).Progress,next=geometry.ProjectXY(Point(frame.GetProperty("nextTower")),team).Progress;
    var near=RoamingLaneAssessment.NearTowerOrConcern(front,next,PhaseSafetyState.Safe);Assert.True(near);
    result=policy.Choose(O(now,new(EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:near)));
   }
   Assert.NotNull(result);Assert.Equal(GamePhase.ROAMING,result.Phase);Assert.True(result.IsUnlocked(PhaseOption.CatchOtherWave));
   // A return-wave activity does not undo the already qualified strategic phase.
   Assert.Equal(GamePhase.ROAMING,policy.Choose(O(last+4,new(EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:false))).Phase);
   policy.Choose(O(last+5,new(),2));Assert.Equal(GamePhase.ENDING,policy.Choose(O(last+8,new(),2)).Phase);count++;
  }
  Assert.Equal(3,count);
 }
 [Fact] public void BothGuardiansDownQualifiesRuleThreeOnlyWithWaveOrConcern()
 {
  var p=new PhaseGatePolicy(new(Enabled:true,RetainQualifiedRoaming:true));
  Assert.Equal(GamePhase.LANING,p.Choose(O(1,new(EnemyGuardianDefeated:true,OwnGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:false))).Phase);
  for(int i=2;i<=5;i++)p.Choose(O(i,new(EnemyGuardianDefeated:true,OwnGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:true)));
  Assert.Equal(GamePhase.ROAMING,p.Choose(O(6,new())).Phase);
 }
 [Fact] public void ConcernCanQualifyWithoutWaveSnapshotButUnknownAndFifteenMinutesDoNot()
 {
  Assert.True(RoamingLaneAssessment.NearTowerOrConcern(null,null,PhaseSafetyState.Dangerous));
  Assert.Null(RoamingLaneAssessment.NearTowerOrConcern(null,null,PhaseSafetyState.Unknown));
  var p=new PhaseGatePolicy(new(Enabled:true,RetainQualifiedRoaming:true));
  Assert.Equal(GamePhase.LANING,p.Choose(O(1000,new())).Phase);
  for(int i=0;i<4;i++)p.Choose(O(1001+i,new(EnemyGuardianDefeated:true,WaveNearEnemyTowerOrConcerned:RoamingLaneAssessment.NearTowerOrConcern(null,null,PhaseSafetyState.Dangerous))));
  Assert.Equal(GamePhase.ROAMING,p.Choose(O(1005,new())).Phase);
 }
}
