using System.Numerics;
namespace MetaBot.Decision.Positioning;
public static class GoalCommitment
{
    // Uncalibrated score priors: .35s braking loss,50u arrival band,200u displacement scale.
    // Finite switching cost, never eligibility/time locking. Same existing goal costs0.
    public static float Cost(Vector3 self,Vector3 candidate,PositionEstimate incumbent,float payoffPerSecond,bool includeArrival=false,float switchingSeconds=.35f)
    {
        if(!incumbent.HasValue||!PositionEstimate.Finite(self)||!PositionEstimate.Finite(candidate)||!float.IsFinite(payoffPerSecond)||!float.IsFinite(switchingSeconds)||switchingSeconds<0)return 0;
        var old=new Vector2(incumbent.Value.X-self.X,incumbent.Value.Y-self.Y);
        var next=new Vector2(candidate.X-self.X,candidate.Y-self.Y);
        float remaining=old.Length();if(remaining<=50&&!includeArrival)return 0;
        float change=Vector2.Distance(new(candidate.X,candidate.Y),new(incumbent.Value.X,incumbent.Value.Y));
        if(change<1)return 0;
        float reverse=remaining>1&&next.Length()>1?(1-Math.Clamp(Vector2.Dot(old/remaining,Vector2.Normalize(next)),-1,1))*.5f:1;
        return MathF.Max(0,payoffPerSecond)*switchingSeconds*Math.Clamp(change/200,0,1)*(.25f+.75f*reverse);
    }
}
