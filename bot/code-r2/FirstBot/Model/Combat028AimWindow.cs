using System.Numerics;
namespace MetaBot.Model;
public readonly record struct Combat028AimResult(bool Known,bool AtTarget,bool Moving,float RayDistance,int Consecutive,int StartTick,bool Qualified);
// n2 19.20.55 developer definitions: ray-within-R, velocity>=50, 8 ticks.
// Exact native samples at consecutive ticks are required; no interpolation.
public struct Combat028AimWindow
{
    private int _last,_count;private long _episode;
    public Combat028AimResult Observe(long episode,int tick,in Combat028AimSample sample,float? radius)
    {
        bool known=radius is{} r && float.IsFinite(r) && r>0 &&
            float.IsFinite(sample.EyePosition.LengthSquared()) && float.IsFinite(sample.EyeAngles.LengthSquared()) &&
            float.IsFinite(sample.AdmittedTargetPosition.LengthSquared()) && float.IsFinite(sample.Velocity.LengthSquared());
        float distance=float.NaN;bool atTarget=false,moving=false;
        if(known)
        {
            float pitch=sample.EyeAngles.X*MathF.PI/180,yaw=sample.EyeAngles.Y*MathF.PI/180;
            var ray=new Vector3(MathF.Cos(pitch)*MathF.Cos(yaw),MathF.Cos(pitch)*MathF.Sin(yaw),-MathF.Sin(pitch));
            var delta=sample.AdmittedTargetPosition-sample.EyePosition;
            float t=Vector3.Dot(delta,ray);
            distance=(delta-MathF.Max(t,0)*ray).Length();
            atTarget=t>=0 && distance<=radius!.Value;moving=sample.Velocity.LengthSquared()>=2500;
        }
        if(episode!=_episode || tick!=_last+1)_count=0;
        _episode=episode;_last=tick;_count=known && atTarget && moving?_count+1:0;
        return new(known,atTarget,moving,distance,_count,_count==0?tick:tick-_count+1,_count>=8);
    }
}
