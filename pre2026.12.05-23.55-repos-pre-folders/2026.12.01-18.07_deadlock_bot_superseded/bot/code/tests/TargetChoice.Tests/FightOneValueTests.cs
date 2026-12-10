using Bot.Utility;
using Xunit;
// N5_FIGHT_ONE_VALUE (run 118: a full-HP 2v1 FightWinnable at flat 10 out-ranked farming).
public class FightOneValueTests
{
 static float V(float enemyFraction,int allies,float ownFraction=1,double clock=120,float dps=52,float travel=1)
 {
  float enemyHp=MathF.Max(enemyFraction,.05f)*TargetKillValue.Priors.HeroHealth;
  double engagement=enemyHp/(dps*(1+allies));
  var allyFractions=new float?[allies];for(int i=0;i<allies;i++)allyFractions[i]=1f;
  return OneValueEngagements.Fight(clock,allies,ownFraction,allyFractions,[enemyFraction],travel,engagement,1*HeroEncounterCost.DpsPerEnemy/1000f,3,3).Value;
 }
 static float Lane(int allies)=>OneValueUnitPolicy.Wave(0,allies);
 [Fact] public void HealthyHeroFightIsWorthLessThanFarmInTheSameUnit()
 {
  Assert.True(V(1f,1)<Lane(1),$"full-HP 2v1 {V(1f,1)} vs lane {Lane(1)}");
  Assert.True(V(1f,0)<Lane(0),$"full-HP 1v1 {V(1f,0)} vs lane {Lane(0)}");
 }
 [Fact] public void LowHeroFightIsWorthMoreThanFarm()
 {
  Assert.True(V(.25f,1)>Lane(1),$"1/4-HP 2v1 {V(.25f,1)} vs lane {Lane(1)}");
  Assert.True(V(.25f,1)>V(.6f,1)&&V(.6f,1)>V(1f,1));
 }
}
