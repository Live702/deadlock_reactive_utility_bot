using System.Numerics;
namespace MetaBot.Decision.Positioning;
// Uncalibrated engineering priors: short, finite switching friction, never a dwell lock.
public sealed class NoFrontGoalMemory
{
    public const float Weight=2,DistanceScale=200,Seconds=2;
    private PositionEstimate anchor;private uint life;private float changedAt,lastNow;
    public void Observe(uint currentLife,float now,bool active,PositionEstimate chosen)
    {
        if(!active||!chosen.HasValue||!float.IsFinite(now)){anchor=default;return;}
        if(!anchor.HasValue||life!=currentLife||now<lastNow||Vector3.Distance(anchor.Value,chosen.Value)>1){anchor=chosen;changedAt=now;}
        life=currentLife;lastNow=now;
    }
    public float Cost(uint currentLife,float now,Vector3 candidate)
    {
        if(!anchor.HasValue||life!=currentLife||!float.IsFinite(now)||now<lastNow||!PositionEstimate.Finite(candidate))return 0;
        float remaining=Math.Clamp(1-(now-changedAt)/Seconds,0,1);
        return Weight*remaining*Math.Clamp(Vector3.Distance(candidate,anchor.Value)/DistanceScale,0,1);
    }
}
