using Bot.Utility.ValveReplica;
using Xunit;
// n2 17:32 (1)(2) bot-object fields and n2 17:52 m_Conditions (COND_SEE_ENEMY bit 5).
public class ValveBotFieldsTests
{
 [Fact] public void OffsetsAndTagsArePinned()
 {
  Assert.Equal((0x4990,0x4994,0x4a98,0x4a9c,0x4aa0,0x4aa1),(ValveNativeOffsets.BotWorkingLane,ValveNativeOffsets.BotAssignedLane,ValveNativeOffsets.BotRecentDamage,
   ValveNativeOffsets.BotNextRoll,ValveNativeOffsets.BotUnseenA,ValveNativeOffsets.BotUnseenB));
  Assert.Equal(5,ValveNativeOffsets.CondSeeEnemyBit);
  Assert.Equal("offset:m_pBot+0x4990",ValveNativeFields.Sources["workingLane"]);Assert.StartsWith("schema:CAI_BaseNPC.m_Conditions",ValveNativeFields.Sources["conditions"]);
 }
 [Fact] public void SeeEnemyIsBit5OfTheConditionsWord()
 {
  Assert.True(new ValveNativeFields{Conditions=[0x20u,0,0,0]}.SeeEnemy);Assert.True(new ValveNativeFields{Conditions=[0xffffffffu,0,0,0]}.SeeEnemy);
  Assert.False(new ValveNativeFields{Conditions=[0xffffffdfu,0,0,0]}.SeeEnemy);Assert.Null(new ValveNativeFields().SeeEnemy);
 }
 [Fact] public void PlausibilityCoversTheNewFields()
 {
  var good=new ValveNativeFields{WorkingLane=4,AssignedLane=6,RecentDamage=120,NextRollTime=130};
  var r=ValveNativePlausibility.Check(good,100);
  Assert.Equal(4,r.WorkingLane);Assert.Equal(6,r.AssignedLane);Assert.Equal(120f,r.RecentDamage);Assert.Equal(130f,r.NextRollTime);Assert.Empty(r.Errors);
  var bad=ValveNativePlausibility.Check(good with{WorkingLane=3,AssignedLane=0x1234,RecentDamage=float.NaN,NextRollTime=-5},100);
  Assert.Null(bad.WorkingLane);Assert.Null(bad.AssignedLane);Assert.Null(bad.RecentDamage);Assert.Null(bad.NextRollTime);Assert.Equal(4,bad.Errors.Count);
  Assert.Null(ValveNativePlausibility.Check(good with{NextRollTime=100+3601},100).NextRollTime);
 }
 [Fact] public void TheReaderReadsThemFromTheBotAndTheBrain()
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeFieldReader.cs")),@"//[^\n]*","");
  foreach(var f in new[]{"BotWorkingLane","BotAssignedLane","BotRecentDamage","BotNextRoll","BotUnseenA","BotUnseenB"})Assert.Contains("(bp,ValveNativeOffsets."+f+")",src);
  // tip19b: every value read is also STORED in the returned record (tip18f/19a lost these in a merge and logged null)
  foreach(var a in new[]{"WorkingLane=workingLane","AssignedLane=assignedLane","RecentDamage=recentDamage","NextRollTime=nextRoll","UnseenA=unseenA","UnseenB=unseenB",
   "LaneObjective=laneObjective","LastLaneChangeTime=lastLaneChange","TakeoverByte=takeover","Conditions=conditions","EnemyMemory=memory"})Assert.Contains(a,src);
  Assert.Contains("npc.m_Conditions.Handle",src);Assert.DoesNotContain("BrainConditions",src);   // n7's schema read, no raw +0xc58
 }
}
