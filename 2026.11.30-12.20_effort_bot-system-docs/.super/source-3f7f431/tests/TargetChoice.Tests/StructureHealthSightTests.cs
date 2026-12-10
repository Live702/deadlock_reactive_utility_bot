using Bot.Perception;
using Xunit;
// n2 22:40 ruling (N5_STRUCTURE_HP_SIGHT): shrine always; Guardian/Walker/Patron/base guardian only seen or last-seen
// with its age; never a fresh unseen read.
public class StructureHealthSightTests
{
 const int Team=2;const uint Guardian=50,Shrine=60;
 static StructureHealthSample S(int hp,int max=5500,float at=0)=>new(hp,max,(float)hp/max,at);

 // n2's test: an UNSEEN Guardian's HP is the last-seen value plus its age, not the live one.
 [Fact]public void AnUnseenGuardiansHpIsTheLastSeenValueWithItsAgeNotTheLiveOne()
 {
  var m=new StructureHealthMemory();
  var seen=StructureHealthSight.Admit(m,Team,Guardian,"guardian",seenWithResources:true,S(4000),now:10);
  Assert.Equal(StructureHealthSource.Live,seen.Source);Assert.Equal(4000,seen.Sample.Health);Assert.Equal(0f,seen.Age);
  var unseen=StructureHealthSight.Admit(m,Team,Guardian,"guardian",seenWithResources:false,S(1000),now:25);   // live native value 1000
  Assert.Equal(StructureHealthSource.Remembered,unseen.Source);
  Assert.Equal(4000,unseen.Sample.Health);Assert.Equal(10f,unseen.Sample.SeenAt);Assert.Equal(15f,unseen.Age);
 }
 [Theory][InlineData("guardian")][InlineData("walker")][InlineData("patron")][InlineData("barrack")]
 public void ANeverSeenTowerHasNoHpAtAll(string role)
 {
  var a=StructureHealthSight.Admit(new(),Team,Guardian,role,false,S(1234),5);
  Assert.Equal(StructureHealthSource.None,a.Source);Assert.False(a.Sample.HasValue);Assert.Null(a.Age);
 }
 [Fact]public void ShrineHpIsAlwaysAdmittedLive()
 {
  var m=new StructureHealthMemory();
  var a=StructureHealthSight.Admit(m,Team,Shrine,"shrine",seenWithResources:false,S(3000,5000),now:40);
  Assert.Equal(StructureHealthSource.AlwaysTransmitted,a.Source);Assert.Equal(3000,a.Sample.Health);Assert.Equal(0f,a.Age);Assert.Equal(40f,a.Sample.SeenAt);
 }
 [Fact]public void ASightUpdatesTheMemoryAndANewerSightWins()
 {
  var m=new StructureHealthMemory();
  StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,S(5000),10);
  StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,S(3000),20);
  var r=StructureHealthSight.Admit(m,Team,Guardian,"guardian",false,S(1),21);Assert.Equal(3000,r.Sample.Health);Assert.Equal(1f,r.Age);
  m.Record(Team,Guardian,S(4500,at:15));   // an older report never overwrites a newer one
  Assert.True(m.TryRecall(Team,Guardian,22,out var s));Assert.Equal(3000,s.Health);
 }
 [Fact]public void MemoryIsPerTeam()
 {
  var m=new StructureHealthMemory();StructureHealthSight.Admit(m,2,Guardian,"guardian",true,S(4000),10);
  Assert.Equal(StructureHealthSource.None,StructureHealthSight.Admit(m,3,Guardian,"guardian",false,S(4000),11).Source);
  Assert.Equal(StructureHealthSource.Remembered,StructureHealthSight.Admit(m,2,Guardian,"guardian",false,S(4000),11).Source);
 }
 [Fact]public void ANewMatchClearsTheMemory()
 {
  var m=new StructureHealthMemory();StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,S(4000),1500);
  Assert.Equal(StructureHealthSource.None,StructureHealthSight.Admit(m,Team,Guardian,"guardian",false,S(4000),3).Source);
  Assert.Equal(0,m.Count);
  // And it works again after the reset.
  StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,S(5000),4);Assert.Equal(StructureHealthSource.Remembered,StructureHealthSight.Admit(m,Team,Guardian,"guardian",false,S(1),6).Source);
 }
 [Fact]public void SeenButWithoutValuesFallsBackToMemory()
 {
  var m=new StructureHealthMemory();StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,S(4000),10);
  var a=StructureHealthSight.Admit(m,Team,Guardian,"guardian",true,new(null,null,null,0),12);
  Assert.Equal(StructureHealthSource.Remembered,a.Source);Assert.Equal(4000,a.Sample.Health);
 }
 [Theory][InlineData("shrine",StructureHealthRule.Always)][InlineData("guardian",StructureHealthRule.SeenOrLastSeen)][InlineData("walker",StructureHealthRule.SeenOrLastSeen)]
 [InlineData("patron",StructureHealthRule.SeenOrLastSeen)][InlineData("barrack",StructureHealthRule.SeenOrLastSeen)][InlineData("mid-boss",StructureHealthRule.NotGated)][InlineData(null,StructureHealthRule.NotGated)]
 public void Rules(string? role,StructureHealthRule rule)=>Assert.Equal(rule,StructureHealthSight.RuleFor(role));
 [Fact]public void InvalidSamplesAreNotRemembered()
 {
  var m=new StructureHealthMemory();m.Record(Team,0,S(1,at:1));m.Record(Team,Guardian,S(1,at:float.NaN));m.Record(Team,Guardian,new(null,null,null,1));Assert.Equal(0,m.Count);
 }

 static string Source(string file)
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return File.ReadAllText(Path.Combine(root!.FullName,"FirstBot",file));
 }
 // Wiring: OFF by default; applied only to enemy structures in the two HP-carrying captures; the boundary keeps the
 // seen time only with VisibleResources; Belief ages HP from the seen time; the minimap percent is not read.
 [Fact]public void WiringIsFlaggedScopedAndAged()
 {
  string sight=Source("StructureHpSight.cs"),capture=Source("PolicyPerception.cs"),fields=Source(Path.Combine("Model","PolicyFields.cs")),belief=Source(Path.Combine("Decision","Belief.cs"));
  Assert.Contains("Environment.GetEnvironmentVariable(\"N5_STRUCTURE_HP_SIGHT\")==\"1\"",sight);
  Assert.Contains("StructureHpSight.Enabled&&consumer is \"leash-plan\" or \"native-aim-utility-target\"&&observed.Kind==\"Structure\"&&entity.TeamNum!=pawn.TeamNum",capture);
  Assert.Contains("VisibleHealthAt=f.HasFlag(PolicyField.VisibleResources)?e.VisibleHealthAt:null",fields);
  Assert.Contains("now-seenAt",belief);
  Assert.DoesNotContain("m_vecFOWEntities",sight.Replace("(m_vecFOWEntities)","").Replace("m_vecFOWEntities receipt",""));
 }
}
// n2 22:56 item 2: the 5 s age cap for KillProjected / dive / finisher.
public class StructureHealthKillAgeCapTests
{
 [Theory][InlineData(100f,104.9f,true)][InlineData(100f,105.1f,false)][InlineData(100f,105f,true)][InlineData(100f,100f,true)][InlineData(100f,140f,false)]
 public void AnAgeOf4Point9ProjectsAnd5Point1IsUnknown(float seenAt,float now,bool usable)=>Assert.Equal(usable,StructureHealthSight.UsableForKillProjection(seenAt,now));
 [Fact]public void LiveOrFlagOffHpIsUsable()=>Assert.True(StructureHealthSight.UsableForKillProjection(null,100));
 [Theory][InlineData(float.NaN,100f)][InlineData(101f,100f)][InlineData(100f,float.NaN)]
 public void InvalidOrFutureSightTimesAreNotUsable(float seenAt,float now)=>Assert.False(StructureHealthSight.UsableForKillProjection(seenAt,now));
 [Fact]public void TheRememberedAgeFromTheMemoryDrivesTheCap()
 {
  var m=new StructureHealthMemory();
  StructureHealthSight.Admit(m,2,50,"guardian",true,new(4000,5500,4000/5500f,0),100);
  var at49=StructureHealthSight.Admit(m,2,50,"guardian",false,new(1,5500,0,0),104.9f);
  var at51=StructureHealthSight.Admit(m,2,50,"guardian",false,new(1,5500,0,0),105.1f);
  Assert.True(StructureHealthSight.UsableForKillProjection(at49.Sample.SeenAt,104.9f));
  Assert.False(StructureHealthSight.UsableForKillProjection(at51.Sample.SeenAt,105.1f));
  Assert.Equal(4000,at51.Sample.Health);   // valuation readers still get the value with its age
 }
 [Fact]public void TheTradeCaptureAppliesTheCapUnderTheFlag()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  string s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","Perception","Legacy","LegacyTowerTradeCapture.cs"));
  Assert.Contains("bool fresh=!StructureHpSight.Enabled||Bot.Perception.StructureHealthSight.UsableForKillProjection(e.VisibleHealthAt,frame.Time);",s);
  Assert.Contains("var health=current&&fresh&&PolicyFields.VisibleHealthIfAdmitted(e)",s);
  Assert.Contains("ProjectedTowerKillEnabled&&current&&health.Value.HasValue",s);   // the finisher forecast is fed by the same capped fact
 }
}
