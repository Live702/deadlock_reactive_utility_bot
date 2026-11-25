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
    private int[]? _envelopeIndices;
    public const float EnvelopeTolerance=30; // developer approximation, native projections remain exact
    private int[] EnvelopeIndices()
    {
        if(_envelopeIndices!=null) return _envelopeIndices;
        var keep=new SortedSet<int>{0,_points.Length-1};
        var pending=new Stack<(int A,int B)>();pending.Push((0,_points.Length-1));
        while(pending.TryPop(out var pair))
        {
            var a=_points[pair.A];var delta=_points[pair.B]-a;
            float best=EnvelopeTolerance*EnvelopeTolerance;int found=-1;
            for(int i=pair.A+1;i<pair.B;i++)
            {
                float t=delta.LengthSquared()>0?Math.Clamp(Vector3.Dot(_points[i]-a,delta)/delta.LengthSquared(),0,1):0;
                float d=Vector3.DistanceSquared(_points[i],a+t*delta);
                if(d>best){best=d;found=i;}
            }
            if(found>=0){keep.Add(found);pending.Push((pair.A,found));pending.Push((found,pair.B));}
        }
        return _envelopeIndices=keep.ToArray();
    }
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
    public LaneProjection Project(Vector3 point,int team)=>ProjectCore(point,team,false);
    public LaneProjection ProjectXY(Vector3 point,int team)=>ProjectCore(point,team,true);
    private LaneProjection ProjectCore(Vector3 point, int team,bool xy)
    {
        if (!Finite(point) || team is not (2 or 3)) throw new ArgumentException("Invalid projection input.");
        float best = float.PositiveInfinity, along = 0;
        Vector3 closest = default;
        for (int i = 1; i < _points.Length; i++)
        {
            var delta = _points[i] - _points[i - 1];
            var measure=xy?new Vector3(delta.X,delta.Y,0):delta;
            var offset=point-_points[i-1];if(xy)offset.Z=0;
            float t=measure.LengthSquared()>0?Math.Clamp(Vector3.Dot(offset,measure)/measure.LengthSquared(),0,1):0;
            var candidate = _points[i - 1] + t * delta;
            var difference=point-candidate;if(xy)difference.Z=0;
            float distance=difference.LengthSquared();
            if (distance >= best) continue;
            best = distance; closest = candidate;
            along = _prefix[i - 1] + t * delta.Length();
        }
        return new(team == TeamAtStart ? along : Length - along, MathF.Sqrt(best), closest);
    }
    public Vector3 AtProgress(float progress,int team)
    {
        if(team is not (2 or 3) || !float.IsFinite(progress)) throw new ArgumentException("Invalid lane progress.");
        float native=team==TeamAtStart?Math.Clamp(progress,0,Length):Length-Math.Clamp(progress,0,Length);
        for(int i=1;i<_points.Length;i++)
            if(native<=_prefix[i]) return Vector3.Lerp(_points[i-1],_points[i],(native-_prefix[i-1])/(_prefix[i]-_prefix[i-1]));
        return _points[^1];
    }
    public IReadOnlyList<Vector3> FromStartTo(float progress,int team,bool simplifyEnvelope=false)
    {
        var output=new List<Vector3>{AtProgress(0,team)};
        IEnumerable<int> indices=simplifyEnvelope?EnvelopeIndices():Enumerable.Range(0,_points.Length);
        var ordered=team==TeamAtStart?indices:indices.Reverse();
        foreach(int i in ordered)
        {
            float along=team==TeamAtStart?_prefix[i]:Length-_prefix[i];
            if(along>0 && along<progress) output.Add(_points[i]);
        }
        var end=AtProgress(progress,team);
        if(Vector3.Distance(output[^1],end)>.01f) output.Add(end);
        return output;
    }
    public float? UniquePlaneProgress(Vector3 origin,Vector3 normal,int team)
    {
        if(!Finite(origin)||!Finite(normal)||normal.LengthSquared()<.001f) return null;
        var crossings=new List<float>();
        for(int i=1;i<_points.Length;i++)
        {
            float a=Vector3.Dot(_points[i-1]-origin,normal),b=Vector3.Dot(_points[i]-origin,normal);
            if(MathF.Abs(a)<.001f && MathF.Abs(b)<.001f) return null;
            if(a*b>0) continue;
            float fraction=a/(a-b);
            if(fraction<0 || fraction>1) continue;
            float along=_prefix[i-1]+fraction*(_prefix[i]-_prefix[i-1]);
            float progress=team==TeamAtStart?along:Length-along;
            if(!crossings.Any(p=>MathF.Abs(p-progress)<.01f)) crossings.Add(progress);
        }
        return crossings.Count==1?crossings[0]:null;
    }

}

public sealed record TrooperObservation(uint Handle, int Team, int Lane, Vector3 Position, bool Alive, bool Dormant);
public sealed record WaveClassification(string Status, string Reason, float? BotProgress = null,
    float? FriendlyFront = null, float? EnemyFront = null, bool? WithOrBehind = null, bool? PastEnemyWave = null,
    float? OriginalBotProgress=null,float? ActorXYProgress=null,string? ActorProjectionMode=null,float? LevelReference=null,string? LevelReferenceSource=null,
    float? ActorLateralDistance=null,float? OriginalLateralDistance=null,float? RailChordDistance=null,
    int? FriendlyInTransit=null,int? EnemyInTransit=null,float? OwnGuardianProgress=null,string? EnemyContext=null);
