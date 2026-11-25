using System.Numerics;

namespace MetaBot.Model;

public static class NativeLanes
{
    // Numeric identity is stable; display names and historical enum names have distinct sources.
    public static readonly IReadOnlyDictionary<int, string> EnumNames = new Dictionary<int, string> {
        [1] = "Yellow", [3] = "Green", [4] = "Blue", [6] = "Purple"
    };
    public static readonly IReadOnlyDictionary<int,string> DisplayNameCandidates = new Dictionary<int,string> {
        [1]="Yellow",[3]="Unused",[4]="Blue",[6]="Green"
    };
    public const string DisplaySource="GameTracking e835dad025d2d4ec7ef126aa13863d1df25d726d scripts/generic_data.vdata m_LaneInfo; n3 static/local comparison 21.34.32; runtime lane positions still require validation";
    public static object Identity(int lane) => new {lane,
        deadworksEnum=new {name=EnumNames.GetValueOrDefault(lane),source="Deadworks v0.6.5 Api/Enums/LaneColor.cs"},
        gameData=new {name=DisplayNameCandidates.GetValueOrDefault(lane),source=DisplaySource},
        displayName=DisplayNameCandidates.GetValueOrDefault(lane),userColorAlias=(string?)null};
}

public readonly record struct LaneProjection(float Progress, float LateralDistance, Vector3 Point);
public sealed class LaneGeometry
{
    private readonly Vector3[] _points;
    private readonly float[] _prefix;
    public int Lane { get; }
    public int TeamAtStart { get; }
    public string Provenance { get; }
    public float Length => _prefix[^1];
    public LaneGeometry(int lane, int teamAtStart, IEnumerable<Vector3> points, string provenance)
    {
        if (!NativeLanes.EnumNames.ContainsKey(lane) || teamAtStart is not (2 or 3))
            throw new ArgumentException("Require a native lane and explicit team orientation.");
        if (string.IsNullOrWhiteSpace(provenance)) throw new ArgumentException("Lane geometry needs provenance.");
        Lane = lane; TeamAtStart = teamAtStart; Provenance = provenance;
        _points = points.ToArray();
        if (_points.Length < 2 || _points.Any(p => !Finite(p))) throw new ArgumentException("Need finite lane points.");
        _prefix = new float[_points.Length];
        for (int i = 1; i < _points.Length; i++)
        {
            float segment = Vector3.Distance(_points[i - 1], _points[i]);
            if (segment <= .001f) throw new ArgumentException("Duplicate lane points.");
            _prefix[i] = _prefix[i - 1] + segment;
        }
        if (!float.IsFinite(Length)) throw new ArgumentException("Lane length overflow.");
    }
    private static bool Finite(Vector3 p) => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z);
    public LaneProjection Project(Vector3 point, int team)
    {
        if (!Finite(point) || team is not (2 or 3)) throw new ArgumentException("Invalid projection input.");
        float best = float.PositiveInfinity, along = 0;
        Vector3 closest = default;
        for (int i = 1; i < _points.Length; i++)
        {
            var delta = _points[i] - _points[i - 1];
            float t = Math.Clamp(Vector3.Dot(point - _points[i - 1], delta) / delta.LengthSquared(), 0, 1);
            var candidate = _points[i - 1] + t * delta;
            float distance = Vector3.DistanceSquared(point, candidate);
            if (distance >= best) continue;
            best = distance; closest = candidate;
            along = _prefix[i - 1] + t * delta.Length();
        }
        return new(team == TeamAtStart ? along : Length - along, MathF.Sqrt(best), closest);
    }
}

public sealed record TrooperObservation(uint Handle, int Team, int Lane, Vector3 Position, bool Alive, bool Dormant);
public sealed record WaveClassification(string Status, string Reason, float? BotProgress = null,
    float? FriendlyFront = null, float? EnemyFront = null, bool? WithOrBehind = null, bool? PastEnemyWave = null);
public sealed record LaneThresholds(float CorridorWidth = 500, float WithWaveTolerance = 80)
{
    public string Authority => "configurable developer defaults; not USER acceptance";
}

public static class WaveClassifier
{
    public static WaveClassification Classify(LaneGeometry? geometry, int lane, int team, Vector3 bot,
        IReadOnlyList<TrooperObservation>? troopers, LaneThresholds thresholds)
    {
        if (geometry == null) return new("unknown", "lane-geometry-unavailable");
        if (geometry.Lane != lane) return new("unknown", "assigned-lane-mismatch");
        if (troopers == null) return new("unknown", "trooper-positions-not-recorded");
        if (!float.IsFinite(thresholds.CorridorWidth) || thresholds.CorridorWidth <= 0 ||
            !float.IsFinite(thresholds.WithWaveTolerance) || thresholds.WithWaveTolerance < 0)
            throw new ArgumentException("Invalid lane thresholds.");
        var hero = geometry.Project(bot, team);
        if (hero.LateralDistance > thresholds.CorridorWidth) return new("outside-lane", "outside-corridor", hero.Progress);
        var valid = troopers.Where(t => t.Lane == lane && t.Alive && !t.Dormant && t.Team is 2 or 3)
            .Select(t => (t.Team, Projection: geometry.Project(t.Position, team)))
            .Where(t => t.Projection.LateralDistance <= thresholds.CorridorWidth).ToArray();
        var friendly = valid.Where(t => t.Team == team).ToArray();
        var enemies = valid.Where(t => t.Team != team).ToArray();
        float? front = friendly.Length == 0 ? null : friendly.Max(t => t.Projection.Progress);
        float? enemy = enemies.Length == 0 ? null : enemies.Min(t => t.Projection.Progress);
        bool? behind = front == null ? null : hero.Progress <= front + thresholds.WithWaveTolerance;
        bool? past = enemy == null ? null : hero.Progress > enemy;
        if (front == null || enemy == null)
            return new("unknown", front == null ? "no-live-friendly-wave" : "no-observed-enemy-wave", hero.Progress, front, enemy, behind, past);
        return new("known", "projected-on-oriented-lane", hero.Progress, front, enemy, behind, past);
    }
}
