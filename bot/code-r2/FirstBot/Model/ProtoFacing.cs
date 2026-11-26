using System.Numerics;
namespace MetaBot.Model;
public readonly record struct ProtoView(float Pitch,float Yaw,float Forward,float Left);
public struct ProtoFacing
{
    private bool _started;private float _time,_yaw,_pitch;
    public ProtoView Apply(float now,Vector3 nativeAngles,float desiredPitch,float desiredYaw,float oldYaw,float forward,float left,ProtoProfile profile)
    {
        if(!_started || now<_time){_started=true;_time=now;_yaw=nativeAngles.Y;_pitch=nativeAngles.X;}
        float dt=Math.Clamp(now-_time,0,profile.Planning.MaximumFrameDelta);_time=now;
        float ease=1-MathF.Exp(-profile.Execution.TurnEasingPerSecond*dt),limit=profile.Execution.TurnRateDegreesPerSecond*dt;
        _yaw=Normalize(_yaw+Math.Clamp(Normalize(desiredYaw-_yaw)*ease,-limit,limit));
        _pitch+=Math.Clamp((desiredPitch-_pitch)*ease,-limit,limit);
        float old=oldYaw*MathF.PI/180,turn=_yaw*MathF.PI/180;
        var world=new Vector2(forward*MathF.Cos(old)-left*MathF.Sin(old),forward*MathF.Sin(old)+left*MathF.Cos(old));
        return new(_pitch,_yaw,Vector2.Dot(world,new(MathF.Cos(turn),MathF.Sin(turn))),Vector2.Dot(world,new(-MathF.Sin(turn),MathF.Cos(turn))));
    }
    public static float Normalize(float degrees)=>((degrees+180)%360+360)%360-180;
}
