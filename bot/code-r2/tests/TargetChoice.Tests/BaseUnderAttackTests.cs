using Bot.Utility;
using Xunit;
// N5_BASE_UNDER_ATTACK (n2 10:18).
public class BaseUnderAttackTests
{
 [Fact] public void SustainedLossOpensAndQuietReleases()
 {
  var t=new BaseUnderAttack();float hp=5000;
  for(double s=0;s<=2.01;s+=.25){t.Observe(1,hp,s);hp-=25;}           // 100 HP/s
  Assert.True(t.Attacked(1));Assert.True(t.Rate(1)>=BaseUnderAttack.MinimumRate);
  Assert.False(t.TryRelease(1,3,false));                                  // only 1 s quiet
  Assert.False(t.TryRelease(1,7,true));                                   // hostile still admitted near it
  Assert.True(t.TryRelease(1,7,false));Assert.False(t.Attacked(1));
 }
 [Fact] public void SingleTrooperTickDoesNotOpen()
 {
  var t=new BaseUnderAttack();float hp=5000;
  for(double s=0;s<=3;s+=.25){t.Observe(2,hp,s);hp-=5;}               // 20 HP/s, below the 40 HP/s prior
  Assert.False(t.Attacked(2));
  var u=new BaseUnderAttack();u.Observe(3,5000,0);u.Observe(3,4975,.5);u.Observe(3,4975,2.5);
  Assert.False(u.Attacked(3));                                            // one 25 HP tick
 }
}
