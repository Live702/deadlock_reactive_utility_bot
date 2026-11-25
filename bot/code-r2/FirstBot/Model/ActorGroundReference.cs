using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
public sealed record NativeRailChord(Vector3 Start,Vector3 End);
public sealed record GroundLevelAnchor(Vector3 Position,string Source);
public sealed record ActorGroundLane(IReadOnlyList<NativeRailChord> Chords,IReadOnlyDictionary<int,float> Levels,IReadOnlyList<GroundLevelAnchor> Anchors);
public sealed class ActorGroundReference(float binUnits,IReadOnlyDictionary<int,ActorGroundLane> lanes)
{
    public float RailDistance(int lane,Vector3 point)
    {
        if(!lanes.TryGetValue(lane,out var data))return float.PositiveInfinity;
        float best=float.PositiveInfinity;
        foreach(var chord in data.Chords)
        {var delta=chord.End-chord.Start;float t=delta.LengthSquared()>0?Math.Clamp(Vector3.Dot(point-chord.Start,delta)/delta.LengthSquared(),0,1):0;best=MathF.Min(best,Vector3.Distance(point,chord.Start+t*delta));}
        return best;
    }
    public (float? Level,string Source) Level(int lane,Vector3 actor,Vector3 xyProjection)
    {
        if(!lanes.TryGetValue(lane,out var data))return(null,"level-reference-unavailable");
        int bin=(int)MathF.Floor(xyProjection.Y/binUnits);
        if(data.Levels.TryGetValue(bin,out float level))return(level,$"approved non-rail cluster lane{lane} bin{bin}");
        GroundLevelAnchor? nearest=null;float best=300*300;
        foreach(var anchor in data.Anchors)
        {float x=anchor.Position.X-actor.X,y=anchor.Position.Y-actor.Y,d=x*x+y*y;if(d<=best && (nearest==null || d<best)){best=d;nearest=anchor;}}
        return nearest==null?(null,"level-reference-unavailable"):(nearest.Position.Z,nearest.Source+" within300XY");
    }
    public static ActorGroundReference FromJson(string json)
    {
        using var document=JsonDocument.Parse(json);var root=document.RootElement;
        if(root.GetProperty("railRadius").GetInt32()!=100 || root.GetProperty("anchorXYRadius").GetInt32()!=300 || root.GetProperty("maximumVerticalMismatch").GetInt32()!=150)throw new ArgumentException("Unexpected preregistered classifier thresholds");
        static Vector3 V(JsonElement e)=>new(e.GetProperty("x").GetSingle(),e.GetProperty("y").GetSingle(),e.GetProperty("z").GetSingle());
        var result=new Dictionary<int,ActorGroundLane>();
        foreach(var lane in root.GetProperty("lanes").EnumerateArray())
        {
            var chords=lane.GetProperty("railChords").EnumerateArray().Select(e=>new NativeRailChord(V(e.GetProperty("start")),V(e.GetProperty("end")))).ToArray();
            if(chords.Length==0)throw new ArgumentException("Native rail chords required");
            result.Add(lane.GetProperty("lane").GetInt32(),new(chords,lane.GetProperty("levels").EnumerateArray().ToDictionary(e=>e.GetProperty("bin").GetInt32(),e=>e.GetProperty("level").GetSingle()),
                lane.GetProperty("anchors").EnumerateArray().Select(e=>new GroundLevelAnchor(V(e.GetProperty("position")),e.GetProperty("source").GetString()!)).ToArray()));
        }
        if(!new[]{1,4,6}.All(result.ContainsKey))throw new ArgumentException("Three reference lanes required");
        return new(root.GetProperty("binUnits").GetSingle(),result);
    }
}
