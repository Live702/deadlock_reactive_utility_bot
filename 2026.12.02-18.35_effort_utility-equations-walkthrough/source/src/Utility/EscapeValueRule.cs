namespace Bot.Utility;
// N5_OPEN_SET_HOLD "Escape needs value > 0" applies only to ENTERING Escape (run 128, Amber L4 actor 1501104854: 35
// CatchOwnWave <-> Escape flips. The incumbent Escape dipped to <= 0, was removed, CatchOwnWave won at -14..-17, and
// Escape returned the next plan). An incumbent Escape is never removed by it; it leaves only by being out-scored.
public static class EscapeValueRule
{
    public static bool RemoveZeroValueEscape(bool isEscape,float score,bool escapeIsIncumbent,bool safetyExit)
        =>isEscape&&!safetyExit&&!escapeIsIncumbent&&float.IsFinite(score)&&score<=0;
}
