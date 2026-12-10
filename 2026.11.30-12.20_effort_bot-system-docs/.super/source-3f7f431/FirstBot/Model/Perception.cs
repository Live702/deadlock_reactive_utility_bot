using System.Numerics;

namespace MetaBot.Model;

public enum Visibility { Unknown, Visible, Hidden }
// Read-time identity is established; the native producer exposes no sample-age
// or sample-life marker. Its intended 0.1s refresh is not an age guarantee.
public sealed record HeroHealthSample(int Hp,int Max,float ReadAt,int ReadTick,uint Pawn,uint Controller,float LastSpawnTime)
{
    public float? ProducerAgeSeconds=>null;
    public string Source=>"native snapshot: controller.PlayerDataGlobal.HealthMax; current pawn HP; producer age Unknown";
}
public sealed record EndingObjectiveObservation(int? Phase,int? AliveState,bool? Damageable,bool Transitioning,bool? OwnPitEligible,bool? MidBossDamageWindow=null)
{
    // Fix H: Patron seen in the cast delay of citadel_ability_tier3boss_aoe_wave (best curse-wave match; unverified on 6880).
    public bool? CurseWaveCasting {get;init;}
    // H5: why the objective reads not damageable (invulnerable / bulletInvulnerable / inactive / destroyed / noHealth); null when damageable or unknown.
    public string? NotDamageableCause {get;init;}
}
public sealed record RuneAvailability(bool? Active,bool? Interactive);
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
    private int? _visibleHealth,_visibleMaximumHealth;private float? _visibleHealthFraction;private bool? _targetsSelf,_tankedByFriendly;
    public int? VisibleHealth {get{ReadSink?.Invoke(PolicyField.VisibleResources);return _visibleHealth;}init=>_visibleHealth=value;}
    public int? VisibleMaximumHealth {get{ReadSink?.Invoke(PolicyField.VisibleResources);return _visibleMaximumHealth;}init=>_visibleMaximumHealth=value;}
    private HeroHealthSample? _heroHealthSample;
    public HeroHealthSample? HeroHealthSample {get{ReadSink?.Invoke(PolicyField.ExactHeroResources);return _heroHealthSample;}init=>_heroHealthSample=value;}
    public float? VisibleHealthFraction {get{ReadSink?.Invoke(PolicyField.VisibleResources);return _visibleHealthFraction;}init=>_visibleHealthFraction=value;}
    public bool? StructureTargetsSelf {get{ReadSink?.Invoke(PolicyField.VisibleStructureTarget);return _targetsSelf;}init=>_targetsSelf=value;}
    public bool? StructureTankedByFriendly {get{ReadSink?.Invoke(PolicyField.VisibleStructureTarget);return _tankedByFriendly;}init=>_tankedByFriendly=value;}
    private bool? _structureWindup;
    public bool? StructureWindup {get{ReadSink?.Invoke(PolicyField.StructureWindup);return _structureWindup;}init=>_structureWindup=value;}
    private EndingObjectiveObservation? _endingObjective;
    public EndingObjectiveObservation? EndingObjective {get{ReadSink?.Invoke(PolicyField.EndingObjective);return _endingObjective;}init=>_endingObjective=value;}
    private RuneAvailability? _rune;
    public RuneAvailability? Rune {get{ReadSink?.Invoke(PolicyField.RuneAvailability);return _rune;}init=>_rune=value;}
    public IReadOnlyDictionary<PolicyField,string>? FieldSources {get;init;}
    public float? VisionRange {get;init;}
    public float? VisionFov {get;init;}
    // N5_STRUCTURE_HP_SIGHT: when the admitted HP was actually seen (last-seen memory); null = this frame's evidence time.
    public float? VisibleHealthAt {get;init;}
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
public sealed record SoulPolicyFacts(bool? OnGround,int? OriginTeam,int? OriginLane,string OriginEvidence)
{
    // item_xp trooper orbs (N5_SOUL_ORBS): native shoot window in GlobalVars.CurTime seconds, and the orb subclass.
    public float? AttackableFrom {get;init;}
    public float? AttackableUntil {get;init;}
    public string? Subclass {get;init;}
}
public sealed record VisibilityEvidence(Visibility State, float ObservedAt, string Source,PolicyField Fields=PolicyFields.Seen,uint? Observer=null,bool SelfLineOfFire=false,float? Range=null,float? Fov=null);
public sealed record DiagnosticFrame(float Time, IReadOnlyList<ObservedEntity> Entities);
// Observer/configuration readiness only. Target-dependent trace work is diagnostic, never a frame flag.
[Flags]
public enum SensingStatus { Ready=0, NotAssessed=1, NoObserver=4, Stale=8, ProducerUnavailable=16, InvalidObservation=32 }
public static class ObserverSensing
{
    // Inputs come exclusively from the observer/config and its own capture clock, before target enumeration.
    public static SensingStatus Evaluate(bool observerAvailable,bool producerEnabled,bool observerConfigValid,float capturedAt,float now,float maxAge)
    {
        var result=SensingStatus.Ready;
        if(!observerAvailable)result|=SensingStatus.NoObserver;
        if(!producerEnabled)result|=SensingStatus.ProducerUnavailable;
        if(!observerConfigValid)result|=SensingStatus.InvalidObservation;
        if(!float.IsFinite(capturedAt)||!float.IsFinite(now)||!float.IsFinite(maxAge)||maxAge<0||capturedAt>now||now-capturedAt>maxAge)result|=SensingStatus.Stale;
        return result;
    }
}
public sealed record PolicyFrame(float Time, ObservedEntity Self, IReadOnlyList<ObservedEntity> AdmittedEntities,
    string Boundary,long AuditId=0,SensingStatus Sensing=SensingStatus.NotAssessed)
{
    public SensingStatus SensingAt(float now,float maxAge)=>!float.IsFinite(now)||!float.IsFinite(maxAge)||maxAge<0||now<Time||now-Time>maxAge
        ?Sensing|SensingStatus.Stale:Sensing;
}
// Diagnostic-only raw aggregates. Never attach to a PolicyFrame or a belief.
public sealed record PerceptionDiagnostics(int UnknownVisibilityCount,IReadOnlyDictionary<int,int> UnknownEnemyLaneCandidates,int UnknownEnemyHeroCandidates,
    bool PolicyInput=false,string Scope="raw unadmitted candidate counts; diagnostic only, forbidden policy/fit features");
