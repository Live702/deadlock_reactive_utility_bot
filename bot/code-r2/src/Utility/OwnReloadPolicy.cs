namespace Bot.Utility;

// Option B R1 (n1 04:16 ruling: the AI is OFF, so nobody presses Reload): our own reload decision, as a player would.
// Press Reload when the clip is empty, or when the clip is below half and we have not wanted to fire for 1.5 s
// (a human tops up between fights). Never while the native reload is already running, and never over a wanted shot
// that still has rounds. Unknown clip data presses nothing (missing is missing, never zero).
public static class OwnReloadPolicy
{
    public const float TopUpFraction=.5f,TopUpQuietSeconds=1.5f;
    public enum Reason : byte { None, Empty, TopUp, InReload, Unknown, Firing }
    public static Reason Decide(int? clip,int? clipSize,bool? inReload,bool fireWanted,float quietSeconds)
    {
        if(clip is not{} c||inReload is not{} reloading||c<0)return Reason.Unknown;
        if(reloading)return Reason.InReload;
        if(c==0)return Reason.Empty;
        if(fireWanted)return Reason.Firing;
        if(clipSize is{} size&&size>0&&c<size*TopUpFraction&&float.IsFinite(quietSeconds)&&quietSeconds>=TopUpQuietSeconds)return Reason.TopUp;
        return Reason.None;
    }
    public static bool Press(Reason r)=>r is Reason.Empty or Reason.TopUp;
}
