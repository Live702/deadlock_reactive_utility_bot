using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace MetaBot.Model;
public enum Combat028PacketKind {Damage,Kill,CampClear,Break,Reward,Opponent,CampMembership,DeathWitness,LifeBoundary,ModifierDiagnostic,Admission,InputApplied,NativeAimSample,NearAdmission,EpisodePath,NearObserver,NearPlanSummary,HeavyExecution}
// Game-thread capture value. Strings must be pre-existing source/context values;
// id formatting, JSON, proof-object construction and hashing belong to worker.
public readonly record struct Combat028Packet(Combat028PacketKind Kind,int Sequence,int Tick,string Role,
    Combat028Identity? Actor,Combat028Identity? Target,string? Episode=null,string? Execution=null,
    int Amount=0,string Source="unknown",bool Flag=false,string? Camp=null,OpponentDecision Decision=default,
    int? DiagnosticReward=null,Combat028Identity? DiagnosticOwner=null,Combat028Identity? DiagnosticClaimer=null,
    Combat028Identity? DiagnosticCollection=null,ReadOnlyMemory<Combat028Identity> CampMembers=default,Combat028RewardProof? CreditProof=null,string? BreakEvent=null,Combat028Identity? CampController=null,int? CampEpoch=null,string? CampNativeName=null,string? CampTargetName=null,string? CampResolution=null,int? HealthBefore=null,long CallbackSequence=0,string? Witness=null,bool SerialChecked=false,bool NotAliveOrInvalid=false,bool DiagnosticOnly=false,string? NativeClass=null,int RawAttackerIndex=-1,int RawTargetIndex=-1,int LifeEpoch=0,string ActorCategory="unknown",Combat028Identity? GenericCastEntity=null,ReadOnlyMemory<int> CampMemberLives=default,int? RawPayloadDamageType=null,int? SourceDamageBits=null,ulong? NativeDamageFlags=null,int? CitadelDamageType=null,Combat028Identity? DamageAbility=null,Combat028Identity? DamageInflictor=null,bool IdentifiedAfterburn=false,long EpisodeNumber=0,long ExecutionNumber=0,int AppliedDecisionTick=0,ulong AppliedButtons=0,float AppliedPitch=0,float AppliedYaw=0,Combat028AimSample AimSample=default,string? VisibilityState=null,int DormantState=-1,Combat028AimResult AimResult=default,float PathLength=0,bool HasNativeAim=false,bool PathReady=false,bool? NativeClearLOS=null,float? TraceFraction=null,bool? StartInSolid=null,uint? TraceHit=null,long AppliedInputSequence=0)
{
    public (string Line,string Marker) FormatOnWorker()
    {
        string id=$"028-{Kind}-{Tick}-{Sequence}";
        string? episode=EpisodeNumber>0?$"028-episode-{EpisodeNumber}":Episode;
        string? execution=ExecutionNumber>0?$"028-applied-{ExecutionNumber}":ExecutionNumber<0?$"028-heavy-{-ExecutionNumber}":Execution;
        bool primaryApplied=(AppliedButtons&1)!=0;
        JsonObject row=Kind switch {
            Combat028PacketKind.HeavyExecution=>new(){["id"]=execution,["tick"]=Tick,["kind"]="executed",["channel"]="native-execution",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["native"]=true,["nativeSource"]="DamageTaken positive HealthLost with64bit HeavyMelee flag and saved actual Weapon1 input",
                ["executed"]=true,["action"]="heavy_melee",["command"]=AppliedInputSequence,["damageFlags64"]=NativeDamageFlags,
                ["appliedInput"]=$"028-applied-{AppliedInputSequence}",["appliedTick"]=AppliedDecisionTick,["observedMeleeAttackType"]=AimSample.MeleeAttackType,
                ["attribution"]="saved full actor/target/life + native heavy flag; developer applied-input context; no native shot GUID"},
            Combat028PacketKind.NearPlanSummary=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-plan-summary",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["observerRows"]=RawAttackerIndex,["targetRows"]=RawTargetIndex,
                ["observerOverflow"]=Amount,["targetOverflow"]=HealthBefore,["observerCap"]=24,["targetCap"]=8,
                ["scope"]="32 fixed-value evidence rows maximum per lane plan plus this summary; overflow is disclosed, never negative LOS proof"},
            Combat028PacketKind.NearObserver=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-observer",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["observer"]=Combat028Adapter.Identity(DiagnosticOwner),
                ["eyePosition"]=new JsonArray(AimSample.EyePosition.X,AimSample.EyePosition.Y,AimSample.EyePosition.Z),
                ["eyeAngles"]=new JsonArray(AimSample.EyeAngles.X,AimSample.EyeAngles.Y,AimSample.EyeAngles.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["visibility"]=VisibilityState,["reason"]=Source,["peripheral"]=Flag,["exactTickCached"]=DiagnosticOnly,
                ["nativeClearLOS"]=NativeClearLOS,["traceFraction"]=TraceFraction,["startInSolid"]=StartInSolid,["hitPackedHandle"]=TraceHit,
                ["scope"]="producer diagnostic only; null nativeClearLOS means no valid native LOS observation (e.g. FOV/budget/physics)"},
            Combat028PacketKind.EpisodePath=>new(){["id"]=id,["tick"]=Tick,["kind"]="path",["channel"]="N5_COMBAT",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["native"]=true,["nativeSource"]="Nav.GetNearestPoint hull0 max200; shared GlobalNav.FindPath complete endpoint within40",
                ["complete"]=Flag,["from"]=new JsonArray(AimSample.Position.X,AimSample.Position.Y,AimSample.Position.Z),
                ["to"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["nativePathLength"]=PathLength,["scope"]="read-only route proof toward admitted target; does not move or block ordinary inputs"},
            Combat028PacketKind.NearAdmission=>new(){["id"]=id,["tick"]=Tick,["kind"]="near-admission",["channel"]="N5_NEAR_ADMISSION",["role"]="unknown",
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["native"]=true,
                ["observerPosition"]=new JsonArray(AimSample.Position.X,AimSample.Position.Y,AimSample.Position.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["distanceSquared"]=(AimSample.Position-AimSample.AdmittedTargetPosition).LengthSquared(),["dormant"]=DormantState<0?null:JsonValue.Create(DormantState==1),
                ["visibility"]=VisibilityState,["reason"]=Source,["admitted"]=Flag,
                ["scope"]="producer-only candidate/LOS diagnostic; raw target positions never consumed by policy; no additional trace"},
            Combat028PacketKind.NativeAimSample=>new(){["id"]=id,["tick"]=Tick,["kind"]="aim-observation",["channel"]="N5_028_DIAGNOSTIC",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,["native"]=true,
                ["nativeSource"]="pawn EyePosition, quantized EyeAngles, Position, AbsVelocity; admitted target Position",
                ["eyePosition"]=new JsonArray(AimSample.EyePosition.X,AimSample.EyePosition.Y,AimSample.EyePosition.Z),
                ["eyeAngles"]=new JsonArray(AimSample.EyeAngles.X,AimSample.EyeAngles.Y,AimSample.EyeAngles.Z),
                ["position"]=new JsonArray(AimSample.Position.X,AimSample.Position.Y,AimSample.Position.Z),
                ["velocity"]=new JsonArray(AimSample.Velocity.X,AimSample.Velocity.Y,AimSample.Velocity.Z),
                ["targetPosition"]=new JsonArray(AimSample.AdmittedTargetPosition.X,AimSample.AdmittedTargetPosition.Y,AimSample.AdmittedTargetPosition.Z),
                ["weaponRange"]=AimSample.WeaponRange,["nativeMeleeAttackType"]=AimSample.MeleeAttackType,["radius"]=AimSample.Radius,["radiusSource"]=AimSample.RadiusSource,["atTarget"]=AimResult.Known?JsonValue.Create(AimResult.AtTarget):null,
                ["rayDistance"]=AimResult.Known?JsonValue.Create(AimResult.RayDistance):null,["moving"]=AimResult.Moving,
                ["consecutiveTicks"]=AimResult.Consecutive,["startTick"]=AimResult.StartTick,["endTick"]=Tick,
                ["qualified"]=AimResult.Qualified,["interpretation"]="n2 developer ray-within-native/developer radius, >=50u/s,8 consecutive sampled ticks; fire-window overlap checked separately"},
            Combat028PacketKind.Admission=>new(){["id"]=id,["tick"]=Tick,["kind"]="observe",["channel"]="N5_COMBAT",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["admitted"]=true,["scope"]="fresh combat-command PolicyPerception.Use + SelfLineOfFire + optional lane gate"},
            Combat028PacketKind.InputApplied=>new(){["id"]=execution,["tick"]=Tick,["kind"]=primaryApplied?"executed":"input-applied",["channel"]="developer-execution",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,
                ["native"]=false,["executed"]=true,["action"]=primaryApplied?"fire":"melee-input",["attackApplied"]=primaryApplied,["appliedTick"]=Tick,["decisionTick"]=AppliedDecisionTick,
                ["command"]=ExecutionNumber,["commandIdentitySource"]="developer receipt sequence; not native command or shot GUID",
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
        row["runtimeProof"]=false;int sequence=Sequence;
        var rows=new List<JsonObject>();
        if(Kind==Combat028PacketKind.InputApplied)
        {
            rows.Add(new(){["id"]=id+"-owner",["tick"]=Tick,["kind"]="input-owner",["channel"]="developer-execution",["actor"]=Combat028Adapter.Identity(Actor),
                ["command"]=ExecutionNumber,["writer"]="n5",["native"]=false});
            row["pathReady"]=PathReady;
            if(HasNativeAim)
            {
                float distance=System.Numerics.Vector3.Distance(AimSample.EyePosition,AimSample.AdmittedTargetPosition);
                bool nativeRange=AimSample.WeaponRange is{} range && float.IsFinite(range) && range>0;
                float effectiveRange=primaryApplied?(nativeRange?AimSample.WeaponRange!.Value:600):100;
                rows.Add(new(){["id"]=id+"-reach",["tick"]=Tick,["kind"]="reach-observation",["channel"]="N5_COMBAT",
                    ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,["lifeEpoch"]=LifeEpoch,
                    ["native"]=true,["nativeSource"]="captured native EyePosition and admitted target Position at composition",
                    ["distance"]=distance,["range"]=effectiveRange,["inRange"]=distance<=effectiveRange,
                    ["rangeSource"]=primaryApplied?(nativeRange?"native primary ability VData.m_mapWeaponInfos[primary].m_flRange":"developer stop distance600(gun)"):"developer stop distance100(melee)",
                    ["pathReady"]=PathReady,["sampleTick"]=AppliedDecisionTick,["appliedTick"]=Tick});
            }
        }
        rows.Add(row);
        if(Kind==Combat028PacketKind.NativeAimSample && AimResult.Qualified)
        {
            rows.Add(new(){["id"]=id+"-aim",["tick"]=Tick,["kind"]="aim-interval",["channel"]="N5_COMBAT",["role"]=Role,
                ["actor"]=Combat028Adapter.Identity(Actor),["target"]=Combat028Adapter.Identity(Target),["episode"]=episode,["lifeEpoch"]=LifeEpoch,
                ["native"]=true,["nativeSource"]="consecutive raw native EyePosition/EyeAngles/AbsVelocity + admitted target point; developer geometric definition",
                ["atTarget"]=true,["startTick"]=AimResult.StartTick,["endTick"]=Tick,["consecutiveTicks"]=AimResult.Consecutive,
                ["minimumNativeSpeed"]=50,["radiusSource"]=AimSample.RadiusSource,["requiresFireWindowOverlap"]=true});
        }
        string payload=JsonSerializer.Serialize(new{sequence,records=rows});
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return (JsonSerializer.Serialize(new{sequence,sha256,payload}),(Kind is Combat028PacketKind.NearAdmission or Combat028PacketKind.NearObserver or Combat028PacketKind.NearPlanSummary?"N5_NEAR_ADMISSION_MARKER ":Kind==Combat028PacketKind.Opponent?"N5_028_OPPONENT_MARKER ":Kind==Combat028PacketKind.CampMembership?"N5_028_CATALOG_MARKER ":"N5_028_EPISODE_MARKER ")+JsonSerializer.Serialize(new{sequence,sha256}));
    }
}
