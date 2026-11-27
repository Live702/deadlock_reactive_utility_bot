using System.Numerics;
using System.Runtime.CompilerServices;
using MetaBot.Model.BoundaryRaw;

namespace MetaBot.Model;

internal static partial class UtilityBoundaryCapture
{
    // Reused producer session per leased slot. No SDK reference escapes Submit:
    // the identity map is cleared before ownership passes to the worker.
    internal sealed class Session
    {
        internal const int ElementLimit=32_768,TapLimit=16_384;
        internal RawLease Lease;
        internal Session? Parent;
        internal string Phase="Plan.End";
        internal long CaptureSequence;
        internal int Ordinal,Tick,PhaseSequence,StateIndex;
        internal float Time;
        internal uint Actor,Life;
        internal ulong Decision,PlanOrdinal;
        internal bool HostEnded;
        internal MetaBot.Decision.Activities.LeashCommand SummaryCommand;
        internal bool Emitted,IsRecording,TapsClosed,Normative,Sampled;
        internal int TapPause,TapCount;
        internal int ChosenActivity;
        private bool incomplete;
        private readonly Dictionary<object,int> references=new(4096,ReferenceEqualityComparer.Instance);
        private readonly HashSet<ushort> inputNames=new(256);
        private readonly string?[] reasons=new string?[32];private int reasonCount;
        private readonly NavAnswer[] nav=new NavAnswer[256];private int navCount;
        private bool pendingNav,weaponBefore,weaponAfter,weaponEnded;
        private float navMaximum;private int navHull;private Vector3 navQuery;
        private uint weaponSeen,weaponTrue;
        internal bool TapsActive=>IsRecording&&!TapsClosed&&TapPause==0;
        internal bool Complete=>!incomplete;
        internal void Reset(in RawLease lease,bool recording,string phase,long sequence,int ordinal)
        {
            Lease=lease;IsRecording=recording;Phase=phase;CaptureSequence=sequence;Ordinal=ordinal;
            HostEnded=Emitted=TapsClosed=incomplete=Normative=Sampled=false;TapPause=TapCount=reasonCount=navCount=0;pendingNav=weaponEnded=false;weaponSeen=weaponTrue=0;
            references.Clear();inputNames.Clear();Array.Clear(reasons);Parent=null;
        }
        internal void Add<T>(string name,T value)
        {
            if(!IsRecording)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||!inputNames.Add(id)){Missing("unknown or duplicate input");return;}
            if(!Lease.Pool.BeginTyped(in Lease,id,RawValue<T>.TypeId)||!RawValue<T>.Write(in Lease,0,value))Missing("raw input capacity/layout");
        }
        internal void Add(string name,object? nullOnly)
        {if(nullOnly!=null){Missing("untyped input");return;}Null(name);}

