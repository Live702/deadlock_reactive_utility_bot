using Bot.Contracts;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
public static class TowerTradeCompatibility
{
    public static Estimate PressureScore(bool enabled,TowerTradeDecision decision,Estimate legacy)
        =>enabled?Estimate.From(decision.Score,SourceId.Utility,estimated:true):legacy;
}
