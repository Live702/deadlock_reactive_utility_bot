using System.Numerics;
namespace MetaBot.Model;
public static class TrooperAttackPolicy
{
    // Developer low-health preference among currently admitted in-range enemies.
    public static ObservedEntity? Select(PolicyFrame frame,int lane,Vector3 eye,float? nativeRange)
    {
        if(nativeRange is not{} range || !float.IsFinite(range) || range<=0)return null;
        ObservedEntity? best=null;float bestDistance=float.PositiveInfinity;int bestHealth=int.MaxValue;
        foreach(var e in frame.AdmittedEntities)
        {
            if(e.Kind!="Trooper" || e.Team==frame.Self.Team || e.Lane!=lane || e.Alive!=true || e.Dormant!=false)continue;
            float distance=Vector3.DistanceSquared(eye,e.Position);if(!float.IsFinite(distance) || distance>range*range)continue;
            int health=e.VisibleHealth??int.MaxValue;
            if(best==null || health<bestHealth || health==bestHealth && (distance<bestDistance || distance==bestDistance && e.Handle<best.Handle))
            {best=e;bestHealth=health;bestDistance=distance;}
        }
        return best;
    }
}
public readonly record struct FacingInput(float Pitch,float Yaw,float Forward,float Left);
public struct LaneFacingControl
{
    private bool _started;private float _time,_pitch,_yaw;
    public FacingInput Apply(float now,Vector3 nativeAngles,float desiredPitch,float desiredYaw,float oldCommandYaw,float forward,float left)
    {
        if(!_started || now<_time){_started=true;_time=now;_pitch=nativeAngles.X;_yaw=nativeAngles.Y;}
        float dt=Math.Clamp(now-_time,0,.1f);_time=now;
        float delta=Normalize(desiredYaw-_yaw);float ease=1-MathF.Exp(-8*dt);
        _yaw=Normalize(_yaw+Math.Clamp(delta*ease,-360*dt,360*dt));
        _pitch+=Math.Clamp((desiredPitch-_pitch)*ease,-360*dt,360*dt);
        float old=oldCommandYaw*MathF.PI/180,next=_yaw*MathF.PI/180;
        var world=new Vector2(forward*MathF.Cos(old)-left*MathF.Sin(old),forward*MathF.Sin(old)+left*MathF.Cos(old));
        return new(_pitch,_yaw,Vector2.Dot(world,new(MathF.Cos(next),MathF.Sin(next))),Vector2.Dot(world,new(-MathF.Sin(next),MathF.Cos(next))));
    }
    public static float Normalize(float degrees)=>((degrees+180)%360+360)%360-180;
}
