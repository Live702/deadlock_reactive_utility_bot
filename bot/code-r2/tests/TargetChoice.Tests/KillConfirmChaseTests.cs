using Bot.Contracts;
using Bot.Utility;
using Xunit;
// N5_KILL_CONFIRM_CHASE: commitment until the kill or an abort; priced by the one formula.
public class KillConfirmChaseTests
{
 const float Dps=100;
 // Kill-confirm chase commitment.
 static KillConfirmSighting S(uint h,float hp,float distance=600,float max=1000)=>new(h,TargetKillValue.Assess(true,hp,max,Dps,600,0,1000),new(distance,0,0),distance);
 [Fact] public void BeginsOnlyOnASeenKillProjectedHeroNearby()
 {
  var c=new KillConfirmChase();
  c.Step(1,1,.9f,false,new[]{S(7,900)});Assert.False(c.Active);                 // full HP: not projected
  c.Step(1,1,.9f,false,new[]{S(7,100,distance:3000)});Assert.False(c.Active);   // too far
  c.Step(1,1,.2f,false,new[]{S(7,100)});Assert.False(c.Active);                 // own health under the retreat floor
  var unseen=new KillConfirmSighting(7,TargetKillValue.Assess(true,null,null,Dps,600,0,1000),new(0,0,0),100);
  c.Step(1,1,.9f,false,new[]{unseen});Assert.False(c.Active);                    // unseen HP never projects
  c.Step(1,1,.9f,false,new[]{S(7,100)});Assert.True(c.Active);Assert.Equal(7u,c.Target);
 }
 [Fact] public void KeepsUntilKillOrAbort()
 {
  KillConfirmChase Started(){var c=new KillConfirmChase();c.Step(1,1,.9f,false,new[]{S(7,100)});return c;}
  var c=Started();
  Assert.Equal(KillConfirmEnd.None,c.Step(2,1,.9f,false,ReadOnlySpan<KillConfirmSighting>.Empty));Assert.True(c.Active); // out of sight 1 s
  Assert.Equal(KillConfirmEnd.None,c.Step(2.2,1,.9f,false,new[]{S(7,300,800)}));Assert.Equal(800,c.LastPosition.X);   // seen again: refresh
  Assert.Equal(KillConfirmEnd.TargetLost,c.Step(3.8,1,.9f,false,ReadOnlySpan<KillConfirmSighting>.Empty));Assert.False(c.Active);
  Assert.Equal(KillConfirmEnd.Killed,Started().Step(2,1,.9f,true,ReadOnlySpan<KillConfirmSighting>.Empty));
  Assert.Equal(KillConfirmEnd.OwnHealthFloor,Started().Step(2,1,.25f,false,new[]{S(7,100)}));
  Assert.Equal(KillConfirmEnd.NewLife,Started().Step(2,2,.9f,false,new[]{S(7,100)}));
  var priced=Started();Assert.Equal(KillConfirmEnd.None,priced.Priced(3));Assert.Equal(KillConfirmEnd.ValueAtOrBelowZero,priced.Priced(0));Assert.False(priced.Active);
 }
 // USER priority 3: a SEEN hero at <= 1/4 HP begins a chase even when the kill is not projected inside 3 s of contact.
 [Fact] public void QuarterHealthSeenHeroBeginsAChase()
 {
  var e=TargetKillValue.Assess(true,500,2000,Dps,600,0,1000);
  Assert.False(KillConfirmChase.Projected(e));                                  // 500 HP at 100 DPS = 5 s: not projected
  Assert.True(KillConfirmChase.Begins(new(7,e,new(0,0,0),100,.25f)));
  Assert.False(KillConfirmChase.Begins(new(7,e,new(0,0,0),100,.26f)));
  Assert.False(KillConfirmChase.Begins(new(7,e,new(0,0,0),100)));               // no seen fraction: projection only
  var unseen=TargetKillValue.Assess(true,null,null,Dps,600,0,1000);
  Assert.False(KillConfirmChase.Begins(new(7,unseen,new(0,0,0),100,.1f)));      // an unseen HP never begins one
  var c=new KillConfirmChase();c.Step(1,1,.9f,false,new[]{new KillConfirmSighting(7,e,new(0,0,0),100,.25f)});Assert.True(c.Active);
 }
 // n2 (2b) N5_CHASE_TEAM_SIGHT: a team-seen recall keeps the chase from its OWN observation time.
 [Fact] public void TeamSeenRecallKeepsTheChaseFromItsObservationTime()
 {
  var c=new KillConfirmChase();c.Step(1,1,.9f,false,new[]{S(7,100)});Assert.True(c.Active);
  var recall=S(7,100) with{EvidenceAt=2.0};                                                    // seen by the team at 2.0
  Assert.Equal(KillConfirmEnd.None,c.Step(3.0,1,.9f,false,new[]{recall}));Assert.True(c.Active);
  Assert.Equal(KillConfirmEnd.None,c.Step(3.4,1,.9f,false,new[]{recall}));                    // 2.0 + 1.5 = 3.5: still kept
  Assert.Equal(KillConfirmEnd.TargetLost,c.Step(3.6,1,.9f,false,new[]{recall}));              // the same old recall cannot extend it
  var d=new KillConfirmChase();d.Step(1,1,.9f,false,new[]{S(7,100)});
  Assert.Equal(KillConfirmEnd.None,d.Step(5,1,.9f,false,new[]{S(7,100) with{EvidenceAt=4.9}}));// a fresh team sighting keeps it
 }
}
