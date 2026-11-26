using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;

public sealed partial class Combat028Producer
{
    private static readonly Combat028AppliedInputs AppliedInputs=new();
    private readonly record struct FireFact(uint Actor,uint Target,int DecisionTick,float Range,float Distance);
    private readonly record struct FireReference(uint Actor,uint Target,int Life,long Episode,long Execution);
    private static readonly FireFact[] FireFacts=new FireFact[16384];
    private static readonly FireReference[] LatestFire=new FireReference[16384];
    internal static void PrepareAppliedInput(CCitadelPlayerPawn pawn,CBaseEntity target,Vector3 admittedPosition,int tick,float nativeRange)
    {
        uint actor=pawn.EntityHandle;
        if(Path==null || !TrooperOnly || Role(Combat028Identity.FromPacked(actor))!="subject")return;
        if(Capture(target) is not{} full)return;
        int life=NativeLives.GetValueOrDefault(full,-1);
        bool changed=AppliedInputs.Prepare(actor,target.EntityHandle,life,tick,out var context);
        FireFacts[actor&0x3fff]=new(actor,target.EntityHandle,tick,nativeRange,Vector3.Distance(pawn.EyePosition,admittedPosition));
        if(!changed)return;
        if(TrackedTargets.Count>=4096 && !TrackedTargets.Contains(full))throw new InvalidOperationException("028 tracked target cap exceeded");
        TrackedTargets.Add(full);TrackedIndices[full.index]=true;
        var packet=new Combat028Packet(Combat028PacketKind.Admission,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),full,
            LifeEpoch:life,EpisodeNumber:context.Episode);
        EnqueueStamped(Path,in packet);
    }
    // Scalar copies only AFTER the sole writer writes fresh/cleared command fields.
    // No SDK/native reads, scans, formatting, heap objects or inferred shot IDs.
    internal static void AppliedInput(uint actor,uint controller,in ScalarCommandIntent intent,int tick,bool fresh)
    {
        if(Path==null || !TrooperOnly || Role(Combat028Identity.FromPacked(actor))!="subject")return;
        var fact=FireFacts[actor&0x3fff];
        bool context=fresh && fact.Actor==actor && fact.DecisionTick==intent.DecisionTick;
        var raw=new Combat028Packet(Combat028PacketKind.RawInput,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),
            context?Combat028Identity.FromPacked(fact.Target):null,Flag:fresh,DiagnosticOwner:Combat028Identity.FromPacked(controller),
            AppliedDecisionTick:intent.DecisionTick,AppliedButtons:fresh?intent.Buttons1:0,AppliedPitch:intent.Pitch,AppliedYaw:intent.Yaw,
            Source:context?"fresh admitted combat-command context":"no matching fresh fire context; movement/release or UNKNOWN");
        EnqueueStamped(Path,in raw);
        if(!fresh || !context || !AppliedInputs.Consume(actor,intent.DecisionTick,tick,(intent.Buttons1&(ulong)InputButton.Attack)!=0,out var applied))return;
        var packet=new Combat028Packet(Combat028PacketKind.InputApplied,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),Combat028Identity.FromPacked(applied.Target),
            LifeEpoch:applied.LifeEpoch,EpisodeNumber:applied.Episode,ExecutionNumber:applied.Execution,AppliedDecisionTick:intent.DecisionTick,
            AppliedButtons:intent.Buttons1,AppliedPitch:intent.Pitch,AppliedYaw:intent.Yaw,NativeRange:fact.Range,NativeDistance:fact.Distance);
        LatestFire[actor&0x3fff]=new(actor,applied.Target,applied.LifeEpoch,applied.Episode,applied.Execution);
        EnqueueStamped(Path,in packet);
    }
    private static (long Episode,long Execution) AppliedLink(Combat028Identity? actor,Combat028Identity? target)
    {
        if(actor is not{} a || target is not{} t)return default;
        uint packedActor=(uint)(a.index|(a.generation<<14)),packedTarget=(uint)(t.index|(t.generation<<14));
        var found=LatestFire[a.index];
        return found.Actor==packedActor && found.Target==packedTarget && NativeLives.TryGetValue(t,out int life) && life==found.Life?(found.Episode,found.Execution):default;
    }
}
