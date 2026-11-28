using Bot.Perception;
using Xunit;
// n1 21:0x: live VData read of the Guardian / Walker player-damage limits. Pure resolver only; the native reader
// (LeashingNativeController.TowerDamageLimit.cs) just supplies the raw VData / ConVar values.
public class TowerDamageLimitTests
{
 const float G=SustainedFireGeometry.GuardianNativeRange,W=SustainedFireGeometry.WalkerNativeRange;
 [Fact]public void At6880ValuesTheLiveReadIsExactlyTheConstants()
 {
  // Behaviour-neutral: bitwise the same caps, allowance and capped working range as 038b47a's constants.
  var g=TowerDamageLimits.Resolve("guardian",944.882f,20f);var w=TowerDamageLimits.Resolve("walker",866.142f,null);
  Assert.Equal(SustainedFireGeometry.GuardianDamageCap,g.DamageCap);Assert.Equal(SustainedFireGeometry.WalkerDamageCap,w.DamageCap);
  Assert.Equal(G,g.NativeRange);Assert.Equal(W,w.NativeRange);Assert.Equal(SustainedFireGeometry.GuardianHeightAllowance,g.HeightAllowance);
  Assert.False(g.FromConstants);Assert.False(w.FromConstants);
  foreach(var range in new[]{1200f,7000f,900f,500f,float.NaN})
  {
   Assert.Equal(SustainedFireGeometry.CappedRange(range,"guardian"),SustainedFireGeometry.CappedRange(range,g));
   Assert.Equal(SustainedFireGeometry.CappedRange(range,"walker"),SustainedFireGeometry.CappedRange(range,w));
  }
 }
 [Theory][InlineData(80f,100f)][InlineData(79f,100f)][InlineData(79.99f,100f)][InlineData(float.NaN,100f)][InlineData(500f,100f)][InlineData(80f,float.NaN)]
 public void At6880ValuesTheHeightRuleIsUnchanged(float standZ,float targetZ)
 {
  Assert.Equal(SustainedFireGeometry.HeightAllowed("guardian",standZ,targetZ),SustainedFireGeometry.HeightAllowed(TowerDamageLimits.Resolve("guardian",G,20),standZ,targetZ));
  Assert.Equal(SustainedFireGeometry.HeightAllowed("walker",standZ,targetZ),SustainedFireGeometry.HeightAllowed(TowerDamageLimits.Resolve("walker",W,null),standZ,targetZ));
  Assert.Equal(SustainedFireGeometry.HeightAllowed(null,standZ,targetZ),SustainedFireGeometry.HeightAllowed(TowerDamageLimits.Resolve(null,null,null),standZ,targetZ));
 }
 [Theory][InlineData("guardian",null)][InlineData("guardian",float.NaN)][InlineData("guardian",float.PositiveInfinity)][InlineData("guardian",0f)][InlineData("guardian",-944.882f)][InlineData("guardian",299f)][InlineData("guardian",3001f)]
 [InlineData("walker",null)][InlineData("walker",float.NaN)][InlineData("walker",0f)][InlineData("walker",100000f)]
 public void AFailedOrImplausibleReadFallsBackToTheConstants(string role,float? read)
 {
  var l=TowerDamageLimits.Resolve(role,read,20);
  Assert.True(l.FromConstants);Assert.StartsWith("fallback",l.RangeSource);
  Assert.Equal(SustainedFireGeometry.NativeRange(role),l.NativeRange);Assert.Equal(SustainedFireGeometry.DamageCap(role),l.DamageCap);
 }
 [Fact]public void AMovedLimitMovesTheCapByTheSameMargin()
 {
  // A game update that shrinks the Guardian to 800 and grows the Walker to 1000 moves both caps; the margin is kept.
  var g=TowerDamageLimits.Resolve("guardian",800,20);var w=TowerDamageLimits.Resolve("walker",1000,null);
  Assert.Equal(800-TowerDamageLimits.GuardianMargin,g.DamageCap,3);Assert.Equal(1000-TowerDamageLimits.WalkerMargin,w.DamageCap,3);
  Assert.True(g.DamageCap<800&&w.DamageCap<1000);Assert.Contains("m_flInvulRange",g.RangeSource);Assert.Contains("m_flInvulModifierRange",w.RangeSource);
  // The whole 0.65-0.9 stand band still ends at the cap, so every stand is inside the new native range.
  var target=new Bot.Contracts.WorldPoint(0,0,0);
  foreach(var x in new[]{1400f,960f,700f,300f})
  {
   var s=SustainedFireGeometry.Stand(new(x,0,0),target,SustainedFireGeometry.CappedRange(1200,g));Assert.NotNull(s);Assert.True(MathF.Abs(s!.Value.X)<=g.DamageCap+.01f,$"{x} -> {s.Value.X}");
  }
 }
 [Fact]public void TheHeightConVarIsReadAndAFailedReadFallsBackTo20()
 {
  var live=TowerDamageLimits.Resolve("guardian",G,35);Assert.Equal(35,live.HeightAllowance);Assert.Contains("convar",live.HeightSource);
  Assert.True(SustainedFireGeometry.HeightAllowed(live,70,100));Assert.False(SustainedFireGeometry.HeightAllowed(live,64,100));
  foreach(var bad in new float?[]{null,float.NaN,-1,501})
  {var l=TowerDamageLimits.Resolve("guardian",G,bad);Assert.Equal(20,l.HeightAllowance);Assert.StartsWith("fallback",l.HeightSource);}
  // A ConVar fallback does not mark the RANGE as a fallback.
  Assert.False(TowerDamageLimits.Resolve("guardian",G,null).FromConstants);
 }
 [Theory][InlineData(null)][InlineData("barrack")][InlineData("patron")][InlineData("shrine")][InlineData("unknown-trooper-boss")]
 public void OtherStructuresHaveNoPositionGate(string? role)
 {
  var l=TowerDamageLimits.Resolve(role,944.882f,20);Assert.Equal(TowerDamageLimits.Unlimited,l);
  Assert.Equal(1200,SustainedFireGeometry.CappedRange(1200,l));Assert.True(SustainedFireGeometry.HeightAllowed(l,-5000,100));
 }
 [Fact]public void TheWalkerIgnoresTheHeightConVar()
 {
  var w=TowerDamageLimits.Resolve("walker",W,35);Assert.False(w.HeightGated);Assert.True(SustainedFireGeometry.HeightAllowed(w,-5000,100));
 }
 [Fact]public void MarginsAreN6s()
 {
  Assert.Equal(900f,G-TowerDamageLimits.GuardianMargin);Assert.Equal(820f,W-TowerDamageLimits.WalkerMargin);
  Assert.InRange(TowerDamageLimits.GuardianMargin,44.8f,44.9f);Assert.InRange(TowerDamageLimits.WalkerMargin,46.1f,46.2f);
 }
}

