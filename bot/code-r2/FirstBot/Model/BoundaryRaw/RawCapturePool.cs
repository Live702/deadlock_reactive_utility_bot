using System.Buffers.Binary;
using System.Numerics;

namespace MetaBot.Model.BoundaryRaw;

// Preallocated producer/worker handoff. A slot remains leased until its typed
// snapshot has been reconstructed and serialized by the consumer.
internal enum RawKind:byte { Null,Boolean,UInt32,UInt64,Float32,Float64,Vector3,Text,Bytes,ObjectStart,ObjectEnd,ArrayStart,ArrayEnd,TypedValue,TypedTap }
internal readonly record struct RawTap(int Sequence,ushort Name,int Reference,RawKind Kind,ulong X,ulong Y,ulong Z);
internal readonly record struct RawLease(RawCapturePool Pool,int Index,long Generation);

internal sealed class RawCapturePool
{
    private sealed class Frame(int bytes,int taps)
    {
        internal readonly byte[] Data=new byte[bytes];
        internal readonly RawTap[] Taps=new RawTap[taps];
        internal long Generation;
        internal int State,Length,TapCount;
        internal bool Incomplete;
    }
    private SpinLock gate=new(false);
    private readonly Frame[] frames;
    private readonly int[] free;
    private readonly RawLease[] queue;
    private int freeCount,head,tail,queued;
    internal long Rents,PoolEmpty,Accepted,Written,LostAccepted,LeaseViolations,IncompleteRecords;
    internal int QueueMaximum;
    internal RawCapturePool(int capacity,int byteCapacity,int tapCapacity)
    {
        if(capacity<=0||byteCapacity<=0||tapCapacity<=0)throw new ArgumentOutOfRangeException(nameof(capacity));
        frames=new Frame[capacity];free=new int[capacity];queue=new RawLease[capacity];
        for(int i=0;i<capacity;i++){frames[i]=new(byteCapacity,tapCapacity);free[i]=i;}
        freeCount=capacity;
    }
    internal bool TryRent(out RawLease lease)
    {
        bool taken=false;
        try
        {
            gate.Enter(ref taken);
            Rents++;
            if(freeCount==0){PoolEmpty++;lease=default;return false;}
            int index=free[--freeCount];var frame=frames[index];
            if(frame.Generation==long.MaxValue){LeaseViolations++;lease=default;return false;}
            frame.Generation++;frame.State=1;frame.Length=frame.TapCount=0;frame.Incomplete=false;
            lease=new(this,index,frame.Generation);return true;
        }
        finally{if(taken)gate.Exit();}
    }
    private bool Matches(in RawLease lease,int state)
        =>ReferenceEquals(lease.Pool,this)&&(uint)lease.Index<(uint)frames.Length
            &&frames[lease.Index].Generation==lease.Generation&&frames[lease.Index].State==state;
    internal bool ReturnProducer(in RawLease lease)
    {
        bool taken=false;
        try
        {
            gate.Enter(ref taken);
            if(!Matches(in lease,1)){LeaseViolations++;return false;}
            frames[lease.Index].State=0;free[freeCount++]=lease.Index;return true;
        }
        finally{if(taken)gate.Exit();}
    }
    internal bool Submit(in RawLease lease)
    {
        bool taken=false;
        try
        {
            gate.Enter(ref taken);
            if(!Matches(in lease,1)){LeaseViolations++;return false;}
            frames[lease.Index].State=2;queue[tail]=lease;tail=(tail+1)%queue.Length;
            queued++;Accepted++;QueueMaximum=Math.Max(QueueMaximum,queued);return true;
        }
        finally{if(taken)gate.Exit();}
    }
    internal bool TryBeginSerialization(out RawLease lease)
    {
        bool taken=false;
        try
        {
            gate.Enter(ref taken);
            if(queued==0){lease=default;return false;}
            lease=queue[head];queue[head]=default;head=(head+1)%queue.Length;queued--;
            if(!Matches(in lease,2)){LeaseViolations++;lease=default;return false;}
            frames[lease.Index].State=3;return true;
        }
        finally{if(taken)gate.Exit();}
    }
    internal bool CompleteSerialization(in RawLease lease,bool serialized)
    {
        bool taken=false;
        try
        {
            gate.Enter(ref taken);
            if(!Matches(in lease,3)){LeaseViolations++;return false;}
            var frame=frames[lease.Index];
            if(serialized)Written++;else LostAccepted++;
            if(frame.Incomplete)IncompleteRecords++;
            frame.State=0;free[freeCount++]=lease.Index;return true;
        }
        finally{if(taken)gate.Exit();}
    }
    internal bool Complete=>Accepted==Written&&LostAccepted==0&&PoolEmpty==0&&LeaseViolations==0&&IncompleteRecords==0&&freeCount==frames.Length;
    // Generated producers write one complete typed value at a time. This span
    // never escapes the synchronous call; queued/serializing leases reject writes.
    private Span<byte> Append(in RawLease lease,ushort field,RawKind kind,int length)
    {
        if(!Matches(in lease,1)){Interlocked.Increment(ref LeaseViolations);return default;}
        var frame=frames[lease.Index];
        if(length<0||length>frame.Data.Length-frame.Length-7){frame.Incomplete=true;return default;}
        int at=frame.Length;frame.Length+=7+length;
        var header=frame.Data.AsSpan(at,7);BinaryPrimitives.WriteUInt16LittleEndian(header,field);
        header[2]=(byte)kind;BinaryPrimitives.WriteInt32LittleEndian(header[3..],length);
        return frame.Data.AsSpan(at+7,length);
    }
    internal bool UInt32(in RawLease lease,ushort field,uint value)
    {var span=Append(in lease,field,RawKind.UInt32,4);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt32LittleEndian(span,value);return true;}
    internal bool Boolean(in RawLease lease,ushort field,bool value)
    {var span=Append(in lease,field,RawKind.Boolean,1);if(span.IsEmpty)return false;span[0]=value?(byte)1:(byte)0;return true;}
    internal bool UInt64(in RawLease lease,ushort field,ulong value)
    {var span=Append(in lease,field,RawKind.UInt64,8);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt64LittleEndian(span,value);return true;}
    internal bool Float32(in RawLease lease,ushort field,float value)
    {var span=Append(in lease,field,RawKind.Float32,4);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt32LittleEndian(span,BitConverter.SingleToUInt32Bits(value));return true;}
    internal bool Float64(in RawLease lease,ushort field,double value)
    {var span=Append(in lease,field,RawKind.Float64,8);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt64LittleEndian(span,BitConverter.DoubleToUInt64Bits(value));return true;}
    internal bool Vector(in RawLease lease,ushort field,in Vector3 value)
    {
        var span=Append(in lease,field,RawKind.Vector3,12);if(span.IsEmpty)return false;
        BinaryPrimitives.WriteUInt32LittleEndian(span,BitConverter.SingleToUInt32Bits(value.X));
        BinaryPrimitives.WriteUInt32LittleEndian(span[4..],BitConverter.SingleToUInt32Bits(value.Y));
        BinaryPrimitives.WriteUInt32LittleEndian(span[8..],BitConverter.SingleToUInt32Bits(value.Z));return true;
    }
    internal bool Text(in RawLease lease,ushort field,ReadOnlySpan<char> value)
    {
        if(value.Length>int.MaxValue/2)return false;
        int before=Matches(in lease,1)?frames[lease.Index].Length:-1;
        var span=Append(in lease,field,RawKind.Text,value.Length*2);
        if(value.Length>0&&span.IsEmpty)return false;
        if(before<0||frames[lease.Index].Length!=before+7+value.Length*2)return false;
        for(int i=0;i<value.Length;i++)BinaryPrimitives.WriteUInt16LittleEndian(span[(i*2)..],value[i]);return true;
    }
    internal bool BeginObject(in RawLease lease,ushort field,uint typeId)
    {var span=Append(in lease,field,RawKind.ObjectStart,4);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt32LittleEndian(span,typeId);return true;}
    internal bool BeginTyped(in RawLease lease,ushort field,uint typeId,bool tap=false)
    {var span=Append(in lease,field,tap?RawKind.TypedTap:RawKind.TypedValue,4);if(span.IsEmpty)return false;BinaryPrimitives.WriteUInt32LittleEndian(span,typeId);return true;}
    internal int ProducerLength(in RawLease lease)=>Matches(in lease,1)?frames[lease.Index].Length:-1;
    internal bool IsIncomplete(in RawLease lease)=>!Matches(in lease,3)||frames[lease.Index].Incomplete;
    internal bool BeginArray(in RawLease lease,ushort field,int count)
    {
        if(count<0)return MarkIncomplete(in lease);
        var span=Append(in lease,field,RawKind.ArrayStart,4);if(span.IsEmpty)return false;BinaryPrimitives.WriteInt32LittleEndian(span,count);return true;
    }
    internal bool EmptyToken(in RawLease lease,ushort field,RawKind kind)
    {
        int before=Matches(in lease,1)?frames[lease.Index].Length:-1;
        Append(in lease,field,kind,0);
        return before>=0&&frames[lease.Index].Length==before+7;
    }
    internal bool MarkIncomplete(in RawLease lease)
    {
        if(!Matches(in lease,1)){Interlocked.Increment(ref LeaseViolations);return false;}
        frames[lease.Index].Incomplete=true;return false;
    }
    internal bool Bytes(in RawLease lease,ushort field,ReadOnlySpan<byte> value)
    {
        int before=Matches(in lease,1)?frames[lease.Index].Length:-1;
        var span=Append(in lease,field,RawKind.Bytes,value.Length);
        if(value.Length>0&&span.IsEmpty)return false;
        if(before<0||frames[lease.Index].Length!=before+7+value.Length)return false;
        value.CopyTo(span);return true;
    }
    internal bool Tap(in RawLease lease,ushort name,int reference,RawKind kind,ulong x,ulong y=0,ulong z=0)
    {
        if(!Matches(in lease,1)){Interlocked.Increment(ref LeaseViolations);return false;}
        var frame=frames[lease.Index];
        if(frame.TapCount==frame.Taps.Length){frame.Incomplete=true;return false;}
        int sequence=frame.TapCount++;frame.Taps[sequence]=new(sequence,name,reference,kind,x,y,z);return true;
    }
    internal ReadOnlySpan<byte> Values(in RawLease lease)
    {
        if(!Matches(in lease,3))throw new InvalidOperationException("not a current serialization lease");
        return frames[lease.Index].Data.AsSpan(0,frames[lease.Index].Length);
    }
    internal ReadOnlySpan<RawTap> Taps(in RawLease lease)
    {
        if(!Matches(in lease,3))throw new InvalidOperationException("not a current serialization lease");
        return frames[lease.Index].Taps.AsSpan(0,frames[lease.Index].TapCount);
    }
}
