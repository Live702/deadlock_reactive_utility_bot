namespace MetaBot.Model;
// n2 10.01.34 developer default: body of the wave, never its unsupported lone leader.
// Positioning only. The frozen classifier continues measuring against the furthest friendly.
public static class SupportFrontPolicy
{
    public static float? Select(IEnumerable<float> groundedFriendlyProgress)
    {
        var firstTwo=groundedFriendlyProgress.OrderByDescending(p=>p).Take(2).ToArray();
        return firstTwo.Length<2?null:firstTwo[1];
    }
    public static float Goal(float support,float? enemy)=>MathF.Max(0,MathF.Min(support-200,enemy is{} e?e-200:float.PositiveInfinity));
    public static bool GoalAllowed(float goal,float? support)=>support is not{} s || goal<=s;
    public static bool StepAllowed(float from,float to,float? support)=>support is not{} s || to<=s || from>s && to<from;
}
