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
 [Fact] public void ZeroSeatedAfterTheGraceIsReportedNotSilent()
 {
  Assert.Equal(ReplicaSeating.Verdict.Waiting,ReplicaSeating.Check(0,6,5));
  Assert.Equal(ReplicaSeating.Verdict.ZeroSeated,ReplicaSeating.Check(0,6,20));
  Assert.Equal(ReplicaSeating.Verdict.Partial,ReplicaSeating.Check(4,6,25));
  Assert.Equal(ReplicaSeating.Verdict.Seated,ReplicaSeating.Check(6,6,1));
  Assert.NotEqual(ReplicaSeating.Verdict.Seated,ReplicaSeating.Check(0,0,100));  // zero expected never counts as seated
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
