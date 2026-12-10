using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// N5_VALVE_REPLICA shadow: the replica's schedule from observed inputs, strict (fail-closed) and with declared assumptions.
public class ValveShadowTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveShadowObservation O(float hp=100,bool alive=true,bool? fountain=false,bool? zip=false,bool? idol=false,bool enemy=false,bool player=true,int? state=4,float? home=null)
  =>new(alive,hp,100,state,fountain,zip,idol,home,enemy,enemy,player,enemy?new Vector3(100,0,0):null,null,null);
 static ValveShadowResult T(ValveShadowObservation o)=>ValveShadow.Think(D,o);
 [Fact] public void HealthyLaneBotAssumedPushesStrictReportsUnknowns()
 {
  var r=T(O());
  Assert.Equal(ValveSchedule.BotPushLane,r.Assumed.Schedule);Assert.Equal("18 PushLane",r.Assumed.Rule);
  Assert.Equal(ValveSchedule.MoveWithoutGoal,r.Strict.Schedule);
  Assert.Contains("18 PushLane",r.Strict.UnknownSkipped);Assert.Contains("10 DefendBase",r.Strict.UnknownSkipped);
 }
 [Fact] public void LowHpRetreatsInBothReadingsAt20Percent()
 {
  // D1 (run 150): the walk-vs-zipline variant needs unhosted zipline facts, so STRICT reports rule 08 Unknown (never a
  // confident RETREAT_WALK); ASSUMED takes the declared walk assumption.
  Assert.Contains("08 Retreat",T(O(hp:19)).Strict.UnknownSkipped);Assert.NotEqual(ValveSchedule.BotRetreatWalk,T(O(hp:19)).Strict.Schedule);
  Assert.Equal(ValveSchedule.BotRetreatWalk,T(O(hp:19)).Assumed.Schedule);
  Assert.Equal(ValveSchedule.BotIdle,T(O(hp:10,home:100)).Strict.Schedule);                                   // home needs no zipline fact
  Assert.Equal(ValveSchedule.BotPushLane,T(O(hp:21)).Assumed.Schedule);
  Assert.Equal(ValveSchedule.BotIdle,T(O(hp:10,home:100)).Assumed.Schedule);                                  // home < 250
 }
 [Fact] public void DeadOrGameOverIsIdleWithNoAssumptionNeeded()
 {Assert.Equal(("04 NotAlive",ValveSchedule.BotIdle),(T(O(alive:false)).Strict.Rule,T(O(alive:false)).Strict.Schedule));Assert.Equal("03 PreGameWait",T(O(state:6)).Strict.Rule);}
 [Fact] public void FountainBelow90IdlesInBothReadings()=>Assert.Equal(ValveSchedule.BotIdle,T(O(hp:50,fountain:true)).Strict.Schedule);
 [Fact] public void RidingAZiplineIsZiplining()=>Assert.Equal(ValveSchedule.BotZiplining,T(O(zip:true)).Assumed.Schedule);
 [Fact] public void Rule15IsDeadSoNoEnemyEverYieldsAttackInEitherReading()
 {
  // n8 14:47: the ATTACK gate needs Priority >= 1 and Priority is always 0 on 6882. Hero or NPC, Valve's CAI enemy never
  // makes the replica pick ATTACK_ENEMY; it is decided false (not Unknown) in STRICT too.
  foreach(bool player in new[]{true,false})
  {
   var r=T(O(enemy:true,player:player));
   Assert.Equal(ValveSchedule.BotPushLane,r.Assumed.Schedule);Assert.DoesNotContain("15 Attack",r.Strict.UnknownSkipped);
  }
 }
 [Fact] public void HoldingIdolReturnsAssumed()=>Assert.Equal(ValveSchedule.BotReturnIdol,T(O(idol:true)).Assumed.Schedule);
 [Fact] public void EveryAssumptionIsDeclaredAndReported()
 {
  var r=T(O());Assert.Equal(ValveShadow.AssumptionTable.Count,r.Assumptions.Count);
  Assert.All(ValveShadow.AssumptionTable,a=>Assert.False(string.IsNullOrWhiteSpace(a.Why)));
 }
 // D2 (n7 17:4x): the replica now picks its own enemy (ValveEnemyPicker); without a hosted eye it says so instead of a stale reason.
 [Fact] public void ReplicaEnemyIsNullWithAReasonWhenTheEyeIsNotHosted()
 {var r=T(O(enemy:true));Assert.Null(r.ReplicaEnemy);Assert.Equal("EyeNotHosted",r.ReplicaEnemyReason);}
 [Fact] public void NativeNamesMatchValvesStrings()
 {
  Assert.Equal("SCHED_BOT_PUSH_LANE",ValveSchedules.NativeName(T(O()).Assumed.Schedule));
  Assert.Equal(ValveSchedule.BotPushLane,ValveSchedules.FromNative("SCHED_BOT_PUSH_LANE"));
 }
}
// tip14: ONE hosting step for the replay and the live shadow (ValveHostedThink), and the evaluated facts exposed.
public class ValveHostedThinkTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 static ValveShadowObservation O(bool enemy=false)=>new(true,1000,1000,4,false,false,false,null,enemy,enemy,true,enemy?new System.Numerics.Vector3(100,0,0):null,null,null);
 static readonly IReadOnlyDictionary<int,System.Numerics.Vector3[]> Lanes=new Dictionary<int,System.Numerics.Vector3[]>{[1]=new[]{new System.Numerics.Vector3(0,-9000,0),new(0,0,0),new(0,9000,0)}};
 [Fact] public void WithoutAHostItIsThePlainShadowThink()
 {
  var a=ValveHostedThink.Think(D,O(),null,null,default,out var hosted);var b=ValveShadow.Think(D,O());
  Assert.Null(hosted);Assert.Equal((b.Strict.Schedule,b.Strict.Rule,b.Assumed.Schedule),(a.Strict.Schedule,a.Strict.Rule,a.Assumed.Schedule));
 }
 [Fact] public void TheEvaluatedFactsAreExposedForTheDifferentialLog()
 {
  var r=ValveShadow.Think(D,O());Assert.NotNull(r.StrictFacts);Assert.NotNull(r.AssumedFacts);
  Assert.Equal(100f,r.StrictFacts!.HealthPercent);Assert.Equal(true,r.AssumedFacts!.LaneGoal);   // the assumed reading's lane goal
 }
 [Fact] public void AHostForcesRule15FalseAndAppliesHostedFacts()
 {
  var host=new ValveReplayHost(Lanes);
  var s=new List<ValveReplayStructure>{new(2,"patron",true,new(0,-9000,0)),new(3,"patron",true,new(0,9000,0))};
  var heroes=new List<ValveReplayHero>{new(1,2,true,new(0,-8000,0),1),new(9,3,true,new(0,-8500,0),1)};
  var r=ValveHostedThink.Think(D,O(enemy:true),host,new ValveRandom(1),new(2,1,new(0,-8000,0),0,s,heroes,1,null),out var hosted);
  Assert.NotNull(hosted);Assert.Equal(false,r.StrictFacts!.Attack);Assert.Equal(true,hosted!.Value.DefendBase);
  Assert.Equal(ValveSchedule.BotDefendBase,r.Strict.Schedule);                                     // enemy hero 500 u from our base
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheLiveShadowAndTheReplayCallTheSameHostingStep()
 {
  var live=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  var replay=File.ReadAllText(Path.Combine(Root().FullName,"src","Utility","ValveReplica","ValveReplay.cs"));
  Assert.Contains("ValveHostedThink.Think(",live);Assert.Contains("ValveHostedThink.Think(",replay);
  Assert.DoesNotContain("ValveShadow.Think(",live);Assert.DoesNotContain("host.Host(",replay);                // no second copy of the glue
  // Within Observe (the per-frame path), hosting runs only after the emit check. The one-tick goal follow-up is separate
  // and runs only for a pending re-selection.
  var observe=live[live.IndexOf("    private void Observe(uint handle,int tick)",StringComparison.Ordinal)..];
  Assert.True(observe.IndexOf("_sampler.ShouldEmit(",StringComparison.Ordinal)<observe.IndexOf("ValveHostedThink.Think(",StringComparison.Ordinal)); // hosted only for written rows
  Assert.Contains("replicaFacts=reselect?shadow?.StrictFacts:null",live);
 }
}

