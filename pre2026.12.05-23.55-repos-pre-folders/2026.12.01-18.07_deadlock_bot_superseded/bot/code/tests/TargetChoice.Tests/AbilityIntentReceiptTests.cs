using System.Text.Json;
using Bot.Contracts;
using Xunit;
public class AbilityIntentReceiptTests
{
 static AbilityUseIntent Intent(ulong target=7,int allowed=2)
 {
  var session=new BotSession(new(1),new(1),new(1),new(1));
  var envelope=new MessageEnvelope(session,new(new(100),new(1.5),default),new(116),new(1),new(1),new(6875));
  var t=new EntityRef(new(target),new(3),new(1));
  var allowedSet=new OwnedValues<EntityRef>(Enumerable.Repeat(t,allowed).ToArray());
  return new(envelope,new(42),new FocusSelection(FocusMode.ExplicitTarget,new(true,t),new(1),allowedSet),AbilityUseDisposition.Request,AbilityTargetKind.Hero);
 }
 [Fact] public void RawIntentIsNotSerialisable_TheRun63Bug()
  =>Assert.ThrowsAny<Exception>(()=>JsonSerializer.Serialize(new{intent=Intent()}));
 [Fact] public void ReceiptSerialisesWithAllFields()
 {
  var json=JsonSerializer.Serialize(new{intent=AbilityUseIntentReceipt.From(Intent())});
  var d=JsonDocument.Parse(json).RootElement.GetProperty("intent");
  Assert.Equal(100,d.GetProperty("IssuedTick").GetInt64());Assert.Equal(116,d.GetProperty("ExpiresAfterTick").GetInt64());
  Assert.Equal(42UL,d.GetProperty("Decision").GetUInt64());Assert.Equal("Request",d.GetProperty("Disposition").GetString());
  Assert.Equal("Hero",d.GetProperty("TargetKind").GetString());Assert.Equal(7UL,d.GetProperty("TargetId").GetUInt64());
  Assert.Equal(2,d.GetProperty("AllowedTargetCount").GetInt32());
 }
 [Fact] public void NullIntentSerialisesAsNull()=>Assert.Equal("{\"intent\":null}",JsonSerializer.Serialize(new{intent=AbilityUseIntentReceipt.From(null)}));
 [Fact] public void ThrottleEmitsOnChangeOrInterval()
 {
  var a=AbilityUseIntentReceipt.From(Intent());var b=AbilityUseIntentReceipt.From(Intent(target:8));
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(a,null,100,-1));        // first
  Assert.False(AbilityUseIntentReceipt.ShouldEmit(a,a,101,100));         // same, inside interval
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(b,a,101,100));          // changed
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(a,a,164,100));          // interval elapsed
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(a,a,50,100));           // clock rewind
  Assert.False(AbilityUseIntentReceipt.ShouldEmit(null,null,101,100));   // null both, inside interval
 }
 [Fact] public void ReissuedLiveEnvelopeDoesNotDefeatThrottle()
 {
  var a=AbilityUseIntentReceipt.From(Intent())!;
  var reissued=a with{IssuedTick=101,ExpiresAfterTick=117,Decision=43};
  Assert.False(AbilityUseIntentReceipt.ShouldEmit(reissued,a,101,100));
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(reissued,a,164,100));
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(reissued with{TargetGeneration=4},a,101,100));
  Assert.True(AbilityUseIntentReceipt.ShouldEmit(reissued with{Disposition="Withdraw"},a,101,100));
 }

}
