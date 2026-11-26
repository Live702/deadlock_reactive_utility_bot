using DeadworksManaged.Api;
using MetaBot.Model;
using System.Numerics;

public sealed partial class Combat028Producer
{
    private static readonly Combat028AppliedInputs AppliedInputs=new();
    private static readonly int[] NextAimSample=new int[16384];
    private static readonly Combat028AimWindow[] AimWindows=new Combat028AimWindow[16384];
    private static readonly Combat028AimSample[] LatestAim=new Combat028AimSample[16384];
    private static readonly uint[] SampleActors=new uint[16384],SampleTargets=new uint[16384];
    private static readonly long[] CompletePathEpisodes=new long[16384];
    private static readonly int[] NextPathTry=new int[16384];
    internal static void PrepareAppliedInput(CCitadelPlayerPawn pawn,CBaseEntity target,Vector3 admittedPosition,int tick,float? observedWeaponRange,uint? meleeAttackType)
    {
        uint actor=pawn.EntityHandle;
        if(Path==null || Role(Combat028Identity.FromPacked(actor))!="subject")return;
        if(Capture(target) is not{} full)return;
        int life=NativeLives.GetValueOrDefault(full,-1);
        bool changed=AppliedInputs.Prepare(actor,target.EntityHandle,life,tick,out var context);
        if(changed)
        {
        TrackedTargets.Add(full);TrackedIndices[full.index]=true;
        var packet=new Combat028Packet(Combat028PacketKind.Admission,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),full,
            LifeEpoch:life,EpisodeNumber:context.Episode);
        EvidenceJournalWorker.Enqueue028(Path,in packet);
            CompletePathEpisodes[actor&0x3fff]=0;NextPathTry[actor&0x3fff]=tick;
        }
        if(tick>=NextAimSample[actor&0x3fff] || SampleActors[actor&0x3fff]!=actor || SampleTargets[actor&0x3fff]!=target.EntityHandle)
        {
            NextAimSample[actor&0x3fff]=tick+1;
            var collision=target.Collision;float? radius=collision?.BoundingRadius;string radiusSource="native CCollisionProperty.BoundingRadius";
            if(radius is not{} nativeRadius || !float.IsFinite(nativeRadius) || nativeRadius<=0)
            {
                radius=NativeTargetFacts.Classify(target,pawn.TeamNum) is TargetKind.EnemyHero or TargetKind.Trooper?40:null;
                radiusSource=radius==null?"unknown radius; no atTarget credit":"developer target radius40; native collision radius unavailable";
            }
            var reading=new Combat028AimSample(pawn.EyePosition,pawn.EyeAngles,pawn.Position,pawn.AbsVelocity,admittedPosition,radius,radiusSource,observedWeaponRange,meleeAttackType);
            LatestAim[actor&0x3fff]=reading;SampleActors[actor&0x3fff]=actor;SampleTargets[actor&0x3fff]=target.EntityHandle;
            var geometric=AimWindows[actor&0x3fff].Observe(context.Episode,tick,in reading,radius);
            var sample=new Combat028Packet(Combat028PacketKind.NativeAimSample,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),full,
                LifeEpoch:life,EpisodeNumber:context.Episode,AimSample:reading,AimResult:geometric);
            EvidenceJournalWorker.Enqueue028(Path,in sample);
        }

        TryEpisodePath(in context,pawn.Position,admittedPosition,tick);
    }
    private static void TryEpisodePath(in Combat028AppliedInputs.Receipt context,Vector3 actorPosition,Vector3 admittedTarget,int tick)
    {
        int index=(int)(context.Actor&0x3fff);
        if(CompletePathEpisodes[index]==context.Episode || tick<NextPathTry[index] || Vector3.DistanceSquared(actorPosition,admittedTarget)>800*800)return;
        NextPathTry[index]=tick+1;
        var start=Nav.GetNearestPoint(actorPosition,maxDistance:200,hull:0);
        var end=Nav.GetNearestPoint(admittedTarget,maxDistance:200,hull:0);
        if(start==null || end==null){NextPathTry[index]=tick+32;return;}
        if(!SnappedLegPolicy.WithinCap(start.Value,end.Value)){NextPathTry[index]=tick+32;return;}
        var path=GlobalNav.FindPath(start.Value,end.Value,hull:0,allowPartial:false);
        if(path==null){if(GlobalNav.LastNativeFailed)NextPathTry[index]=tick+32;return;}
        CompletePathEpisodes[index]=context.Episode;
        var packet=new Combat028Packet(Combat028PacketKind.EpisodePath,++Sequence,tick,"subject",Combat028Identity.FromPacked(context.Actor),Combat028Identity.FromPacked(context.Target),
            LifeEpoch:context.LifeEpoch,EpisodeNumber:context.Episode,Flag:true,PathLength:path.Length,
            AimSample:new(default,default,start.Value,default,end.Value));
        EvidenceJournalWorker.Enqueue028(Path!,in packet);
    }
    // No SDK, formatting, native lookup or allocation in this usercmd receipt.
    internal static void AppliedInput(uint actor,in ScalarCommandIntent intent,int tick)
    {
        if(Path==null || !AppliedInputs.Consume(actor,intent.DecisionTick,tick,(intent.Buttons1&(ulong)(InputButton.Attack|InputButton.Weapon1))!=0,out var applied))return;
        var packet=new Combat028Packet(Combat028PacketKind.InputApplied,++Sequence,tick,"subject",Combat028Identity.FromPacked(actor),Combat028Identity.FromPacked(applied.Target),
            LifeEpoch:applied.LifeEpoch,EpisodeNumber:applied.Episode,ExecutionNumber:applied.Execution,AppliedDecisionTick:intent.DecisionTick,AppliedButtons:intent.Buttons1,AppliedPitch:intent.Pitch,AppliedYaw:intent.Yaw,AimSample:LatestAim[actor&0x3fff],HasNativeAim:true,PathReady:CompletePathEpisodes[actor&0x3fff]==applied.Episode);
        var key=(actor,applied.Target);
        if(AppliedLinks.Count>=4096 && !AppliedLinks.ContainsKey(key))throw new InvalidOperationException("028 applied-link capacity exhausted");
        AppliedLinks[key]=(applied.Episode,applied.Execution,applied.LifeEpoch);
        if((intent.Buttons1&(ulong)InputButton.Weapon1)!=0)
        {
            if(HeavyInputs.Count>=4096 && !HeavyInputs.ContainsKey(key))throw new InvalidOperationException("028 heavy input capacity exhausted");
            HeavyInputs[key]=(applied.Episode,applied.Execution,applied.LifeEpoch,tick);
        }
        EvidenceJournalWorker.Enqueue028(Path,in packet);
    }
    private static readonly Dictionary<(uint Actor,uint Target),(long Episode,long Input,int Life,int Tick)> HeavyInputs=new(4096);
    private static readonly Dictionary<(Combat028Identity Actor,Combat028Identity Target),(long Episode,long Execution,int Life)> HeavyExecutions=new(4096);
    private static (long Episode,long Execution) HeavyLink(Combat028Identity? actor,Combat028Identity? target)
    {
        if(actor is not{} a || target is not{} t)return default;
        var found=HeavyExecutions.GetValueOrDefault((a,t));
        return NativeLives.TryGetValue(t,out int life) && life==found.Life?(found.Episode,found.Execution):default;
    }
    private static (long Episode,long Execution) ObserveHeavyExecution(Combat028Identity? actor,Combat028Identity? target,int tick,int lost,ulong? flags)
    {
        if(actor is not{} a || target is not{} t || Role(a)!="subject" || lost<=0 || !Combat028DamageMechanism.HeavyMelee(flags))return default;
        uint packedActor=(uint)(a.index|(a.generation<<14)),packedTarget=(uint)(t.index|(t.generation<<14));
        var input=HeavyInputs.GetValueOrDefault((packedActor,packedTarget));
        if(input.Input<=0 || input.Tick>tick || !NativeLives.TryGetValue(t,out int life) || input.Life!=life)return default;
        if(HeavyExecutions.Count>=4096 && !HeavyExecutions.ContainsKey((a,t)))throw new InvalidOperationException("028 heavy execution capacity exhausted");
        int ordinal=++Sequence;
        var packet=new Combat028Packet(Combat028PacketKind.HeavyExecution,ordinal,tick,"subject",a,t,
            LifeEpoch:life,EpisodeNumber:input.Episode,ExecutionNumber:-ordinal,AppliedInputSequence:input.Input,AppliedDecisionTick:input.Tick,
            NativeDamageFlags:flags,AimSample:LatestAim[a.index]);
        HeavyExecutions[(a,t)]=(input.Episode,-ordinal,life);
        EvidenceJournalWorker.Enqueue028(Path!,in packet);
        return(input.Episode,-ordinal);
    }
    private static readonly Dictionary<(uint Actor,uint Target),(long Episode,long Execution,int Life)> AppliedLinks=new(4096);
    private static (long Episode,long Execution) AppliedLink(Combat028Identity? actor,Combat028Identity? target)
    {
        if(actor is not{} a || target is not{} t)return default;
        var found=AppliedLinks.GetValueOrDefault(((uint)(a.index|(a.generation<<14)),(uint)(t.index|(t.generation<<14))));
        return NativeLives.TryGetValue(t,out int life) && life==found.Life?(found.Episode,found.Execution):default;
    }
}
