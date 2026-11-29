using Bot.Utility.ValveReplica;
using Xunit;
// Run 150 identity check (n1 17:3x): RETREAT_ZIPLINE vs RETREAT_WALK. Valve's upgrade tracked the zipline ability's usable
// state exactly (65 / 65 usable -> zipline, 46 / 46 not usable -> walk).
public class ValveRetreatZiplineTests
{
 static ValveRetreatDecision D(bool? usable,float home=9000)=>ValveRetreat.Decide(ValveDifficulty.Easy,ValveRetreat.Input(100,1000,ValveLaneFlag.NotModeled,home,usable));
 [Fact]public void UsableZiplineUpgradesTheRetreat()=>Assert.Equal(ValveSchedule.BotRetreatZipline,D(true).Schedule);
 [Fact]public void AZiplineInItsDamageLockoutWalks()=>Assert.Equal(ValveSchedule.BotRetreatWalk,D(false).Schedule);
 [Fact]public void UnknownUsableDoesNotUpgrade()=>Assert.Equal(ValveSchedule.BotRetreatWalk,D(null).Schedule);
 [Fact]public void AtHomeItIdlesWhateverTheZipline()=>Assert.Equal(ValveSchedule.BotIdle,D(true,100).Schedule);
 [Fact]public void TheShadowCarriesTheUsableFactIntoTheLadder()
 {
  var o=new ValveShadowObservation(true,100,1000,null,false,false,false,9000,false,false,false,null,null,null){ZiplineUsable=true};
  // n2 17:48: STRICT stays Unknown (node finder + reachability unhosted); ASSUMED carries n7's usable mapping, INTERPRETED.
  var r=ValveShadow.Think(ValveDifficulty.Easy,o);
  Assert.Contains("08 Retreat",r.Strict.UnknownSkipped);Assert.NotEqual(ValveSchedule.BotRetreatZipline,r.Strict.Schedule);
  Assert.Equal(ValveSchedule.BotRetreatZipline,r.Assumed.Schedule);Assert.Contains("INTERPRETED:usable->node+reach",r.Retreat.Reason);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveShadow.Think(ValveDifficulty.Easy,o with{ZiplineUsable=false}).Assumed.Schedule);
 }
 // The live usable test itself (n8 spec 13): in the fountain now >= cooldown end; elsewhere damaged unset or now >= damaged + 3.
 [Fact]public void Run150WalkRowsWereInsideThe3sDamageLockout()
 {
  Assert.False(ValveZiplineData.UsableFair(false,63.7f,0,63.390625f));    // run 150 actor row at 63.7 s: damaged 0.3 s before
  Assert.True(ValveZiplineData.UsableFair(false,66.5f,0,63.390625f));
 }
}
