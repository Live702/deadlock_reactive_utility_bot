using MetaBot.Movement.Legacy;
using Xunit;
public class HoldMantleBlockTests
{
 const ulong Mantle=1UL<<48;
 [Fact] public void MantleBitIsTheSdkValue()=>Assert.Equal(281474976710656UL,HoldMantleBlock.MantleBit);
 [Fact] public void BlocksOnlyMantleInFullHoldScope()=>Assert.Equal(Mantle,HoldMantleBlock.Mask(true,true,true,true,false,true));
 [Fact] public void BlocksNothingElse()
 {
  ulong m=HoldMantleBlock.Mask(true,true,true,true,false,true);
  Assert.Equal(0UL,m&2UL);          // Jump
  Assert.Equal(0UL,m&(1UL<<44));    // Innate1
  Assert.Equal(0UL,m&(0b1111UL<<33)); // Ability1..4
  Assert.Equal(0UL,m&~Mantle);
 }
 [Theory]
 [InlineData(false,true,true,true,false,true)]  // flag OFF
 [InlineData(true,false,true,true,false,true)]  // Valve executor (delegation): never touched
 [InlineData(true,true,false,true,false,true)]  // stale / other-life frame
 [InlineData(true,true,true,false,false,true)]  // not inhibited (moving)
 [InlineData(true,true,true,true,true,true)]    // released
 [InlineData(true,true,true,true,false,false)]  // inhibited for arrival, but no Hold request
 public void OutOfScopeBlocksNothing(bool en,bool ours,bool cur,bool inh,bool rel,bool hold)
  =>Assert.Equal(0UL,HoldMantleBlock.Mask(en,ours,cur,inh,rel,hold));
}
