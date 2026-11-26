using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
public sealed record Combat028WarmupReport(IReadOnlyList<string> Branches,bool FirstFrameEqual);
public static class Combat028Warmup
{
    private static string FirstFrame()=>JsonSerializer.Serialize(OpponentFixtureModel.Decide(3,false,true,0,Vector3.Zero,Vector3.Zero,
        [new(1,2,new(100,0,0),true,true)],[],true));
    public static Combat028WarmupReport Run()
    {
        string before=FirstFrame();_=OpponentScalarInput.Compose(Vector3.Zero,new(0,0,50),new(80,0,0),new(100,0,50));var actor=new Combat028Identity(10,2);var target=new Combat028Identity(30,2);
        foreach(bool visible in new[]{false,true})foreach(bool ai in new[]{false,true})foreach(bool catalog in new[]{false,true})
            _=OpponentFixtureModel.Decide(3,ai,true,.9f,Vector3.Zero,Vector3.Zero,[new(1,2,new(100,0,0),true,visible)],[],catalog);
        _=OpponentFixtureModel.Decide(3,false,true,0,Vector3.Zero,Vector3.Zero,[],[new(new(10,0,9000),1300,true,true)],true);
        _=OpponentFixtureModel.Decide(2,false,true,0,Vector3.Zero,Vector3.Zero,[],[],true);
        _=OpponentFixtureModel.Decide(3,false,false,0,Vector3.Zero,Vector3.Zero,[],[],true);
        _=OpponentFixtureModel.Decide(3,false,true,0,Vector3.Zero,Vector3.Zero,new OpponentCandidate[129],[],true);
        _=OpponentFixtureModel.Decide(3,false,true,0,Vector3.Zero,Vector3.Zero,[],[new(Vector3.Zero,float.NaN,true,true)],true);
        _=OpponentFixtureModel.Decide(3,false,true,0,Vector3.Zero,new(300,0,0),[new(1,3,Vector3.Zero,true,true)],[],true);
        foreach(string source in new[]{"bullet","ability","unknown"})foreach(bool applied in new[]{true,false})
            _=Combat028Adapter.Damage("warm",0,"subject",actor,target,"warm",10,source,"exec",applied).ToJsonString();
        _=Combat028Adapter.DeathWitness("warm-death",0,target,"OnKilled-pre",2,false,false).ToJsonString();
        _=Combat028Adapter.DeathWitness("warm-liveness",0,target,"developer-liveness",3,true,true).ToJsonString();
        _=Combat028Adapter.Damage("warm-lethal",0,"subject",actor,target,"warm",10,"bullet","warm-execution",healthBefore:10).ToJsonString();
        var archive=new Combat028IdentityArchive();archive.Observe(target);archive.Deleted(target);_=archive.Resolve(30);
        _=Combat028Adapter.KillRecord("warm",0,"subject",actor,archive.Resolve(30),"warm").ToJsonString();
        archive.Observe(new(30,3));_=archive.Resolve(30);_=Combat028Adapter.KillRecord("warm",0,"unknown",null,null,null,"unknown").ToJsonString();
        _=Combat028Adapter.CampMembership("camp",[target],"synthetic source").ToJsonString();
        foreach(Combat028Identity? who in new Combat028Identity?[]{actor,null})
        {
            _=Combat028Adapter.CampClear("warm",0,"subject",who,"camp").ToJsonString();
            foreach(bool heavy in new[]{true,false})_=Combat028Adapter.Break("warm",0,"subject",who,target,"warm",heavy,"exec").ToJsonString();
            _=Combat028Adapter.Reward("warm",0,"subject",who,target,"warm","break",10,"synthetic source").ToJsonString();
            _=Combat028Adapter.Reward("warm",0,"unknown",who,null,null,null,null,null).ToJsonString();
        }
        _=Combat028Adapter.Reward("warm",0,"subject",actor,target,"warm","break",10,"synthetic explicit native proof",
            new(target,actor,actor,true,true,"EBreakablePickup",10,100,110,"break")).ToJsonString();
        foreach(var kind in Enum.GetValues<Combat028PacketKind>())
        {
            var packet=new Combat028Packet(kind,1,1,"subject",actor,target,"warm","exec",10,"bullet",true,"camp",CampMembers:new Combat028Identity[]{target});
            _=packet.FormatOnWorker();
        }
        return new(Combat028Adapter.Branches,before==FirstFrame());
    }
}
