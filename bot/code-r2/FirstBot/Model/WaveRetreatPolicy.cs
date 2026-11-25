namespace MetaBot.Model;
public static class WaveRetreatPolicy
{
    public static bool Anticipate(int groundedCount,float actorProgress,float guardianProgress)=>groundedCount<=1 && actorProgress>guardianProgress;
    public static bool Ahead(float actorProgress,float? front,float deadband)=>front is{} f && actorProgress>f+deadband;
}
