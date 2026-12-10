namespace Bot.Utility;
// N5_SWITCH_COST_PRICED (n2 GO 10:47/10:48; run 127: A -> B -> A bounces 2.2 per bot-minute, B winning by a median
// +1.6). A change of plan has a REAL cost in the one unit: seconds that earn nothing while we turn and re-path. The
// CHALLENGER's value rate is diluted by it over its own commitment, V' = V x C / (C + T). The incumbent is untouched;
// an option that keeps the same goal pays nothing. Not an incumbent bonus.
public static class PricedSwitchCost
{
    public const float YawDegreesPerSecond=150f; // the B motor's yaw cap (n8: 10 x 15 deg/s)
    public const float ReplanSeconds=.2f;        // the plan cadence: one re-plan before the mover follows the new goal
    public const float MinimumCommitSeconds=1f;  // the one-unit floor (OneValueUnitPolicy)
    public static float SwitchSeconds(float yawDeltaDegrees)
        =>float.IsFinite(yawDeltaDegrees)?MathF.Min(180,MathF.Abs(yawDeltaDegrees))/YawDegreesPerSecond+ReplanSeconds:ReplanSeconds;
    // Only a positive value is diluted (a negative value must not be pulled towards zero).
    public static float Diluted(float value,float commitSeconds,float switchSeconds)
    {
        if(!float.IsFinite(value)||value<=0||!float.IsFinite(switchSeconds)||switchSeconds<=0)return value;
        float c=float.IsFinite(commitSeconds)?MathF.Max(MinimumCommitSeconds,commitSeconds):MinimumCommitSeconds;
        return value*c/(c+switchSeconds);
    }
}