        internal void Null(string name)
        {
            if(!IsRecording)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||!inputNames.Add(id)||!Lease.Pool.BeginTyped(in Lease,id,0)||!Lease.Pool.EmptyToken(in Lease,0,RawKind.Null))Missing("raw null input");
        }
        internal bool Contains(string name)=>inputNames.Contains(TypedSnapshotCodec.Name(name));
        internal void BeginFields(string name)
        {
            if(!IsRecording)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||!inputNames.Add(id)||!Lease.Pool.BeginTyped(in Lease,id,0)||!Lease.Pool.BeginObject(in Lease,0,0))Missing("raw group");
        }
        internal void Field<T>(string name,T value)
        {
            if(!IsRecording)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||!Lease.Pool.BeginTyped(in Lease,id,RawValue<T>.TypeId)||!RawValue<T>.Write(in Lease,0,value))Missing("raw field");
        }
        internal void SpanField<T>(string name,ReadOnlySpan<T> value)
        {
            if(!IsRecording)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||!Lease.Pool.BeginTyped(in Lease,id,RawValue<T[]>.TypeId)||!TypedSnapshotCodec.WriteSpan(in Lease,0,value))Missing("raw span");
        }
        internal void EndFields(){if(IsRecording&&!Lease.Pool.EmptyToken(in Lease,0,RawKind.ObjectEnd))Missing("raw group end");}
        internal void BeginFieldsArray(string name,int count)
        {if(!IsRecording)return;Lease.Pool.BeginTyped(in Lease,TypedSnapshotCodec.Name(name),0);Lease.Pool.BeginArray(in Lease,0,count);}
        internal void BeginArrayFields(){if(IsRecording)Lease.Pool.BeginObject(in Lease,0,0);}
        internal void EndFieldsArray(){if(IsRecording)Lease.Pool.EmptyToken(in Lease,0,RawKind.ArrayEnd);}
        internal void AddTap<T>(string name,T value)=>WriteTap(name,0,value);
        internal void AddEntityTap<T>(string name,int reference,T value)=>WriteTap(name,reference,value);
        private void WriteTap<T>(string name,int reference,T value)
        {
            if(!TapsActive)return;ushort id=TypedSnapshotCodec.Name(name);
            if(id==0||TapCount>=TapLimit){Missing("unknown tap or tap limit");return;}
            int at=Lease.Pool.ProducerLength(in Lease);
            if(!Lease.Pool.BeginTyped(in Lease,id,RawValue<T>.TypeId,true)||!RawValue<T>.Write(in Lease,0,value)
                ||!Lease.Pool.Tap(in Lease,id,reference,RawKind.TypedTap,(ulong)at))Missing("raw tap capacity/layout");
            TapCount++;
        }
        internal int ReferenceId(object value)
        {
            if(references.TryGetValue(value,out int id))return id;
            if(references.Count==4096){Missing("native reference bound");return -1;}
            id=references.Count+1;references.Add(value,id);return id;
        }
        internal void Inventory<T>(int category,IReadOnlyList<T> values) where T:class
        {
            if(!TapsActive)return;
            if(values.Count>4096){Missing("native inventory identity bound");return;}
            ushort id=TypedSnapshotCodec.Name("native-inventory");int at=Lease.Pool.ProducerLength(in Lease);
            Lease.Pool.BeginTyped(in Lease,id,0,true);Lease.Pool.BeginObject(in Lease,0,0);
            Field("category",category);
            Lease.Pool.BeginTyped(in Lease,TypedSnapshotCodec.Name("references"),RawValue<int[]>.TypeId);
            Lease.Pool.BeginObject(in Lease,0,RawValue<int[]>.TypeId);Lease.Pool.UInt32(in Lease,0,(uint)values.Count);Lease.Pool.BeginArray(in Lease,0,values.Count);
            for(int i=0;i<values.Count;i++)RawValue<int>.Write(in Lease,0,ReferenceId(values[i]));
            Lease.Pool.EmptyToken(in Lease,0,RawKind.ArrayEnd);Lease.Pool.EmptyToken(in Lease,0,RawKind.ObjectEnd);
            Field("producerOnly",true);Field("policyInput",false);EndFields();
            Lease.Pool.Tap(in Lease,id,0,RawKind.TypedTap,(ulong)at);TapCount++;
        }
        internal void StartNavQuery(float maximum,int hull,Vector3 query)
        {if(!IsRecording)return;if(pendingNav)Missing("unpaired nav query");pendingNav=true;navMaximum=maximum;navHull=hull;navQuery=query;}
        internal void EndNavQuery(Vector3? result)
        {
            if(!IsRecording)return;
            if(!pendingNav||navCount==nav.Length){Missing("unpaired or excessive nav query");return;}
            pendingNav=false;nav[navCount++]=new(navMaximum,navHull,navQuery,result);
        }
        private static int WeaponIndex(string step)=>step switch
        {"AbilityComponent"=>0,"Primary"=>1,"PrimaryValid"=>2,"PrimarySchema"=>3,"VData"=>4,"MapScanEntered"=>5,"MapEntryFound"=>6,"MapScanCompleted"=>7,_=>-1};
        private static readonly string[] WeaponNames=["AbilityComponent","Primary","PrimaryValid","PrimarySchema","VData","MapScanEntered","MapEntryFound","MapScanCompleted"];
        internal void BeginWeaponBinding(bool bound){if(!IsRecording)return;weaponBefore=bound;weaponSeen=weaponTrue=0;}
        internal void WeaponStep(string step,bool value){if(!IsRecording)return;int bit=WeaponIndex(step);if(bit<0){Missing("unknown weapon step");return;}weaponSeen|=1u<<bit;if(value)weaponTrue|=1u<<bit;else weaponTrue&=~(1u<<bit);}
        internal void EndWeaponBinding(bool bound){if(IsRecording){weaponAfter=bound;weaponEnded=true;}}
        internal void Missing(string reason)
        {incomplete=true;if(reasonCount<reasons.Length)reasons[reasonCount++]=reason;if(IsRecording)Lease.Pool.MarkIncomplete(in Lease);}
        internal void Require(params ReadOnlySpan<string> names)
        {if(!IsRecording)return;foreach(string name in names)if(!Contains(name)&&name!="ownWeaponBind")Missing("required input absent");if(names.Contains("ownWeaponBind")&&!weaponEnded)Missing("weapon binding absent");}
        internal void Detach()=>references.Clear();
        internal string FailureOnWorker()=>string.Join(";",reasons.Take(reasonCount));
        internal Packet RestoreOnWorker()
        {
            var worker=new WorkerSession(Phase,CaptureSequence,Ordinal);var reader=new TypedSnapshotCodec.Reader(Lease.Pool.Values(in Lease));var taps=Lease.Pool.Taps(in Lease);int tap=0;
            while(!reader.Done)
            {
                var entry=reader.ReadEntry();string name=TypedSnapshotCodec.Name(entry.Name);
                if(!entry.Tap)worker.Add(name,entry.Value);
                else
                {
                    if(tap>=taps.Length||taps[tap].Name!=entry.Name)throw new InvalidDataException("raw tap order");
                    int reference=taps[tap++].Reference;
                    if(reference!=0)worker.AddEntityTap(name,reference,entry.Value);else worker.AddTap(name,entry.Value);
                }
            }
            if(tap!=TapCount)throw new InvalidDataException("raw tap count");
            if(weaponEnded)
            {
                worker.BeginWeaponBinding(weaponBefore);
                for(int i=0;i<WeaponNames.Length;i++)if((weaponSeen&(1u<<i))!=0)worker.WeaponStep(WeaponNames[i],(weaponTrue&(1u<<i))!=0);
                worker.EndWeaponBinding(weaponAfter);
            }
            for(int i=0;i<navCount;i++){var n=nav[i];worker.StartNavQuery(n.Maximum,n.Hull,n.Query);worker.EndNavQuery(n.Result);}
            if(pendingNav)worker.Missing("native nav query had no answer");
            if(incomplete)for(int i=0;i<reasonCount;i++)worker.Missing(reasons[i]!);
            return worker.Finish(Actor,Life,Decision,Tick,Time,workerSnapshot:true);
        }
        private readonly record struct NavAnswer(float Maximum,int Hull,Vector3 Query,Vector3? Result);
    }
}
