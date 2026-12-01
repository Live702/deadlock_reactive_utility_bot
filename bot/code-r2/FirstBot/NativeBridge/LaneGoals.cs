using System.Numerics;
using System.Text.Json;

namespace MetaBot.NativeBridge;

// Per-lane movement goals for N1_NATIVE_BRIDGE_GOAL_MODE=lane: for each lane, the vertex of
// its ground centerline (config/lane-selected.json) nearest the map centre. The map centre
// is the horizontal mean of every centerline vertex of every lane. Vertices are recorded
// ground positions, so a goal is always a point the lane actually passes. This only picks
// the goal; Valve's navigator plans and follows the path.
internal sealed record LaneGoals(string Map, IReadOnlyDictionary<int, Vector3> Goals)
{
    public const string ResourceName = "MetaBot.SelectedLaneGeometry";

    // Parses selected-lane-geometry-v1. Throws on any other protocol or a lane without points.
    public static LaneGoals FromGeometry(Stream json)
    {
        using JsonDocument document = JsonDocument.Parse(json);
        JsonElement root = document.RootElement;
        string protocol = root.GetProperty("protocol").GetString() ?? "";
        if (protocol != "selected-lane-geometry-v1")
            throw new InvalidDataException($"unexpected lane geometry protocol '{protocol}'");
        string map = root.GetProperty("map").GetString() ?? throw new InvalidDataException("lane geometry has no map");

        var centerlines = new Dictionary<int, IReadOnlyList<Vector3>>();
        foreach (JsonElement lane in root.GetProperty("lanes").EnumerateArray())
        {
            if (lane.GetProperty("kind").GetString() != "ground-lane-centerline")
                continue;
            Vector3[] points = lane.GetProperty("points").EnumerateArray()
                .Select(p => new Vector3(p.GetProperty("x").GetSingle(), p.GetProperty("y").GetSingle(), p.GetProperty("z").GetSingle()))
                .ToArray();
            centerlines.Add(lane.GetProperty("lane").GetInt32(), points);
        }
        return new LaneGoals(map, Select(centerlines));
    }

    public static IReadOnlyDictionary<int, Vector3> Select(IReadOnlyDictionary<int, IReadOnlyList<Vector3>> centerlines)
    {
        if (centerlines.Count == 0 || centerlines.Values.Any(points => points.Count == 0))
            throw new InvalidDataException("every lane needs at least one centerline point");

        Vector2 centre = Vector2.Zero;
        int count = 0;
        foreach (Vector3 point in centerlines.Values.SelectMany(points => points))
        {
            centre += new Vector2(point.X, point.Y);
            count++;
        }
        centre /= count;

        return centerlines.ToDictionary(
            lane => lane.Key,
            lane => lane.Value.MinBy(point => Vector2.DistanceSquared(new Vector2(point.X, point.Y), centre)));
    }
}
