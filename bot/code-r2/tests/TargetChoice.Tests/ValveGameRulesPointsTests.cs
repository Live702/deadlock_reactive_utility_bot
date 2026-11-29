using System.Numerics;
using System.Text.RegularExpressions;
using Bot.Utility.ValveReplica;
using Xunit;
// Valve's exact home / base (GameRules +0x16b8 / +0x16c4, +0x100 / +0x104) replace the substitutes, read-only and guarded.
public class ValveGameRulesPointsTests
{
 [Fact] public void OffsetsAreTheDecodedOnes()
  =>Assert.Equal((0x100,0x104,0x16b8,0x16c4),(ValveGameRulesOffsets.BaseHandleTeam2,ValveGameRulesOffsets.BaseHandleTeam3,ValveGameRulesOffsets.HomeTeam2,ValveGameRulesOffsets.HomeTeam3));
 [Fact] public void PlausibilityRejectsGarbage()
 {
  Assert.True(ValveGameRulesPoints.Plausible(new(-1280,-10016,1231)));
  Assert.False(ValveGameRulesPoints.Plausible(Vector3.Zero));Assert.False(ValveGameRulesPoints.Plausible(new(float.NaN,0,0)));
  Assert.False(ValveGameRulesPoints.Plausible(new(1e9f,0,0)));Assert.False(ValveGameRulesPoints.Plausible(new(0,0,1e5f)));
  Assert.False(ValveGameRulesPoints.PlausibleHandle(0));Assert.False(ValveGameRulesPoints.PlausibleHandle(0xFFFFFFFF));Assert.True(ValveGameRulesPoints.PlausibleHandle(1234));
 }
 [Fact] public void TheExactPointWinsElseTheSubstituteWithItsSource()
 {
  Assert.Equal((new Vector3(1,2,3),"gamerules:+0x16b8"),ValveGameRulesPoints.Choose(new(1,2,3),"gamerules:+0x16b8",new(9,9,9),"substitute:spawn-centroid"));
  Assert.Equal((new Vector3(9,9,9),"substitute:spawn-centroid"),ValveGameRulesPoints.Choose(null,"gamerules:+0x16b8",new(9,9,9),"substitute:spawn-centroid"));
  Assert.Equal(((Vector3?)null,"none"),ValveGameRulesPoints.Choose(null,"x",null,"y"));
  var g=new ValveGameRulesPoints{Home2=new(1,1,1),Base3=new(2,2,2)};Assert.Equal(new Vector3(1,1,1),g.Home(2));Assert.Null(g.Home(3));Assert.Equal(new Vector3(2,2,2),g.Base(3));
 }
 [Fact] public void TheHostUsesAnExactBaseForDefendBase()
 {
  var lanes=new Dictionary<int,Vector3[]>{[1]=new[]{new Vector3(0,-9000,0),new(0,0,0),new(0,9000,0)}};var host=new ValveReplayHost(lanes);
  var s=new List<ValveReplayStructure>{new(2,"patron",true,new(0,-9000,0)),new(3,"patron",true,new(0,9000,0))};
  var heroes=new List<ValveReplayHero>{new(1,2,true,new(0,-3000,0),1),new(9,3,true,new(0,-3500,0),1)};       // enemy 5500 u from the Patron
  Assert.Equal(false,host.Host(2,1,new(0,-3000,0),0,s,heroes,ValveDifficulty.Medium,new ValveRandom(1),1).DefendBase);
  var exact=new Dictionary<int,Vector3>{[2]=new(0,-4000,0)};                                                     // Valve's base 500 u from it
  Assert.Equal(true,host.Host(2,1,new(0,-3000,0),0,s,heroes,ValveDifficulty.Medium,new ValveRandom(1),1,null,exact).DefendBase);
 }
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheReaderIsReadOnlyGuardedAndUsesTheDecodedOffsets()
 {
  var r=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","GameRulesPointReader.cs"));
  Assert.Contains("if(NativeFieldReader.Refusal is{} refusal)return new(){Skipped=refusal};",r);           // n4's version guard (6882 / 6883)
  Assert.Contains("GameRules.Pointer",r);Assert.DoesNotMatch(@"Marshal\.(Write|Copy|Zero)|SetEnvironment|Bots\.|ExecuteCommand|\bunsafe\b",r);
  foreach(var o in new[]{"ValveGameRulesOffsets.HomeTeam2","ValveGameRulesOffsets.HomeTeam3","ValveGameRulesOffsets.BaseHandleTeam2","ValveGameRulesOffsets.BaseHandleTeam3"})Assert.Contains(o,r);
  Assert.Contains("ValveGameRulesPoints.Plausible(",r);
 }
 [Fact] public void TheObserverPrefersTheExactPointsAndLogsTheSource()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("HomeFor(pawn.TeamNum).Point",o);Assert.Contains("BaseFor(BaseFor(pawn.TeamNum).Point)",o);Assert.Contains("{BasePoints=HostBasePoints()}",o);
  Assert.Contains("homeBase=reselect?HomeBaseReceipt(pawn.TeamNum):null",o);Assert.Contains("\"substitute:spawn-centroid\"",o);Assert.Contains("\"substitute:patron\"",o);
 }
}
