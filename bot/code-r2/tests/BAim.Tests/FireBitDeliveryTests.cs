using MetaBot.Model;
using Xunit;
// Run 107 (n9 04:38): 0 Attack bits in 180,477 commands. Usercmds are consumed 1-2 ticks after the intent is planned,
// and the old filter kept Attack only on tick == DecisionTick. The fire bit now belongs to the first consuming callback.
public class FireBitDeliveryTests
{
 const ulong Attack=1,Forward=8;
 static readonly ScalarCommandIntent I=new(10,12,true,1,0,0,0,0,Attack|Forward,Attack|Forward,0,CurrentFireOnly:true);
 [Fact] public void OldRuleStrippedEveryLaggedCommand()=>Assert.Equal(Forward,I.Buttons1At(11)); // the run 107 defect
 [Theory,InlineData(10),InlineData(11),InlineData(12)]
 public void AttackSurvivesTheFirstConsumingCallbackAtAnyLagUpToExpiry(int tick)
 {Assert.Equal(Attack|Forward,I.Buttons1At(tick,tick));Assert.Equal(Attack|Forward,I.Buttons2At(tick,tick));}
 [Fact] public void RetainedIntentReusedLaterLosesAttackKeepsMovement()
 {Assert.Equal(Forward,I.Buttons1At(12,11));Assert.Equal(Forward,I.Buttons2At(12,11));}
 [Fact] public void NoFireOutsideTheIntentWindow(){Assert.Equal(Forward,I.Buttons1At(13,13));Assert.Equal(Forward,I.Buttons1At(9,9));}
 [Fact] public void WithoutCurrentFireOnlyNothingIsFiltered()=>Assert.Equal(Attack|Forward,(I with{CurrentFireOnly=false}).Buttons1At(12,11));
}
