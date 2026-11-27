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
        var lane=new LaneGeometry(1,2,snap.LanePoints,"declared constructed geometry");
        var front=Estimate.From(lane.ProjectXY(new(700,0,0),2).Progress,SourceId.Admission);
        var behind=PositionAttractors.BehindFront(lane,2,front,Estimate.From(100,SourceId.OwnNative));
        var progress=Estimate.From(lane.ProjectXY(behind.Value,2).Progress,SourceId.Assessment);
        Vector3[] proposals=new Vector3[8];PositionAttractors.LaneCandidates(lane,2,progress,Vector3.Zero,200,proposals);
        snap=snap with{ConstructedIdentitySnaps=false,Snaps=proposals.Select((p,i)=>new SnapAnswer(p,250,0,i==0?null:p+new Vector3(12,0,0))).ToArray()};
        return [new(snap.Run,"eight explicit native query answers: one null and moved snapped destinations",[new(snap)])];
    }
}
