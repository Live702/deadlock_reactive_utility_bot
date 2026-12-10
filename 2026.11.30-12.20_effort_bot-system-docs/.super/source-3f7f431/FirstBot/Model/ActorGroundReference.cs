using System.Numerics;
using System.Text.Json;
namespace MetaBot.Model;
public sealed record NativeRailChord(Vector3 Start,Vector3 End);
public sealed record GroundLevelAnchor(Vector3 Position,string Source);
public sealed record ActorGroundLane(IReadOnlyList<NativeRailChord> Chords,IReadOnlyDictionary<int,float> Levels,IReadOnlyList<GroundLevelAnchor> Anchors,IReadOnlyDictionary<int,Vector3>? Guardians=null,IReadOnlyList<GroundLevelAnchor>? ClusterAnchors=null);
public sealed class ActorGroundReference(float binUnits,IReadOnlyDictionary<int,ActorGroundLane> lanes,bool transitAware=false,bool approvedGroundLevelOverride=false)
{
    public bool TransitAware=>transitAware;
    public bool ApprovedGroundLevelOverride=>approvedGroundLevelOverride;
    public ActorGroundReference V2()=>new(binUnits,lanes,transitAware,false);
    public (float? Level,string Source) MatchingApprovedLevel(int lane,int team,Vector3 actor)
    {
        if(!approvedGroundLevelOverride || !lanes.TryGetValue(lane,out var data))return(null,"no matching approved v3 level");
        var candidates=data.Anchors.Concat(data.ClusterAnchors??[]);
        if(Guardian(lane,team) is{} own)candidates=candidates.Append(new(own,"own-team map-public outer guardian"));
        foreach(var anchor in candidates)
        {
            float x=anchor.Position.X-actor.X,y=anchor.Position.Y-actor.Y;
            if(x*x+y*y<=300*300 && MathF.Abs(actor.Z-anchor.Position.Z)<=150)return(anchor.Position.Z,"v3 approved ground: "+anchor.Source);
        }
        return(null,"no matching approved v3 level");
    }
    public ActorGroundReference ActorOnlyV1()=>new(binUnits,lanes,false);
    public Vector3? Guardian(int lane,int team)=>lanes.TryGetValue(lane,out var data) && data.Guardians!=null && data.Guardians.TryGetValue(team,out var position)?position:null;
    public LaneProjection ActorProjection(LaneGeometry geometry,int lane,int team,Vector3 point)
    {var original=geometry.Project(point,team);return RailDistance(lane,original.Point)<=100?geometry.ProjectXY(point,team):original;}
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
                lane.GetProperty("anchors").EnumerateArray().Select(e=>new GroundLevelAnchor(V(e.GetProperty("position")),e.GetProperty("source").GetString()!)).ToArray(),
                lane.TryGetProperty("guardians",out var guardians)?guardians.EnumerateArray().ToDictionary(e=>e.GetProperty("team").GetInt32(),e=>V(e.GetProperty("position"))):null,
                lane.TryGetProperty("approvedClusterAnchors",out var clusterAnchors)?clusterAnchors.EnumerateArray().Select(e=>new GroundLevelAnchor(V(e.GetProperty("position")),e.GetProperty("source").GetString()!)).ToArray():null));
        }
        if(!new[]{1,4,6}.All(result.ContainsKey))throw new ArgumentException("Three reference lanes required");
        return new(root.GetProperty("binUnits").GetSingle(),result,root.TryGetProperty("excludeInTransitFront",out var transit) && transit.GetBoolean(),root.TryGetProperty("approvedGroundLevelOverride",out var levelOverride) && levelOverride.GetBoolean());
    }
}
