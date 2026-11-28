using Bot.Contracts;
using Bot.Utility;
using Xunit;
using G=Bot.Utility.GuardianGoalGuard.Guardian;
// n1 05:3x: the mover goal never lands inside an untanked enemy Guardian's range (N5_GUARDIAN_GOAL_GUARD).
public class GuardianGoalGuardTests
{
 static readonly WorldPoint Gp=new(0,0,250);
 static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
 [Fact]public void AGoalInsideAnUntankedGuardianMovesToTheEdgeOnTheSameBearing()
 {
  var r=GuardianGoalGuard.Apply(new(600,0,100),new(2000,0,100),[new G(7,Gp,1300,false)]);
  Assert.True(r.Changed);Assert.Equal(7u,r.Guardian);Assert.True(H(r.Goal,Gp)>1300+GuardianGoalGuard.Margin);Assert.Equal(0,r.Goal.Y,3);Assert.True(r.Goal.X>0);
  Assert.Equal(100,r.Goal.Z);   // z kept; the host snaps to the nav mesh
 }
 [Fact]public void ATankedGuardianDoesNotMoveTheGoal()
  =>Assert.False(GuardianGoalGuard.Apply(new(600,0,100),new(2000,0,100),[new G(7,Gp,1300,true)]).Changed);
 [Fact]public void AGoalOutsideTheRangeAndMarginIsUnchanged()
 {
  Assert.False(GuardianGoalGuard.Apply(new(1401,0,0),new(2000,0,0),[new G(7,Gp,1300,false)]).Changed);
  Assert.True(GuardianGoalGuard.Apply(new(1399,0,0),new(2000,0,0),[new G(7,Gp,1300,false)]).Changed);   // inside the 100 u margin
 }
 [Fact]public void AGoalOnTheGuardianUsesTheBotsOwnBearing()
 {
  var r=GuardianGoalGuard.Apply(new(0,0,0),new(0,-3000,0),[new G(7,Gp,1300,false)]);
  Assert.True(r.Changed);Assert.True(r.Goal.Y< -1400);Assert.Equal(0,r.Goal.X,3);
 }
 [Fact]public void OverlappingRangesFallBackToHoldingOurOwnSafePosition()
 {
  G[] gs=[new G(1,Gp,1300,false),new G(2,new(2500,0,0),1300,false)];
  var self=new WorldPoint(0,5000,0);
  var r=GuardianGoalGuard.Apply(new(1000,0,0),self,gs);   // the union along the line cannot be escaped on that bearing
  Assert.True(r.Changed);foreach(var g in gs)Assert.False(GuardianGoalGuard.Inside(r.Goal,g));
 }
 [Fact]public void InsideOverlapWeStepOutFromTheNearestGuardian()
 {
  G[] gs=[new G(1,Gp,1300,false),new G(2,new(2500,0,0),1300,false)];
  var r=GuardianGoalGuard.Apply(new(1000,0,0),new(200,300,0),gs);
  Assert.True(r.Changed);Assert.False(GuardianGoalGuard.Inside(r.Goal,gs[0]));
 }
 [Fact]public void UnknownRangeOrBadInputChangesNothing()
 {
  Assert.False(GuardianGoalGuard.Apply(new(600,0,0),new(2000,0,0),[new G(7,Gp,null,false)]).Changed);
  Assert.False(GuardianGoalGuard.Apply(new(float.NaN,0,0),new(2000,0,0),[new G(7,Gp,1300,false)]).Changed);
  Assert.False(GuardianGoalGuard.Apply(new(0,0,0),new(0,0,0),[new G(7,Gp,1300,false)]).Changed);   // no bearing at all
 }
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void TheUsercmdPathReadsOnlyTheInLeaseSnapshot()
 {
  // Run 112/113: reading a.Admitted from the usercmd path raised millions of read-after-completed-lease violations.
  string s=Source("LeashingNativeController.GuardianGoalGuard.cs"),host=Source("LeashingNativeController.cs");
  int use=s.IndexOf("private static void OwnGuardianGoalGuard(",StringComparison.Ordinal);Assert.True(use>0);
  Assert.DoesNotContain("Admitted",s[use..]);
  Assert.Contains("CaptureGuardianGoalFacts(a);",host);
  Assert.True(host.IndexOf("PrepareGuardianStand(a,pawn);",StringComparison.Ordinal)<host.IndexOf("CaptureGuardianGoalFacts(a);",StringComparison.Ordinal));
  Assert.Contains("age<=GuardianGoalFactsMaximumAge",s);
 }
 [Fact]public void FlaggedOnTheAiOffMoverGoalBeforeUnstickAndMoveTo()
 {
  string s=Source("LeashingNativeController.GuardianGoalGuard.cs"),host=Source("LeashingNativeController.cs");
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_GUARDIAN_GOAL_GUARD\")==\"1\"",s);Assert.DoesNotContain("FindPath(",s);
  int guard=host.IndexOf("OwnGuardianGoalGuard(a,pawn,",StringComparison.Ordinal),unstick=host.IndexOf("var unstick=OwnUnstickPlan(",StringComparison.Ordinal),moveTo=host.IndexOf("brain.MoveTo(move",StringComparison.Ordinal);
  Assert.True(guard>0&&guard<unstick&&unstick<moveTo,"guard runs on the final goal before unstick and MoveTo");
 }
}
// Run 109's costly episode: goals OUTSIDE the range, the walk to them crossed it.
public class GuardianRouteGuardTests
{
 static readonly WorldPoint Amber=new(0,-1792,0);
 static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
 static Bot.Utility.GuardianGoalGuard.Guardian G(bool tanked=false)=>new(1,Amber,1300,tanked);
 [Fact]public void Run109InsideTheRangeWithAFarGoalExitsRadiallyFirst()
 {
  // 14:06: Sapphire bot at (1284,-1658), 1,291 u from the Amber Guardian; CatchWave goal (-4838,5377).
  var r=GuardianGoalGuard.Apply(new(-4838,5377,0),new(1284,-1658,0),[G()]);
  Assert.True(r.Changed);Assert.Equal(GuardianGoalGuard.RouteKind.Exit,r.Route);
  Assert.True(H(r.Goal,Amber)>1400);Assert.True(r.Goal.X>1284,"exit on our own outward bearing");
 }
 [Fact]public void Run109EscapeThroughTheRangeGoesAroundTheEdge()
 {
  // Outside the range, at (1500,-2600); the straight line to the escape goal (-87,1041) cuts the range.
  var r=GuardianGoalGuard.Apply(new(-87,1041,0),new(1500,-2600,0),[G()]);
  Assert.True(r.Changed);Assert.Equal(GuardianGoalGuard.RouteKind.Around,r.Route);
  Assert.True(H(r.Goal,Amber)>1400,"the waypoint is on the safe ring");
 }
 [Fact]public void AnOutwardGoalFromInsideIsKeptAndAClearRouteIsUntouched()
 {
  Assert.False(GuardianGoalGuard.Apply(new(4000,-1700,0),new(1284,-1658,0),[G()]).Changed);   // already leaving
  Assert.False(GuardianGoalGuard.Apply(new(5000,3000,0),new(3000,0,0),[G()]).Changed);         // line stays clear
 }
 [Fact]public void ATankedGuardianNeverBendsTheRoute()
  =>Assert.False(GuardianGoalGuard.Apply(new(-4838,5377,0),new(1284,-1658,0),[G(true)]).Changed);
 [Fact]public void WalkingTheRingConvergesAroundTheGuardian()
 {
  // Re-apply each step as the mover would: the bot circles at the ring and ends on the far side without entering.
  var self=new WorldPoint(1500,-2600,0);var goal=new WorldPoint(-87,1041,0);bool entered=false;
  for(int i=0;i<60;i++)
  {
   var r=GuardianGoalGuard.Apply(goal,self,[G()]);var to=r.Goal;float dx=to.X-self.X,dy=to.Y-self.Y,l=MathF.Sqrt(dx*dx+dy*dy);
   if(l<1)break;float s=MathF.Min(150,l);self=new(self.X+dx/l*s,self.Y+dy/l*s,0);
   if(H(self,Amber)<1300)entered=true;
   if(!r.Changed&&H(self,goal)<200)break;
  }
  Assert.False(entered,"never inside the Guardian's range");Assert.True(H(self,goal)<400,$"reached the goal: {H(self,goal)}");
 }
}

