using Xunit;
using R=AbilityLevelUpInputRoute;
public class AbilityLevelUpInputRouteTests
{
 [Fact] public void AfterburnIsAbility3Bit35()=>Assert.Equal(0x800000000UL,R.ButtonForSlot(3));
 [Theory][InlineData(1,1UL<<33)][InlineData(2,1UL<<34)][InlineData(4,1UL<<36)][InlineData(0,0UL)][InlineData(5,0UL)]
 public void SlotButtons(int slot,ulong bit)=>Assert.Equal(bit,R.ButtonForSlot(slot));
 [Fact] public void ExactlyOneForcedPressOfTheChosenSlotOnly()
 {
  int presses=0;
  for(int t=90;t<130;t++){var(b,f)=R.Buttons(3,100,t);if(f!=0){presses++;Assert.Equal(R.ButtonForSlot(3),f);Assert.Equal(0UL,b&f);Assert.Equal(R.AllSignature&~f,b);Assert.Equal(100+R.PressOffset,t);}}
  Assert.Equal(1,presses);
 }
 [Fact] public void EveryOtherWindowTickBlocksAllSignaturesAndOutsideTouchesNothing()
 {
  for(int t=90;t<130;t++)
  {
   var(b,f)=R.Buttons(3,100,t);bool inWin=t>=100&&t<100+R.WindowTicks;
   if(!inWin)Assert.Equal((0UL,0UL),(b,f));else if(t!=100+R.PressOffset)Assert.Equal((R.AllSignature,0UL),(b,f));
  }
 }
 [Fact] public void FreeCursorOnThroughPressThenExplicitOffThenUntouched()
 {
  Assert.Null(R.FreeCursor(100,99));
  for(int t=100;t<=100+R.PressOffset;t++)Assert.True(R.FreeCursor(100,t));
  for(int t=101+R.PressOffset;t<100+R.WindowTicks;t++)Assert.False(R.FreeCursor(100,t));
  Assert.Null(R.FreeCursor(100,100+R.WindowTicks));
  Assert.True(R.PressOffset>=1,"mode must be carried at least one command before the press");
 }
 [Fact] public void UnarmedIsInert(){Assert.Null(R.FreeCursor(-1,5));Assert.Equal((0UL,0UL),R.Buttons(3,-1,5));Assert.Equal((0UL,0UL),R.Buttons(9,100,102));}
 [Fact] public void DuplicateCallbacksCannotForceTheAttemptTwice()
 {
  var first=R.Buttons(3,100,102,pressAlreadyDelivered:false);
  Assert.Equal(R.ButtonForSlot(3),first.Force);
  Assert.Equal((R.AllSignature,0UL),R.Buttons(3,100,102,pressAlreadyDelivered:true));
  Assert.Equal((0UL,0UL),R.Buttons(3,100,107,pressAlreadyDelivered:true));
 }

 [Fact] public void ArmingDefersDuringDangerHeroCombatAndPrimaryOnlyActivity()
 {
  Assert.True(R.CanArm(false,false,false));
  Assert.False(R.CanArm(true,false,false));Assert.False(R.CanArm(false,true,false));
  Assert.False(R.CanArm(false,false,true));Assert.False(R.CanArm(false,false,false,true));
 }

 [Theory][InlineData(false,false,false,true)][InlineData(true,false,false,false)][InlineData(false,true,false,false)][InlineData(false,false,true,false)][InlineData(true,true,true,false)]
 public void ArmsOnlyOutsideHotStoveRetreatAndHeroFight(bool hot,bool retreat,bool fight,bool arm)=>Assert.Equal(arm,R.CanArm(hot,retreat,fight));
}
