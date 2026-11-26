using System.Numerics;
using MetaBot.Model;
namespace MetaBot.Decision.Motor;
public static class DelegatedLegGeometry
{
    public const float OriginSnap=250,EndpointSnap=40;
    public const int ShorteningAttempts=3;
    private static bool Usable(Vector3 p)=>PositionEstimate.Finite(p)&&MathF.Abs(p.X)!=float.MaxValue&&MathF.Abs(p.Y)!=float.MaxValue&&MathF.Abs(p.Z)!=float.MaxValue;
    public static DelegationLegValidation Validate(Vector3 self,Vector3 proposed,Func<Vector3,float,Vector3?> snap,Func<Vector3,Vector3,DelegationLegStatus> path)
    {
        if(!Usable(self)||!Usable(proposed))return new(DelegationLegStatus.Failed,default);
        var origin=snap(self,OriginSnap);var endpoint=snap(proposed,EndpointSnap);
        if(origin is not{} from||endpoint is not{} goal||!Usable(from)||!Usable(goal))return new(DelegationLegStatus.Failed,default);
        for(int i=0;(!SnappedLegPolicy.WithinCap(from,goal)||!SnappedLegPolicy.WithinCap(self,goal))&&i<ShorteningAttempts;i++)
        {
            endpoint=snap(SnappedLegPolicy.Shorten(from,proposed,i),EndpointSnap);
            if(endpoint is not{} shorter||!Usable(shorter))return new(DelegationLegStatus.Failed,default);
            goal=shorter;
        }
        if(!SnappedLegPolicy.WithinCap(from,goal)||!SnappedLegPolicy.WithinCap(self,goal))return new(DelegationLegStatus.Failed,default);
        var status=path(from,goal);
        return new(status,status==DelegationLegStatus.Ready?goal:default);
    }
}
