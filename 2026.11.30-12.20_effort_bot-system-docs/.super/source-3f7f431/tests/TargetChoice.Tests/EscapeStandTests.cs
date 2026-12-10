using System.Numerics;
using Bot.Utility;
using Xunit;
// N5_ESCAPE_REAL_STAND (n7 04:59 run-107 replay: Escape stands equal to the bot's own position).
public class EscapeStandTests
{
 [Fact] public void StandAtSelfOrUnderExecutorMinimumIsReplaced()
 {
  var self=new Vector3(0,0,100);
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,self,false));
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,new(150,0,100),false));
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,null,false));
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,new(1000,0,100),true)); // hold is not an escape
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,new(float.NaN,0,0),false));
  Assert.False(EscapeStandPolicy.NeedsReplacement(self,new(300,0,100),false));
  Assert.True(EscapeStandPolicy.NeedsReplacement(self,new(0,0,900),false)); // vertical only is not a move
 }
 [Fact] public void StepGoesHomeAndAwayFromThreat()
 {
  var self=Vector3.Zero;
  var s=EscapeStandPolicy.Stand(self,new(-2000,0,0),new(500,0,0),600)!.Value;
  Assert.True(s.X<=-599);Assert.Equal(0,s.Z);
  // Threat between us and home: the step bends sideways rather than through the threat.
  var bent=EscapeStandPolicy.Stand(self,new(0,-2000,0),new(0,-300,0),600);
  Assert.NotNull(bent);Assert.True(MathF.Abs(bent!.Value.X)>599); // opposed: sideways, never standing
  var side=EscapeStandPolicy.Stand(self,new(0,-2000,0),new(200,-300,0),600)!.Value;
  Assert.True(side.X<0);
  // Unknown threat: straight home; unknown home: straight away.
  Assert.True(EscapeStandPolicy.Stand(self,new(0,3000,0),null,600)!.Value.Y>599);
  Assert.True(EscapeStandPolicy.Stand(self,null,new(0,300,0),600)!.Value.Y<-599);
  Assert.Null(EscapeStandPolicy.Stand(self,null,null,600));
  // A step below the minimum is raised so the executor moves.
  Assert.True(Vector3.Distance(self,EscapeStandPolicy.Stand(self,new(0,3000,0),null,50)!.Value)>=EscapeStandPolicy.MinimumMove);
 }
 [Fact] public void ThreatCentreIsDamageWeighted()
 {
  var c=EscapeStandPolicy.ThreatCentre([(new(0,0,0),100f),(new(100,0,0),300f),(new(5000,0,0),0f),(new(float.NaN,0,0),50f)])!.Value;
  Assert.Equal(75,c.X,3);
  Assert.Null(EscapeStandPolicy.ThreatCentre([]));
 }
}
