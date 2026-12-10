using Bot.Utility;
using Xunit;
// FAB ALWAYS take and deny souls (n4 Claude, 2026.11.27). Mechanics: n8 17:20 (item_xp, ~0.7 s window, denies native-on).
public class SoulHintTests
{
 static SoulHintInput I(bool safe=true,float hp=1,bool fight=false,int enemies=0,int allies=0)=>new(2,hp,safe,new(hp,enemies,allies,false),1500,100,fight);
 static SoulOrbView O(uint h,float d,int team,float from=99.8f,float until=100.5f)=>new(h,d,team,from,until);

 [Fact] public void OwnershipFromDeadTrooperTeam()
 {
  Assert.Equal(SoulHintAction.Secure,SoulHintPolicy.ActionFor(2,3)); // enemy trooper died: our orb
  Assert.Equal(SoulHintAction.Deny,SoulHintPolicy.ActionFor(2,2));   // our trooper died: their orb
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.ActionFor(2,null));
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.ActionFor(2,4));
 }
 [Fact] public void ShootableOnlyInsideTheWindow()
 {
  Assert.True(SoulHintPolicy.Shootable(O(1,100,3,from:99,until:100.7f),100));
  Assert.True(SoulHintPolicy.Shootable(O(1,100,3,from:100.1f,until:100.7f),100)); // lead 0.15 s
  Assert.False(SoulHintPolicy.Shootable(O(1,100,3,from:100.3f,until:100.9f),100));
  Assert.False(SoulHintPolicy.Shootable(O(1,100,3,from:99,until:99.9f),100));
  Assert.False(SoulHintPolicy.Shootable(new(1,100,3,99,null),100)); // unknown end: no claim
 }
 [Fact] public void SecureBeatsDenyThenNearest()
 {
  var h=SoulHintPolicy.Choose(I(),[O(1,200,2),O(2,900,3),O(3,400,3)]);
  Assert.Equal(SoulHintAction.Secure,h.Action);Assert.Equal(3u,h.Handle);Assert.Equal("SecureOwnOrb",h.Reason);
  Assert.Equal(100.5f,h.Until,3);
 }
 [Fact] public void DenyOnlyWhenSafeAndHealthy()
 {
  Assert.Equal(SoulHintAction.Deny,SoulHintPolicy.Choose(I(),[O(1,200,2)]).Action);
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.Choose(I(safe:false),[O(1,200,2)]).Action);
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.Choose(I(hp:.2f),[O(1,200,2)]).Action);
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.Choose(I(enemies:2),[O(1,200,2)]).Action); // very diveable
  Assert.Equal(SoulHintAction.Secure,SoulHintPolicy.Choose(I(safe:false),[O(1,200,3)]).Action); // securing our own orb needs no safe area
 }
 [Fact] public void CommitmentsAndRangeAreRespected()
 {
  Assert.Equal("HeroFightCommitted",SoulHintPolicy.Choose(I(fight:true),[O(1,200,3)]).Reason);
  Assert.Equal("ImmediateDeathThreat",SoulHintPolicy.Choose(I(hp:.02f),[O(1,200,3)]).Reason);
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.Choose(I(),[O(1,1600,3)]).Action);
  Assert.Equal(SoulHintAction.None,SoulHintPolicy.Choose(I(),[]).Action);
 }
 [Fact] public void HoldIsCappedByWindowAndMaximum()
 {
  var h=SoulHintPolicy.Choose(I(),[O(1,200,3,from:99,until:103)]);
  Assert.Equal(100+SoulHintPolicy.MaximumHoldSeconds,h.Until,3);
 }
}
