using Bot.Contracts;
using Bot.Perception;
using Bot.Utility;
using Xunit;
// n2 19:05 GO / n1 21:4x: N5_SAFE_TEAM_FACTS changes only the INPUTS of roaming Safe(); PhaseSafeArea.Assess decides.
public class RoamingStandSafetyTests
{
 static RoamingStandFacts F(float? local=null,float? team=null,float? ally=null,bool strong=false,float? cover=null,float? enemy=null)=>new(local,team,ally,strong,cover,enemy);
 static PhaseSafetyState On(RoamingStandFacts f)=>RoamingStandSafety.Assess(true,f).State;

 public static IEnumerable<object?[]> Inputs()
 {
  foreach(float? lag in new float?[]{null,-200,0,50,149,151,400,float.NaN})
   foreach(float? ally in new float?[]{null,0,300,549,551,2000,float.NaN})
    foreach(bool strong in new[]{false,true})
     yield return [lag,ally,strong];
 }
 // Flag OFF is exactly the previous Safe() expression: PhaseSafeArea.Assess(new(lag,nearby,null,strong,null)),
 // whatever team facts are supplied.
 [Theory][MemberData(nameof(Inputs))]
 public void FlagOffIsThePreviousRule(float? lag,float? ally,bool strong)
 {
  var expected=PhaseSafeArea.Assess(new(lag,ally,null,strong,null));
  foreach(var f in new[]{F(lag,null,ally,strong),F(lag,900,ally,strong,400,5000),F(lag,null,ally,strong,100,50)})
   Assert.Equal(expected,RoamingStandSafety.Assess(false,f));
 }
 // Flag ON with no team facts (no team lag beyond the local one, no cover) is also the previous rule.
 [Theory][MemberData(nameof(Inputs))]
 public void FlagOnWithoutTeamFactsIsThePreviousRule(float? lag,float? ally,bool strong)
  =>Assert.Equal(PhaseSafeArea.Assess(new(lag,ally,null,strong,null)),RoamingStandSafety.Assess(true,F(lag,null,ally,strong)));

 // n2 test 1: a REMOTE DefendWalker stand (no local troops or allies: locally Unknown) covered by our own Walker is Safe.
 [Fact]public void ARemoteDefendWalkerStandWithOwnWalkerCoverIsSafe()
 {
  // The stand is 400 u behind our Walker along the lane: the existing Covers rule (Walker: inside its range).
  var walker=new SafePosition(SafePositionKind.Walker,400,1300,true,1f);Assert.True(LaningPlayPolicy.Covers(walker));
  var f=F(cover:walker.Distance,enemy:2600);
  Assert.Equal(PhaseSafetyState.Unknown,RoamingStandSafety.Assess(false,f).State);
  Assert.Equal(PhaseSafetyState.Safe,On(f));Assert.Equal("OwnStructureCover",RoamingStandSafety.Assess(true,f).Reason);
  Assert.Equal(PhaseSafetyState.Safe,On(F(cover:400)));   // no admitted enemy hero at all
 }
 // n2 test 2: an ADMITTED enemy hero nearer to the stand than our covering structure removes the cover.
 [Fact]public void AnAdmittedEnemyHeroNearerThanOurCoverIsNotSafe()
 {
  Assert.NotEqual(PhaseSafetyState.Safe,On(F(cover:400,enemy:399)));
  Assert.NotEqual(PhaseSafetyState.Safe,On(F(cover:400,enemy:0)));
  Assert.Equal(PhaseSafetyState.Safe,On(F(cover:400,enemy:400)));  // equally near: the structure still covers
  Assert.False(RoamingStandSafety.CoverHolds(F(cover:400,enemy:120)));
 }
 [Fact]public void CoverNeverOverridesAStrongAdmittedEnemy()=>Assert.Equal(PhaseSafetyState.Dangerous,On(F(cover:400,strong:true)));
 [Fact]public void InvalidCoverIsNoCover()
 {
  foreach(float? c in new float?[]{null,float.NaN,float.PositiveInfinity,-1})Assert.False(RoamingStandSafety.CoverHolds(F(cover:c)));
  Assert.True(RoamingStandSafety.CoverHolds(F(cover:400,enemy:float.NaN)));  // a non-finite enemy distance is not an admitted enemy
 }
 // Team-known own troopers: a stand behind our wave in a lane this bot cannot see locally.
 [Fact]public void TeamKnownOwnWaveMakesARemoteStandSafe()
 {
  Assert.Equal(PhaseSafetyState.Unknown,RoamingStandSafety.Assess(false,F(team:600)).State);
  Assert.Equal(PhaseSafetyState.Safe,On(F(team:600)));
  // Ahead of the team-known wave is not safe: lag is known and negative.
  Assert.Equal(PhaseSafetyState.Dangerous,On(F(team:-300)));
 }
 [Theory][InlineData(100f,600f,600f)][InlineData(600f,100f,600f)][InlineData(null,300f,300f)][InlineData(300f,null,300f)][InlineData(float.NaN,200f,200f)][InlineData(-50f,float.NaN,-50f)]
 public void TheFarthestForwardOwnWaveDefinesTheLag(float? local,float? team,float expected)=>Assert.Equal(expected,RoamingStandSafety.Lag(local,team));
 [Fact]public void NoWaveAnywhereIsNoLag()=>Assert.Null(RoamingStandSafety.Lag(null,float.NaN));
 [Fact]public void WithoutATeamLagTheLocalLagIsPassedThroughUnchanged()=>Assert.True(float.IsNaN(RoamingStandSafety.Lag(float.NaN,null)!.Value));
}
