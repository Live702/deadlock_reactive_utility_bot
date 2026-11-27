using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MetaBot.Model;

namespace MetaBot.Model.BoundaryRaw;

internal sealed class LightRecorder
{
    internal const string Contract="f75179fe903e31fa1ee14998afb3ca6404dc37112d88883b1527bcfac77ee890";
    internal const int SamplingN=4;internal const ulong SamplingSeed=0x17;
    private const int Capacity=64,MaxStates=4096,MaxSamples=32768;
    internal sealed record Profile(string Resource,string Hash,string Raw,JsonElement Value);
    internal struct Lifetime
    {
        internal uint Actor,Life;internal int Profile,Team,Lane;internal bool Selected;
        internal ulong PlanCount;internal int CheckpointTick,PhaseSequence,PhaseRank,SampleIndex;
        internal ulong CurrentOrdinal;internal bool HasPlan,Sampled,PlanReturned;
        internal long PlanEntries,ApplyEntries,CommandEntries;
        internal long CheckpointSequence;internal int LastTick,PlanCallback,ApplyCallback,CommandCallback;
    }
    internal struct Sample
    {internal int State;internal ulong Ordinal;internal int PhaseCount;internal bool Apply,Command;}
    private readonly RawCapturePool pool;
    private readonly UtilityBoundaryCapture.Session[] slots;
    private readonly UtilityBoundaryCapture.Session[] suppressed;
    private readonly Dictionary<(uint,uint),int> stateIndex=new(MaxStates);
    private readonly Dictionary<uint,int> profileIndex=new(MaxStates);
    private readonly Lifetime[] states=new Lifetime[MaxStates];private int stateCount;
    private readonly Sample[] samples=new Sample[MaxSamples];private int sampleCount;
    internal readonly Profile[] Profiles;
    internal readonly UtilityBoundaryScope Scope;
    internal readonly string Path,Run;
    internal readonly int SlotCapacity,BytesPerSlot;
    private readonly ManualResetEventSlim ready=new(false);
    private readonly Thread worker;private readonly AutoResetEvent signal=new(false);
    private int closing,depth,drained;private bool disabled;private long sequence,producerLoss,workerLoss,prePlanSummaries,outsideSummaries;
    private Exception? error;
    private long acceptedBytes;
    internal Action<long,JsonElement>? FullObserverOnWorker=null;
    private LrWorkerOutput? manualOutput;
    internal bool Complete=>pool.Complete&&producerLoss==0&&workerLoss==0&&error==null;
    internal LightRecorder(string path,UtilityBoundaryScope scope,Assembly assembly,bool startWorker=true,int capacity=Capacity,int bytes=2*1024*1024)
    {
        SlotCapacity=capacity;BytesPerSlot=bytes;Path=path;Run=System.IO.Path.GetFileName(path);Scope=scope;
        Profiles=assembly.GetManifestResourceNames().Where(n=>n.StartsWith("MetaBot.Persona.leash-",StringComparison.Ordinal)).Order(StringComparer.Ordinal).Select(n=>
        {using var stream=assembly.GetManifestResourceStream(n)!;using var doc=JsonDocument.Parse(stream);string raw=doc.RootElement.GetRawText();return new Profile(n["MetaBot.Persona.".Length..],Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(raw))),raw,doc.RootElement.Clone());}).ToArray();
        if(Profiles.Length==0)throw new InvalidDataException("embedded recorder profiles absent");
        ColdMetadata.Prepare(assembly);
        pool=new(capacity,bytes,UtilityBoundaryCapture.Session.TapLimit);
        slots=new UtilityBoundaryCapture.Session[capacity];for(int i=0;i<slots.Length;i++)slots[i]=new();
        suppressed=new UtilityBoundaryCapture.Session[64];for(int i=0;i<suppressed.Length;i++)suppressed[i]=new();
        worker=new Thread(Work){Name="lr-v1 pooled boundary writer",IsBackground=true};
        if(startWorker)
        {
            worker.Start();
            if(!ready.Wait(TimeSpan.FromSeconds(5))||error!=null)
            {Interlocked.Increment(ref workerLoss);Volatile.Write(ref closing,1);signal.Set();throw new IOException("lr-v1 worker/declaration not ready",error);}
        }
    }
    internal void Bind(uint actor,string resource)
    {
        int index=-1;for(int i=0;i<Profiles.Length;i++)if(Profiles[i].Resource==resource){index=i;break;}
        if(index<0||profileIndex.Count==MaxStates){Interlocked.Increment(ref producerLoss);return;}
        profileIndex[actor]=index;
    }
    internal string ProfileId(UtilityBoundaryCapture.Session session)=>Profiles[states[session.StateIndex].Profile].Hash;
    internal UtilityBoundaryCapture.Session? Enter(uint actor,uint life,int team,int lane,string phase,int tick,float now)
    {
        if(disabled||Volatile.Read(ref closing)!=0)return null;
        var parent=UtilityBoundaryCapture.Current;long seq=Interlocked.Increment(ref sequence);
        if(depth==suppressed.Length){Interlocked.Increment(ref producerLoss);disabled=true;UtilityBoundaryCapture.Current=null;return null;}
        int level=depth++;
        bool normative=false,full=false,sampled=false;ulong ordinal=0;int phaseOrdinal=0,ps=0,si=-1;
        if(!stateIndex.TryGetValue((actor,life),out si))
        {
            if(stateCount==MaxStates||!profileIndex.TryGetValue(actor,out int profile)){Interlocked.Increment(ref producerLoss);si=-1;}
            else
            {
                si=stateCount++;stateIndex.Add((actor,life),si);
                states[si]=new(){Actor=actor,Life=life,Profile=profile,Team=team,Lane=lane,Selected=Scope.Selects(team,lane),LastTick=-1,SampleIndex=-1};
            }
        }
        if(si>=0)
        {
            ref var s=ref states[si];
            if(phase=="Plan.End")s.PlanEntries++;else if(phase=="Apply.End")s.ApplyEntries++;else s.CommandEntries++;
            if(s.LastTick!=tick){s.PlanCallback=s.ApplyCallback=s.CommandCallback=0;s.LastTick=tick;}
            phaseOrdinal=phase=="Plan.End"?s.PlanCallback++:phase=="Apply.End"?s.ApplyCallback++:s.CommandCallback++;
            if(s.Selected&&phase=="Plan.End")
            {
                CloseCheckpoint(ref s);
                ordinal=s.PlanCount++;sampled=RawPlanSelector.Select(actor,life,ordinal,SamplingN,SamplingSeed);
                s.CurrentOrdinal=ordinal;s.CheckpointTick=tick;s.CheckpointSequence=seq;s.PhaseSequence=s.PhaseRank=0;s.HasPlan=true;s.PlanReturned=false;s.Sampled=sampled;s.SampleIndex=-1;
                if(sampled)
                {
                    if(sampleCount==MaxSamples){Interlocked.Increment(ref producerLoss);sampled=s.Sampled=false;}
                    else {s.SampleIndex=sampleCount;samples[sampleCount++]=new(){State=si,Ordinal=ordinal};}
                }
                normative=true;full=sampled;
            }
            else if(s.Selected&&s.HasPlan&&s.PlanReturned&&s.Sampled&&s.CheckpointTick==tick)
            {
                ordinal=s.CurrentOrdinal;sampled=true;int rank=phase=="Apply.End"?1:2;
                if(rank<s.PhaseRank||(s.PhaseSequence==0&&rank!=1))Interlocked.Increment(ref producerLoss);
                s.PhaseRank=Math.Max(s.PhaseRank,rank);ps=++s.PhaseSequence;
                ref var ledger=ref samples[s.SampleIndex];ledger.PhaseCount++;ledger.Apply|=rank==1;ledger.Command|=rank==2;
                normative=full=true;
            }
            else if(s.Selected)Interlocked.Increment(ref prePlanSummaries);
            else Interlocked.Increment(ref outsideSummaries);
        }
        RawLease lease=default;bool rented=normative&&pool.TryRent(out lease);
        if(normative&&!rented)Interlocked.Increment(ref producerLoss);
        var session=rented?slots[lease.Index]:suppressed[level];
        session.Reset(in lease,full&&rented,phase,seq,phaseOrdinal);
        session.Parent=parent;session.Normative=normative&&rented;session.Sampled=sampled;session.StateIndex=si;
        session.Actor=actor;session.Life=life;session.Tick=tick;session.Time=now;session.PlanOrdinal=ordinal;session.PhaseSequence=ps;
        UtilityBoundaryCapture.Current=session;return session;
    }
    internal void Leave(UtilityBoundaryCapture.Session session,ulong decision,int activity,MetaBot.Decision.Activities.LeashCommand intent)
    {
        if(session.Emitted)return;session.Emitted=true;
        if(!ReferenceEquals(UtilityBoundaryCapture.Current,session)||depth<=0)Interlocked.Increment(ref producerLoss);
        UtilityBoundaryCapture.Current=disabled?null:session.Parent;session.Parent=null;depth=Math.Max(0,depth-1);
        if(session.StateIndex>=0&&session.Phase=="Plan.End")states[session.StateIndex].PlanReturned=true;
        session.Decision=decision;session.ChosenActivity=activity;session.SummaryCommand=intent;session.Detach();
        if(session.Normative)
        {if(!pool.Submit(in session.Lease))Interlocked.Increment(ref producerLoss);signal.Set();}
    }
    private void CloseCheckpoint(ref Lifetime s)
    {
        if(s.SampleIndex>=0)
        {ref var sample=ref samples[s.SampleIndex];if(!sample.Apply||!sample.Command||sample.PhaseCount<2)Interlocked.Increment(ref producerLoss);}
        s.HasPlan=false;s.SampleIndex=-1;
    }
    internal bool Drain()
    {
        if(Volatile.Read(ref drained)!=0)return Complete;
        if(Volatile.Read(ref closing)==0)
        {for(int i=0;i<stateCount;i++)CloseCheckpoint(ref states[i]);Volatile.Write(ref closing,1);signal.Set();}
        if((worker.ThreadState&System.Threading.ThreadState.Unstarted)!=0)PumpOnWorker();
        else if(!worker.Join(TimeSpan.FromSeconds(30))){Interlocked.Increment(ref workerLoss);return false;}
        Volatile.Write(ref drained,1);return Complete;
    }
    // Offline caller may synchronously consume a lease on a dedicated simulated
    // worker between allocation-measurement windows; never called by a host tap.
    internal void InitializeOnWorker(){manualOutput??=new LrWorkerOutput(this,Path);ready.Set();}
    internal void PumpOnWorker(bool seal=true)
    {
        InitializeOnWorker();var output=manualOutput??throw new InvalidOperationException("manual worker output absent");
        while(pool.TryBeginSerialization(out var lease))WriteOne(output,in lease);
        if(seal){output.Seal();output.Dispose();manualOutput=null;}
    }
    private void Work()
    {
        try
        {
            using var output=new LrWorkerOutput(this,Path);ready.Set();
            while(true)
            {
                while(pool.TryBeginSerialization(out var lease))WriteOne(output,in lease);
                if(Volatile.Read(ref closing)!=0)break;
                signal.WaitOne(100);
            }
            output.Seal();
        }
        catch(Exception ex)
        {error=ex;ready.Set();Interlocked.Increment(ref workerLoss);while(pool.TryBeginSerialization(out var lease))pool.CompleteSerialization(in lease,false);}
    }
    private void WriteOne(LrWorkerOutput output,in RawLease lease)
    {
        bool success=false;
        try
        {
            var session=slots[lease.Index];if(pool.IsIncomplete(in lease))throw new InvalidDataException("incomplete raw capture: "+session.FailureOnWorker()+";unprepared="+TypedSnapshotCodec.UnpreparedTypes);
            long bytes=output.Write(session);acceptedBytes+=bytes;
            if(acceptedBytes>4L*1024*1024*1024)throw new IOException("declared4GiB recorder cap");
            success=true;
        }
        catch(Exception ex){error??=ex;output.Invalidate(slots[lease.Index].Actor,slots[lease.Index].Life);Interlocked.Increment(ref workerLoss);}
        finally{pool.CompleteSerialization(in lease,success);}
    }
    internal object ManifestOnWorker()=>new{schema="utility-boundary-lr-manifest-v1",run=Run,contractSHA256=Contract,
        complete=Complete,@sealed=Volatile.Read(ref closing)!=0,selector=new{algorithm=RawPlanSelector.Algorithm,n=SamplingN,seedHex=SamplingSeed.ToString("x16",CultureInfo.InvariantCulture)},
        phaseOrder=new[]{"Plan.End","Apply.End","ApplyNativeInput.End"},lifetimes=Enumerable.Range(0,stateCount).Where(i=>states[i].Selected).Select(i=>new{actor=states[i].Actor,life=states[i].Life,profileId=Profiles[states[i].Profile].Hash,planCount=states[i].PlanCount,
            sampledPhaseCounts=samples.Take(sampleCount).Where(x=>x.State==i).Select(x=>new{planOrdinal=x.Ordinal,phaseCount=x.PhaseCount}).ToArray()}).ToArray()};
    internal object ReceiptOnWorker()=>new{schema="utility-boundary-lr-worker-v1",complete=Complete,entered=sequence,pool.Rents,pool.Accepted,pool.Written,pool.PoolEmpty,pool.LostAccepted,pool.LeaseViolations,pool.IncompleteRecords,pool.QueueMaximum,
        producerLoss,workerLoss,prePlanSummaries,outsideSummaries,
        perLifetime=states.Take(stateCount).Select(s=>new{actor=s.Actor,life=s.Life,selected=s.Selected,s.PlanEntries,s.ApplyEntries,s.CommandEntries,coverage=s.Selected?"sampled checkpoints only":"UNCOVERED outside declared scope"}).ToArray(),acceptedBytes,error=error?.GetType().Name,message=error?.Message,
        poolCapacity=SlotCapacity,rawBytesPerSlot=BytesPerSlot,tapCapacity=UtilityBoundaryCapture.Session.TapLimit,auxiliaryCoverage="outside-scope/pre-Plan callback counts only; UNCOVERED",transport="dedicated preallocated raw lease ring; worker-only serialization"};
}
