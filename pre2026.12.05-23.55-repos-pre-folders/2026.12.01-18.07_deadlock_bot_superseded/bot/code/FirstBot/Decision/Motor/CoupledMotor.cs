using System.Numerics;
using System.Text.Json;
namespace MetaBot.Decision.Motor;
public sealed record MotorProfile(string Name,string Authority,float ReactionSeconds,float BallisticSeconds,float OvershootFraction,float SettleSeconds,
    float TrackingLagSeconds,float AimErrorDegrees,float AngularSpeedErrorGain,float TurnRateDegrees,float Easing,float FireAlignmentDegrees)
{
    public static MotorProfile Read(Stream source)
    {
        var p=JsonSerializer.Deserialize<MotorProfile>(source,new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("Missing motor profile");
        foreach(float value in new[]{p.ReactionSeconds,p.BallisticSeconds,p.SettleSeconds,p.TrackingLagSeconds,p.AimErrorDegrees,p.AngularSpeedErrorGain})if(!float.IsFinite(value)||value<0)throw new InvalidDataException("Invalid motor time/error");
        if(!float.IsFinite(p.OvershootFraction)||p.OvershootFraction<0||p.OvershootFraction>1||!float.IsFinite(p.TurnRateDegrees)||p.TurnRateDegrees<=0||!float.IsFinite(p.Easing)||p.Easing<=0||!float.IsFinite(p.FireAlignmentDegrees)||p.FireAlignmentDegrees<0)throw new InvalidDataException("Invalid motor scale");
        return p;
    }
}
public readonly record struct MotorFrame(uint Actor,uint Focus,int Tick,float Now,float Delta,Vector3 Position,Vector3 Eye,float NativePitch,float NativeYaw,
    PositionEstimate Stand,PositionEstimate Face,bool MoveRequested,bool FireRequested);
public readonly record struct MotorOutput(float Forward,float Left,float Pitch,float Yaw,bool ReactionReady,bool AimAligned,string Phase);
public sealed class CoupledMotor(MotorProfile profile,uint seed)
{
    private uint focus;private bool acquired;private float acquiredAt,ballisticYaw,ballisticPitch,lastDesiredYaw,priorNow;
    private static float Wrap(float angle){angle%=360;return angle>180?angle-360:angle< -180?angle+360:angle;}
    public MotorOutput Apply(in MotorFrame f)
    {
        if(!PositionEstimate.Finite(f.Position)||!PositionEstimate.Finite(f.Eye)||!float.IsFinite(f.NativePitch)||!float.IsFinite(f.NativeYaw)||!float.IsFinite(f.Now)||!float.IsFinite(f.Delta)||f.Delta<=0)
            return new(0,0,0,0,false,false,"invalid-own-frame");
        float dt=MathF.Min(f.Delta,.1f),pitch=f.NativePitch,yaw=f.NativeYaw;bool hasFace=f.Face.HasValue&&Vector3.DistanceSquared(f.Face.Value,f.Eye)>.001f;
        bool ready=false;string phase="no-focus";
        if(hasFace)
        {
            var delta=f.Face.Value-f.Eye;float targetYaw=MathF.Atan2(delta.Y,delta.X)*180/MathF.PI,targetPitch=-MathF.Atan2(delta.Z,new Vector2(delta.X,delta.Y).Length())*180/MathF.PI;
            if(!acquired||focus!=f.Focus||f.Now<priorNow)
            {
                acquired=true;focus=f.Focus;acquiredAt=f.Now;
                ballisticYaw=targetYaw+Wrap(targetYaw-yaw)*profile.OvershootFraction;ballisticPitch=targetPitch+(targetPitch-pitch)*profile.OvershootFraction;lastDesiredYaw=targetYaw;
            }
            float since=f.Now-acquiredAt;ready=since>=profile.ReactionSeconds;
            float angularSpeed=MathF.Abs(Wrap(targetYaw-lastDesiredYaw))/dt;lastDesiredYaw=targetYaw;
            if(ready)
            {
                float active=since-profile.ReactionSeconds;bool ballistic=active<profile.BallisticSeconds;
                float error=(profile.AimErrorDegrees+angularSpeed*profile.AngularSpeedErrorGain)*MathF.Sin(f.Now*7+(seed%1024));
                float settling=profile.SettleSeconds>0?Math.Clamp((active-profile.BallisticSeconds)/profile.SettleSeconds,0,1):1;
                float desiredYaw=ballistic?ballisticYaw:targetYaw+error*(1-.5f*settling),desiredPitch=ballistic?ballisticPitch:targetPitch;
                float easing=1-MathF.Exp(-profile.Easing*dt),lag=profile.TrackingLagSeconds>0?Math.Clamp(dt/profile.TrackingLagSeconds,0,1):1;
                float fraction=ballistic?easing:MathF.Min(easing,lag),limit=profile.TurnRateDegrees*dt;
                yaw=Wrap(yaw+Math.Clamp(Wrap(desiredYaw-yaw)*fraction,-limit,limit));pitch=Math.Clamp(pitch+Math.Clamp((desiredPitch-pitch)*fraction,-limit,limit),-89,89);
                phase=ballistic?"ballistic":settling<1?"settling":"tracking";
            }
            else phase="reaction";
            priorNow=f.Now;
            // Readiness is judged against observed native aim, never merely requested aim.
            bool aligned=ready&&MathF.Abs(Wrap(targetYaw-f.NativeYaw))<=profile.FireAlignmentDegrees&&MathF.Abs(targetPitch-f.NativePitch)<=profile.FireAlignmentDegrees;
            return Compose(f,pitch,yaw,ready,aligned,phase);
        }
        acquired=false;return Compose(f,pitch,yaw,false,false,phase);
    }
    internal static MotorOutput Compose(in MotorFrame f,float pitch,float yaw,bool ready,bool aligned,string phase)
    {
        Vector2 move=default;if(f.MoveRequested&&f.Stand.HasValue)
        {
            var d=f.Stand.Value-f.Position;move=new(d.X,d.Y);float length=move.Length();if(length>1)move=move/length*Math.Clamp(length/80,0,1);else move=default;
        }
        float angle=yaw*MathF.PI/180;return new(Vector2.Dot(move,new(MathF.Cos(angle),MathF.Sin(angle))),Vector2.Dot(move,new(-MathF.Sin(angle),MathF.Cos(angle))),pitch,yaw,ready,aligned,phase);
    }
}
public enum FireDenial : ushort
{
    None=0, Deferred=1, OutsideFov=2, NativeNotReady=3, Alignment=4, Occluded=5, Invalid=6,
    OutsideObserverRange=7, AdmissionRejected=8, StaleIntent=9, QueryMismatch=10, Reaction=11, OutsidePrimaryRange=12
}
public readonly record struct FiringLease(uint Observer,uint Target,int Tick,Vector3 Origin,Vector3 Endpoint,bool Admitted,bool ClearLOS,bool NativeReady,FireDenial AdmissionDenial=FireDenial.None)
{
    public bool Allows(uint observer,uint target,int tick,Vector3 origin,Vector3 endpoint)=>Observer==observer&&Target==target&&Tick==tick&&Origin==origin&&Endpoint==endpoint&&Admitted&&ClearLOS&&NativeReady;
    public FireDenial Denial(uint observer,uint target,int tick,Vector3 origin,Vector3 endpoint,bool currentIntent,bool inPrimaryRange,bool reactionReady,bool aligned)
    {
        if(!currentIntent)return FireDenial.StaleIntent;
        if(!Admitted)return AdmissionDenial==FireDenial.None?FireDenial.AdmissionRejected:AdmissionDenial;
        if(Observer!=observer||Target!=target||Tick!=tick||Origin!=origin||Endpoint!=endpoint)return FireDenial.QueryMismatch;
        if(!ClearLOS)return FireDenial.Occluded;
        if(!inPrimaryRange)return FireDenial.OutsidePrimaryRange;
        if(!NativeReady)return FireDenial.NativeNotReady;
        if(!reactionReady)return FireDenial.Reaction;
        return aligned?FireDenial.None:FireDenial.Alignment;
    }
}
