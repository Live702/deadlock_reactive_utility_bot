using Bot.Utility;
using Xunit;
// N5_FIGHT_REAL_DEATH (run 120: 1 kill in 10 min; every one-unit fight scored negative).
public class FightRealDeathTests
{
 static float V(float enemyFraction,int allies=1,double clock=300,float dps=52)
 {
  float enemyHp=MathF.Max(enemyFraction,.05f)*TargetKillValue.Priors.HeroHealth;
  double engagement=enemyHp/(dps*(1+allies));
  var allyFractions=new float?[allies];for(int i=0;i<allies;i++)allyFractions[i]=1f;
  var v=OneValueEngagements.Fight(clock,allies,1f,allyFractions,[enemyFraction],1,engagement,HeroEncounterCost.DpsPerEnemy/1000f,3,3);
  return OneValueEngagements.RealDeathFightValue(v,HeroEncounterCost.DpsPerEnemy,1000,1,clock);
 }
 static float Lane=>OneValueUnitPolicy.Wave(0,1);
 [Fact] public void OrderingAgainstFarm()
 {
  Assert.True(V(1f)<Lane,$"full {V(1f)} lane {Lane}");          // a healthy-hero fight stays below farm
  Assert.True(V(.5f)>Lane,$"half {V(.5f)} lane {Lane}");        // half HP is genuinely better value: fight, bring it low
  Assert.True(V(.25f)>V(.5f),$"quarter {V(.25f)} half {V(.5f)}");
 }
 [Fact] public void LowHeroFightIsPositiveAndBetterThanTheOldTerm()
 {
  double eng=250/(52.0*2);
  var v=OneValueEngagements.Fight(300,1,1,[1f],[.25f],1,eng,.05f,3,3);
  float real=OneValueEngagements.RealDeathFightValue(v,50,1000,1,300);
  Assert.True(real>0,$"real {real}");Assert.True(real>v.Value,$"real {real} old {v.Value}");
 }
}
