using Bot.Utility.ValveReplica;
using Xunit;
// n8 16:41 native fields; n2 16:41 conditions 1-3.
public class ValveNativeFieldsTests
{
 [Fact] public void VersionGuardAllowsOnly6882And6883()
 {
  Assert.Equal(6883,ValveVersionGuard.ParseServerVersion("ClientVersion=6883\r\nServerVersion=6883\r\nProductName=citadel"));
  Assert.Null(ValveVersionGuard.ParseServerVersion("ProductName=citadel"));Assert.Null(ValveVersionGuard.ParseServerVersion(null));
  Assert.Null(ValveVersionGuard.Refusal(6882));Assert.Null(ValveVersionGuard.Refusal(6883));
  Assert.Equal("ServerVersion6884NotAllowed",ValveVersionGuard.Refusal(6884));Assert.Equal("ServerVersionUnknown",ValveVersionGuard.Refusal(null));
 }
 [Fact] public void OffsetsAndSourcesArePinned()
 {
  Assert.Equal((0x1714,0x1890,0x1898,0x1880,0x1730,0x1738),(ValveNativeOffsets.TargetSlot,ValveNativeOffsets.PendingAbility,ValveNativeOffsets.Reevaluate,ValveNativeOffsets.LastAbilityTime,ValveNativeOffsets.HeldMask,ValveNativeOffsets.PressedMask));
  Assert.Equal("offset:+0x1714",ValveNativeFields.Sources["targetSlot"]);Assert.Equal("offset:+0x1890",ValveNativeFields.Sources["pendingAbility"]);
  Assert.StartsWith("schema:",ValveNativeFields.Sources["ziplineDamagedTime"]);Assert.Equal(17,ValveNativeFields.Sources.Count);Assert.Equal("offset:m_pBot+0x4998",ValveNativeFields.Sources["laneObjective"]);Assert.StartsWith("offset:m_pBot+0x4988",ValveNativeFields.Sources["lastLaneChangeTime"]);
  Assert.Equal((0x1f00,0x4998,0x4988),(ValveNativeOffsets.PawnBotPointerSchemaOffset,ValveNativeOffsets.BotLaneObjective,ValveNativeOffsets.BotLastLaneChange));
  Assert.Equal(0x100000000000000UL,ValveNativeOffsets.ZiplineButton);
 }
 [Fact] public void DerivedFactsNullWhenNotRead()
 {
  var none=new ValveNativeFields{Skipped="ServerVersionUnknown"};
  Assert.Null(none.PendingAbilitySet);Assert.Null(none.ZiplineAttached);Assert.Null(none.ZiplineUsable(10,false,null));
  var f=new ValveNativeFields{PendingAbility=0xffff,ZiplineAttachState=3,ZiplineDamagedTime=8};
  Assert.False(f.PendingAbilitySet);Assert.True(f.ZiplineAttached);
  Assert.False(f.ZiplineUsable(10.9f,false,null));Assert.True(f.ZiplineUsable(11,false,null));              // damaged + 3 s
  Assert.True(f.ZiplineUsable(5,true,4));Assert.False(f.ZiplineUsable(5,true,6));Assert.Null(f.ZiplineUsable(5,true,null)); // fountain: cooldown end
  Assert.True((f with{PendingAbility=2}).PendingAbilitySet);
 }
 [Fact] public void LaneFieldsAreReadFromThePlayerBotNotTheController()   // n8 17:28 (run 150 garbage)
 {
  var d=new DirectoryInfo(AppContext.BaseDirectory);while(d!=null&&!Directory.Exists(Path.Combine(d.FullName,"FirstBot")))d=d.Parent;
  var src=System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(Path.Combine(d!.FullName,"FirstBot","NativeFieldReader.cs")),@"//[^\n]*","");
  Assert.Contains("CCitadelPlayerPawn)?.m_pBot",src);
  Assert.Contains("Marshal.ReadInt32(bp,ValveNativeOffsets.BotLaneObjective)",src);Assert.Contains("F(bp,ValveNativeOffsets.BotLastLaneChange)",src);
  Assert.DoesNotContain("pawn.Controller",src);                                    // no controller-relative reads remain
 }
}
