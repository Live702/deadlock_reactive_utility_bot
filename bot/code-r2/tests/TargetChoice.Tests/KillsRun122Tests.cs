using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_CHASE_LAST_SEEN and N5_FIGHT_SPLIT_FIRE (run 122: 0 kills; chases TargetLost at 1.6 s; 2v2 <= half -12).
public class KillsRun122Tests
{
 static KillConfirmSighting S(double hp=300)=>new(7,new TargetKillValueEstimate(50,600,0,(float)hp,true,2.9f,1,3,false),new(0,0,0),500,.25f);
 [Fact] public void ChaseSurvivesAShortSightGapWithTheLongerLimit()
 {
  var c=new KillConfirmChase{LostLimit=KillConfirmChase.LastSeenLostSeconds};
  c.Step(0,1,.9f,false,[S()]);Assert.True(c.Active);
  Assert.Equal(KillConfirmEnd.None,c.Step(2,1,.9f,false,[]));                 // 2 s unseen: kept (old limit 1.5 would drop)
  Assert.Equal(KillConfirmEnd.TargetLost,c.Step(3.2,1,.9f,false,[]));
  var old=new KillConfirmChase();old.Step(0,1,.9f,false,[S()]);
  Assert.Equal(KillConfirmEnd.TargetLost,old.Step(2,1,.9f,false,[]));        // default unchanged
  var floor=new KillConfirmChase{LostLimit=3};floor.Step(0,1,.9f,false,[S()]);
  Assert.Equal(KillConfirmEnd.OwnHealthFloor,floor.Step(1,1,.2f,false,[]));  // HP floor still ends it
 }
 [Fact] public void SplitFireRaisesAnEvenFightButNotAHealthyOne()
 {
  float V(float enemy,int enemies,bool split)
  {
   float hp=MathF.Max(enemy,.05f)*1000;double eng=hp/(52*2);
   var them=new float?[enemies];them[0]=enemy;for(int i=1;i<enemies;i++)them[i]=1f;
   var v=OneValueEngagements.Fight(300,1,1,[1f],them,1,eng,enemies*50f/1000,3,3);
   return OneValueEngagements.RealDeathFightValue(v,enemies*50f/(split?2:1),1000,1,300);
  }
  Assert.True(V(.5f,2,true)>V(.5f,2,false));
  Assert.True(V(1f,1,true)<OneValueUnitPolicy.Wave(0,1)); // a healthy-hero fight stays below farm
 }
}
