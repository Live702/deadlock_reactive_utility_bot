using Bot.Contracts;
using Bot.Utility;
using Xunit;
// n1 16:11: first-pass utility-chosen Mid Boss (N5_MID_BOSS_UTILITY). Lift, gates, and the own-team memory.
public class MidBossUtilityTests
{
 static readonly BotSession Actor=new(new(1),new(2),new(1),new(1));
 static readonly EntityRef Boss=new(new(7),new(1),new(1));
 static readonly MessageEnvelope Envelope=new(Actor,new(new(100),new(10),default),new(116),new(1),new(1),new(6880));
 static EndingSituation S(float hp=1000,int allies=0)=>new(Envelope,true,2,new(0,0,0),hp,1000,1000,80,0,allies);
 // Seen, attack-ready boss in range (all native gates true) and a far, not-yet-qualified one.
 static EndingObjective Ready()=>new(Boss,4,EndingObjectiveKind.MidBoss,new(500,0,0),true,true,true,true,false,true,15000,true);
 static EndingObjective Far()=>new(Boss,4,EndingObjectiveKind.MidBoss,new(6000,0,0),true,true,false,null,false,null,null,null);
 static EndingCandidate C(EndingObjective o,float hp=1000,int allies=0)=>EndingPolicy.Evaluate(S(hp,allies),o);
 static MidBossUtilityPolicy.Assessment A(EndingObjective o,float hp=1000,int allies=0,bool enabled=true,bool urgent=false)
  =>MidBossUtilityPolicy.Assess(enabled,urgent,S(hp,allies),C(o,hp,allies),1,0);
 static MidBossUtilityPolicy.Assessment K(int committed,int enemies)=>MidBossUtilityPolicy.Assess(true,false,S(),C(Far()),committed,enemies);