public static class PerceptionBoundary
{
    public static PolicyFrame Project(DiagnosticFrame raw,uint ownedSelf,
        IReadOnlyDictionary<uint,VisibilityEvidence> evidence,float maxEvidenceAge,SensingStatus sensing=SensingStatus.NotAssessed)
    {
        Validate(raw,maxEvidenceAge);
        var self=raw.Entities.SingleOrDefault(e=>e.Handle==ownedSelf)??throw new ArgumentException("Owned self absent from diagnostic frame.");
        var visible=new List<ObservedEntity>();
        foreach(var entity in raw.Entities)
            if(entity.Handle!=ownedSelf && evidence.TryGetValue(entity.Handle,out var fact) && Current(raw.Time,fact,maxEvidenceAge) &&
                fact.State==Visibility.Visible && fact.Fields.HasFlag(PolicyField.Position))visible.Add(PolicyFields.Scope(entity,fact));
        return new(raw.Time,self,visible.AsReadOnly(),"explicit current admission; sensing readiness is not an enemy-absence proof",Sensing:sensing);
    }
    public static PerceptionDiagnostics Diagnose(DiagnosticFrame raw,uint ownedSelf,IReadOnlyDictionary<uint,VisibilityEvidence> evidence,float maxEvidenceAge)
    {
        Validate(raw,maxEvidenceAge);var self=raw.Entities.Single(e=>e.Handle==ownedSelf);
        int unknown=0,heroes=0;var lanes=new Dictionary<int,int>();
        foreach(var entity in raw.Entities.Where(e=>e.Handle!=ownedSelf))
        {
            bool valid=evidence.TryGetValue(entity.Handle,out var fact) && Current(raw.Time,fact,maxEvidenceAge);
            if(!valid || fact!.State==Visibility.Unknown)unknown++;
            if(valid && fact!.State==Visibility.Visible)continue;
            if(entity.Kind=="EnemyHero")heroes++;
            if(entity.Kind=="Trooper" && entity.Team!=self.Team && entity.Lane is{} lane)lanes[lane]=lanes.GetValueOrDefault(lane)+1;
        }
        return new(unknown,lanes,heroes);
    }
    private static bool Current(float now,VisibilityEvidence fact,float maxAge)=>float.IsFinite(fact.ObservedAt) && fact.ObservedAt<=now && now-fact.ObservedAt<=maxAge && !string.IsNullOrWhiteSpace(fact.Source);
    private static void Validate(DiagnosticFrame raw,float maxAge)
    {if(!float.IsFinite(raw.Time)||!float.IsFinite(maxAge)||maxAge<0)throw new ArgumentException("Invalid perception clock or evidence age.");}
}
