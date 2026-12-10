using System.Numerics;
using MetaBot.Model;
using MetaBot.Decision.Fixtures;
namespace Bot.Replay.Production;
public static class ContentionScenario
{
    public static CoverageScenario Make()
    {
        const string id="S-LANE-TOWER-CONTENTION";
        ControllerFrame At(int tick,float time,bool reset=false)
        {
            var f=ControllerTests.Frame(tick,time,reset);
            var tower=new ObservedEntity(4,3,new(8000,0,0),"Structure",Alive:true,Lane:1,Dormant:false,
                StructureRange:1300,Fields:PolicyFields.MapPublic|PolicyField.VisibleResources,EvidenceAt:time)
                {StructureRole="guardian",VisibleHealth=5000,VisibleMaximumHealth=5000};
            var observation=f.PlanObservation with{AdmittedEntities=f.PlanObservation.AdmittedEntities.Append(tower).ToArray()};
            return f with{Run=id,Executor=LeashMovementExecutor.Valve,PlanObservation=observation,AimObservation=observation,
                Inventory=f.Inventory.Append(new EntityValue(4,3,tower.Position,"guardian")).ToArray(),
                LanePoints=[new(-2000,0,0),new(12000,0,0)]};
        }
        return new(id,"declared public remote guardian gives distinct Lane versus Tower references; real function evaluation order retained as auxiliary trace",
            [new(At(64,123.25f,true)),new(At(65,123.267f) with{Plan=false}),new(At(80,123.54f))]);
    }
}
