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
    public readonly record struct Result(Vector3 Point,float StartZ,float? Fraction,bool? StartInSolid,float? EndZ,bool RaisedKept,bool UsedUp=false);
    // trace(start,end) returns null when the trace did not run; that is a miss.
    public static Vector3 Drop(Vector3 raised,Func<Vector3,Vector3,Hit?> trace)=>Detail(raised,trace).Point;
    // upTrace (n8 2026.11.30-10.09, 0xc65da0): after the down trace, trace UP by Depth from the same start; an up hit replaces the down hit only if strictly nearer
    // (|dz| from the start; best starts at 99999). No hit from either returns the raised point. No start-in-solid rule exists natively.
    public static Result Detail(Vector3 raised,Func<Vector3,Vector3,Hit?> trace,bool upTrace=false)
    {
        var start=new Vector3(raised.X,raised.Y,raised.Z+StartRaise);
        var end=new Vector3(raised.X,raised.Y,start.Z-Depth);
        static bool Valid(Hit h)=>h.Fraction<1f&&float.IsFinite(h.End.X)&&float.IsFinite(h.End.Y)&&float.IsFinite(h.End.Z);
        var down=trace(start,end);
        Vector3 point=raised;bool hit=false,usedUp=false;float best=99999f;
        if(down is{} h&&Valid(h)){point=h.End;hit=true;best=MathF.Abs(h.End.Z-start.Z);}
        if(upTrace&&trace(start,new Vector3(raised.X,raised.Y,start.Z+Depth)) is{} u&&Valid(u)&&MathF.Abs(u.End.Z-start.Z)<best){point=u.End;hit=true;usedUp=true;}
        if(down is not{} d)return new(point,start.Z,null,null,null,!hit,usedUp);
        return new(point,start.Z,d.Fraction,d.StartInSolid,d.End.Z,!hit,usedUp);
    }
}
