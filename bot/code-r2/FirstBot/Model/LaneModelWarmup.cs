using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
public sealed record LaneWarmupReport(IReadOnlyList<string> Branches,bool FirstFrameEqual);
// Initialization only: no native entities, issued perception leases, controller state or policy outputs.
public static class LaneModelWarmup
{
    public static LaneWarmupReport Run(IReadOnlyDictionary<int,LaneGeometry> paths,ActorGroundReference? reference=null)
    {
        if(!new[]{1,4,6}.All(paths.ContainsKey))throw new ArgumentException("Three lanes required for complete warmup");
        reference??=new(250,paths.ToDictionary(p=>p.Key,p=>new ActorGroundLane(
            [new(p.Value.AtProgress(0,2)+new Vector3(0,0,1000),p.Value.AtProgress(p.Value.Length,2)+new Vector3(0,0,1000))],
            new Dictionary<int,float>(),[new(p.Value.AtProgress(0,2),"synthetic pin")],
            new Dictionary<int,Vector3>{{2,p.Value.AtProgress(1000,2)}})),true,true);
        string before=FirstFrameSignature(paths,reference);
        var branches=new HashSet<string>();
        var recovery=new GroundStuckRecovery();recovery.Observe(0,Vector3.Zero,true,true);recovery.Observe(1,Vector3.Zero,true,true);recovery.Observe(1.5f,Vector3.Zero,true,true);
        _=GroundStuckRecovery.Side(Vector3.Zero,Vector3.UnitY,Vector3.UnitX);_=GroundStuckRecovery.Clear(Vector3.Zero,Vector3.UnitX,new(1,Vector3.Zero,64,"synthetic"),24);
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
            branches.Add("existing-lane-front-envelope");
            float progress=reference.ActorProjection(paths[lane],lane,team,self.Position).Progress;
            _=reference.Level(lane,self.Position,paths[lane].ProjectXY(self.Position,team).Point);
            _=reference.MatchingApprovedLevel(lane,team,self.Position);
            branches.Add("ground-reference-level");
            for(int candidate=0;candidate<=3;candidate++)
            {
                var goal=paths[lane].AtProgress(WaveRetreatPolicy.BackwardGoal(progress,candidate),team);
                foreach(bool returned in new[]{true,false})
                {
                    var result=RetreatPathResult.Evaluate(returned,goal,goal,[self.Position,goal],self.Position,progress,paths[lane],reference,lane,team);
                    _=LaneBranchEvidence.Serialize(0,"backward-retreat-candidate",LaneBranchEvidence.Backward(999,lane,candidate,progress,progress,result,"synthetic"));
                }
            }
            branches.Add("backward-candidates-accepted-rejected");
            _=RetreatPathResult.Evaluate(true,self.Position,self.Position,[self.Position],self.Position,progress,paths[lane],reference,lane,team);
            branches.Add("zero-length-pin-path-result");
            foreach(bool losing in new[]{true,false})
            {
                _=WaveRetreatPolicy.Anticipate(losing?1:3,1100,1000,4);
                _=LaneBranchEvidence.Serialize(0,"losing-wave-transition",LaneBranchEvidence.Losing(999,lane,losing,losing?1:3,4,1100,1000));
            }
            branches.Add("losing-wave-trigger-cancel");
            foreach(float actor in new[]{500f,701f,1001f})
            {
                _=EnemyWaveGuard.Retreat(actor,600,1000);_=EnemyWaveGuard.GoalAllowed(actor,600,1000);
                _=EnemyWaveGuard.StepAllowed(actor,actor-100,600,1000);_=EnemyWaveGuard.GoalLimit(1000);
                _=LaneBranchEvidence.Serialize(0,"enemy-front-guard",LaneBranchEvidence.EnemyFront(999,lane,actor,600,1000,"synthetic trigger/goal clamp/escape"));
            }
            branches.Add("enemy-front-hard-guard-goal-and-escape");
            foreach(float[] supports in new float[][]{[],[100],[100,500],[500,100,800]})
            {
                var body=SupportFrontPolicy.Select(supports);if(body is{} b)_=SupportFrontPolicy.Goal(b,null);
                _=SupportFrontPolicy.GoalAllowed(500,body);_=SupportFrontPolicy.StepAllowed(700,600,body);
            }
            branches.Add("friendly-support-second-front-always");
            _=LaneBranchEvidence.Serialize(0,"enemy-front-escape-step",LaneBranchEvidence.Escape(999,lane,1100,1050,500,600,1000));
            LaneStructure[] structures=[new(888,Vector3.Zero,1300,lane,"guardian","guardian")];
            var clamped=StructureSafetyRules.ClampFromPin(new(-3000,0,0),Vector3.Zero,structures);
            _=LaneBranchEvidence.Serialize(0,"clamped",LaneBranchEvidence.Clamp(999,lane,Vector3.Zero,clamped));
            _=StructureSafetyRules.MayOccupy(Vector3.Zero,1,team,[],structures,true);
            _=StructureSafetyRules.MayTraverse(new(100,0,0),new(2000,0,0),1,team,[],structures,true);
            _=StructureSafetyRules.MayTraverse(new(-3000,0,0),new(3000,0,0),1,team,[],structures,true);
            branches.Add("structure-clamp-escape-result");
            var chord=paths[lane].AtProgress(paths[lane].Length*.5f,team);
            var syntheticTransit=new ActorGroundReference(250,new Dictionary<int,ActorGroundLane>{{lane,new([new(chord,chord+Vector3.UnitY*500)],new Dictionary<int,float>(),[new(self.Position,"synthetic pin")],new Dictionary<int,Vector3>{{team,self.Position}})}},true,true);
            var transitFrame=frame with {AdmittedEntities=[new(777,team,chord,"Trooper",Alive:true,Lane:lane,Dormant:false),new(776,team,self.Position,"Structure",Alive:true,Lane:lane){StructureRole="guardian"}]};
            var transitEnvelope=LanePositioning.Envelope(transitFrame,lane,paths,0,syntheticTransit,1,true,1300);
            _=new LanePositioning().Plan(transitFrame,lane,paths,0,transitEnvelope,syntheticTransit);
            branches.Add("in-transit-front-result");
            // Exercise the actual ground-reference, populated safety-envelope specialization too.
            var groundedFrame=frame with {AdmittedEntities=[
                new(774,team,self.Position,"Trooper",Alive:true,Lane:lane,Dormant:false),
                new(775,team,paths[lane].AtProgress(paths[lane].Length*.42f,team),"Trooper",Alive:true,Lane:lane,Dormant:false),
                new(773,team==2?3:2,paths[lane].AtProgress(paths[lane].Length*.6f,team),"Structure",Alive:true,Lane:lane,StructureRange:1300){StructureRole="guardian"}]};
            var groundedEnvelope=LanePositioning.Envelope(groundedFrame,lane,paths,0,reference,1,true,1300);
            var groundedPlan=new LanePositioning().Plan(groundedFrame,lane,paths,0,groundedEnvelope,reference);
            _=groundedEnvelope.Safe(groundedPlan.Destination);_=groundedEnvelope.GroundRetreatStep(self.Position);_=groundedEnvelope.GroundRejoinStep(self.Position);
            _=EnemyWaveGuard.Retreat(progress,null,progress-10);_=EnemyWaveGuard.RetreatLimit(null,progress);
            _=SnappedLegPolicy.WithinCap(self.Position,self.Position);_=SnappedLegPolicy.Shorten(self.Position,self.Position+Vector3.UnitX*1013,0);

        }
        // All identity sets are local. Exercise the reference-type batching specialization too.
        object[] identities=[new SyntheticIdentity(2,1),new SyntheticIdentity(1,0),new SyntheticIdentity(2,1)];
        _=OrderedCandidateBatch.Select(identities,4,x=>((SyntheticIdentity)x).Category,x=>((SyntheticIdentity)x).Handle);
        var handles=new HashSet<uint>{1,2};handles.Add(3);handles.Remove(2);_=handles.SetEquals(new uint[]{1,3});handles.Clear();
        branches.Add("structure-identity-batch-create-delete-verify");
        bool equal=before==FirstFrameSignature(paths,reference);
        if(!equal)throw new InvalidOperationException("Synthetic warmup leaked decision state");
        return new(branches.Order().ToArray(),equal);
    }
    private sealed record SyntheticIdentity(uint Handle,int Category);
    public static string FirstFrameSignature(IReadOnlyDictionary<int,LaneGeometry> paths,ActorGroundReference reference)
    {
        var self=new ObservedEntity(999,2,paths[1].AtProgress(500,2),"Self",Alive:true,Lane:1);
        var frame=new PolicyFrame(1,self,[],0,"synthetic first-frame equality probe");
        return JsonSerializer.Serialize(new LanePositioning().Plan(frame,1,paths,0,groundReference:reference),new JsonSerializerOptions{IncludeFields=true});
    }
}
