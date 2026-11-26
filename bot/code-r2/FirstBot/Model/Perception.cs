using System.Numerics;

namespace MetaBot.Model;

public enum Visibility { Unknown, Visible, Hidden }
public sealed record ObservedEntity
{
    internal Action<PolicyField>? ReadSink {get;init;}
    public uint Handle {get;init;}
    private int _team;
    public int Team {get{ReadSink?.Invoke(PolicyField.Team);return _team;} init=>_team=value;}
    private Vector3 _position;
    public Vector3 Position {get{ReadSink?.Invoke(PolicyField.Position);return _position;} init=>_position=value;}
    private string _kind="unknown";
    public string Kind {get{ReadSink?.Invoke(PolicyField.Kind);return _kind;} init=>_kind=value;}
    private AttackKind? _nativeAttack;
    public AttackKind? NativeAttack {get{ReadSink?.Invoke(PolicyField.AttackEligibility);return _nativeAttack;} init=>_nativeAttack=value;}
    private bool? _alive;
    public bool? Alive {get{ReadSink?.Invoke(PolicyField.Alive);return _alive;} init=>_alive=value;}
    private int? _lane;
    public int? Lane {get{ReadSink?.Invoke(PolicyField.Lane);return _lane;} init=>_lane=value;}
    private bool? _dormant;
    public bool? Dormant {get{ReadSink?.Invoke(PolicyField.Dormant);return _dormant;} init=>_dormant=value;}
    private float? _structureRange;
    public float? StructureRange {get{ReadSink?.Invoke(PolicyField.StructureRange);return _structureRange;} init=>_structureRange=value;}
    private string? _structureType;
    public string? StructureType {get{ReadSink?.Invoke(PolicyField.StructureIdentity);return _structureType;} init=>_structureType=value;}
    private SoulPolicyFacts? _soul;
    public SoulPolicyFacts? Soul {get{ReadSink?.Invoke(PolicyField.SoulObservation);return _soul;} init=>_soul=value;}
    public string? KnowledgeSource {get;init;}
    public PolicyField Fields {get;init;}
    private bool _selfLineOfFire;
    public bool SelfLineOfFire {get{ReadSink?.Invoke(PolicyField.SelfLineOfFire);return _selfLineOfFire;} init=>_selfLineOfFire=value;}
    public uint? Observer {get;init;}
    public float? EvidenceAt {get;init;}
    private string? _structureRole;
    public string? StructureRole {get{ReadSink?.Invoke(PolicyField.StructureIdentity);return _structureRole;} init=>_structureRole=value;}
    private HeroKnowledge? _hero;
    public HeroKnowledge? Hero {get{ReadSink?.Invoke(PolicyField.HeroResources);ReadSink?.Invoke(PolicyField.ScoreboardFarm);return _hero;} init=>_hero=value;}
    private int? _visibleHealth;
    public int? VisibleHealth {get{ReadSink?.Invoke(PolicyField.VisibleHealth);return _visibleHealth;}init=>_visibleHealth=value;}
    private int? _visibleMaximumHealth;
    public int? VisibleMaximumHealth {get{ReadSink?.Invoke(PolicyField.VisibleHealth);return _visibleMaximumHealth;}init=>_visibleMaximumHealth=value;}
    public IReadOnlyDictionary<PolicyField,string>? FieldSources {get;init;}
    public float? VisionRange {get;init;}
    public float? VisionFov {get;init;}
    public ObservedEntity(uint Handle,int Team,Vector3 Position,string Kind="unknown",AttackKind? NativeAttack=null,bool? Alive=null,int? Lane=null,bool? Dormant=null,float? StructureRange=null,string? StructureType=null,SoulPolicyFacts? Soul=null,string? KnowledgeSource=null,PolicyField Fields=PolicyFields.Seen,bool SelfLineOfFire=false,uint? Observer=null,float? EvidenceAt=null)
    {
        this.Handle=Handle;
        this.Team=Team;
        this.Position=Position;
        this.Kind=Kind;
        this.NativeAttack=NativeAttack;
        this.Alive=Alive;
        this.Lane=Lane;
        this.Dormant=Dormant;
        this.StructureRange=StructureRange;
        this.StructureType=StructureType;
        this.Soul=Soul;
        this.KnowledgeSource=KnowledgeSource;
        this.Fields=Fields;
        this.SelfLineOfFire=SelfLineOfFire;
        this.Observer=Observer;
        this.EvidenceAt=EvidenceAt;
    }
}
public sealed record SoulPolicyFacts(bool? OnGround,int? OriginTeam,int? OriginLane,string OriginEvidence);
public sealed record VisibilityEvidence(Visibility State, float ObservedAt, string Source,PolicyField Fields=PolicyFields.Seen,uint? Observer=null,bool SelfLineOfFire=false,float? Range=null,float? Fov=null,
    bool? NativeClearLOS=null,float? NativeTraceFraction=null,bool? NativeStartInSolid=null,uint? NativeTraceHit=null);
