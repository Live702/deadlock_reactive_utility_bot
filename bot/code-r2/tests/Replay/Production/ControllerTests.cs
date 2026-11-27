using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Model;
using MetaBot.Decision;
using MetaBot.Decision.Fixtures;
namespace Bot.Replay.Production;
public static class ControllerTests
{
    internal static JsonElement Profile()
    {
        using var input=Assembly.GetExecutingAssembly().GetManifestResourceStream("MetaBot.Persona.leash-aggressive")!;
        using var doc=JsonDocument.Parse(input);return doc.RootElement.Clone();
    }
    private static ObservedEntity Fact(uint handle,int team,Vector3 at,string kind,int hp,float time,bool ownShot=false)=>
        new(handle,team,at,kind,Alive:true,Lane:1,Dormant:false,Fields:PolicyFields.Seen|(ownShot?PolicyField.SelfLineOfFire:0),Observer:1,SelfLineOfFire:ownShot,EvidenceAt:time)
            {VisibleHealth=hp,VisibleMaximumHealth=100};
    public static ControllerFrame Frame(int tick,float time,bool reset=false)
    {
        var self=Fact(1,2,Vector3.Zero,"Hero",100,time);
        ObservedEntity[] facts=[Fact(2,2,new(700,0,0),"Trooper",100,time),Fact(3,3,new(1000,0,0),"Trooper",1,time,true)];
        var observation=new PolicyFrame(time,self,facts,"explicit constructed admitted facts",Sensing:SensingStatus.Ready);
        return new(ControllerFrame.Version,"real-plan-constructed",1,1,tick,0,0,time,.017f,reset,true,[],"aggressive-v1",2,1,
            LeashMovementExecutor.Ours,PositionEstimate.From(new(-1000,0,0),SourceId.PublicMap),true,true,
            new(1,2,Vector3.Zero,new(0,0,60),100,100,true,true,1100,20,.25f,1),
            [new(2,2,new(700,0,0),"Trooper"),new(3,3,new(1000,0,0),"Trooper")],observation,observation,
            [new(-2000,0,0),new(4000,0,0)],[],true,1300,[],Vector3.Zero);
    }
    public static ControllerFrame[] ExampleFrames()=>[Frame(64,123.25f,true),Frame(65,123.267f) with {Plan=false,Phase=1},
        Frame(80,123.54f) with {Damage=[new(40,true)]},Frame(81,123.557f) with {Plan=false,Phase=1},
        Frame(96,123.88f),Frame(97,123.897f) with {Plan=false,Phase=1}];
    public static IEnumerable<string> Example()
    {
        var p=Profile();yield return TapeJson.Write(new ControllerProfile("profile","real-plan-constructed",1,1,"aggressive-v1",ControllerDriver.ProfileHash(p),p));
        foreach(var frame in ExampleFrames())yield return TapeJson.Write(new ControllerEnvelope("frame",frame));
    }
    public static ReplayRow[] Execute(ControllerFrame[] frames)
    {
        var driver=new ControllerDriver();var p=Profile();
        driver.AddProfile(new("profile",frames[0].Run,1,1,"aggressive-v1",ControllerDriver.ProfileHash(p),p));
        return frames.Select(driver.Step).ToArray();
    }
    public static object Run()
    {
        int checks=0;void Require(bool value,string name){checks++;if(!value)throw new InvalidOperationException(name);}
        var frames=ExampleFrames();var baseline=Execute(frames);var again=Execute(frames);
        Require(Comparison.Compare(baseline,again).Verdict=="PASS","real production Plan/Apply determinism");
        Require(baseline.All(x=>x.Verdict=="COVERED"),"six real controller callbacks covered");
        Require(baseline[0].Controller!.Value.GetProperty("curTime").GetSingle()==123.25f,"explicit CurTime is not tick/64");
        Require(baseline[0].Controller!.Value.GetProperty("SnapCalls").GetInt32()==8,"real PreparePoints executes native snap requests");
        Require(baseline[0].Controller!.Value.GetProperty("PlanCaptures").GetInt32()==1,"real Plan acquires supplied admitted frame");
        Require(baseline[2].Controller!.Value.GetProperty("HotView").GetProperty("Active").GetBoolean(),"real damage hook and hot-stove response exercised");
        Require(baseline[2].Controller!.Value.GetProperty("StructureRetreatBonus").GetSingle()>0,"real incoming structure response exercised");
        Require(baseline[0].Controller!.Value.GetProperty("positions").GetArrayLength()==9,"real shared ninth retained candidate");
        Require(baseline[0].Controller!.Value.GetProperty("terms").GetArrayLength()==30,"real all-activity terms include structure/hot stove");
        var context=baseline[0].Controller!.Value.GetProperty("context");
        Require(context.GetProperty("Time").GetSingle()==frames[0].CurTime,"F5 real Context uses recorded native CurTime");
        Require(context.GetProperty("Option").GetProperty("Target").GetUInt32()==baseline[0].Controller!.Value.GetProperty("Focus").GetUInt32(),"F3 Context uses admitted Focus, not selected target assumed wholesale");
        Require(context.GetProperty("Granted").GetString()=="None","F4/F5 source Context grants None; real Runner owns claims");
        var round=frames.Select(f=>TapeJson.Read<ControllerFrame>(TapeJson.Write(f))).ToArray();
        Require(Comparison.Compare(baseline,Execute(round)).Verdict=="PASS","complete real-controller input roundtrip");
        var missing=frames.ToArray();missing[0]=missing[0] with {ConstructedIdentitySnaps=false};
        var result=Execute(missing);
        Require(result.All(r=>r.Verdict=="UNCOVERED"),"missing service answer taints subsequent callbacks");
        Require(Comparison.Compare(result,result).Verdict=="UNCOVERED","matching missing native answers do not pass");
        var changed=frames.ToArray();changed[0]=changed[0] with {CurTime=456.25f};
        Require(Comparison.Compare(baseline,Execute(changed)).Verdict=="DIVERGED","real source clock change detected");
        var towerFrame=CoverageScenarios.All().Single(s=>s.Id=="S-TOWER-UNTANKED").Steps[0].Frame with{GuardianRangeCaptured=false};
        Require(Execute([towerFrame]).Single().Verdict=="UNCOVERED","missing guardian tap is not recorded null");
        var oracle=AdditionalScenarios.All().Single().Steps[0].Frame;
        var lane=new LaneGeometry(1,2,oracle.LanePoints,"constructed query fixture");
        var front=Estimate.From(lane.ProjectXY(new(700,0,0),2).Progress,SourceId.Admission);
        var behind=MetaBot.Decision.Positioning.PositionAttractors.BehindFront(lane,2,front,Estimate.From(100,SourceId.OwnNative));
        var progress=Estimate.From(lane.ProjectXY(behind.Value,2).Progress,SourceId.Assessment);
        Vector3[] proposals=new Vector3[8];MetaBot.Decision.Positioning.PositionAttractors.LaneCandidates(lane,2,progress,Vector3.Zero,200,proposals);
        var explicitSnaps=oracle with{ConstructedSnapOracle=null,Snaps=proposals.Select((point,i)=>new SnapAnswer(point,250,0,i==0?null:point+new Vector3(12,0,0))).ToArray()};
        var phantom=explicitSnaps with{Snaps=[..explicitSnaps.Snaps,explicitSnaps.Snaps[0]]};
        Require(Execute([phantom]).Single().Verdict=="UNCOVERED","phantom snap answer rejected");
        var reordered=explicitSnaps with{Snaps=explicitSnaps.Snaps.Reverse().ToArray()};
        Require(Execute([reordered]).Single().Verdict=="UNCOVERED","reordered snap answers rejected");
        return new{verdict="PASS",checks,rows=baseline.Length,scope="exact extracted production Plan and native-aim Apply utility prefix, actuator tail excluded"};
    }
}
