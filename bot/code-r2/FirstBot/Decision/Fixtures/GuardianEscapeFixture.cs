using System.Numerics;
using MetaBot.Decision.Positioning;
namespace MetaBot.Decision.Fixtures;
// Test geometry only; no change to movement, damage, health or policy.
public static class GuardianEscapeFixture
{
    public static readonly Vector3 Guardian=new(0,1792,376.03125f);
    // Recorded scored/native-snapped lane-facing candidate in run36r; public Guardian/body geometry replayed offline.
    public static readonly Vector3 Seed=new(84.857574f,1350.411f,384.53918f);
    public const float MaxSnap=50,MinimumDistance=350,MaximumDistance=550,BodyMargin=112,LatestBirthSeconds=15;
    public static bool EmptyWindow(float now,int liveTroopers)=>float.IsFinite(now)&&now>=0&&now<=LatestBirthSeconds&&liveTroopers==0;
    public static bool DeepInside(Vector3 point,Vector3 guardian,float playerRange)=>float.IsFinite(playerRange)&&playerRange>0&&Vector3.Distance(point,guardian)<=playerRange*.65f;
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
