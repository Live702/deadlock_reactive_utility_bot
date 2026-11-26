using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Travel;
public readonly record struct TravelNode(int Id,string Key,string Kind,Vector3 Origin,string Source);
public sealed record TravelCatalogue(string Map,string Fingerprint,TravelNode[] Nodes,float UnitsPerMetre,float InfernusBaseSpeed)
{
    public TravelCatalogue WithLanePoints(Stream selectedLanes)
    {
        using var doc=JsonDocument.Parse(selectedLanes);var all=Nodes.ToList();
        if(doc.RootElement.GetProperty("map").GetString()!=Map)throw new InvalidDataException("Lane map mismatch");
        foreach(var lane in doc.RootElement.GetProperty("lanes").EnumerateArray())
        {
            int id=lane.GetProperty("lane").GetInt32(),ordinal=0;
            foreach(var p in lane.GetProperty("points").EnumerateArray())
            {
                Vector3 point=new(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle());
                if(!PositionEstimate.Finite(point))throw new InvalidDataException("Invalid sourced lane point");
                all.Add(new(all.Count,Fingerprint+":lane:"+id+":"+ordinal++,"lane-sample",point,"lane-selected.json: observed trajectory; Z not proven walkable"));
            }
        }
        return this with {Nodes=all.ToArray()};
    }
    public static TravelCatalogue Load(Stream input,string expectedMap,string expectedFingerprint)
    {
        using var doc=JsonDocument.Parse(input);var root=doc.RootElement;
        string map=root.GetProperty("map").GetString()!,fingerprint=root.GetProperty("map_vpk_sha256").GetString()!;
        if(map!=expectedMap||fingerprint!=expectedFingerprint)throw new InvalidDataException("Travel catalogue/map fingerprint mismatch");
        var nodes=new List<TravelNode>();var keys=new HashSet<string>();
        void Add(string key,string kind,JsonElement origin,string source)
        {
            Vector3 p=new(origin[0].GetSingle(),origin[1].GetSingle(),origin[2].GetSingle());
            if(!PositionEstimate.Finite(p)||!keys.Add(key))throw new InvalidDataException("Invalid/duplicate public travel node");
            nodes.Add(new(nodes.Count,fingerprint+":"+key,kind,p,source));
        }
        foreach(var n in root.GetProperty("native_origin_nodes").EnumerateArray())
            Add(n.GetProperty("static_key").GetString()!,n.GetProperty("kind").GetString()!,n.GetProperty("origin"),n.GetProperty("source_file").GetString()+":"+n.GetProperty("source_line"));
        foreach(var n in root.GetProperty("historical_map_public_guardians").EnumerateArray())
            Add("public-guardian:"+n.GetProperty("team")+":"+n.GetProperty("lane"),"guardian",n.GetProperty("origin"),n.GetProperty("source_status").GetString()!);
        foreach(var n in root.GetProperty("derived_base_gateway_candidates").EnumerateArray())
            Add("derived-gateway:"+n.GetProperty("team")+":"+n.GetProperty("lane"),"gateway",n.GetProperty("origin"),n.GetProperty("status").GetString()!);
        float speed=0;
        foreach(var hero in root.GetProperty("hero_base_stats").EnumerateArray())
            if(hero.GetProperty("hero").GetString()=="hero_inferno")speed=hero.GetProperty("base_units_per_second").GetSingle();
        float units=root.GetProperty("units_per_metre").GetSingle();
        if(!float.IsFinite(speed)||speed<=0||!float.IsFinite(units)||units<=0)throw new InvalidDataException("Invalid movement prior");
        return new(map,fingerprint,nodes.ToArray(),units,speed);
    }
}
