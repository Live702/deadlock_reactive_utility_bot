using System.Numerics;
using MetaBot.Decision;
using MetaBot.Model;
using MetaBot.Decision.Fixtures;
using MetaBot.Decision.Positioning;
namespace Bot.Replay.Production;
public static class AdditionalScenarios
{
    public static CoverageScenario[] All()
    {
        ControllerFrame At(string id,int tick,float time,bool reset=true)=>ControllerTests.Frame(tick,time,reset) with{Run=id};
        var snap=At("S-SNAP-FAIL",64,123.25f);
        snap=snap with{ConstructedIdentitySnaps=false,Snaps=[],ConstructedSnapOracle="first-null-then-query-plus12"};
        return [new(snap.Run,"CONSTRUCTED SDK oracle: first query null, later query+12; not a recorded answer stream",[new(snap)])];
    }
}
