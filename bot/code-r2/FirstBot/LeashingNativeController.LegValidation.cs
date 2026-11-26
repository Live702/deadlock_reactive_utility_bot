using System.Numerics;
using DeadworksManaged.Api;
using MetaBot.Decision.Motor;
using MetaBot.Decision.Selection;
internal static partial class LeashingNativeController
{
    private static DelegationLegValidation ValidateDelegatedLeg(Actor a,Vector3 self,Vector3 proposed)
    {
        a.LegValidationStatus="geometry-snap-or-cap-rejected";
        try
        {
            return DelegatedLegGeometry.Validate(self,proposed,
                (point,radius)=>Nav.GetNearestPoint(point,maxDistance:radius,hull:0),
                (from,goal)=>
                {
                    var path=GlobalNav.FindPath(from,goal,hull:0,allowPartial:false,retreat:a.Activity==ActivityKind.RetreatHeal);
                    a.LegValidationStatus=path!=null?"complete-path-validated":GlobalNav.LastStatus=="admitted"?"native-path-failed":GlobalNav.LastStatus;
                    return path!=null?DelegationLegStatus.Ready:a.LegValidationStatus is "frame-token-busy" or "retreat-priority-pending"?DelegationLegStatus.Deferred:DelegationLegStatus.Failed;
                });
        }
        catch(Exception error)
        {a.LegValidationStatus="validation-exception:"+error.GetType().Name;return new(DelegationLegStatus.Failed,default);}
    }
}
