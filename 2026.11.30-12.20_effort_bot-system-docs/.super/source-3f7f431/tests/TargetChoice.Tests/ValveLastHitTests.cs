using Bot.Utility.ValveReplica;
using Xunit;
// Gaps 28 / 31 (last hit), the decoded part: engage_last_hit_threshold default 0 (n8 13:18) in Valve's PriorityEvaluator
// (n8 02.50), read literally; n8 14:04 spec (element 31 DECODED): no working last hit on 6882; nearest-first target choice.
public class ValveLastHitTests
{
 static ValvePriorityInput T(bool hero,float health,float dist2,ValveTargetClass c=ValveTargetClass.Trooper)
  =>new(true,hero,hero,false,health,dist2,hero?ValveTargetClass.Player:c,false,false,false,false,false,false,false,null,false,false,false);
 public static TheoryData<ValveDifficultyLevel> Levels=>new(){ValveDifficultyLevel.Easy,ValveDifficultyLevel.Medium,ValveDifficultyLevel.Hard,ValveDifficultyLevel.Guided};
 [Theory][MemberData(nameof(Levels))]
 public void WithTheDecodedDefaultsThePriorityIsEvaluableAtEveryDifficulty(ValveDifficultyLevel l)
 {var d=ValveDifficulty.For(l);Assert.Equal(0f,d.EngageLastHitThreshold);Assert.NotNull(ValvePriority.Score(T(true,500,100),d));}
 [Fact]public void ThresholdZeroMeansNoLiveTargetIsALastHit()
 {
  var d=ValveDifficulty.Medium;
  Assert.Equal(0f,ValvePriority.Score(T(false,1,1),d));        // a trooper at 1 HP is not a last hit: R = 0 -> priority 0
  Assert.Equal(0f,ValvePriority.Score(T(true,1,1),d));         // a hero at 1 HP, 1 u away: priority 0 (literal gate)
 }
 [Fact]public void ZeroRangeAtZeroDistanceIsNaNAndTruncatesToIntMin_I1Confirmed()
 {
  var s=ValvePriority.Score(T(false,1,0),ValveDifficulty.Medium)!.Value;Assert.True(float.IsNaN(s));
  Assert.Equal(int.MinValue,ValvePriority.Truncated(s));Assert.Equal(int.MinValue,ValvePriority.Truncated(3e9f));Assert.Equal(-7,ValvePriority.Truncated(-7.9f));
  Assert.Equal(2u,ValveEnemyChooser.Best([new(1,0,int.MinValue,true),new(2,100,0,true)]));   // INT_MIN ranks below 0
 }
 [Fact]public void ADeadTargetScoresZeroBeforeTheGate()=>Assert.Equal(0f,ValvePriority.Score(T(true,0,0) with{Alive=false},ValveDifficulty.Medium));
 [Fact]public void WithAllPrioritiesZeroTheChooserRanksByDistanceAndPrefersSight()
 {
  var d=ValveDifficulty.Medium;
  int P(ValvePriorityInput x)=>ValvePriority.Truncated(ValvePriority.Score(x,d)!.Value);
  ValveCandidate[] c=[new(1,400*400,P(T(true,50,400*400)),false),new(2,600*600,P(T(false,20,600*600)),true),new(3,900*900,P(T(false,5,900*900)),true)];
  Assert.All(c,x=>Assert.Equal(0,x.Priority));
  Assert.Equal(2u,ValveEnemyChooser.Best(c));                  // nearest WITH sight, not the nearer hero without it
  Assert.Equal(1u,ValveEnemyChooser.Best([c[0] with{LosWithinRange=false},c[1] with{LosWithinRange=false}]));   // none in sight: the top (nearest)
 }
 [Fact]public void APositiveThresholdWouldOpenTheGateForAHeroAtLastHitHealth()
 {
  // Hypothetical value, to show the term (not a default): threshold 100 -> R = heroMult x 1000 x 1.
  var d=ValveDifficulty.Hard with{EngageLastHitThreshold=100};
  var low=ValvePriority.Score(T(true,90,500*500),d)!.Value;var high=ValvePriority.Score(T(true,110,500*500),d)!.Value;
  Assert.True(low>0);Assert.Equal(0f,high);
  Assert.Equal(0f,ValvePriority.Score(T(false,90,10),d));      // a trooper never opens it (heroMult factor is 0 for non-heroes)
 }
 // n8 14:04: the authored short keys are ignored (not schema fields): they never change the priority.
 [Fact]public void AuthoredShortLastHitKeysAreIgnored()
 {
  var d=ValveDifficulty.Medium;
  Assert.Equal(0f,d.EngageLastHitThreshold);
  Assert.Equal(0f,ValvePriority.Score(T(true,d.AuthoredShortLastHitThreshold-1,100),d));   // below the authored short value: still no last hit
 }
 // n8 14:04 item 6: every bonus is dead code with 6882 data.
 [Theory][MemberData(nameof(Levels))]
 public void EveryPriorityBonusIsDeadCodeWithShippedData(ValveDifficultyLevel l)
 {
  var d=ValveDifficulty.For(l);
  var rich=new ValvePriorityInput(true,true,true,true,10,300*300,ValveTargetClass.Player,false,false,false,true,true,true,true,.1f,true,true,true);
  var objective=new ValvePriorityInput(true,false,false,false,10,300*300,ValveTargetClass.Shrine,false,false,false,true,true,true,true,.1f,false,true,true);
  Assert.Equal(0f,ValvePriority.Score(rich,d));Assert.Equal(0f,ValvePriority.Score(objective,d));
 }
 // n8 14:04 item 7: the faithful target rule: nearest in LOS within weapon range, else nearest; re-pick every 0.2 s.
 [Fact]public void TheTargetRuleIsNearestInSightElseNearestRepickedEvery0Point2s()
 {
  Assert.Equal(.2f,ValveBrainData.RepickSeconds);
  ValveCandidate[] c=[new(7,100,0,false),new(8,200,0,true),new(9,50,0,false)];
  Assert.Equal(8u,ValveEnemyChooser.Best(c));
  Assert.Equal(9u,ValveEnemyChooser.Best([c[0],c[2]]));
 }
}
