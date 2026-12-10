using MetaBot.Model;
using Xunit;
// P1 N5_TRACE_BUDGET_FOLLOWS_PLAN (n2 21:55): the planning actor takes idle leash-plan slots only; the global 96 and
// every other consumer's reservation are kept; OFF and ON allocate identically before pooling.
public class FollowsPlanTests
{
    static readonly uint[] Twelve=Enumerable.Range(1,12).Select(i=>(uint)i).ToArray();
    static string[] Consumers=>SharedTraceBudget.RegisteredConsumers.ToArray();
    static (SharedTraceBudget Off,SharedTraceBudget On) Pair(float tick)
    {var off=new SharedTraceBudget();off.BeginTick(tick,Twelve);var on=new SharedTraceBudget(){FollowsPlan=true};on.BeginTick(tick,Twelve);return(off,on);}
    public static IEnumerable<object[]> Ticks()=>Enumerable.Range(60,10).Select(t=>new object[]{(float)t});

    [Theory][MemberData(nameof(Ticks))]
    public void OnAllocatesExactlyAsOffBeforePooling(float tick)
    {var(off,on)=Pair(tick);foreach(var a in Twelve)foreach(var c in Consumers)Assert.Equal(off.QuotaFor(a,c),on.QuotaFor(a,c));}

    [Theory][MemberData(nameof(Ticks))]
    public void PlannerGainsExactlyTheIdleLeashPlanSlots(float tick)
    {
        var(off,on)=Pair(tick);
        uint donor=2;bool donorHad=on.QuotaFor(donor,"leash-plan")>0;if(donorHad){Assert.True(on.Spend(donor,"leash-plan",tick));off.Spend(donor,"leash-plan",tick);}
        int idle=Twelve.Where(a=>a!=1&&!(a==donor&&donorHad)).Sum(a=>on.QuotaFor(a,"leash-plan"));
        int offPlan=0;while(off.Spend(1,"leash-plan",tick))offPlan++;
        int onPlan=0;while(on.Spend(1,"leash-plan",tick))onPlan++;
        Assert.Equal(offPlan+idle,onPlan);Assert.True(onPlan>offPlan);Assert.Equal(idle,on.PooledSlots);
    }

    [Theory][MemberData(nameof(Ticks))]
    public void EveryOtherReservationIsKeptAndTheGlobalCapHolds(float tick)
    {
        var(_,on)=Pair(tick);var before=Twelve.SelectMany(a=>Consumers.Select(c=>(a,c,q:on.QuotaFor(a,c)))).ToArray();
        while(on.Spend(1,"leash-plan",tick)){}
        foreach(var(a,c,q) in before)
        {
            if(c=="leash-plan")continue;int got=0;while(on.Spend(a,c,tick))got++;
            Assert.True(got==q,$"actor {a} {c}: reserved {q}, got {got}");
            if(q>0)Assert.True(got>0,"no consumer with a reservation is starved");
        }
        foreach(var a in Twelve)while(on.Spend(a,"leash-plan",tick)){}
        Assert.True(on.GlobalUsed<=SharedTraceBudget.GlobalLimit);
    }

    [Fact]
    public void TotalRaysNeverExceedTheGlobalCapWhenEveryoneSpendsEverything()
    {
        var(_,on)=Pair(70);foreach(var a in Twelve)foreach(var c in Consumers)while(on.Spend(a,c,70)){}
        Assert.Equal(SharedTraceBudget.GlobalLimit,on.GlobalUsed);
    }

    [Fact]
    public void PoolingResetsOnTheNextTick()
    {
        // Same slice history (the reservation rotation advances per slice), OFF as the reference.
        var(off,on)=Pair(80);while(on.Spend(1,"leash-plan",80)){}while(off.Spend(1,"leash-plan",80)){}
        off.BeginTick(81,Twelve);on.BeginTick(81,Twelve);
        foreach(var a in Twelve){Assert.Equal(off.QuotaFor(a,"leash-plan"),on.QuotaFor(a,"leash-plan"));Assert.Equal(off.AllocationFor(a),on.AllocationFor(a));}
    }

    [Fact]
    public void OffNeverPools()
    {var b=new SharedTraceBudget();b.BeginTick(90,Twelve);while(b.Spend(1,"leash-plan",90)){}Assert.Equal(0,b.PooledSlots);}
}
