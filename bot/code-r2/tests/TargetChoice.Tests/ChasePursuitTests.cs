using System.Numerics;
using Bot.Utility;
using Xunit;
// N5_CHASE_PURSUE_RETREAT (n2 09:58) pure pursuit point.
public class ChasePursuitTests
{
 static readonly Vector3 Last=new(0,0,0),Tower=new(3000,0,0),Base=new(0,3000,0);
 [Fact] public void AdvancesAlongTheTowerLineAtHeroSpeed()
 {
  var (p,end,line)=KillConfirmChase.PursuitPoint(Last,null,Tower,Base,2);
  Assert.Equal(0,line);Assert.False(end);Assert.Equal(2*KillConfirmChase.HeroSpeed,p.X,1);Assert.Equal(0,p.Y,1);
 }
 [Fact] public void StopsAtTheLineEnd()
 {
  var (p,end,_)=KillConfirmChase.PursuitPoint(Last,null,Tower,Base,60);
  Assert.True(end);Assert.Equal(3000,p.X,1);
 }
 [Fact] public void HeadingWithin45DegreesPicksThatLine()
 {
  var (_,_,line)=KillConfirmChase.PursuitPoint(Last,new Vector2(.2f,1),Tower,Base,1);
  Assert.Equal(1,line);                                     // seen fleeing toward the base
  var (_,_,l2)=KillConfirmChase.PursuitPoint(Last,new Vector2(-1,-1),Tower,Base,1);
  Assert.Equal(0,l2);                                       // no line within 45 deg: the tower line
 }
 [Fact] public void NoLineHoldsTheLastSeenPoint()
 {
  var (p,end,line)=KillConfirmChase.PursuitPoint(Last,null,null,null,3);
  Assert.Equal(-1,line);Assert.True(end);Assert.Equal(Last,p);
 }
 [Fact] public void FleeingFractionIsFloorPlusTen()=>Assert.Equal(SustainedRetreatPolicy.HealthFloor+.1f,KillConfirmChase.FleeingFraction,4);
}
