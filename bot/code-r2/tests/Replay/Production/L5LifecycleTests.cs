using System.Security.Cryptography;
using System.Text.Json;
using Bot.Contracts;
using Bot.Utility;
namespace Bot.Replay.Production;
public static class L5LifecycleTests
{
    public static object Run(string startup)
    {
        string hash=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(startup)));int checks=0;
        void Require(bool value,string why){checks++;if(!value)throw new InvalidOperationException(why);}
        uint actor=15698641;JsonElement Packet(uint life,ulong ordinal)=>JsonSerializer.SerializeToElement(new{actor,life,tick=100+(int)ordinal,phase="Plan.End",inputs=new{preState=new{Decision=ordinal,CommittedAt=999,CommittedGoal="LEGACY_ONLY",CommittedLife=life}}});
        void Reset()=>L5Lifecycle.Initialize(startup,hash);
        bool Refused(uint life,ulong ordinal){try{L5Lifecycle.Enter(Packet(life,ordinal));return false;}catch(MissingAnswer){return true;}}
        Reset();L5Lifecycle.Enter(Packet(1,0));Require(L5Lifecycle.Fresh&&L5Lifecycle.Complete,"captured first-life start accepted");
        Require(L5Lifecycle.Legacy.GetProperty("CommittedGoal").GetString()=="LEGACY_ONLY","legacy state retained, not migrated");
        L5Lifecycle.Enter(Packet(1,1));Require(!L5Lifecycle.Fresh&&L5Lifecycle.Complete,"contiguous Plan carries life");
        Require(Refused(1,3),"gap rejected");Require(Refused(1,4),"later rows remain uncovered after gap");
        Reset();Require(Refused(1,9),"midlife never assumed zero history");
        Reset();Require(Refused(2,0),"unwitnessed new life cannot borrow registration life1");
        Reset();L5Lifecycle.Enter(Packet(1,0));L5Lifecycle.Failed("input unavailable");Require(Refused(1,1),"unreplayable Plan taints later state");
        var goal=new CommonGoalState();var before=JsonSerializer.Serialize(L5Lifecycle.Snapshot(goal));
        goal.Begin(new(new(1),new(1),new(1),new(1)),new(new(1),new(1),default));
        goal.Select(new(1),new(100,0,0),new(new(50),default,DistanceMetric.SpatialXYZ,new(0)));
        var after=JsonSerializer.Serialize(L5Lifecycle.Snapshot(goal));Require(before!=after&&after.Contains("nextGoal"),"private lifecycle state captured, not only public properties");
        L5Lifecycle.Enabled=false;
        return new{verdict="PASS",checks,label="COUNTERFACTUAL lifecycle replay",scope="constructed transport/life-boundary controls, not native G3 acceptance"};
    }
}
