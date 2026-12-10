using System.Numerics;
using Bot.Contracts;

namespace MetaBot.Decision.Activities;

// Copies the existing current-frame admitted target; no native target lookup or
// new sensing. Unknown current admission must not become a cast request.
public static class AbilityObservationCapture
{
    public static AbilityCastObservation Capture(int tick,uint focus,Vector3 ownEye,
        ReadOnlySpan<LeashTarget> targets,float? ownRange,bool? ownReady)
    {
        if(focus!=0&&PositionEstimate.Finite(ownEye))
            foreach(ref readonly var target in targets)
                if(target.Handle==focus&&target.Alive&&target.AdmittedTick==tick&&target.Position.HasValue)
                    return new(tick,focus,true,Vector3.Distance(ownEye,target.Position.Value),ownRange,ownReady);
        return new(tick,focus,null,null,ownRange,ownReady);
    }
}
