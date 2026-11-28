using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// n4 roaming progression (N5_ROAMING_PROGRESSION; USER 18:38: unlock 15:00, 40% by 17:00, 100% map-wide by 23:00).
public class RoamingProgressionTests
{
 static ProgressionHero H(uint h,int team,GamePhase p=GamePhase.LANING,bool? contested=false,bool promoted=false)=>new(h,team,p,contested,promoted);
 static ProgressionHero[] Teams(int perTeam)=>Enumerable.Range(0,2*perTeam).Select(i=>H((uint)(i+1),i<perTeam?2:3)).ToArray();
 [Fact] public void ShareFollowsUserSchedule()
 {
  Assert.Equal(0,RoamingProgressionPolicy.TargetShare(899));Assert.Equal(0,RoamingProgressionPolicy.TargetShare(900));
  Assert.Equal(.2f,RoamingProgressionPolicy.TargetShare(960),3);Assert.Equal(.4f,RoamingProgressionPolicy.TargetShare(1020),3);
  Assert.Equal(.7f,RoamingProgressionPolicy.TargetShare(1200),3);Assert.Equal(1,RoamingProgressionPolicy.TargetShare(1380));
  Assert.Equal(1,RoamingProgressionPolicy.TargetShare(2400));
  Assert.Equal(0,RoamingProgressionPolicy.TargetShare(null));Assert.Equal(0,RoamingProgressionPolicy.TargetShare(double.NaN));
 }
 [Fact] public void FortyPercentAtSeventeenAndAllAtTwentyThree()
 {
  var six=Teams(6);
  Assert.Empty(RoamingProgressionPolicy.Promote(six,899));
  var at17=RoamingProgressionPolicy.Promote(six,1020); // ceil(.4*6)=3 per team
  Assert.Equal(3,at17.Count(h=>h<=6));Assert.Equal(3,at17.Count(h=>h>6));
  Assert.Equal(12,RoamingProgressionPolicy.Promote(six,1380).Count);
 }
 [Fact] public void StaggeredNotSimultaneous()
 {
  var six=Teams(6);var counts=new[]{905.0,930,960,990,1020}.Select(t=>RoamingProgressionPolicy.Promote(six,t).Count).ToArray();
  Assert.True(counts.Zip(counts.Skip(1)).All(p=>p.Second>=p.First));Assert.True(counts[0]<counts[^1]);Assert.True(counts[0]<=2);
 }
 [Fact] public void QuietLanesFirstAndNaturalRoamersCount()
 {
  var heroes=new[]{H(1,2,contested:true),H(2,2,contested:null),H(3,2,contested:false),H(4,2,contested:true),H(5,2,contested:true)};
  var p=RoamingProgressionPolicy.Promote(heroes,960); // ceil(.2*5)=1
  Assert.Equal(new uint[]{3},p.ToArray());
  var withRoamer=heroes.Select(h=>h.Handle==1?h with{Phase=GamePhase.ROAMING}:h).ToArray();
  Assert.Empty(RoamingProgressionPolicy.Promote(withRoamer,960)); // the natural roamer already meets the target
  var ending=heroes.Select(h=>h.Handle==5?h with{Phase=GamePhase.ENDING}:h).ToArray();
  Assert.Empty(RoamingProgressionPolicy.Promote(ending,960)); // ENDING retains roaming and counts as past LANING
 }
 [Fact] public void PromotionIsSticky()
 {
  var heroes=new[]{H(1,2,promoted:true),H(2,2)};
  Assert.Contains(1u,RoamingProgressionPolicy.Promote(heroes,600)); // never demoted, even before the window
 }
 [Fact] public void ScoreRampAndLanePresenceDecay()
 {
  Assert.Equal(1,RoamingProgressionPolicy.BasisScale(true,RoamingOptionKind.OtherWave,900));
  Assert.Equal(1.5f,RoamingProgressionPolicy.BasisScale(true,RoamingOptionKind.OtherWave,1140),3);
  Assert.Equal(2,RoamingProgressionPolicy.BasisScale(true,RoamingOptionKind.DefendWalker,1380));
  Assert.Equal(1,RoamingProgressionPolicy.BasisScale(true,RoamingOptionKind.SideCamp,1380)); // side camp is laning (n2 18:39)
  Assert.Equal(1,RoamingProgressionPolicy.BasisScale(false,RoamingOptionKind.OtherWave,1380));
  Assert.Equal(3,RoamingProgressionPolicy.LanePresenceDiscount(true,1380,false));
  Assert.Equal(0,RoamingProgressionPolicy.LanePresenceDiscount(true,1380,true)); // contested own wave keeps full value (USER 18:43)
  Assert.Equal(0,RoamingProgressionPolicy.LanePresenceDiscount(false,1380,false));
  // Run 95 own-wave LanePresence winner about 15; at 23:00 a perfect other-lane wave (11*2=22) plus push-out (+3) clears 15-3=12;
  // own-wave play is not suppressed: it keeps at least 80% of its value.
  Assert.True(15-RoamingProgressionPolicy.LanePresenceDiscount(true,1380,false)>=.8f*15);
  Assert.True(11*RoamingProgressionPolicy.BasisScale(true,RoamingOptionKind.OtherWave,1380)+RoamingProgressionPolicy.Bonus(MapWideConsideration.PushOutLane,1380)>15-RoamingProgressionPolicy.LanePresenceDiscount(true,1380,false));
 }
 [Fact] public void ConsiderationBonuses()
 {
  Assert.Equal(0,RoamingProgressionPolicy.Bonus(MapWideConsideration.PeelGankedTeammate,900));
  Assert.Equal(5,RoamingProgressionPolicy.Bonus(MapWideConsideration.PeelGankedTeammate,1380));
  Assert.True(RoamingProgressionPolicy.Bonus(MapWideConsideration.PeelGankedTeammate,1380)>RoamingProgressionPolicy.Bonus(MapWideConsideration.PeelTeamFight,1380));
  Assert.Equal(0,RoamingProgressionPolicy.Bonus(MapWideConsideration.KillEnemyWalker,1380,null)); // unknown health adds nothing
  Assert.Equal(4.5f,RoamingProgressionPolicy.Bonus(MapWideConsideration.KillEnemyWalker,1380,.25f),3);
  Assert.Equal(0,RoamingProgressionPolicy.Bonus(MapWideConsideration.None,1380));
 }
 [Fact] public void PeelAndTeamFightRules()
 {
  Assert.True(RoamingProgressionPolicy.TeammateGanked(2,1));Assert.False(RoamingProgressionPolicy.TeammateGanked(1,1));Assert.False(RoamingProgressionPolicy.TeammateGanked(0,1));
  Assert.True(RoamingProgressionPolicy.PeelViable(2,1));Assert.False(RoamingProgressionPolicy.PeelViable(3,1));
  Assert.True(RoamingProgressionPolicy.TeamFight(2,2));Assert.False(RoamingProgressionPolicy.TeamFight(1,3));
 }
 [Fact] public void WalkerThreatDetectedOnApproachBeforeRange()
 {
  Assert.True(RoamingProgressionPolicy.EarlyWalkerThreat(3000,1300,approaching:true));   // early: closing in, out of range
  Assert.False(RoamingProgressionPolicy.EarlyWalkerThreat(3000,1300,approaching:false)); // standing off is not an approach
  Assert.True(RoamingProgressionPolicy.EarlyWalkerThreat(1200,1300,approaching:false));  // inside range: late case still counts
  Assert.False(RoamingProgressionPolicy.EarlyWalkerThreat(3600,1300,approaching:true));
  Assert.False(RoamingProgressionPolicy.EarlyWalkerThreat(null,1300,true));Assert.False(RoamingProgressionPolicy.EarlyWalkerThreat(float.NaN,1300,true));
 }
 static PhaseGateObservation Obs(double clock,bool promoted)
 {
  var stamp=new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1)));
  Fact<T> K<T>(T v)=>new(KnowledgeState.Known,new(true,v),default,stamp);
  return new PhaseGateObservation(new(new(new(1),new(1),new(1),new(1)),new(new(64),new(1),default),new(100000),new(1),new(1),new(6875)),
   K(0),new(),K(new Seconds(clock)),new(PhaseSafetyState.Safe,null,null,0,0,"t"),K(0),K(800),K(new Hp(100)),K(new Hp(90))){ProgressionRoaming=promoted,BaseGuardiansAtOrBelowHalf=K(0)};
 }
 [Fact] public void GateEntersRoamingWhenPromotedAndEndingStillWins()
 {
  var gate=new PhaseGatePolicy(new(true,TransitionSeconds:0));
  Assert.Equal(GamePhase.LANING,gate.Choose(Obs(1000,false)).Phase);
  var d=gate.Choose(Obs(1001,true));
  Assert.Equal(GamePhase.ROAMING,d.Phase);Assert.Equal("R6_ProgressionPromoted",d.Reason);Assert.True(d.CanOffer(PhaseOption.Gank));
  Assert.Equal(GamePhase.ROAMING,gate.Choose(Obs(1002,true)).Phase); // sticky without RetainQualifiedRoaming
  var e=gate.Choose(Obs(1003,true) with{BaseGuardiansAtOrBelowHalf=new(KnowledgeState.Known,new(true,1),default,new EvidenceStamp(new(new(new(64),new(1),default),new(100000),new(1)),EvidenceSource.SelfSeen,new(new(1),new(1),new(1))))});
  Assert.Equal(GamePhase.ENDING,e.Phase);
  Assert.Equal(GamePhase.LANING,new PhaseGatePolicy(new(true,TransitionSeconds:0)).Choose(Obs(1000,false)).Phase); // flag OFF path: no promotion, no change
 }
}
