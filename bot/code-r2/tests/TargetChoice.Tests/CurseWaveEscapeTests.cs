using Bot.Contracts;
using Bot.Utility;
using Xunit;
// USER 23:03-23:05: the curse-wave reaction is immediate and 100% except when stunned. The decision takes no utility input.
public class CurseWaveEscapeTests
{
    static readonly WorldPoint C=new(0,0,700);
    [Theory][InlineData(false,false)][InlineData(true,false)]
    public void EveryDetectedWaveWithUsInsideEscapesUnlessStunned(bool stunned,bool _)
    {
        foreach(float d in new[]{0f,100,300,472,589,590})
        {
            var self=new WorldPoint(d,0,700);Assert.True(CurseWaveEscape.Inside(self,C));
            Assert.Equal(stunned?CurseWaveAction.StunnedCannotMove:CurseWaveAction.Escape,CurseWaveEscape.Decide(true,CurseWaveEscape.Inside(self,C),stunned));
        }
    }
    [Fact]public void OutsideOrNoWaveIsNoAction()
    {
        Assert.False(CurseWaveEscape.Inside(new(591,0,700),C));
        Assert.Equal(CurseWaveAction.None,CurseWaveEscape.Decide(true,false,false));
        Assert.Equal(CurseWaveAction.None,CurseWaveEscape.Decide(false,true,false));
    }
    [Theory][InlineData(100,0)][InlineData(0,-300)][InlineData(0,0)][InlineData(-400,400)]
    public void TheExitIsOutsideTheRadiusAndAtMostAboutFifteenMetres(float x,float y)
    {
        var exit=CurseWaveEscape.ExitPoint(new(x,y,710),C);float r=CurseWaveEscape.Horizontal(exit,C);
        Assert.True(r>CurseWaveEscape.ExitRadius);Assert.True(r<=CurseWaveEscape.ExitRadius+25.01f);Assert.False(CurseWaveEscape.Inside(exit,C));Assert.Equal(710,exit.Z);
    }
    [Fact]public void TheExitIsTheNearestOutwardPoint()
    {var exit=CurseWaveEscape.ExitPoint(new(300,0,700),C);Assert.Equal(615,exit.X,2);Assert.Equal(0,exit.Y,2);}
    [Theory][InlineData(true,double.NaN,10,true)][InlineData(false,9,10,true)][InlineData(false,8.5,10,true)][InlineData(false,8.4,10,false)][InlineData(false,double.NaN,10,false)]
    public void ActiveDuringTheCastDelayAndTheHold(bool casting,double last,double now,bool expected)=>Assert.Equal(expected,CurseWaveEscape.Active(casting,last,now));
}
public class CurseWaveGenericCentreTests
{
    static readonly WorldPoint Patron=new(0,0,700),Shrine=new(1500,0,980);
    [Fact]public void InsideAnyCandidateCentreTriggers()
    {
        var centres=new[]{Patron,Shrine};
        Assert.True(CurseWaveEscape.InsideAny(new(1300,0,980),centres)); // near the shrine, far from the Patron
        Assert.True(CurseWaveEscape.InsideAny(new(200,0,700),centres));
        Assert.False(CurseWaveEscape.InsideAny(new(750,0,700),centres));
    }
    [Theory][InlineData(1300,0)][InlineData(200,50)][InlineData(800,0)][InlineData(1500,0)]
    public void TheExitIsOutsideEveryCentre(float x,float y)
    {
        var centres=new[]{Patron,Shrine,new WorldPoint(750,500,800)};var self=new WorldPoint(x,y,800);
        if(!CurseWaveEscape.InsideAny(self,centres))return;
        Assert.False(CurseWaveEscape.InsideAny(CurseWaveEscape.ExitPoint(self,centres),centres));
    }
 // Run 130: 587 u from the centre is outside the 472 u ring (0 HP lost) though inside the 590 u exit margin.
 [Fact] public void RingIsTheWavesReachNotTheExitMargin()
 {
  var c=new Bot.Contracts.WorldPoint(0,0,0);
  Assert.False(CurseWaveEscape.InRing(new(587,0,0),c));Assert.True(CurseWaveEscape.Inside(new(587,0,0),c));
  Assert.True(CurseWaveEscape.InRing(new(400,0,0),c));Assert.False(CurseWaveEscape.InRing(new(400,0,401),c)); // height band
 }
}
