using Bot.Utility;
using Xunit;
// N5_OBSERVE_FIXTURE_SEATS / _LANE: controlled seat counts for n5's differential cases.
public class ObserveFixtureSeatsTests
{
 static IReadOnlyList<(int Team,int Lane,int Ordinal)>? S(string? seats,string? lane=null)=>ObserveFixtureSeats.Select(seats,lane,out _);
 [Fact] public void UnsetOr12IsTheFull6v6()
 {Assert.Equal(12,S(null)!.Count);Assert.Equal(12,S("12")!.Count);Assert.Equal(12,S("")!.Count);Assert.Equal(12,S(null)!.Distinct().Count());}
 [Fact] public void ZeroIsAControlWithNoSeats()=>Assert.Empty(S("0")!);
 [Fact] public void OneIsAnAmberSeatInTheChosenLaneDefault1()
 {Assert.Equal(new[]{(2,1,0)},S("1"));Assert.Equal(new[]{(2,4,0)},S("1","4"));Assert.Equal(new[]{(2,6,0)},S("1","6"));}
 [Fact] public void TwoIsA1v1InTheChosenLane()=>Assert.Equal(new[]{(2,6,0),(3,6,0)},S("2","6"));
 [Theory][InlineData("3",null)][InlineData("6",null)][InlineData("x",null)][InlineData("1","2")][InlineData("2","0")][InlineData("2","lane")]
 public void AnythingElseRefusesWithAReason(string seats,string? lane){Assert.Null(ObserveFixtureSeats.Select(seats,lane,out var why));Assert.Contains("must be",why);}
 [Fact] public void EverySelectionIsASubsetOfThe6v6Seats()
 {foreach(var c in new[]{("1","1"),("1","4"),("2","6"),("0","1")})Assert.All(S(c.Item1,c.Item2)!,x=>Assert.Contains(x,ObserveFixtureSeats.SixVSix));}
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheFixtureFiltersTheSameSeatPlanAndReportsTheChoice()
 {
  var s=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","FirstBot.ObserveFixture.cs"));
  Assert.Contains("Bot.Utility.ObserveFixtureSeats.Select(Environment.GetEnvironmentVariable(\"N5_OBSERVE_FIXTURE_SEATS\"),Environment.GetEnvironmentVariable(\"N5_OBSERVE_FIXTURE_LANE\")",s);
  Assert.Contains("PlanLeashSeats(seats,true,",s);Assert.Contains("complete=seats.All(",s);Assert.Contains("seats=seatReason",s);
  var fixture=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","Decision","Fixtures","LeashingFixture.cs"));
  Assert.Contains("m1Seats=[new(2,1,0),new(2,1,1),new(2,4,0),new(2,4,1),new(2,6,0),new(2,6,1),new(3,1,0),new(3,1,1),new(3,4,0),new(3,4,1),new(3,6,0),new(3,6,1)]",fixture); // = ObserveFixtureSeats.SixVSix
 }
}
