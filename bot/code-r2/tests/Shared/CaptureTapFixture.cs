using System.Reflection;
using MetaBot.Model;
using MetaBot.Model.BoundaryRaw;

// Offline adapter for tests of the actual pooled tap path. Cold metadata is
// prepared before attachment; decoding is worker-side and outside producer work.
internal sealed class CaptureTapFixture
{
    private readonly RawCapturePool pool=new(1,2*1024*1024,16384);
    private readonly UtilityBoundaryCapture.Session raw=new();
    internal CaptureTapFixture()
    {
        ColdMetadata.Prepare(Assembly.GetExecutingAssembly());
        if(!pool.TryRent(out var lease))throw new InvalidDataException("test rent");
        raw.Reset(in lease,true,"Plan.End",1,0);
    }
    public static implicit operator UtilityBoundaryCapture.Session(CaptureTapFixture value)=>value.raw;
    internal int TapCount=>raw.TapCount;
    internal bool TapsClosed {get=>raw.TapsClosed;set=>raw.TapsClosed=value;}
    internal UtilityBoundaryCapture.Packet Finish(uint actor,uint life,ulong decision,int tick,float time)
    {
        raw.Actor=actor;raw.Life=life;raw.Decision=decision;raw.Tick=tick;raw.Time=time;raw.Detach();
        if(!pool.Submit(in raw.Lease)||!pool.TryBeginSerialization(out _))throw new InvalidDataException("test transfer");
        var packet=raw.RestoreOnWorker();pool.CompleteSerialization(in raw.Lease,true);return packet;
    }
}
