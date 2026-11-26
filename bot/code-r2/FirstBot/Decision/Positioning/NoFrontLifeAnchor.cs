using System.Numerics;
namespace MetaBot.Decision.Positioning;
public readonly record struct NoFrontAnchorView(bool Known,float? X,float? Y,float? Z,float? AcquiredAt,float? Age,string ReleaseCause,long Acquisitions,long Releases);
// Persistent finite positional friction. Replanning/goal motion NEVER renews this anchor.
public sealed class NoFrontLifeAnchor
{
    public const float Weight=2,DistanceScale=200;
    private PositionEstimate anchor;private uint life;private float acquiredAt,lastNow;
    private string releaseCause="uninitialized";private long acquisitions,releases;
    private void Clear(string cause){if(anchor.HasValue)releases++;anchor=default;releaseCause=cause;}
    public void Observe(uint currentLife,float now,bool frontKnown,bool safetyBranch,PositionEstimate chosen=default)
    {
        if(currentLife==0||!float.IsFinite(now)||now<0)return;
        if(life!=currentLife)Clear("new-life");else if(now<lastNow)Clear("clock-rollback");
        life=currentLife;lastNow=now;
        if(frontKnown){Clear("front-known");return;}
        if(safetyBranch){Clear("safety-branch");return;}
        // Missing/changed stand or another ordinary activity does not reset an acquired anchor.
        if(!anchor.HasValue&&chosen.HasValue&&PositionEstimate.Finite(chosen.Value))
        {anchor=chosen;acquiredAt=now;acquisitions++;}
    }
    public float Cost(uint currentLife,float now,Vector3 candidate)
    {
        if(!anchor.HasValue||life!=currentLife||!float.IsFinite(now)||now<lastNow||!PositionEstimate.Finite(candidate))return 0;
        return Weight*Math.Clamp(Vector3.Distance(candidate,anchor.Value)/DistanceScale,0,1);
    }
    public NoFrontAnchorView Read(uint currentLife,float now)
    {
        bool known=anchor.HasValue&&life==currentLife&&float.IsFinite(now)&&now>=lastNow;
        return new(known,known?anchor.Value.X:null,known?anchor.Value.Y:null,known?anchor.Value.Z:null,known?acquiredAt:null,known?now-acquiredAt:null,releaseCause,acquisitions,releases);
    }
}
