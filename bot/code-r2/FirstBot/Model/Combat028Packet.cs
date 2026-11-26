using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
namespace MetaBot.Model;
public enum Combat028PacketKind {Damage,Kill,CampClear,Break,Reward,Opponent,CampMembership}
// Game-thread capture value. Strings must be pre-existing source/context values;
// id formatting, JSON, proof-object construction and hashing belong to worker.
public readonly record struct Combat028Packet(Combat028PacketKind Kind,int Sequence,int Tick,string Role,
    Combat028Identity? Actor,Combat028Identity? Target,string? Episode=null,string? Execution=null,
    int Amount=0,string Source="unknown",bool Flag=false,string? Camp=null,OpponentDecision Decision=default,
    int? DiagnosticReward=null,Combat028Identity? DiagnosticOwner=null,Combat028Identity? DiagnosticClaimer=null,
    Combat028Identity? DiagnosticCollection=null,ReadOnlyMemory<Combat028Identity> CampMembers=default,Combat028RewardProof? CreditProof=null,string? BreakEvent=null,Combat028Identity? CampController=null,int? CampEpoch=null,string? CampNativeName=null,string? CampTargetName=null,string? CampResolution=null)
{
    public (string Line,string Marker) FormatOnWorker()
    {
        string id=$"028-{Kind}-{Tick}-{Sequence}";
        JsonObject row=Kind switch {
            Combat028PacketKind.Damage=>Combat028Adapter.Damage(id,Tick,Role,Actor,Target,Episode,Amount,Source,Execution),
            Combat028PacketKind.Kill=>Combat028Adapter.KillRecord(id,Tick,Role,Actor,Target,Episode,Source),
            Combat028PacketKind.CampClear=>Combat028Adapter.CampClear(id,Tick,Role,Actor,Camp,CampController,CampEpoch),
            Combat028PacketKind.Break=>Combat028Adapter.Break(id,Tick,Role,Actor,Target,Episode,Flag,Execution),
            Combat028PacketKind.CampMembership=>Combat028Adapter.CampMembership(Camp!,CampMembers.ToArray(),Source,CampController,CampEpoch,CampNativeName,CampTargetName,CampResolution),
            Combat028PacketKind.Reward=>Combat028Adapter.Reward(id,Tick,Role,Actor,Target,Episode,BreakEvent,Amount,Source,CreditProof),
            _=>new(){["id"]=id,["tick"]=Tick,["kind"]="opponent-decision",["channel"]="N5_OPPONENT",["role"]="opponent",
                ["actor"]=Combat028Adapter.Identity(Actor),["decision"]=JsonSerializer.SerializeToNode(Decision)}};
        if(Kind==Combat028PacketKind.Reward)row["pickupDiagnostics"]=new JsonObject{["policyInput"]=false,["proof"]=false,["m_iGoldReward"]=DiagnosticReward,
            ["m_hOwnerEntity"]=DiagnosticOwner==null?null:Combat028Adapter.Identity(DiagnosticOwner),
            ["m_hAssignedClaimer"]=DiagnosticClaimer==null?null:Combat028Adapter.Identity(DiagnosticClaimer),
            ["collection"]=DiagnosticCollection==null?null:Combat028Adapter.Identity(DiagnosticCollection)};
        if(Kind==Combat028PacketKind.CampMembership){row["role"]="unknown";row["spawnTimingObservation"]="NOT OBSERVED: pinned camp schema exposes no spawn/respawn timer getter; sourced120s/85s are configuration, not observed scheduling";}
        row["runtimeProof"]=false;int sequence=Sequence;
        string payload=JsonSerializer.Serialize(new{sequence,records=new[]{row}});
        string sha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return (JsonSerializer.Serialize(new{sequence,sha256,payload}),(Kind==Combat028PacketKind.Opponent?"N5_028_OPPONENT_MARKER ":Kind==Combat028PacketKind.CampMembership?"N5_028_CATALOG_MARKER ":"N5_028_EPISODE_MARKER ")+JsonSerializer.Serialize(new{sequence,sha256}));
    }
}
