using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;

public sealed partial class Combat028Producer
{
    private static readonly Combat028AppliedInputs AppliedInputs=new();
    private static readonly int[] NextAimSample=new int[16384];
    internal static void PrepareAppliedInput(CCitadelPlayerPawn pawn,CBaseEntity target,Vector3 admittedPosition,int tick)
    {
        uint actor=pawn.EntityHandle;
        if(Path==null || Role(Combat028Identity.FromPacked(actor))!="subject")return;
        if(Capture(target) is not{} full)return;
        int life=NativeLives.GetValueOrDefault(full,-1);
        bool changed=AppliedInputs.Prepare(actor,target.EntityHandle,life,tick,out var context);
        if(tick>=NextAimSample[actor&0x3fff])
        {
            NextAimSample[actor&0x3fff]=tick+13;
            var reading=new Combat028AimSample(pawn.EyePosition,pawn.EyeAngles,pawn.Position,pawn.AbsVelocity,admittedPosition);
            var sample=new Combat028Packet(Combat028PacketKind.NativeAimSample,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),full,
                LifeEpoch:life,EpisodeNumber:context.Episode,AimSample:reading);
            EvidenceJournalWorker.Enqueue028(Path,in sample);
        }
        if(!changed)return;
        TrackedTargets.Add(full);TrackedIndices[full.index]=true;
        var packet=new Combat028Packet(Combat028PacketKind.Admission,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),full,
            LifeEpoch:life,EpisodeNumber:context.Episode);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    // No SDK, formatting, native lookup or allocation in this usercmd receipt.
    internal static void AppliedInput(uint actor,in ScalarCommandIntent intent,int tick)
    {
        if(Path==null || !AppliedInputs.Consume(actor,intent.DecisionTick,tick,(intent.Buttons1&(ulong)InputButton.Attack)!=0,out var applied))return;
        var packet=new Combat028Packet(Combat028PacketKind.InputApplied,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),Combat028Identity.FromPacked(applied.Target),
            LifeEpoch:applied.LifeEpoch,EpisodeNumber:applied.Episode,ExecutionNumber:applied.Execution,AppliedDecisionTick:intent.DecisionTick,AppliedButtons:intent.Buttons1,AppliedPitch:intent.Pitch,AppliedYaw:intent.Yaw);
        var key=(actor,applied.Target);
        if(AppliedLinks.Count>=4096 && !AppliedLinks.ContainsKey(key))throw new InvalidOperationException("028 applied-link capacity exhausted");
        AppliedLinks[key]=(applied.Episode,applied.Execution,applied.LifeEpoch);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    private static readonly Dictionary<(uint Actor,uint Target),(long Episode,long Execution,int Life)> AppliedLinks=new(4096);
    private static (long Episode,long Execution) AppliedLink(Combat028Identity? actor,Combat028Identity? target)
    {
        if(actor is not{} a || target is not{} t)return default;
        var found=AppliedLinks.GetValueOrDefault(((uint)(a.index|(a.generation<<14)),(uint)(t.index|(t.generation<<14))));
        return NativeLives.TryGetValue(t,out int life) && life==found.Life?(found.Episode,found.Execution):default;
    }
}