public sealed record LaneThresholds(float CorridorWidth = 500, float WithWaveTolerance = 80)
{
    public string Authority => "configurable developer defaults; not USER acceptance";
}

public static class WaveClassifier
{
    public static WaveClassification Classify(LaneGeometry? geometry, int lane, int team, Vector3 bot,
        IReadOnlyList<TrooperObservation>? troopers, LaneThresholds thresholds,ActorGroundReference? groundReference=null)
    {
        if (geometry == null) return new("unknown", "lane-geometry-unavailable");
        if (geometry.Lane != lane) return new("unknown", "assigned-lane-mismatch");
        if (troopers == null) return new("unknown", "trooper-positions-not-recorded");
        if (!float.IsFinite(thresholds.CorridorWidth) || thresholds.CorridorWidth <= 0 ||
            !float.IsFinite(thresholds.WithWaveTolerance) || thresholds.WithWaveTolerance < 0)
            throw new ArgumentException("Invalid lane thresholds.");
        var original=geometry.Project(bot,team);var xy=geometry.ProjectXY(bot,team);
        float? rail=groundReference?.RailDistance(lane,original.Point);bool underRail=rail<=100;
        var reference=underRail?groundReference!.Level(lane,bot,xy.Point):(original.Point.Z,"fitted curve z; not in rail mode");
        var hero=underRail?xy:original;
        if(groundReference?.MatchingApprovedLevel(lane,team,bot) is {Level:not null} approved &&
            (reference.Item1==null || MathF.Abs(bot.Z-reference.Item1.Value)>150))reference=approved;
        WaveClassification Result(WaveClassification value)=>value with{OriginalBotProgress=original.Progress,ActorXYProgress=xy.Progress,
            ActorProjectionMode=underRail?"XY nearest segment; original 3D arclength coordinate":"original 3D",LevelReference=reference.Item1,LevelReferenceSource=reference.Item2,
            ActorLateralDistance=hero.LateralDistance,OriginalLateralDistance=original.LateralDistance,RailChordDistance=rail is{} r && float.IsFinite(r)?r:null};
        if(reference.Item1==null)return Result(new("unknown","level-reference-unavailable",hero.Progress));
        if(MathF.Abs(bot.Z-reference.Item1.Value)>150)return Result(new("outside-lane","off-level",hero.Progress));
        if(hero.LateralDistance>thresholds.CorridorWidth)return Result(new("outside-lane","outside-corridor",hero.Progress));
        var eligible=troopers.Where(t=>t.Lane==lane && t.Alive && !t.Dormant && t.Team is 2 or 3).ToArray();
        int friendlyTransit=eligible.Count(t=>t.Team==team && WaveFrontDefinition.InTransit(t,groundReference));
        int enemyTransit=eligible.Count(t=>t.Team!=team && WaveFrontDefinition.InTransit(t,groundReference));
        var valid=WaveFrontDefinition.Grounded(eligible,groundReference).Select(t=>(t.Team,Projection:geometry.Project(t.Position,team)))
            .Where(t=>t.Projection.LateralDistance<=thresholds.CorridorWidth).ToArray();
        var friendly = valid.Where(t => t.Team == team).ToArray();
        var enemies = valid.Where(t => t.Team != team).ToArray();
        float? front = friendly.Length == 0 ? null : friendly.Max(t => t.Projection.Progress);
        float? enemy = enemies.Length == 0 ? null : enemies.Min(t => t.Projection.Progress);
        string enemyContext=enemy!=null?"grounded-enemy-front":enemyTransit>0?"enemy-wave-in-transit":"no-observed-enemy-wave";
        if(front==null && friendlyTransit>0)
        {
            var guardian=groundReference?.Guardian(lane,team);
            if(guardian==null)return Result(new("unknown","guardian-reference-unavailable",hero.Progress)) with{FriendlyInTransit=friendlyTransit,EnemyInTransit=enemyTransit,EnemyContext=enemyContext};
            float guardianProgress=groundReference!.ActorProjection(geometry,lane,team,guardian.Value).Progress;
            bool holding=hero.Progress<=guardianProgress;
            return Result(new("known",holding?"holding at own guardian while wave in transit":"friendly-wave-in-transit",hero.Progress,null,enemy,holding,enemy==null?null:hero.Progress>enemy))
                with{FriendlyInTransit=friendlyTransit,EnemyInTransit=enemyTransit,OwnGuardianProgress=guardianProgress,EnemyContext=enemyContext};
        }
        bool? behind = front == null ? null : hero.Progress <= front + thresholds.WithWaveTolerance;
        bool? past = enemy == null ? null : hero.Progress > enemy;
        if (front == null || groundReference?.TransitAware!=true && enemy == null)
            return Result(new("unknown", front == null ? "no-live-friendly-wave" : "no-observed-enemy-wave", hero.Progress, front, enemy, behind, past)) with{FriendlyInTransit=friendlyTransit,EnemyInTransit=enemyTransit,EnemyContext=enemyContext};
        return Result(new("known", "projected-on-oriented-lane", hero.Progress, front, enemy, behind, past)) with{FriendlyInTransit=friendlyTransit,EnemyInTransit=enemyTransit,EnemyContext=enemyContext};
    }
}
