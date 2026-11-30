using System.Numerics;
namespace Bot.Utility.ValveReplica;
// The front writer's ground drop (native 0xc661b0 via wrapper 0xc66170; n8 2026.11.30-09.29 spec, static read): the raised front point (z already +128) is traced from z+8
// straight down by Depth; a hit (fraction below 1.0) returns the hit point, a miss returns the raised point unchanged. PURE: the trace itself is the host's.
// Unknown (n8): the mask meaning (0x3011), the depth the front's own call passes (2000 is the wrapper default), and the entity the native call ignores.
public static class ValveGroundDrop
{
    public const float StartRaise=8f,Depth=2000f;
    public readonly record struct Hit(float Fraction,Vector3 End){public bool StartInSolid{get;init;}}
    // Diagnostics of one drop. Fraction/StartInSolid/EndZ are null when the trace did not run.
    public readonly record struct Result(Vector3 Point,float StartZ,float? Fraction,bool? StartInSolid,float? EndZ,bool RaisedKept);
    // trace(start,end) returns null when the trace did not run; that is a miss.
    public static Vector3 Drop(Vector3 raised,Func<Vector3,Vector3,Hit?> trace)=>Detail(raised,trace).Point;
    public static Result Detail(Vector3 raised,Func<Vector3,Vector3,Hit?> trace,bool solidIsHit=false)
    {
        var start=new Vector3(raised.X,raised.Y,raised.Z+StartRaise);
        var end=new Vector3(raised.X,raised.Y,start.Z-Depth);
        if(trace(start,end) is not{} h)return new(raised,start.Z,null,null,null,true);
        // solidIsHit (candidate B): a start-in-solid trace reads fraction 0 natively, so it is a hit at the start point.
        if(solidIsHit&&h.StartInSolid)return new(start,start.Z,h.Fraction,true,start.Z,false);
        bool hit=h.Fraction<1f&&float.IsFinite(h.End.X)&&float.IsFinite(h.End.Y)&&float.IsFinite(h.End.Z);
        return new(hit?h.End:raised,start.Z,h.Fraction,h.StartInSolid,h.End.Z,!hit);
    }
}
