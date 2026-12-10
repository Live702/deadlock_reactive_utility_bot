using MetaBot.Model;
using Xunit;
public class EndingSightPriorityTests
{
    record Candidate(uint Id,string Role,float DistanceSquared,bool OwnDestroyed=false);
    [Fact]public void OneExistingSlotMovesShrineAheadOfPatronAndT3WithoutChangingOtherOrder()
    {
        var list=new List<Candidate>{new(1,"hero",1),new(2,"guardian",4),new(3,"barrack",100),new(4,"patron",200),new(5,"shrine",300)};
        Assert.True(EndingSightPriority.Promote(list,c=>EndingSightPriority.Rank(c.Role,c.OwnDestroyed),c=>c.DistanceSquared,2500));
        Assert.Equal(new uint[]{5,1,2,3,4},list.Select(c=>c.Id));
        var budget=new SharedTraceBudget();budget.BeginTick(1,Enumerable.Range(1,12).Select(i=>(uint)i));Assert.True(budget.Spend(1,"leash-plan",1));Assert.False(budget.Spend(1,"leash-plan",1));Assert.Equal(1,budget.GlobalUsed);
    }
    [Fact]public void OwnedDestroyedShrineMemoryAllowsPatronNextWithoutInventingDestruction()
    {
        var list=new List<Candidate>{new(1,"shrine",100,true),new(2,"barrack",1),new(3,"patron",200)};
        Assert.True(EndingSightPriority.Promote(list,c=>EndingSightPriority.Rank(c.Role,c.OwnDestroyed),c=>c.DistanceSquared,2500));Assert.Equal(3u,list[0].Id);
        list[1]=list[1] with{OwnDestroyed=false};Assert.True(EndingSightPriority.Promote(list,c=>EndingSightPriority.Rank(c.Role,c.OwnDestroyed),c=>c.DistanceSquared,2500));Assert.Equal(1u,list[0].Id);
    }
    [Fact]public void InvalidDistantAndNonEndingCandidatesDoNotConsumeTheReservedSlot()
    {var list=new List<Candidate>{new(1,"hero",1),new(2,"shrine",3000*3000),new(3,"patron",float.NaN)};Assert.False(EndingSightPriority.Promote(list,c=>EndingSightPriority.Rank(c.Role),c=>c.DistanceSquared,2500));Assert.Equal(1u,list[0].Id);}
    [Fact]public void NearestSameKindWinsAndUnchosenOrderingStaysStable()
    {var list=new List<Candidate>{new(1,"shrine",1000),new(2,"shrine",100),new(3,"shrine",100)};Assert.True(EndingSightPriority.Promote(list,c=>EndingSightPriority.Rank(c.Role),c=>c.DistanceSquared,2500));Assert.Equal(new uint[]{2,1,3},list.Select(c=>c.Id));}
    [Fact]public void KnownBlockedShrineDoesNotStarveOtherObjectivesAndBecomesProbeEligibleAfterBoundedRetry()
    {
        int observedAt=100,until=observedAt+EndingSightPriority.BlockedProbeRetryTicks;
        Assert.Null(EndingSightPriority.Rank("shrine",false,EndingSightPriority.ProbeDeferred(101,until)));
        Assert.False(EndingSightPriority.ProbeDeferred(100,null));Assert.True(EndingSightPriority.ProbeDeferred(until-1,until));
        Assert.Equal(1,EndingSightPriority.Rank("patron"));Assert.Equal(2,EndingSightPriority.Rank("barrack"));
        Assert.Equal(0,EndingSightPriority.Rank("shrine",false,EndingSightPriority.ProbeDeferred(until,until))); // eligible again, NOT permission to fire
        var target=new Bot.Contracts.EndingTuningObjective(new(new(new(7),new(1),new(1)),3,Bot.Contracts.EndingObjectiveKind.Shrine,new(0,0,0),true,true,true,false,false,null,100),1,null);
        var env=new Bot.Contracts.MessageEnvelope(new(new(1),new(1),new(1),new(1)),new(new(100),new(1),default),new(116),new(1),new(1),new(6875));
        var self=new Bot.Contracts.EndingSituation(env,true,2,new(0,0,0),1000,1000,1200,80,0,1);
        Assert.False(Bot.Utility.EndingFinishPolicy.Evaluate(true,self,target).RequestFire);
    }
}
