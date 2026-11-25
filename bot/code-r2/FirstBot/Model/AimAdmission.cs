using System.Numerics;
namespace MetaBot.Model;
public sealed record AimAdmissionResult(bool Allowed,string Reason,Vector3? ObservedPoint=null);
public static class AimAdmission
{
    public static AimAdmissionResult Evaluate(PolicyFrame current,uint expectedHandle,float admittedAt,
        float now,float maximumAge,bool producerEnabled,bool handleStillValid)
    {
        if(!producerEnabled) return new(false,"producer-off-withdraws-admission");
        if(!handleStillValid) return new(false,"packed-handle-invalid-or-replaced");
        if(!float.IsFinite(now) || !float.IsFinite(admittedAt) || !float.IsFinite(maximumAge) || maximumAge<0 ||
            now<admittedAt || now-admittedAt>maximumAge) return new(false,"admission-expired-or-invalid-clock");
        if(current.Time!=now) return new(false,"policy-frame-not-current-command");
        var target=current.AdmittedEntities.SingleOrDefault(e=>e.Handle==expectedHandle);
        if(target==null) return new(false,"target-hidden-or-unknown-in-current-policy-frame");
        if(!target.SelfLineOfFire) return new(false,"knowledge-or-ally-sighting-does-not-certify-self-shot");
        if(!float.IsFinite(target.Position.LengthSquared())) return new(false,"invalid-observed-position");
        return new(true,"fresh-LOS-FOV-and-perception-boundary-per-command",target.Position);
    }
}
