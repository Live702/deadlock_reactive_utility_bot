using System.Numerics;
namespace MetaBot.Model;
public sealed record LaneStructure(uint Handle,Vector3 Position,float? Range,int? Lane,string? Type,string? Role=null)
{public float? SafetyRange {get;init;}public string? SafetyRangeSource {get;init;}}
public sealed record LanePositionPlan(Vector3 Destination,string Reason,float? FriendlyFront,float? EnemyFront,
    bool WavePresent,bool FrontComplete,bool ThreatCoverageKnown,bool EnemyCoverageKnown=false,int UnknownEnemyCandidates=0,IReadOnlyList<RangeBoundExclusion>? BoundExclusions=null)
{public float? SupportFront {get;init;}public int GroundedFriendlyCount {get;init;}}
public sealed class LanePositioning
{
    public const float HoldBehind=200,FallbackBehindLast=400,StructureMargin=100;
    private float? _lastFront;
    public float? LastFrontObservedAt {get;private set;}
    public LanePositionPlan Plan(PolicyFrame frame,int lane,IReadOnlyDictionary<int,LaneGeometry> paths,float riverY=0,LaneEnvelope? suppliedEnvelope=null,ActorGroundReference? groundReference=null)
    {
        if(!paths.TryGetValue(lane,out var path)) return new(frame.Self.Position,"unknown lane geometry; stop",null,null,false,false,false);
        var allTroops=suppliedEnvelope?.GroundedTroops??Troops(frame);
        bool friendlyTransit=suppliedEnvelope?.FriendlyWaveInTransit??allTroops.Any(t=>t.Team==frame.Self.Team && t.Lane==lane && WaveFrontDefinition.InTransit(t,groundReference));
        var troops=suppliedEnvelope!=null?allTroops:WaveFrontDefinition.Grounded(allTroops,groundReference).ToArray();
        var friendly=troops.Where(t=>t.Team==frame.Self.Team && t.Lane==lane)
            .Select(t=>path.Project(t.Position,frame.Self.Team)).Where(p=>p.LateralDistance<=500).ToArray();
        var enemies=troops.Where(t=>t.Team!=frame.Self.Team && t.Lane==lane)
            .Select(t=>path.Project(t.Position,frame.Self.Team)).Where(p=>p.LateralDistance<=500).ToArray();
        float? front=friendly.Length==0?null:friendly.Max(p=>p.Progress);
        float? enemy=enemies.Length==0?null:enemies.Min(p=>p.Progress);
        if(front!=null){_lastFront=front;LastFrontObservedAt=frame.Time;}
        float goal=front is {} f?MathF.Max(0,f-HoldBehind):MathF.Max(0,(_lastFront??FallbackBehindLast)-FallbackBehindLast);
        if(enemy is {} e) goal=MathF.Min(goal,MathF.Max(0,e-HoldBehind));
        var envelope=suppliedEnvelope??Envelope(frame,lane,paths,riverY,groundReference);
        var ownGuardians=frame.AdmittedEntities.Where(e=>e.Kind=="Structure" && e.Team==frame.Self.Team && e.Lane==lane && e.StructureRole=="guardian" && e.Alive==true).ToArray();
        bool guardianFallback=front==null && (_lastFront==null || friendlyTransit) && ownGuardians.Length==1;
        if(guardianFallback)goal=MathF.Max(0,(groundReference?.ActorProjection(path,lane,frame.Self.Team,ownGuardians[0].Position)??path.Project(ownGuardians[0].Position,frame.Self.Team)).Progress-HoldBehind);
        string reason=front==null?(_lastFront==null?"no admitted friendly wave; retreat toward native lane start":"friendly wave absent; fallback 400 behind last admitted front"):
            "hold 200 behind admitted friendly front; developer default";
        if(guardianFallback)reason=friendlyTransit?"friendly-wave-in-transit; hold behind own outer guardian, do not chase transport front":"no admitted friendly wave yet; hold behind map-public own outer guardian";
        if(!envelope.EnemyCoverageKnown) reason+="; enemy coverage unknown, attack opportunities withheld";
        var destination=path.AtProgress(goal,frame.Self.Team);
        if(front!=null && !envelope.Safe(destination))
        {
            reason="front or structure exclusion; retreat, no opportunity";
            // Search toward our base, never route around an exclusion toward the enemy.
            while(goal>0 && !envelope.Safe(destination)){goal=MathF.Max(0,goal-100);destination=path.AtProgress(goal,frame.Self.Team);}
        }
        return new(destination,reason,front,enemy,front!=null,envelope.Front.Complete,envelope.ThreatCoverageKnown,envelope.EnemyCoverageKnown,envelope.UnknownEnemyCandidates,envelope.BoundExclusions.ToArray())
            {SupportFront=SupportFrontPolicy.Select(friendly.Select(p=>p.Progress)),GroundedFriendlyCount=friendly.Length};
    }
    public static TrooperObservation[] Troops(PolicyFrame frame)=>frame.AdmittedEntities
        .Where(e=>e.Kind=="Trooper" && e.Alive==true && e.Dormant==false && e.Lane!=null)
        .Select(e=>new TrooperObservation(e.Handle,e.Team,e.Lane!.Value,e.Position,true,false)).ToArray();
    public static LaneEnvelope Envelope(PolicyFrame frame,int lane,IReadOnlyDictionary<int,LaneGeometry> paths,float riverY=0,ActorGroundReference? groundReference=null,float? selfHealthFraction=null,bool outsideOnly=false,float? runtimeGuardianRange=null)
    {
        var rawTroops=Troops(frame);var troops=WaveFrontDefinition.Grounded(rawTroops,groundReference).ToArray();
        bool friendlyTransit=rawTroops.Any(t=>t.Team==frame.Self.Team && t.Lane==lane && WaveFrontDefinition.InTransit(t,groundReference));
        var knownStructures=frame.AdmittedEntities.Where(e=>e.Kind=="Structure").ToArray();
        LaneStructure ReadStructure(ObservedEntity e)=>new(e.Handle,e.Position,e.StructureRange,e.Lane,e.StructureType,e.StructureRole)
        {SafetyRange=e.StructureRole=="guardian"?runtimeGuardianRange:null,SafetyRangeSource=e.StructureRole=="guardian"?"max(runtime guardian convar/entity,1300), n3 convars.txt:5077":"max(sourced entity range,1300), n2 06.46.52 conservative floor"};
        var structures=knownStructures.Where(e=>e.Team!=frame.Self.Team && e.Alive==true).Select(ReadStructure).ToArray();
        var sourcedDefinitions=knownStructures.Select(ReadStructure).Where(s=>s.Role is "guardian" or "walker" or "barrack" && s.Range is >0 && float.IsFinite(s.Range.Value)).ToArray();
        var front=ThreeLaneFront.Build(frame.Self.Team,paths,troops,new(0,riverY,0),Vector3.UnitY,"configurable developer river plane; source native koth anchors");
        return new(frame.Self.Team,lane,frame.Self.Position,paths,troops,structures,front,frame.AdmittedEntities.Any(e=>e.Kind=="Structure"),frame.UnknownEnemyLaneCandidates?.GetValueOrDefault(lane),sourcedDefinitions,friendlyTransit,selfHealthFraction,outsideOnly);
    }
}
public sealed class LaneEnvelope(int team,int lane,Vector3 self,IReadOnlyDictionary<int,LaneGeometry> paths,
    IReadOnlyList<TrooperObservation> troops,IReadOnlyList<LaneStructure> structures,FrontFrame front,bool structureCatalogKnown=false,int? unknownEnemyCandidates=null,IReadOnlyList<LaneStructure>? sourcedDefinitions=null,bool friendlyInTransit=false,float? selfHealthFraction=null,bool outsideOnly=false)
{
    public IReadOnlyList<TrooperObservation> GroundedTroops=>troops;
    public bool FriendlyWaveInTransit=>friendlyInTransit;
    // Immutable admitted geometry is projected once per envelope, not once per retreat-search step.
    private readonly (TrooperObservation Troop,float Progress)[] _friendly=paths.TryGetValue(lane,out var friendlyPath)
        ?troops.Where(t=>t.Team==team && t.Lane==lane).Select(t=>(t,friendlyPath.Project(t.Position,team).Progress)).ToArray():[];
    private readonly float[] _enemy=paths.TryGetValue(lane,out var enemyPath)
        ?troops.Where(t=>t.Team!=team && t.Lane==lane).Select(t=>enemyPath.Project(t.Position,team).Progress).ToArray():[];
    private readonly LaneStructure[] _boundSources=(sourcedDefinitions??structures).Where(s=>s.Role is "guardian" or "walker" or "barrack" && s.Range is >0 && float.IsFinite(s.Range.Value)).ToArray();
    public FrontFrame Front=>front;
    public int UnknownEnemyCandidates=>unknownEnemyCandidates??0;
    public bool EnemyCoverageKnown=>unknownEnemyCandidates==0;
    public IReadOnlyList<LaneStructure> UnknownBoundSources=>_boundSources;
    public float? UnknownRangeBound
    {get{if(!_boundResolved){_cachedBound=UnknownBoundSources.Count>0?UnknownBoundSources.Max(s=>s.Range!.Value)+LanePositioning.StructureMargin:null;_boundResolved=true;}return _cachedBound;}}
    public bool ThreatCoverageKnown=>structureCatalogKnown && structures.All(s=>s.Range is >0 && float.IsFinite(s.Range.Value));
    public bool ThreatBoundsUsable=>_cachedThreatBounds??=structureCatalogKnown && structures.All(s=>s.Range is >0 && float.IsFinite(s.Range.Value) || UnknownRangeBound!=null);
    public List<RangeBoundExclusion> BoundExclusions {get;}=new();
    private readonly HashSet<RangeBoundExclusion> _boundExclusionSet=new();
    private float? _cachedBound;private bool _boundResolved;private bool? _cachedThreatBounds;
    private float? Radius(LaneStructure s)=>s.Range is >0 && float.IsFinite(s.Range.Value)?s.Range+LanePositioning.StructureMargin:UnknownRangeBound;
    private bool UnknownExcluded(LaneStructure s,Vector3 point)
    {
        if(s.Range is >0 && float.IsFinite(s.Range.Value)) return false;
        var radius=Radius(s);
        if(radius==null || Vector3.Distance(point,s.Position)<=radius)
        {
            var decision=new RangeBoundExclusion(s.Handle,point,radius,"range unsourced; conservative bound");
            if(_boundExclusionSet.Add(decision)) BoundExclusions.Add(decision);
            return true;
        }
        return false;
    }
    public IReadOnlyList<LaneStructure> Structures=>structures;
    public bool Safe(Vector3 point)
    {
        if(!paths.TryGetValue(lane,out var path) || !ThreatBoundsUsable) return false;
        var projection=path.Project(point,team);
        if(projection.LateralDistance>500 || _friendly.Length==0 || projection.Progress>_friendly.Max(t=>t.Progress)+80) return false;
        if(_enemy.Length>0 && projection.Progress>_enemy.Min()) return false;
        foreach(var s in structures)
        {
            if(UnknownExcluded(s,point)) return false;
            float radius=Radius(s)!.Value;
            if(Vector3.Distance(point,s.Position)>radius) continue;
            bool cover=_friendly.Any(t=>Vector3.Distance(t.Troop.Position,s.Position)<=radius && t.Progress>=projection.Progress+80);
            if(!cover) return false;
        }
        return StructureSafetyRules.MayOccupy(point,selfHealthFraction,team,troops,structures,outsideOnly);
    }
    public bool Opportunity(Vector3 target)=>EnemyCoverageKnown && Safe(self) && Safe(target);
    public bool FarmSafe(Vector3 point)=>StructureSafetyRules.MayOccupy(point,selfHealthFraction,team,troops,structures,outsideOnly) && ThreatBoundsUsable && ThreeLaneFront.Area(front,point)=="inside-friendly-front" &&
        structures.All(s=>!UnknownExcluded(s,point) && Vector3.Distance(point,s.Position)>Radius(s)!.Value);
    public bool GroundRetreatStep(Vector3 point)=>structures.All(s=>Vector3.Distance(point,s.Position)>=Vector3.Distance(self,s.Position) ||
        !UnknownExcluded(s,point) && Radius(s) is {} radius && Vector3.Distance(point,s.Position)>radius);
    public bool GroundRejoinStep(Vector3 point)
    {
        if(!paths.TryGetValue(lane,out var path) || !ThreatBoundsUsable || _friendly.Length==0)return false;
        var next=path.Project(point,team);var current=path.Project(self,team);
        if(next.LateralDistance>=current.LateralDistance || next.Progress>_friendly.Max(t=>t.Progress)+80 || _enemy.Length>0 && next.Progress>_enemy.Min())return false;
        foreach(var structure in structures)
        {
            if(UnknownExcluded(structure,point))return false;
            float radius=Radius(structure)!.Value;
            if(Vector3.Distance(point,structure.Position)>radius)continue;
            if(!_friendly.Any(t=>Vector3.Distance(t.Troop.Position,structure.Position)<=radius && t.Progress>=next.Progress+80))return false;
        }
        return StructureSafetyRules.MayOccupy(point,selfHealthFraction,team,troops,structures,outsideOnly);
    }
    public bool RetreatStep(Vector3 point)
    {
        if(!paths.TryGetValue(lane,out var path) || path.Project(point,team).Progress>path.Project(self,team).Progress+.01f) return false;
        return structures.All(s=>Vector3.Distance(point,s.Position)>=Vector3.Distance(self,s.Position) ||
            !UnknownExcluded(s,point) && Radius(s) is {} radius && Vector3.Distance(point,s.Position)>radius);
    }
}

public sealed record RangeBoundExclusion(uint Structure,Vector3 Point,float? Radius,string Reason);
