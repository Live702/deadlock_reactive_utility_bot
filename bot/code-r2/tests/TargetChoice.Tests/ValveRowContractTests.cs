using System.Text.Json;
using Bot.Utility.ValveReplica;
using Xunit;
// TIP16 ROW CONTRACT: the writer, its honesty rules, and the writer-generated fixtures for n9's identity.py step 0.
public class ValveRowContractTests
{
 static DirectoryInfo Root(){var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;return d!;}
 static string F(string n)=>Path.Combine(Root().FullName,"tests","TargetChoice.Tests","Fixtures",n);
 static readonly string[] Required={"replicaCommit","replicaGameBuild","inputMode","replicaUnknown","hostNote","stateSeeded","replicaTask","replicaGoal","replicaEnemy","task","enemy","goalSlot","randomRead","inputProvenance","replicaHostInputs"};
 [Fact] public void TheCommittedFixturesAreExactlyWhatTheWriterProduces()
 {
  if(Environment.GetEnvironmentVariable("N5_WRITE_ROW_FIXTURES")=="1"){File.WriteAllLines(F("row-contract-pass.jsonl"),ValveRowContractFixture.PassRows());File.WriteAllLines(F("row-contract-fail.jsonl"),ValveRowContractFixture.FailRows());}
  Assert.Equal(ValveRowContractFixture.PassRows(),File.ReadAllLines(F("row-contract-pass.jsonl")));
  Assert.Equal(ValveRowContractFixture.FailRows(),File.ReadAllLines(F("row-contract-fail.jsonl")));
 }
 static JsonElement Row(string line)=>JsonDocument.Parse(line[(line.IndexOf(' ')+1)..]).RootElement;
 [Fact] public void EveryRequiredFieldIsWrittenAndProvenanceCoversEveryInput()
 {
  foreach(var l in ValveRowContractFixture.PassRows().Concat(ValveRowContractFixture.FailRows()))
  {
   var r=Row(l);foreach(var k in Required)Assert.True(r.TryGetProperty(k,out _),k);
   var inputs=r.GetProperty("replicaHostInputs").EnumerateObject().Select(p=>p.Name).ToHashSet();
   var prov=r.GetProperty("inputProvenance").EnumerateObject().Select(p=>p.Name).ToHashSet();
   Assert.Equal(inputs,prov);
   Assert.All(r.GetProperty("inputProvenance").EnumerateObject(),p=>Assert.Contains(p.Value.GetProperty("source").GetString(),new[]{"native-read","captured-row","derived","substitute"}));
  }
 }
 [Fact] public void FlagsAreNeverDefaultedTrue()
 {
  var w=ValveRowContract.Write(new(){Mode=ValveInputMode.Exact});
  Assert.Equal(false,w["stateSeeded"]);Assert.Equal(false,w["randomRead"]);Assert.False(w.ContainsKey("randomNeeded"));
  var seeded=ValveRowContract.Write(new(){Mode=ValveInputMode.Exact,SeededState=new Dictionary<string,object?>{["pendingAbility"]=0xffff}});
  Assert.Equal(true,seeded["stateSeeded"]);Assert.Equal(0xffff,seeded["pendingAbility"]);                      // true only with the field on the row
 }
 [Fact] public void ModeAndSubstitutesAreWrittenHonestly()
 {
  Assert.Equal("FAIR",ValveRowContract.Write(new(){Mode=ValveInputMode.Fair})["inputMode"]);
  var w=ValveRowContract.Write(new(){Mode=ValveInputMode.Exact,Inputs=[new("base",null,ValveProvenance.Substitute,null,"Patron")]});
  Assert.Equal("Hosted;Substitute:base",w["hostNote"]);
 }
 [Fact] public void DerivedInputsMustNameRecordedInputsOrTheWriterThrows()
 {
  Assert.Throws<InvalidOperationException>(()=>ValveRowContract.Write(new(){Inputs=[new("x",1,ValveProvenance.Derived,["missing"])]}));
  Assert.Throws<InvalidOperationException>(()=>ValveRowContract.Write(new(){Inputs=[new("x",1,ValveProvenance.Derived)]}));
  Assert.Throws<InvalidOperationException>(()=>ValveRowContract.Write(new(){Inputs=[new("x",1,ValveProvenance.NativeRead),new("x",2,ValveProvenance.NativeRead)]}));
 }
 [Fact] public void TheLiveObserverUsesTheOneWriterOnReselectionRows()
 {
  var o=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("if(reselect&&shadow is{} cs)",o);Assert.Contains("try{row=Merge(row,RowContract(",o);   // n4 2026.11.30: the one call is now guarded so a writer fault cannot lose the row
  Assert.Contains("Bot.Utility.ValveReplica.ValveRowContract.Write(new()",o);
  Assert.Contains("new(\"laneNodes\",LaneGeometryCatalog.Current.Count,S,",o);                                   // our polylines are a substitute, honestly
  Assert.DoesNotContain("replicaHostInputs=reselect",o);                                                         // no second partial input map
 }
}