// Run 116 death: a FightHero dive under a Guardian with our wave in range; admitted range 1,000 against 1,300.
public class GuardianGuardStrictTests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void StrictModeFloorsTheRangeAndUsesOnlyTheOneTankFact()
 {
  string s=Source("LeashingNativeController.GuardianGoalGuard.cs");
  Assert.Contains("GuardianGuardStrictEnabled=Environment.GetEnvironmentVariable(\"N5_GUARDIAN_GUARD_STRICT\")==\"1\";",s);
  Assert.Contains("if(GuardianGuardStrictEnabled)range=MathF.Max(range??0,GuardianAttackRangeFloor);",s);
  // n2 07:24: the ONE tank fact (seen or n4's inference), no extra FightHero rule of ours.
  Assert.Contains("bool tanked=e.Fields.HasFlag(PolicyField.VisibleStructureTarget)&&e.StructureTankedByFriendly==true;",s);
  Assert.Contains("if(GuardianGuardStrictEnabled&&a.Activity==ActivityKind.FightHero)tanked=false;",s);   // n1 07:5x reinstated
  Assert.Contains("if(!tanked&&!GuardianGuardStrictEnabled&&range is{} r)foreach",s);   // own troopers in range no longer count as tanking
 }
 [Fact]public void TheRun116DiveIsGuarded()
 {
  // 9:01: Amber bot at (7743,24) chasing toward the Sapphire Guardian (~(8100,1900)); untanked, 1,300 u range.
  var g=new Bot.Utility.GuardianGoalGuard.Guardian(1,new(8100,1900,0),1300,false);
  var r=Bot.Utility.GuardianGoalGuard.Apply(new(8000,1800,0),new(7743,24,0),[g]);
  Assert.True(r.Changed);Assert.False(Bot.Utility.GuardianGoalGuard.Inside(r.Goal,g)&&MathF.Sqrt((r.Goal.X-8100)*(r.Goal.X-8100)+(r.Goal.Y-1900)*(r.Goal.Y-1900))<1300);
 }
}

