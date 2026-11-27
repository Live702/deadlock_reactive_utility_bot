using Bot.Contracts;
using MetaBot.Decision.Activities;
public static class HeroFinisherCompatibility
{
    public static bool Apply(LeashScene scene,bool enabled,TowerTradeDecision decision,uint packedTarget,double now,double contactSeconds,MetaBot.Decision.Estimate currentPoseScore)
    {
        if(!enabled)return false;
        bool allowed=currentPoseScore.TryValue(out _)&&double.IsFinite(now)&&double.IsFinite(contactSeconds)&&contactSeconds>0&&contactSeconds<=.25&&decision.Target.HasValue&&decision.KillProjected&&decision.DiveAuthorized&&packedTarget!=0&&scene.Self.HasValue;
        scene.HeroFinisherOverrideEnabled=allowed;scene.HeroFinisherTarget=allowed?packedTarget:0;scene.HeroFinisherRank=allowed?decision.Score:0;
        scene.Time=now;scene.HeroFinisherExpiresAt=allowed?now+contactSeconds:now;
        if(allowed)scene.LanePoint=scene.LanePoint with{HasChoice=true,Point=scene.Self,Score=currentPoseScore,HoldOnly=true};
        return allowed;
    }
    public static uint Expire(LeashScene scene,double now)
    {
        scene.Time=now;
        if(!scene.HeroFinisherOverrideEnabled||double.IsFinite(now)&&now<=scene.HeroFinisherExpiresAt)return 0;
        uint previous=scene.HeroFinisherTarget;scene.HeroFinisherOverrideEnabled=false;scene.HeroFinisherTarget=0;scene.HeroFinisherRank=0;
        return previous;
    }
}