public sealed record DiagnosticFrame(float Time, IReadOnlyList<ObservedEntity> Entities);
public sealed record PolicyFrame(float Time, ObservedEntity Self, IReadOnlyList<ObservedEntity> AdmittedEntities,
    int UnknownVisibilityCount, string Boundary,long AuditId=0,IReadOnlyDictionary<int,int>? UnknownEnemyLaneCandidates=null,int UnknownEnemyHeroCandidates=0);

// Raw server diagnostics cannot implicitly become decision inputs. No default LOS or omniscience rule.
public static class PerceptionBoundary
{
    public static PolicyFrame Project(DiagnosticFrame raw, uint ownedSelf,
        IReadOnlyDictionary<uint, VisibilityEvidence> evidence, float maxEvidenceAge)
    {
        if (!float.IsFinite(raw.Time) || !float.IsFinite(maxEvidenceAge) || maxEvidenceAge < 0)
            throw new ArgumentException("Invalid perception clock or evidence age.");
        var self = raw.Entities.SingleOrDefault(e => e.Handle == ownedSelf)
            ?? throw new ArgumentException("Owned self absent from diagnostic frame.");
        var visible = new List<ObservedEntity>();
        int unknown = 0;
        var unknownEnemyLanes=new Dictionary<int,int>();int unknownEnemyHeroes=0;
        foreach (var entity in raw.Entities.Where(e => e.Handle != ownedSelf))
        {
            bool valid=evidence.TryGetValue(entity.Handle,out var fact) && float.IsFinite(fact.ObservedAt) &&
                fact.ObservedAt<=raw.Time && raw.Time-fact.ObservedAt<=maxEvidenceAge && !string.IsNullOrWhiteSpace(fact.Source);
            if(entity.Kind=="EnemyHero" && (!valid || fact!.State!=Visibility.Visible)) unknownEnemyHeroes++;
            if(entity.Kind=="Trooper" && entity.Team!=self.Team && entity.Lane is {} enemyLane && (!valid || fact!.State!=Visibility.Visible))
                unknownEnemyLanes[enemyLane]=unknownEnemyLanes.GetValueOrDefault(enemyLane)+1;
            if (!evidence.TryGetValue(entity.Handle, out fact) || !float.IsFinite(fact.ObservedAt) ||
                fact.ObservedAt > raw.Time || raw.Time - fact.ObservedAt > maxEvidenceAge ||
                string.IsNullOrWhiteSpace(fact.Source) || fact.State == Visibility.Unknown)
            { unknown++; continue; }
            if (fact.State == Visibility.Visible && fact.Fields.HasFlag(PolicyField.Position)) visible.Add(PolicyFields.Scope(entity,fact));
        }
        return new(raw.Time, self, visible.AsReadOnly(), unknown,
            "explicit current visibility evidence; raw candidate scope is not absence proof; USER perception rule pending",UnknownEnemyLaneCandidates:unknownEnemyLanes,UnknownEnemyHeroCandidates:unknownEnemyHeroes);
    }
}
