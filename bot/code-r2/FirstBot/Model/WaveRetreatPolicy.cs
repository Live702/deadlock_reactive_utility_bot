namespace MetaBot.Model;
public static class WaveRetreatPolicy
{
    public static bool Anticipate(int groundedCount,float actorProgress,float guardianProgress)=>groundedCount<=1 && actorProgress>guardianProgress;
    public static float BackwardGoal(float front,int candidate)=>MathF.Max(0,front-200-150*Math.Clamp(candidate,0,3));
    public static bool FirstStepBackward(float current,float next)=>next<=current+.01f;
    public static bool Ahead(float actorProgress,float? front,float deadband)=>front is{} f && actorProgress>f+deadband;
}
