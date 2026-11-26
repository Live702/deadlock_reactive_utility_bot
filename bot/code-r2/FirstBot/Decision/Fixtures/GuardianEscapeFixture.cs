using System.Numerics;
using MetaBot.Decision.Positioning;
namespace MetaBot.Decision.Fixtures;
// Test geometry only; no change to movement, damage, health or policy.
public static class GuardianEscapeFixture
{
    public static readonly Vector3 Guardian=new(0,1792,376.03125f);
    // Repeated native snap in run35 capture, revalidated against post-spawn public Guardian/body geometry.
    public static readonly Vector3 Seed=new(-4.6600394f,784.72504f,322.72345f);
    public const float MaxSnap=50,MinimumDistance=900,MaximumDistance=1100,BodyMargin=112;
    public static bool IsSeat(LeashingSeat seat)=>seat.Team==2&&seat.Lane==4;
    public static bool ValidSnap(Vector3 point,Vector3 guardian)=>PositionEstimate.Finite(point)&&PositionEstimate.Finite(guardian)&&Vector3.Distance(point,Seed)<=MaxSnap&&Vector3.Distance(guardian,Guardian)<=128&&Vector3.Distance(point,guardian)>=MinimumDistance&&Vector3.Distance(point,guardian)<=MaximumDistance;
    // Bounding sphere about entity origin encloses the entire scaled, arbitrarily rotated OBB.
    public static bool ClearsBody(Vector3 point,Vector3 origin,Vector3 min,Vector3 max,float scale,out float radius)
    {
        radius=0;
        if(!PositionEstimate.Finite(point)||!PositionEstimate.Finite(origin)||!PositionEstimate.Finite(min)||!PositionEstimate.Finite(max)||!float.IsFinite(scale)||scale<=0||min.X>max.X||min.Y>max.Y||min.Z>max.Z)return false;
        radius=new Vector3(MathF.Max(MathF.Abs(min.X),MathF.Abs(max.X)),MathF.Max(MathF.Abs(min.Y),MathF.Abs(max.Y)),MathF.Max(MathF.Abs(min.Z),MathF.Abs(max.Z))).Length()*scale;
        return float.IsFinite(radius)&&radius>0&&Vector3.Distance(point,origin)>radius+BodyMargin;
    }
}
