using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace MetaBot.Model;
public enum Combat028PacketKind {Damage,Kill,CampClear,Break,Reward,Opponent,CampMembership,DeathWitness,LifeBoundary,ModifierDiagnostic,Admission,InputApplied,NativeAimSample,NearAdmission,NearObserver,NearPlanSummary,RawInput,Facing}
// Game-thread capture value. Strings must be pre-existing source/context values;
// id formatting, JSON, proof-object construction and hashing belong to worker.
public readonly record struct Combat028Packet(Combat028PacketKind Kind,int Sequence,int Tick,string Role,
    Combat028Identity? Actor,Combat028Identity? Target,string? Episode=null,string? Execution=null,
    int Amount=0,string Source="unknown",bool Flag=false,string? Camp=null,OpponentDecision Decision=default,
    int? DiagnosticReward=null,Combat028Identity? DiagnosticOwner=null,Combat028Identity? DiagnosticClaimer=null,
    Combat028Identity? DiagnosticCollection=null,ReadOnlyMemory<Combat028Identity> CampMembers=default,Combat028RewardProof? CreditProof=null,string? BreakEvent=null,Combat028Identity? CampController=null,int? CampEpoch=null,string? CampNativeName=null,string? CampTargetName=null,string? CampResolution=null,int? HealthBefore=null,long CallbackSequence=0,string? Witness=null,bool SerialChecked=false,bool NotAliveOrInvalid=false,bool DiagnosticOnly=false,string? NativeClass=null,int RawAttackerIndex=-1,int RawTargetIndex=-1,int LifeEpoch=0,string ActorCategory="unknown",Combat028Identity? GenericCastEntity=null,ReadOnlyMemory<int> CampMemberLives=default,int? RawPayloadDamageType=null,int? SourceDamageBits=null,ulong? NativeDamageFlags=null,int? CitadelDamageType=null,Combat028Identity? DamageAbility=null,Combat028Identity? DamageInflictor=null,bool IdentifiedAfterburn=false,long EpisodeNumber=0,long ExecutionNumber=0,int AppliedDecisionTick=0,ulong AppliedButtons=0,float AppliedPitch=0,float AppliedYaw=0,Combat028AimSample AimSample=default,string? VisibilityState=null,int DormantState=-1,bool? NativeClearLOS=null,float? TraceFraction=null,bool? StartInSolid=null,uint? TraceHit=null,float NativeRange=0,float NativeDistance=0,long CapturedUtcTicks=0,float? CapturedMatchTime=null,int ClockStampTick=0)
{
    public (string Line,string Marker) FormatOnWorker()
    {
        string id=$"028-{Kind}-{Tick}-{Sequence}";
        string? episode=EpisodeNumber>0?$"028-episode-{EpisodeNumber}":Episode;
        string? execution=ExecutionNumber>0?$"028-applied-{ExecutionNumber}":Execution;
        JsonObject row=Kind switch {
            Combat028PacketKind.RawInput=>new(){["id"]=id,["tick"]=Tick,["kind"]="raw-input-applied",["channel"]="N5_INPUT_COPY",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Target==null?null:Combat028Adapter.Identity(Target),
                ["controller"]=Combat028Adapter.Identity(DiagnosticOwner),["fresh"]=Flag,["admittedContext"]=Target!=null,["source"]=Source,
                ["decisionTick"]=AppliedDecisionTick,["buttons1"]=AppliedButtons,["pitchWritten"]=Flag?JsonValue.Create(AppliedPitch):null,
                ["yawWritten"]=Flag?JsonValue.Create(AppliedYaw):null,["native"]=false,["writer"]="n5"},
            Combat028PacketKind.Facing=>new(){["id"]=id,["tick"]=Tick,["kind"]="facing-observation",["channel"]="N5_028_DIAGNOSTIC",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["phase"]=Source,["lane"]=RawAttackerIndex,["native"]=true,
                ["nativeYaw"]=AimSample.EyeAngles.Y,["nativePitch"]=AimSample.EyeAngles.X,["rangeKnown"]=Flag,["nativeRange"]=Flag?JsonValue.Create(NativeRange):null,
                ["admittedEnemiesInRange"]=Amount,["outside60"]=HealthBefore,["scope"]="native view vs currently admitted enemy positions;5Hz lane-plan samples; disclosed, not gate"},
            Combat028PacketKind.NearAdmission=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-admission",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["native"]=true,
                ["observerPosition"]=new JsonArray(AimSample.Position.X,AimSample.Position.Y,AimSample.Position.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["distanceSquared"]=(AimSample.Position-AimSample.AdmittedTargetPosition).LengthSquared(),["dormant"]=DormantState<0?null:JsonValue.Create(DormantState==1),
                ["visibility"]=VisibilityState,["reason"]=Source,["admitted"]=Flag,
                ["scope"]="producer-only candidate/LOS diagnostic; raw target positions never consumed by policy; no additional trace"},
            Combat028PacketKind.NearObserver=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-observer",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["observer"]=Combat028Adapter.Identity(DiagnosticOwner),
                ["eyePosition"]=new JsonArray(AimSample.EyePosition.X,AimSample.EyePosition.Y,AimSample.EyePosition.Z),
                ["eyeAngles"]=new JsonArray(AimSample.EyeAngles.X,AimSample.EyeAngles.Y,AimSample.EyeAngles.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["visibility"]=VisibilityState,["reason"]=Source,["peripheral"]=Flag,["exactTickCached"]=DiagnosticOnly,
                ["nativeClearLOS"]=NativeClearLOS,["traceFraction"]=TraceFraction,["startInSolid"]=StartInSolid,["hitPackedHandle"]=TraceHit,
                ["scope"]="producer diagnostic only; null nativeClearLOS means no valid native LOS observation (e.g. FOV/budget/physics)"},
            Combat028PacketKind.NearPlanSummary=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-plan-summary",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["observerRows"]=RawAttackerIndex,["targetRows"]=RawTargetIndex,
                ["observerOverflow"]=Amount,["targetOverflow"]=HealthBefore,["observerCap"]=24,["targetCap"]=8,
                ["scope"]="32 fixed-value evidence rows maximum per lane plan plus this summary; overflow is disclosed, never negative LOS proof"},
            Combat028PacketKind.NativeAimSample=>new(){["id"]=id,["tick"]=Tick,["kind"]="aim-observation",["channel"]="N5_028_DIAGNOSTIC",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,["native"]=true,
                ["nativeSource"]="pawn EyePosition, quantized EyeAngles, Position, AbsVelocity; admitted target Position",
                ["eyePosition"]=new JsonArray(AimSample.EyePosition.X,AimSample.EyePosition.Y,AimSample.EyePosition.Z),
                ["eyeAngles"]=new JsonArray(AimSample.EyeAngles.X,AimSample.EyeAngles.Y,AimSample.EyeAngles.Z),
                ["position"]=new JsonArray(AimSample.Position.X,AimSample.Position.Y,AimSample.Position.Z),
                ["velocity"]=new JsonArray(AimSample.Velocity.X,AimSample.Velocity.Y,AimSample.Velocity.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["interpretation"]="raw native samples; no atTarget or sustained interval assertion"},
            Combat028PacketKind.Admission=>new(){["id"]=id,["tick"]=Tick,["kind"]="observe",["channel"]="N5_COMBAT",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["admitted"]=true,["scope"]="fresh combat-command PolicyPerception.Use + SelfLineOfFire + optional lane gate"},
            Combat028PacketKind.InputApplied=>new(){["id"]=execution,["tick"]=Tick,["kind"]="executed",["channel"]="developer-execution",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["native"]=false,["executed"]=true,["action"]="fire",["attackApplied"]=true,["appliedTick"]=Tick,["decisionTick"]=AppliedDecisionTick,
                ["command"]=ExecutionNumber,["commandIdentitySource"]="developer receipt sequence; not native command or shot GUID",
                ["nativeRange"]=NativeRange,["nativeDistanceAtComposition"]=NativeDistance,["rangeSource"]="native primary VData.m_mapWeaponInfos[primary].m_flRange",
                ["admitted"]=true,["admissionTick"]=AppliedDecisionTick,
                ["executionSource"]="FirstBot sole writer, after fresh scalar command copied",["appliedButtons1"]=AppliedButtons,["appliedPitch"]=AppliedPitch,["appliedYaw"]=AppliedYaw},
            Combat028PacketKind.Damage=>Combat028Adapter.Damage(id,Tick,Role,Actor,Target,episode,Amount,Source,execution,healthBefore:HealthBefore),
            Combat028PacketKind.ModifierDiagnostic=>new(){["id"]=id,["tick"]=Tick,["kind"]="modifier-diagnostic",["channel"]="N5_028_DIAGNOSTIC",["role"]="unknown",["native"]=true,
                ["event"]=Source,["genericCaster"]=Actor==null?null:Combat028Adapter.Identity(Actor),["genericTarget"]=Target==null?null:Combat028Adapter.Identity(Target),
                ["genericCastEntity"]=GenericCastEntity==null?null:Combat028Adapter.Identity(GenericCastEntity),["scope"]="controlled generic args + max16 unattributed samples; argument semantics unknown; not shot/execution proof"},
            Combat028PacketKind.LifeBoundary=>Combat028Adapter.Record(id,Tick,"life-boundary","native-life-observation",Role,Actor,null,null,"developer incarnation counter: full-handle native dead-to-alive read, not engine spawn ID"),
            Combat028PacketKind.DeathWitness=>Combat028Adapter.DeathWitness(id,Tick,Target,Witness??"unknown",CallbackSequence,SerialChecked,NotAliveOrInvalid,DiagnosticOnly),
            Combat028PacketKind.Kill=>Combat028Adapter.KillRecord(id,Tick,Role,Actor,Target,Episode,Source),
            Combat028PacketKind.CampClear=>Combat028Adapter.CampClear(id,Tick,Role,Actor,Camp,CampController,CampEpoch),
            Combat028PacketKind.Break=>Combat028Adapter.Break(id,Tick,Role,Actor,Target,episode,Flag,execution),
            Combat028PacketKind.CampMembership=>Combat028Adapter.CampMembership(Camp!,CampMembers.ToArray(),Source,CampController,CampEpoch,CampNativeName,CampTargetName,CampResolution,CampMemberLives.IsEmpty?null:CampMemberLives.ToArray()),
            Combat028PacketKind.Reward=>Combat028Adapter.Reward(id,Tick,Role,Actor,Target,Episode,BreakEvent,Amount,Source,CreditProof),
            _=>new(){["id"]=id,["tick"]=Tick,["kind"]="opponent-decision",["channel"]="N5_OPPONENT",["role"]="opponent",
                ["actor"]=Combat028Adapter.Identity(Actor),["decision"]=JsonSerializer.SerializeToNode(Decision)}};
        if(Kind==Combat028PacketKind.Reward)row["pickupDiagnostics"]=new JsonObject{["policyInput"]=false,["proof"]=false,["m_iGoldReward"]=DiagnosticReward,
            ["m_hOwnerEntity"]=DiagnosticOwner==null?null:Combat028Adapter.Identity(DiagnosticOwner),
            ["m_hAssignedClaimer"]=DiagnosticClaimer==null?null:Combat028Adapter.Identity(DiagnosticClaimer),
            ["collection"]=DiagnosticCollection==null?null:Combat028Adapter.Identity(DiagnosticCollection)};
        if(Kind==Combat028PacketKind.CampMembership){row["role"]="unknown";row["spawnTimingObservation"]="NOT OBSERVED: pinned camp schema exposes no spawn/respawn timer getter; sourced120s/85s are configuration, not observed scheduling";}
        if(Kind==Combat028PacketKind.Damage)row["nativeDamageTuple"]=new JsonObject{
            ["payloadPlus24"]=RawPayloadDamageType,["sourceDamageBits"]=SourceDamageBits,["damageFlags64"]=NativeDamageFlags,
            ["citadelDamageType"]=CitadelDamageType,["ability"]=DamageAbility==null?null:Combat028Adapter.Identity(DamageAbility),
            ["inflictor"]=DamageInflictor==null?null:Combat028Adapter.Identity(DamageInflictor),["identifiedAfterburn"]=IdentifiedAfterburn};
        row["callbackSequence"]=CallbackSequence;row["nativeClass"]=NativeClass;row["lifeEpoch"]=LifeEpoch;row["actorCategory"]=ActorCategory;
        if(Kind==Combat028PacketKind.Kill){row["rawAttackerIndex"]=RawAttackerIndex;row["rawTargetIndex"]=RawTargetIndex;}
        row["utc"]=CapturedUtcTicks==0?null:new DateTime(CapturedUtcTicks,DateTimeKind.Utc).ToString("O");
        row["matchTime"]=CapturedMatchTime;row["clockStampTick"]=ClockStampTick;row["clockSource"]="simulation-frame cached UTC/game clock; legacy synthetic packets may have no stamp";
        row["runtimeProof"]=false;int sequence=Sequence;
        JsonObject[] rows=Kind==Combat028PacketKind.InputApplied?[
            new(){["id"]=id+"-owner",["tick"]=Tick,["kind"]="input-owner",["channel"]="developer-execution",["actor"]=Combat028Adapter.Identity(Actor),
                ["command"]=ExecutionNumber,["writer"]="n5",["native"]=false,["lifeEpoch"]=LifeEpoch},row]:[row];
        foreach(var captured in rows)
        {
            captured["utc"]=CapturedUtcTicks==0?null:new DateTime(CapturedUtcTicks,DateTimeKind.Utc).ToString("O");
            captured["matchTime"]=CapturedMatchTime;captured["clockStampTick"]=ClockStampTick;
        }
        string payload=JsonSerializer.Serialize(new{sequence,records=rows});
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return (JsonSerializer.Serialize(new{sequence,sha256,payload}),(Kind is Combat028PacketKind.NearAdmission or Combat028PacketKind.NearObserver or Combat028PacketKind.NearPlanSummary?"N5_NEAR_ADMISSION_MARKER ":Kind==Combat028PacketKind.Opponent?"N5_028_OPPONENT_MARKER ":Kind==Combat028PacketKind.CampMembership?"N5_028_CATALOG_MARKER ":"N5_028_EPISODE_MARKER ")+JsonSerializer.Serialize(new{sequence,sha256}));
    }
}
