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
  Assert.StartsWith("schema:",ValveNativeFields.Sources["ziplineDamagedTime"]);Assert.Equal(24,ValveNativeFields.Sources.Count);Assert.StartsWith("schema:CAI_BaseNPC.m_Conditions",ValveNativeFields.Sources["conditions"]);Assert.Equal("offset:m_pBot+0x4998",ValveNativeFields.Sources["laneObjective"]);Assert.StartsWith("offset:m_pBot+0x4988",ValveNativeFields.Sources["lastLaneChangeTime"]);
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
// n7 (n1 17:5x; n8 17:51): the brain's condition words by schema field; COND_SEE_ENEMY bit 5 (static, pending n9's check).
public class ValveConditionBitsTests
{
 [Fact]public void BitsAreReadFromTheFirstWord()
 {
  var f=new ValveNativeFields{Conditions=[0x20u|0x200u,0,0,0]};
  Assert.True(f.SeeEnemy);Assert.True(f.HaveEnemyLos);Assert.False(f.EnemyOccluded);
  Assert.False(new ValveNativeFields{Conditions=[0x400u,0,0,0]}.SeeEnemy);Assert.True(new ValveNativeFields{Conditions=[0x400u,0,0,0]}.EnemyOccluded);
  Assert.Null(new ValveNativeFields().SeeEnemy);                       // not read: Unknown, never false
 }
 [Fact]public void TheReadIsBySchemaFieldReadOnlyAndVersionGuarded()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeFieldReader.cs"));
  Assert.Contains("br.Schema is Schema.CAI_BaseNPC npc&&npc.m_Conditions.Handle",s);
  Assert.Contains("(uint)Marshal.ReadInt32(cb,4*i)",s);Assert.DoesNotContain("Marshal.Write",s);
  Assert.True(s.IndexOf("if(Refusal is not null)return",StringComparison.Ordinal)<s.IndexOf("m_Conditions",StringComparison.Ordinal));   // the version guard returns first
  var o=File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("conditions=native.Conditions,seeEnemy=native.SeeEnemy",o);
 }
}

// n8 18:02: the enemy memory read (schema pointer m_pEnemyServices; count / entries / capacity / grace; 0x18 entries).
public class ValveEnemyMemoryReadTests
{
 static ValveMemoryRaw E(uint h,float t)=>new(h,t);
 [Fact]public void PlausibleMemoryPasses()=>Assert.Null(ValveMemoryPlausibility.Check(2,8,1.75f,[E(10,99),E(20,100)],100));
 [Theory][InlineData(9,8)][InlineData(-1,8)][InlineData(2,300)]
 public void CountBeyondCapacityOrBoundsFails(int count,int cap)=>Assert.StartsWith("MemoryCount",ValveMemoryPlausibility.Check(count,cap,1.75f,[],100));
 [Fact]public void GraceLastSeenAndOrderAreChecked()
 {
  Assert.StartsWith("MemoryGrace",ValveMemoryPlausibility.Check(0,8,0,[],100));
  Assert.StartsWith("MemoryLastSeen",ValveMemoryPlausibility.Check(1,8,1.75f,[E(10,200)],100));          // in the future
  Assert.StartsWith("MemoryOrder",ValveMemoryPlausibility.Check(2,8,1.75f,[E(20,99),E(10,99)],100));      // must be ascending by handle
 }
 [Fact]public void TheReaderUsesTheSchemaPointerAndTheDecodedLayout()
 {
  Assert.Equal((0x50,0x58,0x60,0x7c,0x18,0x8,0x10,0x1710),(ValveNativeOffsets.MemCount,ValveNativeOffsets.MemEntries,ValveNativeOffsets.MemCapacity,ValveNativeOffsets.MemGrace,
   ValveNativeOffsets.MemStride,ValveNativeOffsets.MemHandle,ValveNativeOffsets.MemLastSeen,ValveNativeOffsets.PickRange));
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeFieldReader.cs"));
  Assert.Contains("npc2.m_pEnemyServices is{} es",s);Assert.Contains("ValveMemoryPlausibility.Check(",s);Assert.DoesNotContain("Marshal.Write",s);
 }
}

// n8 19:09: the senses seen list (schema pointer m_pSenses; count +0x100, handles +0x108, last look +0x118).
public class ValveSeenListReadTests
{
 [Fact]public void PlausibleSeenListPasses()=>Assert.Null(ValveSeenPlausibility.Check(2,99.5f,[10u,20u],100));
 [Fact]public void BoundsTimeAndHandlesAreChecked()
 {
  Assert.StartsWith("SeenCount",ValveSeenPlausibility.Check(300,99,[],100));Assert.StartsWith("SeenCount",ValveSeenPlausibility.Check(-1,99,[],100));
  Assert.StartsWith("SeenLastLook",ValveSeenPlausibility.Check(0,101,[],100));Assert.StartsWith("SeenLastLook",ValveSeenPlausibility.Check(0,float.NaN,[],100));
  Assert.StartsWith("SeenHandle",ValveSeenPlausibility.Check(1,99,[0xffffffffu],100));
 }
 [Fact]public void TheReaderUsesTheSchemaPointerAndLogsEveryRow()
 {
  Assert.Equal((0x100,0x108,0x118),(ValveNativeOffsets.SeenCount,ValveNativeOffsets.SeenHandles,ValveNativeOffsets.SeenLastLook));
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeFieldReader.cs"));
  Assert.Contains("npc3.m_pSenses is{} sn",s);Assert.Contains("ValveSeenPlausibility.Check(",s);Assert.DoesNotContain("Marshal.Write",s);
  Assert.True(s.IndexOf("if(Refusal is not null)return",StringComparison.Ordinal)<s.IndexOf("m_pSenses",StringComparison.Ordinal));
  var o=File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativeBrainObserver.cs"));
  Assert.Contains("seenUnits=native.SeenUnits,timeLastLook=native.TimeLastLook,enemyInSeen=",o);
 }
}

// n1 roadmap 7: brain +0x1710 == -1 is an unset sentinel, fail-closed with its own cause, never a read error.
public class ValvePickRangeSentinelTests
{
 [Fact]public void MinusOneIsAnUnsetSentinelNotAReadError()
 {
  var root=new DirectoryInfo(AppContext.BaseDirectory);while(root!=null&&!File.Exists(Path.Combine(root.FullName,"FirstBot","EvidenceJournalWorker.cs")))root=root.Parent;
  var s=File.ReadAllText(Path.Combine(root!.FullName,"FirstBot","NativeFieldReader.cs"));
  Assert.Contains("if(pickRange==-1f){pickRange=null;rangeUnset=true;}",s);
  Assert.True(s.IndexOf("if(pickRange==-1f)",StringComparison.Ordinal)<s.IndexOf("errors.Add($\"PickRange(",StringComparison.Ordinal));
  var l=File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativePickLos.cs"));
  Assert.Contains("if(rangeUnset){errors.Add(\"PickRangeUnset(-1)\");return null;}",l);
  Assert.Contains("pickRangeUnset=native.PickRangeUnset",File.ReadAllText(Path.Combine(root.FullName,"FirstBot","NativeBrainObserver.cs")));
  Assert.False(new ValveNativeFields().PickRangeUnset);
 }
}
