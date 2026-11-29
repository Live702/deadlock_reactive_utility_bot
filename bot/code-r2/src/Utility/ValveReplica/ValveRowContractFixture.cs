using System.Text.Json;
namespace Bot.Utility.ValveReplica;
// Writer-generated fixtures for n9's identity.py STEP 0 (n2 17:06). Every row is produced by ValveRowContract.Write, merged
// onto the native re-selection fields the observer writes. PASS rows: every input is Valve's own (native-read, or derived
// only from native-read). FAIL rows (honesty check): a substitute input, FAIR mode, and a derived-from-substitute input.
public static class ValveRowContractFixture
{
    static ValveInputRecord N(string n,object? v)=>new(n,v,ValveProvenance.NativeRead);
    static IReadOnlyList<ValveInputRecord> AllValve(int i)=>
    [
        N("alive",true),N("health",900-10*i),N("maxHealth",1000),N("gameState",4),N("difficulty","Easy"),N("position",new[]{-7000f+10*i,-700f,129f}),
        N("inFountain",false),N("usingZipline",false),N("holdingIdol",false),N("enemy",null),N("enemyAlive",false),N("enemyIsPlayer",false),N("enemyPosition",null),
        N("pendingAbility",0xffff),N("reevaluate",false),N("laneObjective",0),N("lastLaneChangeTime",12f),N("workingLane",1),N("assignedLane",1),N("recentDamage",0f),N("nextRollTime",70f),N("unseenA",false),N("unseenB",false),N("conditions",0u),new("seeEnemy",false,ValveProvenance.Derived,["conditions"]),N("home",new[]{-1280f,-10016f,1231f}),N("base",new[]{-1280f,-8034f,632f}),
        new("homeDistance2D",8000f-10*i,ValveProvenance.Derived,["home","position"]),N("lane",1),N("gameClock",60f+i),
        N("heroes",12),N("troopers",24),new("defendBase",false,ValveProvenance.Derived,["heroes","troopers","base"]),
    ];
    static Dictionary<string,object?> Native(int i,string schedule)=>new()
    {
        ["event"]="think",["actor"]=1472727757u,["life"]=1u,["tick"]=3840+64*i,["time"]=60.0+i,["team"]=2,["schedule"]=schedule,["reselect"]=true,
        ["excluded"]=false,["replicaSchedule"]=schedule,["replicaRule"]="18 PushLane",
    };
    static string Line(Dictionary<string,object?> native,ValveRowContractInput c)
    {
        foreach(var kv in ValveRowContract.Write(c))native[kv.Key]=kv.Value;
        return "N5_NATIVE_BRAIN_OBSERVE "+JsonSerializer.Serialize(native);
    }
    static ValveRowContractInput C(int i,IReadOnlyList<ValveInputRecord> inputs,ValveInputMode m=ValveInputMode.Exact)=>new()
    {
        ReplicaCommit="0000000000000000000000000000000000000000",ReplicaGameBuild=6883,Mode=m,Inputs=inputs,
        ReplicaTask="BotGetPathToLocation",ReplicaGoal=[-6500f,-650f,130f],NativeTask=0,NativeGoalSlot=[-6500f,-650f,130f],
    };
    public static IEnumerable<string> PassRows()=>Enumerable.Range(0,3).Select(i=>Line(Native(i,"SCHED_BOT_PUSH_LANE"),C(i,AllValve(i))));
    public static IEnumerable<string> FailRows()
    {
        var sub=AllValve(0).Select(x=>x.Name=="base"?new ValveInputRecord("base",new[]{-1280f,-8034f,632f},ValveProvenance.Substitute,null,"own Patron"):x).ToList();
        yield return Line(Native(0,"SCHED_BOT_PUSH_LANE"),C(0,sub));
        yield return Line(Native(1,"SCHED_BOT_PUSH_LANE"),C(1,AllValve(1),ValveInputMode.Fair));
        var nodes=AllValve(2).Append(new("laneNodes",3,ValveProvenance.Substitute,null,"lane-selected.json"))
            .Append(new("laneGoal",true,ValveProvenance.Derived,["position","laneNodes","base"])).ToList();
        yield return Line(Native(2,"SCHED_BOT_PUSH_LANE"),C(2,nodes));
    }
}
