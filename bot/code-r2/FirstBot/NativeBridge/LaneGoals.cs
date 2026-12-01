using System.Numerics;
using System.Text.Json;

namespace MetaBot.NativeBridge;

// Per-lane movement goals for N1_NATIVE_BRIDGE_GOAL_MODE=lane: for each lane, the vertex of
// its ground centerline (config/lane-selected.json) nearest the horizontal midpoint between
// that lane's two guardians (config/classifier-ground-reference-v3.json). The fixture seats
// both teams near their own guardian, so this goal sits between the two seats of a lane.
// Vertices are recorded ground positions, so a goal is always a point the lane actually
// passes. This only picks the goal; Valve's navigator plans and follows the path.
internal sealed record LaneGoals(string Map, IReadOnlyDictionary<int, Vector3> Goals)
{
    public const string GeometryResource = "MetaBot.SelectedLaneGeometry";
    public const string GuardianResource = "MetaBot.ClassifierGroundReference";

    // Parses selected-lane-geometry-v1 centerlines and the per-lane guardian positions.
    public static LaneGoals FromResources(Stream geometry, Stream guardianReference)
    {
        using JsonDocument geometryDocument = JsonDocument.Parse(geometry);
        JsonElement root = geometryDocument.RootElement;
        string protocol = root.GetProperty("protocol").GetString() ?? "";
        if (protocol != "selected-lane-geometry-v1")
            throw new InvalidDataException($"unexpected lane geometry protocol '{protocol}'");
        string map = root.GetProperty("map").GetString() ?? throw new InvalidDataException("lane geometry has no map");

        var centerlines = new Dictionary<int, IReadOnlyList<Vector3>>();
        foreach (JsonElement lane in root.GetProperty("lanes").EnumerateArray())
        {
            if (lane.GetProperty("kind").GetString() != "ground-lane-centerline")
                continue;
            centerlines.Add(lane.GetProperty("lane").GetInt32(), lane.GetProperty("points").EnumerateArray().Select(Point).ToArray());
        }

        using JsonDocument guardianDocument = JsonDocument.Parse(guardianReference);
        var guardians = new Dictionary<int, (Vector3 Team2, Vector3 Team3)>();
        foreach (JsonElement lane in guardianDocument.RootElement.GetProperty("lanes").EnumerateArray())
        {
            var byTeam = lane.GetProperty("guardians").EnumerateArray()
                .ToDictionary(g => g.GetProperty("team").GetInt32(), g => Point(g.GetProperty("position")));
            if (byTeam.Count != 2 || !byTeam.ContainsKey(2) || !byTeam.ContainsKey(3))
                throw new InvalidDataException($"lane {lane.GetProperty("lane").GetInt32()} needs one guardian per team");
            guardians.Add(lane.GetProperty("lane").GetInt32(), (byTeam[2], byTeam[3]));
        }
        return new LaneGoals(map, Select(centerlines, guardians));
    }

    public static IReadOnlyDictionary<int, Vector3> Select(
        IReadOnlyDictionary<int, IReadOnlyList<Vector3>> centerlines,
        IReadOnlyDictionary<int, (Vector3 Team2, Vector3 Team3)> guardians)
    {
        var goals = new Dictionary<int, Vector3>();
        foreach (var (lane, points) in centerlines)
        {
            if (points.Count == 0)
                throw new InvalidDataException($"lane {lane} has no centerline points");
            if (!guardians.TryGetValue(lane, out var pair))
                throw new InvalidDataException($"lane {lane} has no guardian pair");
            Vector2 midpoint = (Horizontal(pair.Team2) + Horizontal(pair.Team3)) / 2;
            goals.Add(lane, points.MinBy(point => Vector2.DistanceSquared(Horizontal(point), midpoint)));
        }
        return goals;
    }

    private static Vector2 Horizontal(Vector3 point) => new(point.X, point.Y);

    private static Vector3 Point(JsonElement p) =>
        new(p.GetProperty("x").GetSingle(), p.GetProperty("y").GetSingle(), p.GetProperty("z").GetSingle());
}
