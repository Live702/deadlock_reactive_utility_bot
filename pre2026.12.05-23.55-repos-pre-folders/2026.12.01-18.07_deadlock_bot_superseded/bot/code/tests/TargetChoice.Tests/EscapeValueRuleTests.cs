using Bot.Utility;
using Xunit;
public class EscapeValueRuleTests
{
 [Fact] public void ZeroValueEscapeCannotBeEnteredButAnIncumbentEscapeIsKept()
 {
  Assert.True(EscapeValueRule.RemoveZeroValueEscape(true,0,false,false));    // entering at 0: removed
  Assert.False(EscapeValueRule.RemoveZeroValueEscape(true,-.3f,true,false)); // already escaping: kept
  Assert.False(EscapeValueRule.RemoveZeroValueEscape(true,2,false,false));   // positive: kept
  Assert.False(EscapeValueRule.RemoveZeroValueEscape(false,-5,false,false)); // not an Escape option
  Assert.False(EscapeValueRule.RemoveZeroValueEscape(true,-1,false,true));   // safety exits disable the rule
 }
 // Reproduces 128's L4 flap: Escape hovers around 0 while CatchOwnWave is deeply negative.
 [Fact] public void Run128L4FlapNoLongerCycles()
 {
  float[] escape={3.53f,-.2f,1.73f,-.1f,2.19f,-.4f,1.21f};const float catchOwnWave=-14.3f;
  string Pick(float e,bool incumbentEscape,bool newRule)
  {
   bool removed=newRule?EscapeValueRule.RemoveZeroValueEscape(true,e,incumbentEscape,false):e<=0;
   return !removed&&e>=catchOwnWave?"Escape":"CatchOwnWave";
  }
  int Flips(bool newRule){string cur="Escape";int n=0;foreach(var e in escape){var next=Pick(e,cur=="Escape",newRule);if(next!=cur)n++;cur=next;}return n;}
  Assert.True(Flips(false)>=5);   // old rule: flips every dip
  Assert.Equal(0,Flips(true));     // new rule: stays in Escape while CatchOwnWave is negative
 }
}