public class TowerDamageLimitOneSourceTests
{
 const float G=SustainedFireGeometry.GuardianNativeRange,W=SustainedFireGeometry.WalkerNativeRange;
 // n2 21:16 amend 2: at 6880 the live-limit fire admission is bitwise the constant one (8ae0429 / d524cb8), on a
 // grid through both limits, the 20 u origin margin and the height rule.
 [Fact]public void FireAdmissionAt6880ValuesEqualsTheConstantPath()
 {
  var limits=new (string? Role,TowerDamageLimit Limit)[]{("guardian",TowerDamageLimits.Resolve("guardian",944.882f,20)),("walker",TowerDamageLimits.Resolve("walker",866.142f,null)),(null,TowerDamageLimits.Resolve(null,null,null)),("barrack",TowerDamageLimits.Resolve("barrack",944.882f,20))};
  var target=new Bot.Contracts.WorldPoint(0,0,100);int checks=0;
  foreach(var (role,limit) in limits)
   foreach(float x in new[]{0f,500f,820f,845.9f,846.142f,846.2f,900f,924.88f,924.882f,924.9f,944.882f,1200f,float.NaN})
    foreach(float z in new[]{100f,80f,79.99f,79f,0f,400f,float.NaN})
    {
     var own=new Bot.Contracts.WorldPoint(x,0,z);
     Assert.Equal(SustainedFireGeometry.FireAdmitted(role,own,target),SustainedFireGeometry.FireAdmitted(limit,own,target));checks++;
    }
  Assert.Equal(4*13*7,checks);
 }
 [Fact]public void AMovedLimitMovesFireAdmissionWithTheSameMargin()
 {
  var g=TowerDamageLimits.Resolve("guardian",800,20);var target=new Bot.Contracts.WorldPoint(0,0,0);
  Assert.True(SustainedFireGeometry.FireAdmitted(g,new(780,0,0),target));Assert.False(SustainedFireGeometry.FireAdmitted(g,new(781,0,0),target));
  Assert.False(SustainedFireGeometry.FireAdmitted(TowerDamageLimits.Resolve("walker",700,null),new(700,0,0),target));
 }
 static DirectoryInfo Root()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);
  while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  Assert.NotNull(root);return root!;
 }
 // n2 21:16 amend 1: the limit receipt (proof of which limit was used, and of a failed read) is Critical evidence.
 [Fact]public void TheLimitReceiptIsCriticalEvidence()
 {
  string worker=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","EvidenceJournalWorker.cs"));
  int classify=worker.IndexOf("internal static EvidenceClass Classify(",StringComparison.Ordinal);Assert.True(classify>=0);
  string rule=worker[classify..worker.IndexOf("EvidenceClass.Critical:EvidenceClass.Diagnostic",classify,StringComparison.Ordinal)];
  Assert.Contains("\"N5_TOWER_DAMAGE_LIMIT\"",rule);
  string reader=File.ReadAllText(Path.Combine(Root().FullName,"FirstBot","LeashingNativeController.TowerDamageLimit.cs"));
  Assert.Contains("\"N5_TOWER_DAMAGE_LIMIT\"",reader);Assert.Contains("readFailed=",reader);
 }
 // Every production use of the Guardian/Walker damage-gate rules takes the live-resolved limit: no FirstBot call
 // reads the role-keyed constant overloads, so the stand cap, the snapped-stand refusal, the height rule, the fire
 // admission and the damage receipt share ONE source.
 [Fact]public void ProductionReadsTheLimitsFromOneSource()
 {
  var call=new System.Text.RegularExpressions.Regex(@"SustainedFireGeometry\.(FireAdmitted|NativeRange|DamageCap|HeightAllowed|CappedRange)\(([^;]*)");
  var uses=new List<string>();
  foreach(string path in Directory.EnumerateFiles(Path.Combine(Root().FullName,"FirstBot"),"*.cs",SearchOption.AllDirectories))
   foreach(System.Text.RegularExpressions.Match m in call.Matches(File.ReadAllText(path)))
   {
    uses.Add(Path.GetFileName(path)+":"+m.Groups[1].Value);
    string args=m.Groups[2].Value;
    Assert.True(args.StartsWith("limit,",StringComparison.Ordinal)||args.StartsWith("TowerLimitFor(",StringComparison.Ordinal)||args.Contains(",limit)",StringComparison.Ordinal),$"{Path.GetFileName(path)}: {m.Value}");
   }
  foreach(string expected in new[]{"LeashingNativeController.cs:FireAdmitted","LeashingNativeController.SustainedFire.cs:CappedRange","LeashingNativeController.SustainedFire.cs:HeightAllowed","LeashingNativeController.TowerDamageRange.cs:HeightAllowed"})
   Assert.Contains(expected,uses);
 }
}
