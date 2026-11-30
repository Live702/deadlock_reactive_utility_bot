using Bot.Utility.ValveReplica;
using System.Text.RegularExpressions;
using Xunit;
// n2 06:57 / n1 06:59: CONTROL must seat team 2 on Delegation with native AI ON for everyone, and must refuse or say so when nothing is seated.
public class ReplicaSeatingTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>Regex.Replace(File.ReadAllText(Directory.GetFiles(Path.Combine(Root(),"FirstBot"),f,SearchOption.AllDirectories).Single()),@"//[^\n]*","");
 [Fact] public void TheObserveOnlyConfigurationOfRuns164To166IsRefused()
 {
  Assert.NotNull(ReplicaSeating.LaunchRefusal(false,false,"delegation"));      // N5_LEASHING_SLICE=0: no Delegation actor can exist
  Assert.NotNull(ReplicaSeating.LaunchRefusal(true,false,"delegation"));       // Delegation needs native-aim research mode
  Assert.NotNull(ReplicaSeating.LaunchRefusal(true,true,"ours"));
  Assert.Null(ReplicaSeating.LaunchRefusal(true,true,"delegation"));
 }
 [Fact] public void Team2DefaultsToDelegationUnderControl(){Assert.Equal("delegation",ReplicaSeating.Team2Executor(null));Assert.Equal("delegation",ReplicaSeating.Team2Executor(""));Assert.Equal("ours",ReplicaSeating.Team2Executor("ours"));}
 [Fact] public void TheGraceRunsFromTheRosterNotFromPluginLoad()
 {
  Assert.Equal(ReplicaSeating.Verdict.Waiting,ReplicaSeating.Check(0,6,null,25));         // run 167: 21 s after load, no bot yet: must NOT say zero seated
  Assert.Equal(ReplicaSeating.Verdict.Waiting,ReplicaSeating.Check(0,6,5,200));
  Assert.Equal(ReplicaSeating.Verdict.ZeroSeated,ReplicaSeating.Check(0,6,20,200));
  Assert.Equal(ReplicaSeating.Verdict.Partial,ReplicaSeating.Check(4,6,25,200));
  Assert.Equal(ReplicaSeating.Verdict.Seated,ReplicaSeating.Check(6,6,null,1));
  Assert.Equal(ReplicaSeating.Verdict.NoFixture,ReplicaSeating.Check(0,6,null,61));       // the fixture never ran: its own, named verdict
  Assert.NotEqual(ReplicaSeating.Verdict.Seated,ReplicaSeating.Check(0,0,3,100));
 }
 [Fact] public void ARegisterThatCannotRunIsRefusedAtLaunch(){Assert.NotNull(ReplicaSeating.LaunchRefusal(true,true,"delegation",false));}
 [Fact] public void ControlStartsTheLeashFixtureItselfAndTheRosterStartsTheGrace()
 {
  Assert.Contains("MetaBot.ReplicaControlFlag.Enabled&&LeashingNativeController.Enabled",Src("FirstBot.cs"));
  Assert.Contains("MetaBot.ReplicaControl.NoteRoster(GlobalVars.CurTime)",Src("FirstBot.LeashingFixture.cs"));
  Assert.Contains("N5_LEASH_TRACE_FILE",Src("ReplicaControl.cs"));
 }
 // The real path: the leash fixture adds team 3 natively and unregistered, the receipt reads the real Actors map, the guard runs every frame, ExecutorOf is the lookup.
 [Fact] public void TheFixtureSeatsTeam2OnlyAndTheReceiptReadsTheRealActorMap()
 {
  var f=Src("FirstBot.LeashingFixture.cs");var l=Src("LeashingNativeController.cs");var rc=Src("ReplicaControl.cs");var fb=Src("FirstBot.cs");
  Assert.Contains("seat.Team==3",f);Assert.Contains("_nativeSeats.Add(seat.Mode)",f);Assert.Contains("MetaBot.ReplicaControl.SeatingRefusal()",f);
  Assert.Contains("Actors.Values.Count(a=>a.Executor==MetaBot.Decision.Fixtures.LeashMovementExecutor.Delegation)",l);
  Assert.Contains("ReplicaSeating.Team2Executor(Environment.GetEnvironmentVariable(\"N5_LEASH_TEAM2_EXECUTOR\"))",l);
  Assert.Contains("N5_REPLICA_CONTROL_SEATED",rc);Assert.Contains("N5_REPLICA_CONTROL_SKIPPED",rc);Assert.Contains("MetaBot.ReplicaControl.CheckSeating(GlobalVars.CurTime)",fb);
  // team 3 is never registered: Register is reached only from ComposeForFrame for owned actors, and the native seat is not owned.
  Assert.DoesNotContain("_owned[pawn.EntityHandle]",f.Substring(f.IndexOf("if(NativeSeat(seat))"),f.IndexOf("continue;",f.IndexOf("if(NativeSeat(seat))"))-f.IndexOf("if(NativeSeat(seat))")));
 }
}
// n2 07:04 B1-B3 on 4f6c7cf.
public class ReplicaSeatingBlockersTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 static string Src(string f)=>System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Directory.GetFiles(Path.Combine(Root(),"FirstBot"),f,SearchOption.AllDirectories).Single()),@"//[^\n]*","");
 [Fact] public void B1TheObserverReadsTheTeam3ReferenceSeatsAtEverySite()
 {
  var o=Src("NativeBrainObserver.cs");
  Assert.Equal(2,System.Text.RegularExpressions.Regex.Matches(o,@"Concat\(ObserveFixture\.Handles\)\.Concat\(ObserveFixture\.ReferenceSeats\)").Count);
  Assert.Contains("!ObserveFixture.ReferenceSeats.Contains(handle)",o);
  Assert.Contains("ObserveFixture.ReferenceSeats.Add(pawn.EntityHandle)",Src("FirstBot.LeashingFixture.cs"));
 }
 [Fact] public void B2NoOrderFramesTakeTheYieldFormAndThePersonaCancelsNothing()
 {
  var n=Src("LeashingNativeController.NativeAim.cs");var d=Src("LeashingNativeController.Delegation.cs");
  Assert.Contains("MetaBot.ReplicaControl.NoOrderCommand(intent,a.Handle,GlobalVars.TickCount,a.Port.Parameters.Epoch)",n);
  Assert.Contains("bool utilityCancellation=!MetaBot.ReplicaControlFlag.Enabled&&",n);
  Assert.Contains("a.HotCancelNative&&!StopSeamEnabled&&!MetaBot.ReplicaControlFlag.Enabled",n);
  Assert.Contains("bool threatOverride=!MetaBot.ReplicaControlFlag.Enabled&&a.DelegationThreatOverride",d);
 }
 [Fact] public void B3TheBypassEnvRefusesTheLaunchAndIsOnTheReceipt()
 {
  Assert.Contains("ReplicaBypassEnv.Refusal(Environment.GetEnvironmentVariable)??",Src("ReplicaControl.cs"));
  Assert.Contains("ReplicaBypassEnv.Receipt(Environment.GetEnvironmentVariable)",Src("ConfigReceipt.cs"));
  Assert.Contains("MoveTimeout=120s(declared,not native)",Src("ReplicaControl.cs"));
 }
}
