namespace MetaBot.Model.BoundaryRaw;

internal struct RawTapGate(RawLease lease)
{
    private int depth;
    private bool closed;
    internal void Pause()=>depth++;
    internal void Resume(){if(depth>0)depth--;}
    internal void Close()=>closed=true;
    internal bool Add(ushort name,int reference,RawKind kind,ulong x,ulong y=0,ulong z=0)
        =>closed||depth>0||lease.Pool.Tap(in lease,name,reference,kind,x,y,z);
}
