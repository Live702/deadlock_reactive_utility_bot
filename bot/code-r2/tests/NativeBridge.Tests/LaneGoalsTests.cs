using System.Numerics;
using System.Reflection;
using System.Text;
using MetaBot.NativeBridge;
using Xunit;

public sealed class LaneGoalsTests
{
    [Fact]
    public void PicksTheVertexNearestTheMeanOfAllCenterlineVertices()
    {
        var centerlines = new Dictionary<int, IReadOnlyList<Vector3>>
        {
            // Mean of all six vertices is (0, 0).
            [1] = [new(-10, -100, 1), new(-10, 0, 2), new(-10, 100, 3)],
            [4] = [new(30, -100, 4), new(15, 5, 5), new(-15, 100, 6)],
        };
        IReadOnlyDictionary<int, Vector3> goals = LaneGoals.Select(centerlines);
        Assert.Equal(new Vector3(-10, 0, 2), goals[1]);
        Assert.Equal(new Vector3(15, 5, 5), goals[4]);
    }

    [Fact]
    public void RefusesALaneWithoutPoints()
    {
        var centerlines = new Dictionary<int, IReadOnlyList<Vector3>> { [1] = [new(0, 0, 0)], [4] = [] };
        Assert.Throws<InvalidDataException>(() => LaneGoals.Select(centerlines));
    }

    [Fact]
    public void RefusesAnotherGeometryProtocol()
    {
        using var json = new MemoryStream(Encoding.UTF8.GetBytes("{\"protocol\":\"lane-geometry-v9\",\"map\":\"m\",\"lanes\":[]}"));
        Assert.Throws<InvalidDataException>(() => LaneGoals.FromGeometry(json));
    }

    // The geometry the plugin embeds (config/lane-selected.json).
    [Fact]
    public void SelectedGeometryGivesOneCenterlineGoalPerLane()
    {
        using Stream json = Assembly.GetExecutingAssembly().GetManifestResourceStream("Fixture.LaneGeometry")
            ?? throw new InvalidOperationException("lane geometry resource missing");
        LaneGoals goals = LaneGoals.FromGeometry(json);
        Assert.Equal("dl_midtown", goals.Map);
        Assert.Equal([1, 4, 6], goals.Goals.Keys.Order().ToArray());
        Assert.Equal(new Vector3(-800.70215f, 6547.961f, 1501.9071f), goals.Goals[1]);
        Assert.Equal(new Vector3(-83.6154f, -18.9600675f, 251.26193f), goals.Goals[4]);
        Assert.Equal(new Vector3(3842.168f, -5287.1807f, 999.02856f), goals.Goals[6]);
    }
}
