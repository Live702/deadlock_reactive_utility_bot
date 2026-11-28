using Bot.Contracts;
namespace Bot.Utility;

// FAB ROAMING 'take sinners, if my health is above what they would deal' (USER 03:10), with n8's 6880 mechanics
// (16:20, research 2026.11.27-16.20_research_sinners-sacrifice-damage-6880): Sinner's Sacrifice is melee-only;
// every punch that takes HP makes it hit the PUNCHER for 80 + 1% of the puncher's max HP.
// N = ceil(sinner current HP / melee damage per punch of the type the adapter ACTUALLY delivers); the encounter
// upper bound is N x retaliation x margin (n8: margin at least 1.2). Unknown inputs give Unknown, never a guess.
public static class SinnersPolicy
{
    public const float RetaliationBase=80f, RetaliationMaxHpFraction=.01f, Margin=1.2f;
    public const int MaximumPunches=20; // bounds a nonsense damage read; ten light punches at base is the known worst case

    public readonly record struct Budget(bool Known,int Punches,float Retaliation,float EncounterDamageUpper,string Reason);

    public static float Retaliation(float ownMaximumHealth)=>RetaliationBase+RetaliationMaxHpFraction*ownMaximumHealth;

    public static Budget Assess(float? sinnerHealth,float? meleeDamagePerPunch,float? ownMaximumHealth)
    {
        if(sinnerHealth is not{} hp||!float.IsFinite(hp)||hp<=0)return new(false,0,0,0,"SinnerHealthUnknown");
        if(meleeDamagePerPunch is not{} dmg||!float.IsFinite(dmg)||dmg<=0)return new(false,0,0,0,"DeliveredMeleeDamageUnknown");
        if(ownMaximumHealth is not{} max||!float.IsFinite(max)||max<=0)return new(false,0,0,0,"OwnMaximumHealthUnknown");
        int punches=(int)MathF.Ceiling(hp/dmg);
        if(punches>MaximumPunches)return new(false,punches,0,0,"TooManyPunches");
        float each=Retaliation(max);
        return new(true,punches,each,punches*each*Margin,"KnownRetaliationBudget");
    }

    // The delivered type: heavy only when a true held-button transport is enabled (the Force-every-tick path is a
    // stream of presses, n2 09:05); otherwise light. A missing damage read stays Unknown.
    public static float? DeliveredDamage(bool heavyHoldDelivered,float? light,float? heavy)=>heavyHoldDelivered?heavy:light;
}
