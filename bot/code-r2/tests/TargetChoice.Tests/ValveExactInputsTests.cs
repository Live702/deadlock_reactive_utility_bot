using System.Numerics;
using System.Text.RegularExpressions;
using Bot.Utility.ValveReplica;
using Xunit;
// N5_VALVE_REPLICA_EXACT_INPUTS (n1 12:59 rule (A), 16:5x): EXACT uses Valve's own value; FAIR uses the substitute.
public class ValveExactInputsTests
{
 static string Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!.FullName;}
 [Fact] public void ExactPicksValvesValueAndNeverFallsBack()
 {
  var valve=new Vector3(1,2,3);var sub=new Vector3(9,9,9);
  Assert.Equal(valve,ValveInputSelect.Pick(ValveInputMode.Exact,valve,sub));
  Assert.Null(ValveInputSelect.Pick(ValveInputMode.Exact,null,sub));                 // missing Valve value: null, not the substitute
  Assert.Equal(sub,ValveInputSelect.Pick(ValveInputMode.Fair,valve,sub));            // FAIR: the substitute
  Assert.Equal("EXACT",ValveInputSelect.Tag(ValveInputMode.Exact));Assert.Equal("FAIR",ValveInputSelect.Tag(ValveInputMode.Fair));
  Assert.True(ValveInputSelect.DefendBaseOmniscient(ValveInputMode.Exact));Assert.False(ValveInputSelect.DefendBaseOmniscient(ValveInputMode.Fair));
  Assert.Equal((0x16b8,0x16c4,0x100,0x104),(ValveInputSelect.HomeOffset(2),ValveInputSelect.HomeOffset(3),ValveInputSelect.BaseHandleOffset(2),ValveInputSelect.BaseHandleOffset(3)));
  Assert.Null(ValveInputSelect.HomeOffset(1));
  Assert.Equal(ValveInputMode.Fair,new ValveShadowObservation(true,1,1,null,null,null,null,null,false,false,false,null,null,null).InputMode); // default FAIR
 }
 [Fact] public void ObserverWiresTheFlagAndLogsInputMode()
 {
  var flag=File.ReadAllText(Path.Combine(Root(),"FirstBot","ValveReplicaFlag.cs"));
  Assert.Contains("\"N5_VALVE_REPLICA_EXACT_INPUTS\"",flag);
  var src=Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeBrainObserver.cs")),@"//[^\n]*","");
  Assert.Contains("inputMode=Bot.Utility.ValveReplica.ValveInputSelect.Tag(mode)",src);
  Assert.Contains("InputMode=mode",src);
  Assert.Contains("exactBase??Bot.Utility.ValveReplica.ValveHomeSubstitute.BaseFor(OwnPatron(pawn.TeamNum))",src);/* n8 20:31: schema base in every mode */Assert.Contains("ExactOr(Bot.Utility.ValveReplica.ValveHomeSubstitute.DistanceToHome2D(cu.Position,Home(pawn.TeamNum)),",src); /* read order: class C position from t-1 */
  var reader=Regex.Replace(File.ReadAllText(Path.Combine(Root(),"FirstBot","NativeFieldReader.cs")),@"//[^\n]*","");
  Assert.Contains("GameRules.Pointer",reader);Assert.DoesNotContain("Marshal.Write",reader);
 }
}
// n8 20:31: the team base point = schema CCitadelGameRules.m_hTowerAmber / m_hTowerSapphire, read in every mode.
public class ValveSchemaBasePointTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 [Fact] public void TheBaseIsTheSchemaTowerHandleVersionGuardedAndPlausible()
 {
  var r=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeFieldReader.cs"));
  foreach(var f in new[]{"2=>gr.m_hTowerAmber,3=>gr.m_hTowerSapphire","if(Refusal is not null){errors.Add(Refusal);return null;}","BasePositionImplausible","CCitadelGameRulesProxy px"})Assert.Contains(f,r);
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("exactBase=NativeFieldReader.ValveBase(pawn.TeamNum,exactErrors);   // n8 20:31",o);
  Assert.DoesNotContain("if(mode!=Bot.Utility.ValveReplica.ValveInputMode.Exact)return null;\n        var d=new Dictionary<int,System.Numerics.Vector3>();",o);
 }
}
