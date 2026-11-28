namespace Bot.Utility;

// P2 N5_SWITCH_COST (n2-approved, n1 06:45; run 113: 7.1 flips per game minute, CatchOwnWave<->Escape 925).
// One formula, no flat bonus: leaving the incumbent forfeits its per-second value for the time spent going to the
// other option's destination and coming back. Charged as a rate over that commitment window:
//   cost = max(0, V_incumbent) x T_return / max(1 s, T_go + T_return)
// Emergencies (hot stove, windup, rail 1 low HP) are exempt by the caller.
public static class SwitchCost
{
    public const float SpeedUnitsPerSecond=OneValueUnitPolicy.Priors.SpeedUnitsPerSecond;
    public static float Cost(float incumbentValue,float goSeconds,float returnSeconds)
    {
        if(!float.IsFinite(incumbentValue)||incumbentValue<=0||!float.IsFinite(goSeconds)||goSeconds<0||!float.IsFinite(returnSeconds)||returnSeconds<=0)return 0;
        return incumbentValue*returnSeconds/MathF.Max(OneValueUnitPolicy.Priors.MinimumCommitSeconds,goSeconds+returnSeconds);
    }
    public static float Seconds(float distance)=>float.IsFinite(distance)&&distance>0?distance/SpeedUnitsPerSecond:0;
}
