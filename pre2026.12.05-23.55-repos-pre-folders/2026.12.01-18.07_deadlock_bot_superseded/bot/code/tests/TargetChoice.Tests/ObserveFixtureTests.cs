using System.Text.RegularExpressions;
using Xunit;
// N5_OBSERVE_FIXTURE (n2 13:44 conditions a-d): a source proof. The fixture adds the 6v6 seats with the leash
// fixture's own native calls and NOTHING else: no ownership, no controller, no commands, no AI toggle.
public class ObserveFixtureTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string Read(params string[] p)=>File.ReadAllText(Path.Combine(new[]{Root().FullName}.Concat(p).ToArray()));
 static string Code(string s)=>Regex.Replace(string.Join("\n",s.Split('\n').Select(l=>{int c=l.IndexOf("//",StringComparison.Ordinal);return c<0?l:l[..c];})),"(setup|reason|source)=\"[^\"]*\"","");
 static string Fixture=>Code(Read("FirstBot","FirstBot.ObserveFixture.cs"));
 [Theory]
 [InlineData("BotOwnership.Register")][InlineData("_owned[")][InlineData("_owned.Add")][InlineData("SetAiEnabled(false")][InlineData("LeashingNativeController")]
 [InlineData("ControllerHost")][InlineData("ExecuteCommand")][InlineData("Force")][InlineData("MoveTo")][InlineData("SetMoveInput")][InlineData("ApplyMovement")]
 [InlineData("Health=")][InlineData("SetHealth")][InlineData("Gold")][InlineData("Currency")][InlineData("GiveItem")][InlineData("Teleport")][InlineData("ConVar")]
 [InlineData("DIRECTION_COMMAND")][InlineData("Persona")]
 public void TheFixtureMakesNoOwnershipControlOrStateWrite(string forbidden)=>Assert.DoesNotContain(forbidden,Fixture);
 [Fact] public void ItUsesTheLeashFixturesExactNativeAddCall()
 {
  const string add="Bots.Add(Heroes.Inferno,seat.Team,plan.Spawn,BotDifficulty.Easy,assignLane:false)";  // same literal, wrapped in a stage in the fixture
  Assert.Contains(add,Code(Read("FirstBot","FirstBot.LeashingFixture.cs")));Assert.Contains(add,Fixture);
  Assert.Single(Regex.Matches(Fixture,@"Bots\.Add\("));
  Assert.Contains("pawn.SetBotLane((LaneColor)seat.Lane)",Fixture);
 }
 [Fact] public void ItUsesTheSharedSeatPlanAndThe6v6Seats()
 {
  Assert.Contains("PlanLeashSeats(seats,true,",Fixture);Assert.Contains("LeashingFixture.SixVSixSeats.ToArray().Where(",Fixture); // a subset of the 6v6 seats (N5_OBSERVE_FIXTURE_SEATS)Assert.Contains("forObserve:true",Fixture);
  Assert.Contains("PlanLeashSeats(LeashingFixture.Seats,LeashingFixture.M1,",Code(Read("FirstBot","FirstBot.LeashingFixture.cs")));
  var seats=Read("FirstBot","Decision","Fixtures","LeashingFixture.cs");
  Assert.Contains("m1Seats=[new(2,1,0),new(2,1,1),new(2,4,0),new(2,4,1),new(2,6,0),new(2,6,1),new(3,1,0),new(3,1,1),new(3,4,0),new(3,4,1),new(3,6,0),new(3,6,1)]",seats);
  Assert.Contains("SixVSixSeats=>m1Seats",seats);
 }
 [Fact] public void DefaultOffAndExclusiveWithOwnedFixturesAndRefusesWithAiOff()
 {
  var s=Fixture;
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_OBSERVE_FIXTURE\")==\"1\"",s);
  foreach(var f in new[]{"N5_LEASHING_SLICE","N5_LANE_AUTOSTART","N5_PROBE_AUTOSTART"})Assert.Contains(f,s);
  Assert.Contains("if(_owned.Count!=0)",s);Assert.Contains("Stage(\"ai-enable\",()=>Bots.AiEnabled||EnableNativeAiForObserve())",s);
 }
 [Fact] public void TheReadyPathOnlyAssignsTheLaneForObserveSeatsAndReturnsBeforeOwnedHandling()
 {
  var fb=Code(Read("FirstBot","FirstBot.cs"));
  int at=fb.IndexOf("ObserveFixture.Lanes.TryGetValue(pawn.EntityHandle,out int observeLane)",StringComparison.Ordinal);Assert.True(at>0);
  var block=fb[at..fb.IndexOf("return;",at,StringComparison.Ordinal)];
  Assert.Contains("SetBotLane",block);Assert.DoesNotContain("_owned",block);Assert.DoesNotContain("Register",block);
 }
 [Fact] public void TheObserverReadsTheUnownedSeats()
  =>Assert.Contains("BotOwnership.Snapshot().Concat(ObserveFixture.Handles).Concat(ObserveFixture.ReferenceSeats).Distinct()",Read("FirstBot","NativeBrainObserver.cs"));
 [Fact] public void NativeAiIsEnabledAtMostOnceTrueOnlyAfterTheBoundedPreMatchWaitAndLogged()
 {
  var s=Fixture;
  Assert.Single(Regex.Matches(s,@"SetAiEnabled\("));Assert.Contains("Bots.SetAiEnabled(true)",s);   // never false
  int wait=s.IndexOf("observe-ai-off-waiting",StringComparison.Ordinal),enable=s.IndexOf("Bots.SetAiEnabled(true)",StringComparison.Ordinal);
  Assert.True(wait>0&&wait<enable,"the pre-match wait precedes the enable");
  Assert.Contains("_observeFixtureAttempts<ObserveAiPreMatchRetries",s);Assert.Contains("ObserveAiPreMatchRetries=6",Read("FirstBot","FirstBot.ObserveFixture.cs"));
  Assert.Contains("\"observe-ai-enabled\"",s);Assert.Contains("observed=Bots.AiEnabled",s);Assert.Contains("_previousAi??=previous",s); // logged readback; restorable
 }
 [Fact] public void OwnedFixturesThatTurnAiOffCannotRunUnderObserve()
 {
  var fb=Code(Read("FirstBot","FirstBot.cs"));
  int tryAdd=fb.IndexOf("private bool TryAdd(string mode)",StringComparison.Ordinal);
  int guard=fb.IndexOf("if(ObserveFixture.Enabled)",tryAdd,StringComparison.Ordinal),leash=fb.IndexOf("TryAddLeashingFixture()",tryAdd,StringComparison.Ordinal);
  Assert.True(guard>tryAdd&&guard<leash,"observe guard precedes every owned fixture in TryAdd");
 }
 // Smoke 143: the fixture went silent after the AI enable. Cause (code read): the shared plan's snap log read seat.Persona,
 // which THROWS without leash persona inputs; Deadworks drops OnGameFrame exceptions silently.
 [Fact] public void ThePlanNeverReadsTheLeashPersonaForObserve()
 {
  var plan=Code(Read("FirstBot","FirstBot.LeashingFixture.cs"));
  int a=plan.IndexOf("PlanLeashSeats(ReadOnlySpan<LeashingSeat>",StringComparison.Ordinal),b=plan.IndexOf("return plans;",a,StringComparison.Ordinal);
  var body=plan[a..b];
  Assert.DoesNotMatch(@"(?<!\?)seat\.Persona(?!\s*:)",Regex.Replace(body,@"forObserve\?null:seat\.Persona",""));
  Assert.Contains("persona=forObserve?null:seat.Persona",body);
  Assert.Contains("bool forObserve=false",plan);                              // the leash fixture keeps logging its persona
 }
 [Fact] public void ObserveSeatsAreKeyedWithTheOrdinalSoTwelveDistinctSeats()
 {
  var s=Read("FirstBot","FirstBot.ObserveFixture.cs");
  Assert.Contains("ObserveKey(LeashingSeat seat)=>$\"observe-{seat.Team}-{seat.Lane}-{seat.Ordinal}\"",s);
  Assert.DoesNotContain("seat.Mode",Code(s));
 }
 [Theory]
 [InlineData("\"ai-enable\"")][InlineData("\"lane-geometry\"")][InlineData("\"seat-plan\"")][InlineData("\"add \"+ObserveKey(seat)")][InlineData("\"lane \"+ObserveKey(seat)")][InlineData("\"roster\"")]
 public void EveryStageIsWrappedInAFaultReceipt(string stage)=>Assert.Contains("Stage("+stage,Fixture);
 [Fact] public void NoThrowEscapesTheFrameAndTheFaultIsLoggedWithTypeAndMessage()
 {
  var s=Fixture;
  Assert.Contains("try{done=TryAddObserveFixture();}",s);Assert.Contains("catch(Exception error){ObserveFault(\"attempt\",error);done=false;}",s);
  Assert.Contains("error=error.GetType().FullName,error.Message,stackTop=top",s);Assert.Contains("\"observe-fixture-fault\"",s);Assert.Contains("\"N5_OBSERVE_FIXTURE_FAULT\"",s);
  Assert.Contains("_observeFixtureDone=done||++_observeFixtureAttempts>=12",s);   // a throwing attempt still counts
 }
 [Fact] public void ThePlanAndAddsRunInTheSameAttemptAsTheAiEnable()
 {
  var s=Fixture;int ai=s.IndexOf("Stage(\"ai-enable\"",StringComparison.Ordinal),plan=s.IndexOf("Stage(\"seat-plan\"",StringComparison.Ordinal),add=s.IndexOf("Stage(\"add \"",StringComparison.Ordinal);
  Assert.True(ai>0&&ai<plan&&plan<add);Assert.Contains("\"observe-fixture-plan\"",s);
 }
}
