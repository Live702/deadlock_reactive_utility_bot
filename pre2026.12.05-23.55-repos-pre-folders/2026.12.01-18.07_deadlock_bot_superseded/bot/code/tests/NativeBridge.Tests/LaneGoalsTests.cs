using System.Numerics;
using System.Reflection;
using System.Text;
using System.Text.Json;
using MetaBot.NativeBridge;
using Xunit;

public sealed class LaneGoalsTests
{
    [Fact]
    public void PicksTheVertexNearestTheGuardianMidpoint()
    {
        var centerlines = new Dictionary<int, IReadOnlyList<Vector3>>
        {
            [1] = [new(0, -100, 1), new(0, 10, 2), new(0, 100, 3)],
            [4] = [new(500, -100, 4), new(500, 60, 5), new(500, 100, 6)],
        };
        var guardians = new Dictionary<int, (Vector3, Vector3)>
        {
            [1] = (new(0, -50, 0), new(0, 50, 0)),     // midpoint (0, 0)
            [4] = (new(500, 0, 0), new(500, 100, 0)),  // midpoint (500, 50)
        };
        IReadOnlyDictionary<int, Vector3> goals = LaneGoals.Select(centerlines, guardians);
        Assert.Equal(new Vector3(0, 10, 2), goals[1]);
        Assert.Equal(new Vector3(500, 60, 5), goals[4]);
    }

    [Fact]
    public void RefusesALaneWithoutPointsOrGuardians()
    {
        var guardians = new Dictionary<int, (Vector3, Vector3)> { [1] = (Vector3.Zero, Vector3.One) };
        Assert.Throws<InvalidDataException>(() => LaneGoals.Select(
            new Dictionary<int, IReadOnlyList<Vector3>> { [1] = [] }, guardians));
        Assert.Throws<InvalidDataException>(() => LaneGoals.Select(
            new Dictionary<int, IReadOnlyList<Vector3>> { [4] = [Vector3.Zero] }, guardians));
    }

    [Fact]
    public void RefusesAnotherGeometryProtocol()
    {
        using var geometry = new MemoryStream(Encoding.UTF8.GetBytes("{\"protocol\":\"lane-geometry-v9\",\"map\":\"m\",\"lanes\":[]}"));
        using Stream guardians = Resource("Fixture.GuardianReference");
        Assert.Throws<InvalidDataException>(() => LaneGoals.FromResources(geometry, guardians));
    }

    // The embedded geometry and guardians: one goal per lane, between that lane's two seats.
    [Fact]
    public void SelectedGeometryGivesGoalsBetweenEachLanesSeats()
    {
        using Stream geometry = Resource("Fixture.LaneGeometry");
        using Stream guardians = Resource("Fixture.GuardianReference");
        LaneGoals goals = LaneGoals.FromResources(geometry, guardians);
        Assert.Equal("dl_midtown", goals.Map);
        Assert.Equal([1, 4, 6], goals.Goals.Keys.Order().ToArray());
        AssertNear(new Vector2(-7675.26f, 42.44f), goals.Goals[1]);
        AssertNear(new Vector2(-83.62f, -18.96f), goals.Goals[4]);
        AssertNear(new Vector2(7844.28f, -122.51f), goals.Goals[6]);

        // Seats: Amber at its approved pin, Sapphire near its own guardian (straight-line).
        Dictionary<int, Vector3> amberPins = AmberPins();
        Dictionary<int, Vector3> sapphireGuardians = SapphireGuardians();
        var expected = new Dictionary<int, (float Amber, float Sapphire)>
        {
            [1] = (2476.3f, 2042.8f),
            [4] = (2323.2f, 1812.9f),
            [6] = (2461.4f, 1998.7f),
        };
        foreach (var (lane, distances) in expected)
        {
            Assert.Equal(distances.Amber, Horizontal(amberPins[lane], goals.Goals[lane]), 0.5f);
            Assert.Equal(distances.Sapphire, Horizontal(sapphireGuardians[lane], goals.Goals[lane]), 0.5f);
            Assert.True(distances.Amber < 3000 && distances.Sapphire < 3000);
        }
    }

    private static void AssertNear(Vector2 expected, Vector3 actual)
    {
        Assert.Equal(expected.X, actual.X, 0.01f);
        Assert.Equal(expected.Y, actual.Y, 0.01f);
    }

    private static float Horizontal(Vector3 a, Vector3 b) => Vector2.Distance(new(a.X, a.Y), new(b.X, b.Y));

    private static Dictionary<int, Vector3> AmberPins()
    {
        using JsonDocument document = JsonDocument.Parse(Resource("Fixture.ApprovedGround"));
        return document.RootElement.GetProperty("pins").EnumerateArray().ToDictionary(
            pin => pin.GetProperty("lane").GetInt32(), pin => Point(pin.GetProperty("approvalPoint")));
    }

    private static Dictionary<int, Vector3> SapphireGuardians()
    {
        using JsonDocument document = JsonDocument.Parse(Resource("Fixture.GuardianReference"));
        return document.RootElement.GetProperty("lanes").EnumerateArray().ToDictionary(
            lane => lane.GetProperty("lane").GetInt32(),
            lane => Point(lane.GetProperty("guardians").EnumerateArray().Single(g => g.GetProperty("team").GetInt32() == 3).GetProperty("position")));
    }

    private static Vector3 Point(JsonElement p) =>
        new(p.GetProperty("x").GetSingle(), p.GetProperty("y").GetSingle(), p.GetProperty("z").GetSingle());

    private static Stream Resource(string name) =>
        Assembly.GetExecutingAssembly().GetManifestResourceStream(name) ?? throw new InvalidOperationException($"{name} missing");
}