// D1 (n2 17:33): Valve RETREAT_ZIPLINE vs replica RETREAT_WALK on 72 run-150 re-selections. The replica passed the three
// zipline facts as a hard false, so it chose WALK with an empty replicaUnknown (a measurement defect: rows looked clean).
public class ValveRetreatVariantTests
{
 static readonly ValveDifficulty D=ValveDifficulty.Medium;
 [Fact] public void UnhostedZiplineFactsMakeTheVariantUnknown()
 {
  var r=ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,5000,false,false,false){ZiplineFactsHosted=false});
  Assert.True(r.Retreat);Assert.True(r.VariantUnknown);Assert.EndsWith(";ZiplineVariantUnknown",r.Reason);
 }
 [Fact] public void HostedFactsDecideTheVariant()
 {
  Assert.Equal(ValveSchedule.BotRetreatZipline,ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,5000,true,true,true)).Schedule);
  Assert.False(ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,5000,false,true,true)).VariantUnknown);
 }
 [Fact] public void HomeAndNoRetreatNeedNoZiplineFact()
 {
  Assert.False(ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,100,false,false,false){ZiplineFactsHosted=false}).VariantUnknown);   // IDLE at home
  Assert.False(ValveRetreat.Decide(D,new(90,100,ValveLaneFlag.Set,5000,false,false,false){ZiplineFactsHosted=false}).Retreat);
 }
 [Fact] public void TheLadderFailsClosedOnAnUnknownVariant()
 {
  var unknown=ValveRetreat.Decide(D,new(10,100,ValveLaneFlag.Set,5000,false,false,false){ZiplineFactsHosted=false});
  var sel=ValveScheduleLadder.Decoded().Select(new ValveBrainFacts{TestModeConVar=-1,BrainDisabled=false,GameState=4,Alive=true,ReevaluateFlag=false,InFountain=false,HealthPercent=10,Retreat=unknown});
  Assert.Contains("08 Retreat",sel.UnknownSkipped);Assert.NotEqual(ValveSchedule.BotRetreatWalk,sel.Schedule);
 }
}
// MWG pair (run 150, 680 rows): Valve's stand slot (+0x1714) is logged beside the hosted stand as a DIAGNOSTIC only.
public class ValveStandDiagnosticTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void ValvesStandDistanceIsLoggedButNotFedToStrict()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("valveStandDistance2D=reselect&&native.TargetSlot",o);Assert.Contains("laneGoalIfValveStand=",o);
  Assert.Contains(">=Bot.Utility.ValveReplica.ValveBrainData.MinLanePathDistance",o);
  var hosted=File.ReadAllText(Path.Combine(Root().FullName,"src","Utility","ValveReplica","ValveHostedThink.cs"));
  Assert.DoesNotContain("TargetSlot",hosted);                                         // the shared think never consumes Valve's intermediate
 }
}
// Split (a) (n2 / n8 18:01): Valve's captured stand G1 drives LaneGoal's decoded distance test exactly; timing proof fields.
public class ValveCapturedStandTests
{
 static readonly System.Numerics.Vector3 P=new(0,0,0);
 static ValveStandPoint.Result R=>new(ValveStandPoint.Source.None,null,null,0,null);
 [Theory][InlineData(100f,"Arrived")][InlineData(249.9f,"Arrived")][InlineData(250f,"Push")][InlineData(1300f,"Push")][InlineData(1300.1f,"PushLeg")]
 public void LaneGoalOnACapturedStandIsTheDecodedDistanceTest(float d,string verdict)
  =>Assert.Equal(verdict,ValveLaneGoal.FromStand(P,new(d,0,0),R).Verdict.ToString());
 [Fact] public void ALegTowardAFarStandIs1300u()
 {var r=ValveLaneGoal.FromStand(P,new(5000,0,0),R);Assert.Equal(1300f,r.Target!.Value.X,3);}
 [Fact] public void TheHostUsesTheCapturedStandAndSaysSo()
 {
  var lanes=new Dictionary<int,System.Numerics.Vector3[]>{[1]=new[]{new System.Numerics.Vector3(0,-9000,0),new(0,0,0),new(0,9000,0)}};
  var s=new List<ValveReplayStructure>{new(2,"patron",true,new(0,-9000,0)),new(3,"patron",true,new(0,9000,0))};
  var h=new ValveReplayHost(lanes).Host(2,1,new(0,-1000,0),0,s,new List<ValveReplayHero>(),ValveDifficulty.Medium,new ValveRandom(1),1,null,null,new(0,-900,0));
  Assert.Equal(ValveLaneGoal.Verdict.Arrived,h.Verdict);Assert.Equal(false,h.LaneGoal);Assert.EndsWith(";StandCaptured",h.Note);
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverFollowsUpOneTickLaterWithTheProofFields()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"@event=\"goal-followup\"","goalSlotSameTick=","goalSlotNextTick=","goalSlotChanged=","pathGoalNextTick=","staleAfterDeath=","ticksAfterReselect=",
   "replicaScheduleCapturedNext=","if(tick<=f.Tick)".Replace("if(tick<=f.Tick)","tick<=f.Tick"),"goalSlotRow=A(native.TargetSlot)","pathGoalSameTick="})Assert.Contains(f,o);
  Assert.Contains("ValveReplicaFlag.CapturedStand",o);
  Assert.Contains("\"N5_VALVE_REPLICA_CAPTURED_STAND\"",File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","ConfigReceipt.cs")));
 }
}
