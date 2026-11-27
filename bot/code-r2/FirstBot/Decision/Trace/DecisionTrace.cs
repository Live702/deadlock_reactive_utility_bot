using System.Buffers.Binary;
using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Trace;
public enum TraceRowType : byte { Context=1, Begin=2, Candidate=3, End=4, Shot=5, Damage=6, Death=7, Fault=8, Parameter=9, Terms=10 }
public readonly record struct TraceHeader(TraceRowType Type,ulong Decision,ulong Belief,int Tick,uint Actor,uint Controller,uint Life,uint ActionEpoch,
    float GameTime,uint ElapsedMs,uint Target,ushort Kind,ushort Candidate,ushort Total,ushort Recorded,ushort Selected,ushort Reason,
    uint Valid,uint Approximate,float Score,float LogProbability,Vector3 Goal,float Param0,float Param1,uint Profile,uint TimeAnchor,uint Flags);
public static class DecisionRowCodec
{
    public const int Size=256;
    public static void Write(Span<byte> destination,in TraceHeader h,ulong sequence,ReadOnlySpan<float> features)
    {
        if(destination.Length<Size||features.Length>32)throw new ArgumentException("Invalid fixed decision row buffer");destination=destination[..Size];destination.Clear();
        BinaryPrimitives.WriteUInt32LittleEndian(destination,0x354e4454);BinaryPrimitives.WriteUInt16LittleEndian(destination[4..],1);destination[6]=(byte)h.Type;
        U64(destination,8,sequence);U64(destination,16,h.Decision);U64(destination,24,h.Belief);U32(destination,32,(uint)h.Tick);U32(destination,36,h.Actor);
        U32(destination,40,h.Controller);U32(destination,44,h.Life);U32(destination,48,h.ActionEpoch);U32(destination,52,1);F32(destination,56,h.GameTime);U32(destination,60,h.ElapsedMs);
        U32(destination,64,h.Target);U16(destination,68,h.Kind);U16(destination,70,h.Candidate);U16(destination,72,h.Total);U16(destination,74,h.Recorded);U16(destination,76,h.Selected);U16(destination,78,h.Reason);
        uint supplied=features.Length==32?uint.MaxValue:(1u<<features.Length)-1;
        uint mask=h.Valid&supplied;
        for(int i=0;i<features.Length;i++){float value=features[i];if(!float.IsFinite(value)){mask&=~(1u<<i);value=0;}F32(destination,128+i*4,value);}
        U32(destination,80,mask);U32(destination,84,h.Approximate&mask);F32(destination,88,h.Score);F32(destination,92,h.LogProbability);
        F32(destination,96,h.Goal.X);F32(destination,100,h.Goal.Y);F32(destination,104,h.Goal.Z);F32(destination,108,h.Param0);F32(destination,112,h.Param1);
        U32(destination,116,h.Profile);U32(destination,120,h.TimeAnchor);U32(destination,124,h.Flags);
    }
    private static void U16(Span<byte> b,int at,ushort x)=>BinaryPrimitives.WriteUInt16LittleEndian(b[at..],x);
    private static void U32(Span<byte> b,int at,uint x)=>BinaryPrimitives.WriteUInt32LittleEndian(b[at..],x);
    private static void U64(Span<byte> b,int at,ulong x)=>BinaryPrimitives.WriteUInt64LittleEndian(b[at..],x);
    private static void F32(Span<byte> b,int at,float x)=>BinaryPrimitives.WriteSingleLittleEndian(b[at..],float.IsFinite(x)?x:0);
}
public sealed class TraceBuffer
{
    public const int Rows=64;internal readonly byte[] Bytes=new byte[Rows*DecisionRowCodec.Size];internal int Count;private int owned;
    // EndFrame flushes partial packets at 64 Hz. Retained 6871 journals show a 1.132 s
    // worker completion stall: 16 leases cover only 0.25 s, irrespective of row capacity.
    // Two seconds of preallocated packet headroom; wire format and loss policy unchanged.
    private static readonly TraceBuffer[] Pool=Enumerable.Range(0,128).Select(_=>new TraceBuffer()).ToArray();
    public static TraceBuffer? TryRent(){foreach(var b in Pool)if(Interlocked.CompareExchange(ref b.owned,1,0)==0){b.Count=0;return b;}return null;}
    public void Release()=>Volatile.Write(ref owned,0);
}
public readonly record struct DecisionTracePacket(TraceBuffer Buffer)
{
    public (string Line,string Marker) FormatOnWorker()
    {
        try{return (JsonSerializer.Serialize(new{kind="decision-batch",schema="n5-decision256-v1",rows=Buffer.Count,
            encoding="binary256-base64",payload=Convert.ToBase64String(Buffer.Bytes,0,Buffer.Count*DecisionRowCodec.Size)}),"N5_DECISION_TRACE rows="+Buffer.Count);}
        finally{Buffer.Release();}
    }
}
public interface ITraceBatchSink { bool TrySend(in DecisionTracePacket packet); } // sink consumes ownership even on rejection
public enum TraceLoss : byte { RowCap, PoolEmpty, QueueRejected, SinkFault }
public readonly record struct TraceCounters(ulong Attempted,ulong Queued,long RowCap,long PoolEmpty,long QueueRejected,long SinkFault);
public sealed class DecisionTraceWriter(ITraceBatchSink sink)
{
    private TraceBuffer? buffer;private int tick=int.MinValue,used;private ulong attempted,queued;private readonly long[] losses=new long[4];
    public TraceCounters Counters=>new(attempted,queued,losses[0],losses[1],losses[2],losses[3]);
    public bool Append(in TraceHeader header,ReadOnlySpan<float> features)
    {
        ulong sequence=++attempted;if(tick!=header.Tick){tick=header.Tick;used=0;}
        if(used>=TraceBuffer.Rows){losses[(int)TraceLoss.RowCap]++;return false;}
        if(buffer==null&&(buffer=TraceBuffer.TryRent())==null){losses[(int)TraceLoss.PoolEmpty]++;return false;}
        if(features.Length>32){losses[(int)TraceLoss.RowCap]++;return false;}
        DecisionRowCodec.Write(buffer.Bytes.AsSpan(buffer.Count*DecisionRowCodec.Size,DecisionRowCodec.Size),in header,sequence,features);buffer.Count++;used++;
        if(buffer.Count==TraceBuffer.Rows)Flush();return true;
    }
    public void Flush()
    {
        if(buffer==null)return;var pending=buffer;buffer=null;var packet=new DecisionTracePacket(pending);int count=pending.Count;
        try{if(sink.TrySend(in packet))queued+=(ulong)count;else losses[(int)TraceLoss.QueueRejected]+=count;}
        catch{pending.Release();losses[(int)TraceLoss.SinkFault]+=count;}
    }
}
