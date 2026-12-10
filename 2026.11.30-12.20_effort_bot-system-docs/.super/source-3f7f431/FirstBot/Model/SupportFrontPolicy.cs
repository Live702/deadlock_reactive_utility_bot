namespace MetaBot.Model;
// n2 10.01.34 developer default: body of the wave, never its unsupported lone leader.
// Positioning only. The frozen classifier continues measuring against the furthest friendly.
public static class SupportFrontPolicy
{
    public static float? Select(IEnumerable<float> groundedFriendlyProgress)
    {
        float first=float.NegativeInfinity,second=float.NegativeInfinity;int count=0;
        foreach(float progress in groundedFriendlyProgress)
        {count++;if(progress>=first){second=first;first=progress;}else if(progress>second)second=progress;}
        return count<2?null:second;
    }
    public static float Goal(float support,float? enemy)=>MathF.Max(0,MathF.Min(support-200,enemy is{} e?e-200:float.PositiveInfinity));
    public static bool GoalAllowed(float goal,float? support)=>support is not{} s || goal<=s;
    public static bool StepAllowed(float from,float to,float? support)=>support is not{} s || to<=s || from>s && to<from;
}
