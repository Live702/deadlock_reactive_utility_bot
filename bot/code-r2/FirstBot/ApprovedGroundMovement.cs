using System.Numerics;
using System.Reflection;
using System.Text.Json;
using MetaBot.Model;
// Static approved map evidence only. No native API and no scoped PolicyFrame retained.
internal static class ApprovedGroundMovement
{
    internal sealed record Target(Vector3 Point,string Source,bool PinnedRetreat);
    private static JsonDocument Load(string name)
    {using var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)??throw new InvalidOperationException(name+" missing");return JsonDocument.Parse(stream);}
    private static readonly JsonDocument Fixture=Load("MetaBot.ApprovedGroundFixture"),Mask=Load("MetaBot.MovementProposal");
    internal static readonly ActorGroundReference ClassifierReference=LoadClassifierReference();
    private static ActorGroundReference LoadClassifierReference()
    {using var document=Load("MetaBot.ClassifierGroundReference");return ActorGroundReference.FromJson(document.RootElement.GetRawText());}
    private static Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
    internal static JsonElement Pin(int lane)=>Fixture.RootElement.GetProperty("pins").EnumerateArray().Single(e=>e.GetProperty("lane").GetInt32()==lane);
    internal static Vector3 Pinned(int lane)=>V(Pin(lane).GetProperty("approvalPoint"));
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
    internal static float RailDistance(int lane,Vector3 point)
    {
        float best=float.PositiveInfinity;
        foreach(var path in Mask.RootElement.GetProperty("lanes").EnumerateArray().Single(l=>l.GetProperty("lane").GetInt32()==lane).GetProperty("nativePaths").EnumerateArray())
        {
            Vector3? previous=null;
            foreach(var node in path.GetProperty("nodes").EnumerateArray())
            {
                var n=node.GetProperty("position");Vector3 next=new(n[0].GetSingle(),n[1].GetSingle(),n[2].GetSingle());
                if(previous is{} a){var d=next-a;float t=d.LengthSquared()>0?Math.Clamp(Vector3.Dot(point-a,d)/d.LengthSquared(),0,1):0;best=MathF.Min(best,Vector3.Distance(point,a+t*d));}previous=next;
            }
        }
        return best;
    }
    internal static Target Resolve(int lane,Vector3 desired)
    {
        float size=Mask.RootElement.GetProperty("defaults").GetProperty("yBinUnits").GetSingle();int bin=(int)MathF.Floor(desired.Y/size);
        var entry=Mask.RootElement.GetProperty("lanes").EnumerateArray().Single(l=>l.GetProperty("lane").GetInt32()==lane).GetProperty("bins").EnumerateArray().FirstOrDefault(b=>b.GetProperty("bin").GetInt32()==bin);
        if(entry.ValueKind!=JsonValueKind.Undefined && entry.GetProperty("chosenLevel").ValueKind==JsonValueKind.Number)
        {
            Vector3 point=new(desired.X,desired.Y,entry.GetProperty("chosenLevel").GetSingle());
            if(RailDistance(lane,point)>100)return new(point,"approved non-rail continuous cluster; native snap still required",false);
        }
        return new(Pinned(lane),"transport/unresolved goal: retreat/hold at approved pinned ground behind own guardian",true);
    }
    internal static Target? ShortLeg(int lane,Vector3 self,Target destination)
    {
        if(Vector3.Distance(self,destination.Point)<=1000)return destination;
        var points=new List<Target>();
        foreach(var e in Fixture.RootElement.GetProperty("probeGroundPoints").EnumerateArray().Where(e=>e.GetProperty("lane").GetInt32()==lane))points.Add(new(V(e.GetProperty("point")),"probe-verified guardian-z ground anchor",destination.PinnedRetreat));
        foreach(var e in Mask.RootElement.GetProperty("lanes").EnumerateArray().Single(e=>e.GetProperty("lane").GetInt32()==lane).GetProperty("bins").EnumerateArray())
            if(e.GetProperty("chosenLevel").ValueKind==JsonValueKind.Number)
            {var point=V(e.GetProperty("classifierFitPoint"));point.Z=e.GetProperty("chosenLevel").GetSingle();if(RailDistance(lane,point)>100)points.Add(new(point,"approved cluster short leg; native snap still required",destination.PinnedRetreat));}
        float before=Vector3.Distance(self,destination.Point);
        return points.Where(p=>Vector3.Distance(self,p.Point)<=1000 && Vector3.Distance(p.Point,destination.Point)<before-25)
            .OrderBy(p=>Vector3.DistanceSquared(p.Point,destination.Point)).FirstOrDefault();
    }
}
