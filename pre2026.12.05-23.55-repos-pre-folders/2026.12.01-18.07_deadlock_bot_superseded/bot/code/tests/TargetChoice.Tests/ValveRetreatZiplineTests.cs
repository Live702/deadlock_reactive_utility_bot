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
// D1 hosted (n8 17:58): node finder (nearest 3-D, same team, the working lane) + nearest-nav reachability.
public class ValveZiplineFinderTests
{
 static System.Numerics.Vector3 V(float x,float y,float z=0)=>new(x,y,z);
 static readonly ValveZipNode[] N={new(1,2,1,V(0,100)),new(2,2,1,V(0,50,300)),new(3,3,1,V(0,10)),new(4,2,4,V(0,5)),new(5,2,1,V(0,50,300))};
 [Fact] public void NearestIs3DSameTeamSameLaneFirstWinsTies()
 {
  Assert.Equal(1u,ValveZiplineFinder.Nearest(N,V(0,0),2,1)!.Value.Id);            // node 2 is nearer in 2-D but 300 u up: 3-D picks 1
  Assert.Equal(3u,ValveZiplineFinder.Nearest(N,V(0,0),3,1)!.Value.Id);            // team filter
  Assert.Equal(4u,ValveZiplineFinder.Nearest(N,V(0,0),2,4)!.Value.Id);            // lane filter
  Assert.Equal(4u,ValveZiplineFinder.Nearest(N,V(0,0),2,0)!.Value.Id);            // lane 0: no lane filter
  Assert.Equal(2u,ValveZiplineFinder.Nearest(N,V(0,50,300),2,1)!.Value.Id);       // tie at 0 between 2 and 5: the first wins
 }
 [Fact] public void FindReportsUnreadInputsAsUnknownAndNoNodeAsFalse()
 {
  Assert.Equal("RegistryUnread",ValveZiplineFinder.Find(null,V(0,0),2,1,_=>true).Note);
  Assert.Equal("WorkingLaneUnread",ValveZiplineFinder.Find(N,V(0,0),2,null,_=>true).Note);
  var none=ValveZiplineFinder.Find(N,V(0,0),2,6,_=>true);Assert.Null(none.Node);Assert.Equal(false,none.Reachable);
  Assert.Equal((true,false,false),ValveZiplineFinder.Facts(true,none));
  var found=ValveZiplineFinder.Find(N,V(0,0),2,1,_=>true);
  Assert.Equal((true,(bool?)null,(bool?)true),ValveZiplineFinder.Facts(true,found));                              // n2 18:45: the unread lane gate -> Unknown
  Assert.Equal((true,(bool?)true,(bool?)true),ValveZiplineFinder.Facts(true,found,laneGateRead:true));
  Assert.Equal((true,(bool?)null,(bool?)null),ValveZiplineFinder.Facts(true,ValveZiplineFinder.Find(null,V(0,0),2,1,_=>true)));
 }
 [Fact] public void TheThreeHostedFactsDecideTheVariantInStrict()
 {
  var D=ValveDifficulty.Medium;
  Assert.Equal(ValveSchedule.BotRetreatZipline,ValveRetreat.Decide(D,ValveRetreat.Input(10,100,ValveLaneFlag.Set,5000,true,true,true)).Schedule);
  Assert.False(ValveRetreat.Decide(D,ValveRetreat.Input(10,100,ValveLaneFlag.Set,5000,true,true,true)).VariantUnknown);
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,ValveRetreat.Input(10,100,ValveLaneFlag.Set,5000,true,false,false)).Schedule);   // no node -> walk, decided
  Assert.Equal(ValveSchedule.BotRetreatWalk,ValveRetreat.Decide(D,ValveRetreat.Input(10,100,ValveLaneFlag.Set,5000,false,true,true)).Schedule);   // not usable -> walk
  Assert.True(ValveRetreat.Decide(D,ValveRetreat.Input(10,100,ValveLaneFlag.Set,5000,true,null,null)).VariantUnknown);                            // unhosted -> Unknown
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverHostsTheFinderAndTheProjection()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"GameEntities.OfType<Schema.CCitadelZipLineNode>()","NavProjection.Projects(p,pawn,Bot.Utility.ValveReplica.ValveZiplineFinder.ReachMaxDistance)",
   "ZiplineNodeFound=zf.NodeFound,ZiplineReachable=zf.Reachable","n.Skipped is null?n.WorkingLane:null","zipFinder="})Assert.Contains(f,o);
  Assert.Equal(0x4990,ValveNativeOffsets.BotWorkingLane);
  var nav=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NavProjection.cs"));
  Assert.Single(System.Text.RegularExpressions.Regex.Matches(System.Text.RegularExpressions.Regex.Replace(nav,@"//[^\n]*",""),@"\bNav\."));Assert.Contains("Nav.GetNearestPoint(p,pawn,maxDistance)",nav);   // read-only projection only
 }
}
// The decoded lane gate (n8 18:47): (IsLaneActive AND node +0x946 == 0) OR the pawn has ZiplineIntro (108).
public class ValveZipLaneGateTests
{
 static System.Numerics.Vector3 V(float x,float y)=>new(x,y,0);
 static ValveZipNode Z(uint id,int lane,float y,bool? disabled)=>new(id,2,lane,V(0,y)){DisabledForPlayers=disabled};
 [Fact] public void LaneActiveIsDecoded()
 {
  Assert.Equal(true,ValveZiplineFinder.LaneActive(0,3));Assert.Equal(true,ValveZiplineFinder.LaneActive(4,0));Assert.Equal(true,ValveZiplineFinder.LaneActive(4,4));
  Assert.Equal(false,ValveZiplineFinder.LaneActive(4,6));Assert.Null(ValveZiplineFinder.LaneActive(4,null));
 }
 [Fact] public void ADisabledNodeIsSkippedUnlessZiplineIntro()
 {
  var nodes=new[]{Z(1,1,10,true),Z(2,1,50,false)};
  Assert.Equal(2u,ValveZiplineFinder.NearestGated(nodes,V(0,0),2,1,0,false).Node!.Value.Id);   // the nearer node is disabled for players
  Assert.Equal(1u,ValveZiplineFinder.NearestGated(nodes,V(0,0),2,1,0,true).Node!.Value.Id);    // ZiplineIntro accepts it
 }
 [Fact] public void AnUnreadGateOnANearerNodeIsUnknownButNotOnAFartherOne()
 {
  Assert.False(ValveZiplineFinder.NearestGated(new[]{Z(1,1,10,null),Z(2,1,50,false)},V(0,0),2,1,0,false).Known);
  var r=ValveZiplineFinder.NearestGated(new[]{Z(1,1,10,false),Z(2,1,50,null)},V(0,0),2,1,0,false);Assert.True(r.Known);Assert.Equal(1u,r.Node!.Value.Id);
  Assert.False(ValveZiplineFinder.NearestGated(new[]{Z(1,1,10,true)},V(0,0),2,1,0,null).Known);            // fails the gate, intro unread
 }
 [Fact] public void TheGatedFindingIsDecidedInStrict()
 {
  var f=ValveZiplineFinder.FindGated(new[]{Z(1,1,10,false)},V(0,0),2,1,0,false,_=>true);
  Assert.Equal((true,(bool?)true,(bool?)true),ValveZiplineFinder.Facts(true,f));
  Assert.Equal((true,(bool?)null,(bool?)null),ValveZiplineFinder.Facts(true,ValveZiplineFinder.FindGated(new[]{Z(1,1,10,null)},V(0,0),2,1,0,false,_=>true)));
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverReadsTheThreeGateInputs()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  foreach(var f in new[]{"ValveZiplineFinder.FindGated(","CV(\"citadel_active_lane\")","NativeObserveExtras.ModState(pawn,(EModifierState)108)","DisabledForPlayers=n.m_bDisableZippingToByPlayers"})Assert.Contains(f,o);
  Assert.Equal(0x946,ValveNativeOffsets.ZipNodeDisabledForPlayers);
 }
}
// n1 178 priority 1 (run 177 loop: 2,807 same-goal RETREAT_WALK Moves at 0.02 s). F not modelled + HP% in [15,20) is RetreatUnknown; ASSUMED took
// the declared threshold 20 and forced RETREAT_WALK even with the zipline usable, node found and reachable. The scheduler then raised ZiplineUsable
// (level) every frame, interrupted the walk, and the ladder picked the same walk again. Flag Assumed20Zipline: the Assumed20 retreat keeps the Decide upgrade rule.
public class ValveAssumed20ZiplineTests
{
 static ValveShadowObservation Obs(bool usable,bool flag)
  =>new ValveShadowObservation(true,170,1000,null,false,false,false,9000,false,false,false,null,null,null){ZiplineUsable=usable,ZiplineNodeFound=usable,ZiplineReachable=usable,Assumed20Zipline=flag};
 [Fact]public void Off_AssumedTwentyWalksEvenWithAUsableZipline_TheLoop()
  =>Assert.Equal(ValveSchedule.BotRetreatWalk,ValveShadow.Think(ValveDifficulty.Easy,Obs(true,false)).Assumed.Schedule);
 [Fact]public void On_AssumedTwentyUpgradesToTheZiplineWhenAllThreeFactsPass()
  =>Assert.Equal(ValveSchedule.BotRetreatZipline,ValveShadow.Think(ValveDifficulty.Easy,Obs(true,true)).Assumed.Schedule);
 [Fact]public void On_AssumedTwentyStillWalksWhenTheZiplineIsNotUsable()
  =>Assert.Equal(ValveSchedule.BotRetreatWalk,ValveShadow.Think(ValveDifficulty.Easy,Obs(false,true)).Assumed.Schedule);
 [Fact]public void TheFlagIsDefaultOffAndOnlyTheObserverFeedsIt()
 {
  string R(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot",f)),@"//[^\n]*","");
  Assert.Contains("Assumed20Zipline=Enabled&&Environment.GetEnvironmentVariable(\"N5_REPLICA_ASSUMED20_ZIPLINE\")==\"1\"",R("ReplicaControl.cs"));
  Assert.Contains("Assumed20Zipline=ReplicaControlFlag.Assumed20Zipline,",R("NativeBrainObserver.cs"));
 }
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
}
