namespace MetaBot.Model;
public static class GroundHoldPolicy
{
    public static bool Valid(float holdProgress,float guardianProgress)=>float.IsFinite(holdProgress) && float.IsFinite(guardianProgress) && holdProgress<=guardianProgress-150;
    public static bool NeedsImmediateFallback(float? previous,float? current,bool seen)=>seen && previous is{} old && (current==null || current.Value<old);
}