// n5 07:35 J21: run 116/117 ENDING goals fenced by far Guardians' route rule.
public class GuardianGuardJ21Tests
{
 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 [Fact]public void AFarGuardianWhoseDiskALongLineCutsDoesNotBendTheRoute()
 {
  // Run 116 receipt: Amber at ~14,000 u from a PressureStructure goal; the line cut the mid Sapphire Guardian (0,1792)
  // 7,000 u away from us. Not imminent: unchanged.
  var g=new Bot.Utility.GuardianGoalGuard.Guardian(1,new(0,1792,0),1000,false);
  Assert.False(Bot.Utility.GuardianGoalGuard.Apply(new(-7292,789,0),new(6500,3500,0),[g]).Changed);
 }
 [Fact]public void ANearCrossingIsStillGuarded()
 {
  var g=new Bot.Utility.GuardianGoalGuard.Guardian(1,new(0,-1792,0),1300,false);
  Assert.True(Bot.Utility.GuardianGoalGuard.Apply(new(-87,1041,0),new(1500,-2600,0),[g]).Changed);   // 1,704 u away: imminent
 }
 [Fact]public void NoBlanketEndingExemptionAndOnlyLaneGuardiansAreGuarded()
 {
  string s=Source("LeashingNativeController.GuardianGoalGuard.cs");
  Assert.DoesNotContain("Phase==GamePhase.ENDING&&a.Activity is ActivityKind.PressureStructure",s);   // n2: no blanket ENDING exemption
  Assert.Contains("e.StructureRole!=\"guardian\"",s);   // lane Guardians (tier 1) only: not barrack/T3, shrine, patron, walker
 }
}

// Run 123: Escape/RetreatHeal at 750-940 u from an untanked Guardian after the wave died (N5_RETREAT_DISC_EXIT).
public class RetreatDiscExitTests
{
 static float H(WorldPoint a,WorldPoint b)=>MathF.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Y-b.Y)*(a.Y-b.Y));
 [Fact]public void ADiagonalOutwardRetreatInsideTheDiscExitsRadiallyFirst()
 {
  // Run 123 sample: Amber bot at (7964,998), 873 u from the Sapphire Guardian (8128,1856); its retreat goal leads
  // outward but diagonally (cos ~0.7), which the normal rule keeps.
  var g=new Bot.Utility.GuardianGoalGuard.Guardian(1,new(8128,1856,0),1300,false);
  var self=new WorldPoint(7964,998,0);var goal=new WorldPoint(6000,-200,0);
  Assert.False(Bot.Utility.GuardianGoalGuard.Apply(goal,self,[g]).Changed);                   // old behaviour: kept
  var r=Bot.Utility.GuardianGoalGuard.Apply(goal,self,[g],retreat:true);
  Assert.True(r.Changed);Assert.Equal(Bot.Utility.GuardianGoalGuard.RouteKind.Exit,r.Route);
  // radial: on the line from the Guardian through us, outside the range
  float cross=MathF.Abs((self.X-8128)*(r.Goal.Y-1856)-(self.Y-1856)*(r.Goal.X-8128));
  Assert.True(H(r.Goal,g.Position)>1400);Assert.True(cross/H(r.Goal,g.Position)<1,"radial");
 }
 [Fact]public void ATankedGuardianOrAnOutsideRetreatIsUnchanged()
 {
  var self=new WorldPoint(7964,998,0);var goal=new WorldPoint(6000,-200,0);
  Assert.False(Bot.Utility.GuardianGoalGuard.Apply(goal,self,[new(1,new(8128,1856,0),1300,true)],retreat:true).Changed);
  Assert.False(Bot.Utility.GuardianGoalGuard.Apply(new(3000,-3000,0),new(5000,-2000,0),[new(1,new(8128,1856,0),1300,false)],retreat:true).Changed);
 }
}
