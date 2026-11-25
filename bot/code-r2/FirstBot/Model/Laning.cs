using System.Numerics;
namespace MetaBot.Model;
public sealed record LaneStructure(uint Handle,Vector3 Position,float? Range,int? Lane,string? Type);
public sealed record LanePositionPlan(Vector3 Destination,string Reason,float? FriendlyFront,float? EnemyFront,
    bool WavePresent,bool FrontComplete,bool ThreatCoverageKnown);
public sealed class LanePositioning
{
    public const float HoldBehind=200,FallbackBehindLast=400,StructureMargin=100;
    private float? _lastFront;
    public float? LastFrontObservedAt {get;private set;}
    public LanePositionPlan Plan(PolicyFrame frame,int lane,IReadOnlyDictionary<int,LaneGeometry> paths,float riverY=0)
    {
        if(!paths.TryGetValue(lane,out var path)) return new(frame.Self.Position,"unknown lane geometry; stop",null,null,false,false,false);
        var troops=Troops(frame);
        var friendly=troops.Where(t=>t.Team==frame.Self.Team && t.Lane==lane)
            .Select(t=>path.Project(t.Position,frame.Self.Team)).Where(p=>p.LateralDistance<=500).ToArray();
        var enemies=troops.Where(t=>t.Team!=frame.Self.Team && t.Lane==lane)
            .Select(t=>path.Project(t.Position,frame.Self.Team)).Where(p=>p.LateralDistance<=500).ToArray();
        float? front=friendly.Length==0?null:friendly.Max(p=>p.Progress);
        float? enemy=enemies.Length==0?null:enemies.Min(p=>p.Progress);
        if(front!=null){_lastFront=front;LastFrontObservedAt=frame.Time;}
        float goal=front is {} f?MathF.Max(0,f-HoldBehind):MathF.Max(0,(_lastFront??FallbackBehindLast)-FallbackBehindLast);
        if(enemy is {} e) goal=MathF.Min(goal,MathF.Max(0,e-HoldBehind));
        var envelope=Envelope(frame,lane,paths,riverY);
        string reason=front==null?(_lastFront==null?"no admitted friendly wave; retreat toward native lane start":"friendly wave absent; fallback 400 behind last admitted front"):
            "hold 200 behind admitted friendly front; developer default";
        var destination=path.AtProgress(goal,frame.Self.Team);
        if(front!=null && !envelope.Safe(destination))
        {
            reason="front or structure exclusion; retreat, no opportunity";
            // Search toward our base, never route around an exclusion toward the enemy.
            while(goal>0 && !envelope.Safe(destination)){goal=MathF.Max(0,goal-100);destination=path.AtProgress(goal,frame.Self.Team);}
        }
        return new(destination,reason,front,enemy,front!=null,envelope.Front.Complete,envelope.ThreatCoverageKnown);
    }
    public static TrooperObservation[] Troops(PolicyFrame frame)=>frame.AdmittedEntities
        .Where(e=>e.Kind=="Trooper" && e.Alive==true && e.Dormant==false && e.Lane!=null)
        .Select(e=>new TrooperObservation(e.Handle,e.Team,e.Lane!.Value,e.Position,true,false)).ToArray();
    public static LaneEnvelope Envelope(PolicyFrame frame,int lane,IReadOnlyDictionary<int,LaneGeometry> paths,float riverY=0)
    {
        var troops=Troops(frame);var structures=frame.AdmittedEntities.Where(e=>e.Kind=="Structure" && e.Team!=frame.Self.Team && e.Alive==true)
            .Select(e=>new LaneStructure(e.Handle,e.Position,e.StructureRange,e.Lane,e.StructureType)).ToArray();
        var front=ThreeLaneFront.Build(frame.Self.Team,paths,troops,new(0,riverY,0),Vector3.UnitY,"configurable developer river plane; source native koth anchors");
        return new(frame.Self.Team,lane,frame.Self.Position,paths,troops,structures,front,frame.AdmittedEntities.Any(e=>e.Kind=="Structure"));
    }
}
public sealed class LaneEnvelope(int team,int lane,Vector3 self,IReadOnlyDictionary<int,LaneGeometry> paths,
    IReadOnlyList<TrooperObservation> troops,IReadOnlyList<LaneStructure> structures,FrontFrame front,bool structureCatalogKnown=false)
{
    public FrontFrame Front=>front;
    public bool ThreatCoverageKnown=>structureCatalogKnown && structures.All(s=>s.Range is >0 && float.IsFinite(s.Range.Value));
    public IReadOnlyList<LaneStructure> Structures=>structures;
    public bool Safe(Vector3 point)
    {
        if(!paths.TryGetValue(lane,out var path) || !ThreatCoverageKnown || ThreeLaneFront.Area(front,point)!="inside-friendly-front") return false;
        var projection=path.Project(point,team);
        var friendly=troops.Where(t=>t.Team==team && t.Lane==lane).Select(t=>path.Project(t.Position,team).Progress).ToArray();
        if(projection.LateralDistance>500 || friendly.Length==0 || projection.Progress>friendly.Max()+80) return false;
        var enemy=troops.Where(t=>t.Team!=team && t.Lane==lane).Select(t=>path.Project(t.Position,team).Progress).ToArray();
        if(enemy.Length>0 && projection.Progress>enemy.Min()) return false;
        foreach(var s in structures)
        {
            float radius=s.Range!.Value+LanePositioning.StructureMargin;
            if(Vector3.Distance(point,s.Position)>radius) continue;
            bool cover=troops.Any(t=>t.Team==team && t.Lane==lane && Vector3.Distance(t.Position,s.Position)<=radius &&
                path.Project(t.Position,team).Progress>=projection.Progress+80);
            if(!cover) return false;
        }
        return true;
    }
    public bool Opportunity(Vector3 target)=>Safe(self) && Safe(target);
    public bool FarmSafe(Vector3 point)=>ThreatCoverageKnown && ThreeLaneFront.Area(front,point)=="inside-friendly-front" &&
        structures.All(s=>Vector3.Distance(point,s.Position)>s.Range!.Value+LanePositioning.StructureMargin);
    public bool RetreatStep(Vector3 point)
    {
        if(!paths.TryGetValue(lane,out var path) || path.Project(point,team).Progress>path.Project(self,team).Progress+.01f) return false;
        return structures.All(s=>s.Range is not >0 || Vector3.Distance(point,s.Position)>s.Range+LanePositioning.StructureMargin ||
            Vector3.Distance(point,s.Position)>=Vector3.Distance(self,s.Position));
    }
}
