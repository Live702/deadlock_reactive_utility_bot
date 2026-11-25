using System.Numerics;
using System.Text.Json;

namespace MetaBot.Model;

public sealed record ClassifiedHero(float Time, uint Handle, int? Lane, WaveClassification Classification,
    string Source = "server-diagnostic-only; not perception-filtered policy input");
public static class SnapshotClassifier
{
    private static Vector3 Point(JsonElement p) => new(p.GetProperty("x").GetSingle(),p.GetProperty("y").GetSingle(),p.GetProperty("z").GetSingle());
    public static IReadOnlyDictionary<int,LaneGeometry> LoadGeometry(string path)
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        var result = new Dictionary<int,LaneGeometry>();
        foreach (var lane in doc.RootElement.GetProperty("lanes").EnumerateArray())
        {
            if (lane.GetProperty("kind").GetString() != "ground-lane-centerline")
                throw new ArgumentException("Zipline visual points are candidates, not a surveyed ground centerline.");
            int id = lane.GetProperty("lane").GetInt32();
            result.Add(id,new(id,lane.GetProperty("teamAtStart").GetInt32(),
                lane.GetProperty("points").EnumerateArray().Select(Point),lane.GetProperty("provenance").GetString()!));
        }
        return result;
    }
    public static IReadOnlyList<ClassifiedHero> Classify(JsonElement snapshot,
        IReadOnlyDictionary<int,LaneGeometry> geometry, LaneThresholds thresholds,ActorGroundReference? groundReference=null)
    {
        float time = snapshot.GetProperty("time").GetSingle();
        TrooperObservation[]? troops = null;
        if (snapshot.TryGetProperty("trooperEntities",out var entities))
            troops = entities.EnumerateArray().Select(t => new TrooperObservation(
                t.GetProperty("handle").GetUInt32(),t.GetProperty("team").GetInt32(),
                t.GetProperty("lane").GetInt32(),Point(t.GetProperty("position")),
                t.GetProperty("health").GetInt32() > 0,t.GetProperty("dormant").GetBoolean())).ToArray();
        var output = new List<ClassifiedHero>();
        foreach (var hero in snapshot.GetProperty("heroes").EnumerateArray())
        {
            uint handle = hero.GetProperty("handle").GetUInt32();
            if (!hero.TryGetProperty("assignedLane",out var assigned) || assigned.ValueKind != JsonValueKind.Number || assigned.GetInt32() == 0)
            { output.Add(new(time,handle,null,new("unknown","assigned-lane-not-recorded"))); continue; }
            int lane = assigned.GetInt32();
            geometry.TryGetValue(lane,out var laneGeometry);
            output.Add(new(time,handle,lane,WaveClassifier.Classify(laneGeometry,lane,
                hero.GetProperty("team").GetInt32(),Point(hero.GetProperty("position")),troops,thresholds,groundReference)));
        }
        return output;
    }
}
