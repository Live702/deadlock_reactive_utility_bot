using MetaBot.Model;
using Xunit;
// P2: n8's four limits as hard conditions (n2 22:01).
public class TeamSightMemoryTests
{
    static VisibilityEvidence Seen(bool self,float at=1)=>new(Visibility.Visible,at,self?"self-LOS: x":"ally-LOS: x",self?PolicyFields.Seen|PolicyField.SelfLineOfFire:PolicyFields.Seen,Observer:self?1u:2u,SelfLineOfFire:self);
    [Fact]public void NegativesAreNeverCachedNorEraseAPositive()
    {
        var m=new TeamSightMemory();m.Record(2,9,100,new(Visibility.Hidden,1,"no LOS"));m.Record(2,9,100,new(Visibility.Unknown,1,"budget"));
        Assert.False(m.TryRecall(2,9,101,out _));
        m.Record(2,9,100,Seen(false));m.Record(2,9,101,new(Visibility.Hidden,1,"no LOS"));Assert.True(m.TryRecall(2,9,102,out _));
    }
    [Fact]public void PerTargetForTheWholeTeamAndNotTheOtherTeam()
    {
        var m=new TeamSightMemory();m.Record(2,9,100,Seen(false));
        Assert.True(m.TryRecall(2,9,101,out var r));Assert.Equal(2u,r.Observer);
        Assert.False(m.TryRecall(3,9,101,out _));Assert.False(m.TryRecall(2,10,101,out _));
        m.Record(2,9,105,Seen(true,2));Assert.True(m.TryRecall(2,9,120,out _)); // a later allied positive refreshes the age
    }
    [Fact]public void RecallIsVisibilityOnlyNeverOwnLineOfFire()
    {
        var m=new TeamSightMemory();m.Record(2,9,100,Seen(true));Assert.True(m.TryRecall(2,9,100,out var r));
        Assert.Equal(Visibility.Visible,r.State);Assert.False(r.SelfLineOfFire);Assert.False(r.Fields.HasFlag(PolicyField.SelfLineOfFire));
        Assert.True(r.Fields.HasFlag(PolicyField.VisibleResources));Assert.Equal(1f,r.ObservedAt);
    }
    [Theory][InlineData(0,true)][InlineData(16,true)][InlineData(17,false)][InlineData(-1,false)]
    public void AgeIsFromTheObservationTickAtMostSixteen(int age,bool expected)
    {var m=new TeamSightMemory();m.Record(2,9,100,Seen(false));Assert.Equal(expected,m.TryRecall(2,9,100+age,out _));}
    [Fact]public void RecallNeverRefreshesTheAge()
    {var m=new TeamSightMemory();m.Record(2,9,100,Seen(false));for(int t=101;t<=116;t++)Assert.True(m.TryRecall(2,9,t,out _));Assert.False(m.TryRecall(2,9,117,out _));}
    [Fact]public void AnOlderObservationNeverOverwritesANewerOne()
    {var m=new TeamSightMemory();m.Record(2,9,110,Seen(false));m.Record(2,9,100,Seen(false));Assert.True(m.TryRecall(2,9,126,out _));}
}