 [Fact]public void DisabledLeavesTheCandidateExactlyEqual()
 {
  var c=C(Far());var a=A(Far(),enabled:false);
  Assert.Equal(0,a.Bonus);Assert.Equal("Disabled",a.Reason);Assert.Equal(c,MidBossUtilityPolicy.Apply(c,a));
 }
 [Fact]public void HealthyApproachIsLiftedToCompeteButNeverGainsFire()
 {
  var c=C(Far());Assert.Equal(EndingAction.Approach,c.Action);Assert.False(c.RequestFire);
  var lifted=MidBossUtilityPolicy.Apply(c,A(Far()));
  Assert.Equal(c.Score+MidBossUtilityPolicy.ApproachLift,lifted.Score,3);
  Assert.False(lifted.RequestFire);Assert.Equal(EndingAction.Approach,lifted.Action);Assert.False(lifted.Focus.HasValue);
  // Run 92 ENDING winner scale: above the idle Escape median (9.3), below BaseAssault (16) and CatchOwnWave (16.4).
  Assert.InRange(lifted.Score,9.3f,16f);
 }
 [Fact]public void AlliesAndQualifiedFireAddBoundedBonuses()
 {
  Assert.Equal(MidBossUtilityPolicy.ApproachLift,K(1,0).Bonus,3);
  Assert.Equal(MidBossUtilityPolicy.ApproachLift+MidBossUtilityPolicy.AllyBonus,K(2,0).Bonus,3);
  var ready=C(Ready());Assert.True(ready.RequestFire);
  Assert.Equal(MidBossUtilityPolicy.ApproachLift+MidBossUtilityPolicy.QualifiedFireBonus,A(Ready()).Bonus,3);
  Assert.Equal("QualifiedFireKeepsEngagement",A(Ready()).Reason);
 }
 [Theory][InlineData(500)][InlineData(400)][InlineData(1)]
 public void AtOrBelowHalfHealthKeepsTheOriginalScore(float hp)
 {
  var a=A(Far(),hp:hp);Assert.Equal(0,a.Bonus);Assert.Equal("AtOrBelowMidBossHealthFloor",a.Reason);
 }
 [Fact]public void UrgentEscapeTransitionAndOtherKindsAreUnchanged()
 {
  Assert.Equal("UrgentEscapeUnchanged",A(Far(),urgent:true).Reason);
  var transition=Far() with{Transitioning=true};Assert.Equal(0,A(transition).Bonus);
  var shrine=Far() with{Kind=EndingObjectiveKind.Shrine,Team=3};Assert.Equal("NotAMidBossCandidate",A(shrine).Reason);
  Assert.Equal("NotAMidBossCandidate",MidBossUtilityPolicy.Assess(true,false,S(),default,1,0).Reason);
 }
 // n2 after b646ba4: a lone bot (even healthy) keeps the original losing score.
 [Fact]public void LoneBotGetsNoLift()
 {
  var a=K(0,0);Assert.Equal(0,a.Bonus);Assert.Equal("NoCommittedAlly;LoneBotUnchanged",a.Reason);
  var c=C(Far());Assert.Equal(c,MidBossUtilityPolicy.Apply(c,a));
 }
 [Theory][InlineData(1,2,true)][InlineData(1,3,false)][InlineData(2,3,true)][InlineData(2,4,false)][InlineData(1,-1,false)]
 public void OurSideMustNotBeOutnumberedAtTheBoss(int committed,int enemies,bool lifted)
 {
  var a=K(committed,enemies);Assert.Equal(lifted,a.Bonus>0);
  if(!lifted)Assert.Equal("OutnumberedAtMidBoss",a.Reason);
 }
 [Fact]public void MemoryStartsUnknownAndOnlyASightingMakesItOfferable()
 {
  var m=new MidBossMemory();Assert.False(m.Known);Assert.False(m.Offerable);
  m.Seen(0,4,new(1,2,3),true,10);Assert.False(m.Known);
  m.Seen(7,4,new(float.NaN,0,0),true,10);Assert.False(m.Known);
  m.Seen(7,4,new(6000,0,0),true,10);Assert.True(m.Offerable);Assert.Equal(7u,m.Handle);Assert.Equal(10,m.SeenTick);
 }
 [Fact]public void RememberedObjectiveCanOnlyProduceAnApproach()
 {
  var m=new MidBossMemory();m.Seen(7,4,new(500,0,0),true,10);
  var o=m.Objective(new(1));
  Assert.False(o.SeenNow);Assert.Null(o.Damageable);Assert.Null(o.OwnPitEligible);Assert.Null(o.MidBossDamageWindow);
  // Even within weapon range a remembered boss is never an Attack: fire needs current own sight and the native gates.
  var c=EndingPolicy.Evaluate(S(),o);Assert.True(c.Available);Assert.Equal(EndingAction.Approach,c.Action);Assert.False(c.RequestFire);
 }
 [Fact]public void DeadSightingIsNotOfferable()
 {
  var m=new MidBossMemory();m.Seen(7,4,new(500,0,0),false,10);Assert.True(m.Known);Assert.False(m.Offerable);
  m.Seen(7,4,new(500,0,0),true,900);Assert.True(m.Offerable);
 }
 [Fact]public void AbsenceNeedsAnOwnBotAtThePitForTheFullWindowAndASightingClearsIt()
 {
  var m=new MidBossMemory();m.Seen(7,4,new(0,0,0),true,0);
  m.NotSeenFrom(new(5000,0,0),10);m.NotSeenFrom(new(5000,0,0),10+MidBossMemory.AbsentTicks*2);Assert.False(m.Absent); // far: no evidence
  m.NotSeenFrom(new(100,0,0),1000);m.NotSeenFrom(new(100,0,0),1000+MidBossMemory.AbsentTicks-1);Assert.False(m.Absent);
  m.NotSeenFrom(new(9000,0,0),1000+MidBossMemory.AbsentTicks);Assert.False(m.Absent); // left the pit: the window resets
  m.NotSeenFrom(new(100,0,0),2000);m.NotSeenFrom(new(100,0,0),2000+MidBossMemory.AbsentTicks);Assert.True(m.Absent);Assert.False(m.Offerable);
  m.Seen(7,4,new(0,0,0),true,3000);Assert.False(m.Absent);Assert.True(m.Offerable);
 }
}
