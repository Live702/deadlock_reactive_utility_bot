using Bot.Contracts;
using MetaBot.Decision;
using MetaBot.Decision.Activities;
public static class TowerTradeCompatibility
{
    // Common activity terms remain in their existing units. Trade is a bounded opportunity,
    // calibrated to Lane's +1 baseline; it cannot replace positional or health/threat costs.
    public const float MaximumTradeOpportunity=4;
    public static Estimate PressureScore(bool enabled,TowerTradeDecision decision,Estimate common)
    {
        if(!enabled)return common;
        if(!common.TryValue(out float baseline))return common;
        float opportunity=decision.Target.HasValue
            ?MaximumTradeOpportunity*decision.Score/(MaximumTradeOpportunity+MathF.Abs(decision.Score)):-5;
        return Estimate.From(baseline+opportunity,SourceId.Utility,common.Spread,common.Age,estimated:true);
    }
}
