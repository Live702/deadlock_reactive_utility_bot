using System.Numerics;
using Bot.Utility.ValveReplica;
using Xunit;
// n6 (n2 16:52): in EXACT mode the live host uses Valve's own base points for the DEFEND_BASE census and the front.
public class ValveExactBaseHostTests
{
 static readonly Dictionary<int,Vector3[]> Lanes=new(){[1]=new[]{new Vector3(0,-9000,0),new(0,0,0),new(0,9000,0)}};
 static readonly List<ValveReplayStructure> S=new(){new(2,"patron",true,new(0,-9000,0)),new(3,"patron",true,new(0,9000,0))};
 static readonly List<ValveReplayHero> H=new(){new(1,2,true,new(0,-3000,0),1),new(9,3,true,new(0,-3500,0),1)};     // enemy 5500 u from our Patron
 [Fact] public void WithoutExactBasesTheHostKeepsThePatron()
  =>Assert.Equal(false,new ValveReplayHost(Lanes).Host(2,1,new(0,-3000,0),0,S,H,ValveDifficulty.Medium,new ValveRandom(1),1).DefendBase);
 [Fact] public void AnExactBaseDrivesTheDefendBaseCensus()
  =>Assert.Equal(true,new ValveReplayHost(Lanes).Host(2,1,new(0,-3000,0),0,S,H,ValveDifficulty.Medium,new ValveRandom(1),1,null,new Dictionary<int,Vector3>{[2]=new(0,-4000,0)}).DefendBase);
 [Fact] public void TheSharedThinkPassesBasePointsToTheHost()
 {
  var o=new ValveShadowObservation(true,1000,1000,4,false,false,false,null,false,false,false,null,null,null);
  ValveHostedThink.Think(ValveDifficulty.Medium,o,new ValveReplayHost(Lanes),new ValveRandom(1),new(2,1,new(0,-3000,0),0,S,H,1,null){BasePoints=new Dictionary<int,Vector3>{[2]=new(0,-4000,0)}},out var hosted);
  Assert.Equal(true,hosted!.Value.DefendBase);
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheObserverPassesExactBasesOnlyInExactMode()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("BasePoints=ExactBasePoints(mode,exactErrors)",o);Assert.Contains("if(mode!=Bot.Utility.ValveReplica.ValveInputMode.Exact)return null;",o);
  Assert.Contains("NativeFieldReader.ValveBase(t,errors)",o);
 }
}
