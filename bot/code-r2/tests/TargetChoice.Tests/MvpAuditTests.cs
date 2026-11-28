using Bot.Utility;
using Xunit;
// MVP audit (n1 05:10): N5_FIGHT_JOIN_RADIUS, N5_PUSH_T3_AFTER_WALKER, N5_PEEL_ORDER.
public class MvpAuditTests
{
 [Fact] public void JoinFightsWithin60m()
 {
  Assert.True(ChooserPriority.JoinFightInReach(2360));Assert.False(ChooserPriority.JoinFightInReach(2361));
  Assert.False(ChooserPriority.JoinFightInReach(float.NaN));Assert.False(ChooserPriority.JoinFightInReach(-1));
 }
 [Fact] public void T3OnlyAfterTheLaneWalkerFalls()
 {
  Assert.True(ChooserPriority.SplitPushRole("guardian",true,true));Assert.True(ChooserPriority.SplitPushRole("walker",true,false));
  Assert.False(ChooserPriority.SplitPushRole("barrack",true,true));   // Walker still up
  Assert.True(ChooserPriority.SplitPushRole("barrack",false,true));   // Walker down: crash into T3
  Assert.False(ChooserPriority.SplitPushRole("barrack",false,false)); // OFF unchanged
  Assert.False(ChooserPriority.SplitPushRole("shrine",false,true));
 }
 [Fact] public void PeelOrderBeatsScore()
 {
  Assert.True(ChooserPriority.DefendBetter("walker",1,"guardian",50,true));
  Assert.True(ChooserPriority.DefendBetter("shrine",1,"walker",50,true));
  Assert.True(ChooserPriority.DefendBetter("barrack",1,"guardian",50,true));
  Assert.False(ChooserPriority.DefendBetter("guardian",99,"barrack",1,true));
  Assert.True(ChooserPriority.DefendBetter("guardian",9,"guardian",5,true));  // same tier: score
  Assert.True(ChooserPriority.DefendBetter("guardian",1,null,0,false));
  Assert.False(ChooserPriority.DefendBetter("walker",float.NaN,null,0,false));
 }
}
