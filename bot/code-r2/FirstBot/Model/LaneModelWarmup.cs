using System.Numerics;
namespace MetaBot.Model;
// Initialization only: no native entities, issued perception leases, controller state or policy outputs.
public static class LaneModelWarmup
{
    public static void Run(IReadOnlyDictionary<int,LaneGeometry> paths)
    {
        if(!new[]{1,4,6}.All(paths.ContainsKey))return;
        var troops=paths.Values.SelectMany(path=>new[]{
            new ObservedEntity((uint)(path.Lane*10+2),2,path.AtProgress(path.Length*.45f,2),"Trooper",Alive:true,Lane:path.Lane,Dormant:false),
            new ObservedEntity((uint)(path.Lane*10+3),3,path.AtProgress(path.Length*.55f,2),"Trooper",Alive:true,Lane:path.Lane,Dormant:false)}).ToArray();
        for(int iteration=0;iteration<4;iteration++)foreach(int team in new[]{2,3})foreach(int lane in new[]{1,4,6})
        {
            var self=new ObservedEntity(999,team,paths[lane].AtProgress(paths[lane].Length*.4f,team),"Self",Alive:true,Lane:lane);
            var entities=troops.Concat(new[]{new ObservedEntity(888,team==2?3:2,paths[lane].AtProgress(paths[lane].Length*.6f,team),"Structure",Alive:true,Lane:lane,StructureRange:600){StructureRole="guardian"}}).ToArray();
            var frame=new PolicyFrame(0,self,entities,0,"synthetic initialization only",UnknownEnemyLaneCandidates:new Dictionary<int,int>{{1,0},{4,0},{6,0}});
            var envelope=LanePositioning.Envelope(frame,lane,paths);
            var plan=new LanePositioning().Plan(frame,lane,paths,0,envelope);
            _=envelope.Safe(plan.Destination);_=envelope.FarmSafe(self.Position);_=envelope.RetreatStep(self.Position);_=envelope.GroundRetreatStep(self.Position);_=envelope.GroundRejoinStep(self.Position);_=envelope.Opportunity(self.Position);
            _=ThreeLaneFront.ChooseFarm(envelope.Front,frame);_=ThreeLaneFront.Retreat(envelope.Front,lane,paths);
            _=WaveClassifier.Classify(paths[lane],lane,team,self.Position,LanePositioning.Troops(frame),new());
        }
    }
}
