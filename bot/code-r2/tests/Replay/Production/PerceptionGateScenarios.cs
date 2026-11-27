using System.Numerics;
using MetaBot.Model;
namespace Bot.Replay.Production;
// Explicit constructed admission fields, same on legacy/current implementations.
public static class PerceptionGateScenarios
{
    public static ControllerFrame[] Tower()
    {
        var frame=ControllerTests.Frame(100,10,true) with{Run="G-TOWER-BEYOND-WEAPON",Apply=false};
        var ally=new ObservedEntity(2,2,new(1400,0,0),"Trooper",Alive:true,Lane:1,Dormant:false,Fields:PolicyFields.Seen,EvidenceAt:10){VisibleHealth=100,VisibleMaximumHealth=100};
        var tower=new ObservedEntity(6,3,new(1500,0,0),"Structure",Alive:true,Lane:1,Dormant:false,
            Fields:PolicyFields.Seen|PolicyField.StructureIdentity|PolicyField.StructureRange|PolicyField.VisibleStructureTarget,EvidenceAt:10)
            {VisibleHealth=1,VisibleMaximumHealth=100,StructureRole="guardian",StructureRange=1300,StructureTankedByFriendly=true,StructureTargetsSelf=false};
        var observation=frame.PlanObservation with{AdmittedEntities=[ally,tower]};
        return [frame with{Pawn=frame.Pawn with{Range=1000},PlanObservation=observation,AimObservation=observation,
            Inventory=[new(2,2,ally.Position,"Trooper"),new(6,3,tower.Position,"guardian")]}];
    }
}
