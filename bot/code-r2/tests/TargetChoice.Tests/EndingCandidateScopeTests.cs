using Bot.Contracts;
using Bot.Utility;
using MetaBot.Model;
using Xunit;

public class EndingCandidateScopeTests
{
    private static readonly string[] Ordinary=["hero","trooper","guardian","walker"];
    private static readonly string[] Ending=["base-guardian","shrine","patron","mid-boss"];
    private static readonly string[] Expanded=[..Ordinary,..Ending];
    private static string[] Candidates(bool enabled,PhaseGateDecision? gate)
        =>EndingCandidateScope.Select<string>(enabled,gate,Ordinary,Expanded).ToArray();

    [Theory][InlineData(GamePhase.LANING)][InlineData(GamePhase.ROAMING)]
    public void FlagOnCannotProduceAnyEndingCandidateBeforeEnding(GamePhase phase)
    {
        // Even an inconsistent mask cannot make a non-ENDING phase sense them.
        var gate=new PhaseGateDecision(true,phase,ulong.MaxValue,ulong.MaxValue,"test",false);
        var actual=Candidates(true,gate);
        Assert.Equal(Ordinary,actual);
        foreach(var ending in Ending)Assert.DoesNotContain(ending,actual);
    }
    [Fact] public void MissingDisabledOrLockedGateKeepsOrdinaryCandidates()
    {
        Assert.Equal(Ordinary,Candidates(true,null));
        Assert.Equal(Ordinary,Candidates(true,new(false,GamePhase.ENDING,ulong.MaxValue,ulong.MaxValue,"off",false)));
        Assert.Equal(Ordinary,Candidates(true,new(true,GamePhase.ENDING,0,0,"locked",false)));
        Assert.Equal(Ordinary,Candidates(false,new(true,GamePhase.ENDING,ulong.MaxValue,ulong.MaxValue,"test",false)));
    }
    [Fact] public void TwoObservedWalkersAndSettledPhaseOpenTheExpandedSet()
    {
        var policy=new PhaseGatePolicy(new(Enabled:true));
        Assert.Equal(Ordinary,Candidates(true,policy.Choose(Observation(1,0))));
        Assert.Equal(Ordinary,Candidates(true,policy.Choose(Observation(2,1))));
        Assert.Equal(Ordinary,Candidates(true,policy.Choose(Observation(5,1))));
        Assert.Equal(Ordinary,Candidates(true,policy.Choose(Observation(6,2))));
        Assert.Equal(Ordinary,Candidates(true,policy.Choose(Observation(8,2))));
        var opened=policy.Choose(Observation(9,2));
        Assert.Equal(GamePhase.ENDING,opened.Phase);
        Assert.Equal(Expanded,Candidates(true,opened));
    }
    private static PhaseGateObservation Observation(double time,int fallen)
    {
        var now=new TimePoint(new((long)(time*64)),new(time),default);
        var envelope=new MessageEnvelope(new(new(1),new(1),new(1),new(1)),now,now.Tick,new(1),new(1),new(6875));
        Fact<T> K<T>(T value)=>new(KnowledgeState.Known,new(true,value),default,
            new(new(now,now.Tick,new(1)),EvidenceSource.PublicEvent,new(new(1),new(1),new(1))));
        return new(envelope,K(fallen),new(),K(new Seconds(time)),new(PhaseSafetyState.Safe,500,null,0,0,"test"),
            K(0),K(800),K(new Hp(100)),K(new Hp(90)));
    }
}
