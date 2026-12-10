using System.Numerics;
using MetaBot.Decision.Positioning;
using Xunit;
public class HotStoveDpsReleaseTests
{
 static HotStoveProfile P()=>new(.4f,.3f,.15f,2,2,450,150,900,100000,100000,.1f);
 [Fact] public void ExactThirtyPercentTriggersAndLowerDoesNot()
 {
  var s=new HotStoveState(P(),true);Assert.False(s.Record(0,119.9f,1000,Vector3.Zero));Assert.False(s.Read(0,1000).Active);
  s.Clear();Assert.True(s.Record(0,120,1000,Vector3.Zero));Assert.True(s.Read(0,1000).Active);
 }
 [Fact] public void DropsBelowTriggerReleasesWithoutSavedZoneSafetyOrTwoSecondHold()
 {
  var s=new HotStoveState(P(),true);s.Record(0,60,1000,Vector3.Zero);s.Record(.2f,60,1000,Vector3.Zero);
  Assert.True(s.Read(.2f,1000,false).Active);var view=s.Read(.4f,1000,false);
  Assert.Equal(.15f,view.DamageFractionPerSecond,4);Assert.False(view.Active);
 }
 [Theory][InlineData(144,1200)][InlineData(300,1000)]
 public void TowerAndSlamSizedAppliedDamageUseSameUnfilteredWindow(float damage,float maximum)
 {
  var s=new HotStoveState(P(),true);Assert.True(s.Record(1,damage,maximum,new(10,20,30)));Assert.True(s.Read(1.39f,maximum).Active);
  Assert.False(s.Read(1.41f,maximum,false).Active);Assert.Equal(0,s.Read(166,maximum,false).DamageFractionPerSecond);
  Assert.False(s.Read(166,maximum,false).Active);
 }
 [Fact] public void SustainedDamageKeepsFlinchAndAfterCalmNewDamageRetriggers()
 {
  var s=new HotStoveState(P(),true);s.Record(0,120,1000,Vector3.Zero);
  for(int i=1;i<20;i++){s.Record(i*.1f,40,1000,Vector3.Zero);Assert.True(s.Read(i*.1f,1000).Active);}
  Assert.False(s.Read(2.4f,1000).Active);Assert.True(s.Record(3,120,1000,Vector3.One));Assert.True(s.Read(3,1000).Active);
 }
 [Fact] public void OffPreservesLegacyStickyReproduction()
 {
  var legacy=new HotStoveState(P());legacy.Record(0,120,1000,Vector3.Zero);
  Assert.True(legacy.Read(165,1000,false).Active);Assert.False(legacy.Read(166,1000,true).Active);
 }
 [Fact] public void RingOverflowCannotPinFlinchForever()
 {
  var s=new HotStoveState(P(),true);s.Record(0,120,1000,Vector3.Zero);
  for(int i=1;i<140;i++)s.Record(i*.001f,1,1000,Vector3.Zero);
  Assert.True(s.Read(.14f,1000).Overflow);Assert.False(s.Read(.6f,1000,false).Overflow);Assert.False(s.Read(.6f,1000,false).Active);
 }
 [Fact] public void InvalidMaxHealthDoesNotFabricateSafeReleaseAndLifeResetClears()
 {
  var s=new HotStoveState(P(),true);s.Record(0,120,1000,Vector3.Zero);Assert.True(s.Read(1,float.NaN).Active);
  Assert.False(s.Read(1,1000).Active);s.Record(2,120,1000,Vector3.Zero);s.Clear();Assert.False(s.Read(2,1000).Active);
 }
}
