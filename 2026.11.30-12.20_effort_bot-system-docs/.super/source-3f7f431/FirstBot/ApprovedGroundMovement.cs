using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Model;
// Static approved map evidence only. No native API and no scoped PolicyFrame retained.
internal static class ApprovedGroundMovement
{
    internal readonly record struct Target(Vector3 Point,string Source,bool PinnedRetreat);
    private static JsonDocument Load(string name)
    {using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)??throw new InvalidOperationException(name+" missing");return JsonDocument.Parse(stream);}
    private static readonly JsonDocument Fixture=Load("MetaBot.ApprovedGroundFixture"),Mask=Load("MetaBot.MovementProposal");
    internal static readonly ActorGroundReference ClassifierReference=LoadClassifierReference();
    private static ActorGroundReference LoadClassifierReference()
    {using var document=Load("MetaBot.ClassifierGroundReference");return ActorGroundReference.FromJson(document.RootElement.GetRawText());}
    private static Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    internal static JsonElement Pin(int lane)=>Fixture.RootElement.GetProperty("pins").EnumerateArray().Single(e=>e.GetProperty("lane").GetInt32()==lane);
    private static readonly Dictionary<int,Vector3> Pins=Fixture.RootElement.GetProperty("pins").EnumerateArray().ToDictionary(e=>e.GetProperty("lane").GetInt32(),e=>V(e.GetProperty("approvalPoint")));
    internal static Vector3 Pinned(int lane)=>Pins[lane];
    internal static void ValidateHolds()
    {
        // OnLoad precedes native map readiness. Validate immutable embedded geometry only;
        // SelectedLaneGeometry still performs its normal matching-map gate before fixtures.
        using var selected=Load("MetaBot.SelectedLaneGeometry");
        if(selected.RootElement.GetProperty("map").GetString()!="dl_midtown" || !selected.RootElement.GetProperty("nativeDiagnosisComplete").GetBoolean())
            throw new InvalidOperationException("Approved static map diagnosis required for hold validation");
        var geometry=selected.RootElement.GetProperty("lanes").EnumerateArray().ToDictionary(l=>l.GetProperty("lane").GetInt32(),
            l=>new LaneGeometry(l.GetProperty("lane").GetInt32(),l.GetProperty("teamAtStart").GetInt32(),l.GetProperty("points").EnumerateArray().Select(V).ToArray(),"immutable embedded geometry for hold validation"));
        foreach(int lane in new[]{1,4,6})ValidateHold(lane,geometry[lane],Pinned(lane));
    }
    internal static void ValidateHold(int lane,LaneGeometry geometry,Vector3 point)
    {
        var guardian=ClassifierReference.Guardian(lane,2)??throw new InvalidOperationException("Own guardian reference missing");
        float hold=ClassifierReference.ActorProjection(geometry,lane,2,point).Progress;
        float own=ClassifierReference.ActorProjection(geometry,lane,2,guardian).Progress;
        if(!GroundHoldPolicy.Valid(hold,own))throw new InvalidOperationException($"Lane{lane} hold must be at least150 actor-rule progress behind guardian");
    }
    private sealed record GroundData((Vector3 A,Vector3 B)[] Chords,Dictionary<int,float> Levels,Target[] Legs);
    private static readonly float BinSize=Mask.RootElement.GetProperty("defaults").GetProperty("yBinUnits").GetSingle();
    private static readonly Dictionary<int,GroundData> Data=BuildData();
    private static Dictionary<int,GroundData> BuildData()
    {
        var result=new Dictionary<int,GroundData>();
        foreach(var lane in Mask.RootElement.GetProperty("lanes").EnumerateArray())
        {
            int id=lane.GetProperty("lane").GetInt32();var chords=new List<(Vector3,Vector3)>();
            foreach(var path in lane.GetProperty("nativePaths").EnumerateArray())
            {
                Vector3? previous=null;
                foreach(var node in path.GetProperty("nodes").EnumerateArray())
                {
                    var n=node.GetProperty("position");Vector3 next=new(n[0].GetSingle(),n[1].GetSingle(),n[2].GetSingle());
                    if(previous is{} a)chords.Add((a,next));previous=next;
                }
            }
            var levels=new Dictionary<int,float>();var legs=new List<Target>();
            foreach(var point in Fixture.RootElement.GetProperty("probeGroundPoints").EnumerateArray())
                if(point.GetProperty("lane").GetInt32()==id)legs.Add(new(V(point.GetProperty("point")),"probe-verified guardian-z ground anchor",false));
            foreach(var bin in lane.GetProperty("bins").EnumerateArray())
                if(bin.GetProperty("chosenLevel").ValueKind==JsonValueKind.Number)
                {
                    float z=bin.GetProperty("chosenLevel").GetSingle();levels.Add(bin.GetProperty("bin").GetInt32(),z);
                    var point=V(bin.GetProperty("classifierFitPoint"));point.Z=z;
                    if(Distance(chords,point)>100)legs.Add(new(point,"approved cluster short leg; native snap still required",false));
                }
            result.Add(id,new(chords.ToArray(),levels,legs.ToArray()));
        }
        return result;
    }
    private static float Distance(IEnumerable<(Vector3 A,Vector3 B)> chords,Vector3 point)
    {
        float best=float.PositiveInfinity;
        foreach(var (a,b) in chords)
        {var d=b-a;float t=d.LengthSquared()>0?Math.Clamp(Vector3.Dot(point-a,d)/d.LengthSquared(),0,1):0;best=MathF.Min(best,Vector3.Distance(point,a+t*d));}
        return best;
    }
    internal static float RailDistance(int lane,Vector3 point)
    {
        float best=float.PositiveInfinity;
        foreach(var (a,b) in Data[lane].Chords)
        {var d=b-a;float t=d.LengthSquared()>0?Math.Clamp(Vector3.Dot(point-a,d)/d.LengthSquared(),0,1):0;best=MathF.Min(best,Vector3.Distance(point,a+t*d));}
        return best;
    }
    internal static Target Resolve(int lane,Vector3 desired)
    {
        if(Data[lane].Levels.TryGetValue((int)MathF.Floor(desired.Y/BinSize),out float z))
        {Vector3 point=new(desired.X,desired.Y,z);if(RailDistance(lane,point)>100)return new(point,"approved non-rail continuous cluster; native snap still required",false);}
        return new(Pinned(lane),"transport/unresolved goal: retreat/hold at approved pinned ground behind own guardian",true);
    }
    internal static Target? ShortLeg(int lane,Vector3 self,Target destination)
    {
        if(Vector3.Distance(self,destination.Point)<=1000)return destination;
        float before=Vector3.Distance(self,destination.Point),best=float.PositiveInfinity;Target? selected=null;
        foreach(var target in Data[lane].Legs)
        {
            float remaining=Vector3.Distance(target.Point,destination.Point);
            if(Vector3.Distance(self,target.Point)<=1000 && remaining<before-25 && remaining<best)
            {best=remaining;selected=target with {PinnedRetreat=destination.PinnedRetreat};}
        }
        return selected;
    }
    internal static void WarmSynthetic()
    {
        foreach(int lane in new[]{1,4,6})
        {
            var pin=Pinned(lane);
            for(int i=0;i<4;i++){_=RailDistance(lane,pin);_=Resolve(lane,pin);_=ShortLeg(lane,pin+new Vector3(0,1500,0),new(pin,"synthetic warmup",true));}
        }
    }
}
