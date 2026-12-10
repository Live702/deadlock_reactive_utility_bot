namespace Bot.Utility;
// Finite development weights, in existing utility units. No visibility or route authority.
public static class LanePushPolicy
{
    public const float WaveStandoff=100, PositionWeight=8, TankedPressureWeight=8;
    public static bool Eligible(bool enabled,float? front,float self,bool admittedHeroInThreatRange)
        =>enabled&&front is{} f&&float.IsFinite(f)&&float.IsFinite(self)&&f>self&&!admittedHeroInThreatRange;
    public static float PositionBonus(bool eligible,float candidate,float front)
        =>!eligible||!float.IsFinite(candidate)||!float.IsFinite(front)||candidate>front?0:
            PositionWeight*MathF.Exp(-MathF.Abs(candidate-(front-WaveStandoff))/300);
    public static float PressureBonus(bool eligible,bool acceptedTrade,bool friendlyTank)
        =>eligible&&acceptedTrade&&friendlyTank?TankedPressureWeight:0;
}
