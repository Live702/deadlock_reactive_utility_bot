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
    // H7 (run 95 ENDING tail: 0.3 bots near the objective, backdoor active 69% of phase 2): in ENDING push our own
    // lane's wave toward the enemy base; staying with it beats optional trips once it is on the enemy half.
    public const float EndingEscortBonus=3;
    public static bool PushDoctrine(bool laningDoctrine,bool endingWavePush,bool ending)=>laningDoctrine||endingWavePush&&ending;
    public static float EndingEscort(bool endingWavePush,bool ending,float? front,float laneLength)
        =>endingWavePush&&ending&&front is{} f&&float.IsFinite(f)&&float.IsFinite(laneLength)&&laneLength>0&&f>laneLength/2?EndingEscortBonus:0;
    public static float PressureBonus(bool eligible,bool acceptedTrade,bool friendlyTank)
        =>eligible&&acceptedTrade&&friendlyTank?TankedPressureWeight:0;
}
