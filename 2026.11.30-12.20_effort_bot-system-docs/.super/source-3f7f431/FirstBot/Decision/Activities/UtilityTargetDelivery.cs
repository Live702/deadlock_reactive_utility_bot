using MetaBot.Decision.Selection;
namespace MetaBot.Decision.Activities;
// Consume the common decision; never re-score it or fall back to a native enemy.
public static class UtilityTargetDelivery
{
    public static LeashTargetChoice Choose(LeashScene scene,ActivityKind activity)
    {
        if(!scene.UtilityFocusEnabled||activity!=ActivityKind.LanePresence&&!scene.UtilityAllActivities||scene.Tick>scene.UtilityFocusExpires||scene.UtilityFocus==0)return default;
        foreach(ref readonly var target in scene.Targets)
            if(target.Handle==scene.UtilityFocus&&target.AdmittedTick==scene.Tick&&target.Alive&&target.Position.HasValue&&target.InPrimaryRange&&(target.Class is LeashTargetClass.Hero or LeashTargetClass.Minion||scene.UtilityAllActivities&&target.Class is LeashTargetClass.Tower or LeashTargetClass.Objective))
                return new(true,target,scene.UtilityFocusValue,false,EligibleTargets:1);
        return default;
    }
}
