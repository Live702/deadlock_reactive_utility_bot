using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Bot.Replay;
namespace Bot.Replay.Production;
internal static class L5Lifecycle
{
    internal static bool Enabled;
    internal static StreamWriter? Output;
    private static readonly HashSet<uint> registered=[];
    private sealed record Cursor(uint Life,ulong Decision,bool SawPlan,bool Tainted,string? Cause);
    private static long lastSequence;
    private static string phase="Plan.End";
    private static readonly Dictionary<uint,Cursor> cursors=[];
    internal static bool Fresh,Complete;
    internal static string? Reason;
    internal static JsonElement Legacy;
    internal static object? Before;
    private static uint currentActor;
    internal static readonly string[] LegacyOnly=["CommittedAt","CommittedLife","CommittedGoal","StructureRouteCost","DelegationUrgentRevision","DelegationThreatOverride","delegation"];
    internal static void Initialize(string startup,string expectedSHA)
    {
        string actual=Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(startup)));
        if(actual!=expectedSHA)throw new InvalidDataException("life-start log pin drift");
        foreach(string line in File.ReadLines(startup))
        {
            int i=line.IndexOf("N5_LEASH_REGISTER ",StringComparison.Ordinal);if(i<0)continue;
            using var doc=JsonDocument.Parse(line[(i+"N5_LEASH_REGISTER ".Length)..]);registered.Add(doc.RootElement.GetProperty("Handle").GetUInt32());
        }
        if(registered.Count!=6)throw new InvalidDataException("captured birth registrations incomplete");
        Enabled=true;cursors.Clear();lastSequence=0;
    }
    internal static void Enter(JsonElement packet)
    {
        Complete=false;Fresh=false;Reason=null;Before=null;
        var state=Checkpoint.Fields(Checkpoint.Fields(packet.GetProperty("inputs")).GetProperty("preState"));
        uint actor=packet.GetProperty("actor").GetUInt32(),life=packet.GetProperty("life").GetUInt32();ulong ordinal=state.GetProperty("Decision").GetUInt64();
        currentActor=actor;phase=packet.GetProperty("phase").GetString()!;
        long sequence=packet.TryGetProperty("captureSequence",out var q)?q.GetInt64():lastSequence+1;
        if(lastSequence!=0&&sequence!=lastSequence+1)
            foreach(var key in cursors.Keys.ToArray()){var c=cursors[key];cursors[key]=c with{Tainted=true,Cause="unobserved state-changing callback: capture-sequence gap/order"};}
        lastSequence=sequence;
        Legacy=JsonSerializer.SerializeToElement(state.EnumerateObject().Where(x=>LegacyOnly.Contains(x.Name)).ToDictionary(x=>x.Name,x=>x.Value.Clone()));
        if(!cursors.TryGetValue(actor,out var previous)||previous.Life!=life)
        {
            // This corpus captures constructor life1 and its first-ever successful Plan.
            // An unrecorded later respawn is NOT assumed to be a captured life start.
            Fresh=life==1&&ordinal==0&&registered.Contains(actor);
            Reason=Fresh?null:"mid-life or no captured life-start witness";
        }
        else if(previous.Tainted)Reason=previous.Cause;
        else if(ordinal!=(previous.SawPlan?previous.Decision+1:0))Reason="Plan ordinal gap";
        Complete=Reason is null;bool plan=phase=="Plan.End";
        cursors[actor]=new(life,plan?ordinal:previous?.Decision??0,plan||previous?.SawPlan==true,!Complete,Reason);
        if(!Complete)throw new MissingAnswer(Reason!);
    }
    internal static void Failed(string why)
    {
        if(!Enabled)return;Complete=false;Reason??=(phase=="Plan.End"?"unreplayable Plan: ":"unobserved state-changing callback: ")+why;
        if(cursors.TryGetValue(currentActor,out var p))cursors[currentActor]=p with{Tainted=true,Cause=Reason};
    }
    internal static bool DerivedNewField(object target,string name)=>Enabled&&
        target is MetaBot.Decision.Positioning.PositionCandidate&&name=="RetiredByUtility";
    internal static object? Snapshot(object? value,int depth=0)
    {
        if(value is null)return null;if(depth>24)throw new InvalidDataException("lifecycle snapshot depth");
        Type type=value.GetType();
        if(type==typeof(float))return new{float32Bits=BitConverter.SingleToUInt32Bits((float)value).ToString("x8")};
        if(type==typeof(double))return new{float64Bits=BitConverter.DoubleToUInt64Bits((double)value).ToString("x16")};
        if(type.IsPrimitive||type.IsEnum||type==typeof(string)||type==typeof(decimal))return value;
        if(value is Array a)
        {
            Type item=type.GetElementType()!;object? zero=item.IsValueType?Activator.CreateInstance(item):null;int end=a.Length;
            while(end>0&&Equals(a.GetValue(end-1),zero))end--;
            return new{type=type.FullName,length=a.Length,storedPrefix=Enumerable.Range(0,end).Select(i=>Snapshot(a.GetValue(i),depth+1)).ToArray(),verifiedDefaultTail=a.Length-end};
        }
        var fields=type.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic);
        return new{type=type.FullName,fields=fields.ToDictionary(f=>f.Name,f=>Snapshot(f.GetValue(value),depth+1))};
    }
    internal static void Finish(JsonElement packet,object? state)
    {
        if(!Enabled||Output is null)return;
        Output.WriteLine(TapeJson.Write(new{schema="l5-counterfactual-lifecycle-v1",label="COUNTERFACTUAL lifecycle replay",actor=packet.GetProperty("actor").GetUInt32(),life=packet.GetProperty("life").GetUInt32(),tick=packet.GetProperty("tick").GetInt32(),phase=packet.GetProperty("phase").GetString(),captureSequence=packet.TryGetProperty("captureSequence",out var seq)?seq.GetInt64():0,covered=Complete,reason=Reason,freshLifeStart=Fresh,legacyColumns=Legacy,fullStateBefore=Before,fullCommonGoalState=state is null?null:Snapshot(state)}));
    }
}
internal static partial class ProductionSubject
{
    internal static object? L5GoalState(uint actor)=>Actors.TryGetValue(actor,out var a)?a.UtilityGoals:null;
}
