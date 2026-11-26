using System.Numerics;
namespace MetaBot.Decision.Positioning;
// Experiment priors in utility/native units; finite, local and expiring, never eligibility.
public sealed record FailedRetreatProfile(float Weight=6,float Radius=200,float Seconds=3);
public sealed class FailedRetreatDestination
{
    private readonly FailedRetreatProfile profile;private uint life;private float lastTime,at;private Vector3 point;private bool known;
    public FailedRetreatDestination(FailedRetreatProfile? profile=null)
    {this.profile=profile??new();if(!float.IsFinite(this.profile.Weight)||this.profile.Weight<0||!float.IsFinite(this.profile.Radius)||this.profile.Radius<=0||!float.IsFinite(this.profile.Seconds)||this.profile.Seconds<=0)throw new ArgumentOutOfRangeException(nameof(profile));}
    public void Observe(uint currentLife,float now)
    {if(currentLife!=life||now<lastTime){known=false;life=currentLife;}lastTime=now;}
    public void Remember(uint currentLife,float now,Vector3 failed)
    {Observe(currentLife,now);if(currentLife==0||!float.IsFinite(now)||!PositionEstimate.Finite(failed))return;point=failed;at=now;known=true;}
    public float Cost(uint currentLife,float now,Vector3 candidate)
    {
        Observe(currentLife,now);if(!known||!float.IsFinite(now)||!PositionEstimate.Finite(candidate))return 0;
        float age=now-at;if(age<0||age>=profile.Seconds)return 0;
        var delta=new Vector2(candidate.X-point.X,candidate.Y-point.Y);
        return profile.Weight*(1-age/profile.Seconds)*MathF.Exp(-delta.LengthSquared()/(2*profile.Radius*profile.Radius));
    }
}
