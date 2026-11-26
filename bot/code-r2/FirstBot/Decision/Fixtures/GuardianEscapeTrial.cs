namespace MetaBot.Decision.Fixtures;
public enum GuardianEscapeResult { InvalidSetup, UnknownEvidence, DiedOrChangedLife, TrooperConfounded, NotExposed, NoHotStove, ExitUnconfirmed, LateExit, Pass }
public readonly record struct GuardianEscapeEvidence(bool Spawned,bool Complete,bool SameLife,bool Died,int LiveTroopersDuringExposure,float BirthAt,float GuardianDamage,float? FirstGuardianHitAt,bool QualifyingWindowIncludesGuardian,float? FirstHotStoveAt,float? ExitConfirmedAt,float SustainedOutsideSeconds,int HotStoveFireCount=0);
// Measurement oracle ONLY; never suppresses waves, manufactures damage or drives a bot.
public static class GuardianEscapeTrial
{
    public const float TriggerBudget=5,ExitBudget=10,TotalBudget=15,OutsideSeconds=1;
    public static GuardianEscapeResult Evaluate(in GuardianEscapeEvidence e)
    {
        if(!e.Spawned)return GuardianEscapeResult.InvalidSetup;
        if(!e.Complete||!float.IsFinite(e.BirthAt)||!float.IsFinite(e.GuardianDamage)||!float.IsFinite(e.SustainedOutsideSeconds)||e.LiveTroopersDuringExposure<0)return GuardianEscapeResult.UnknownEvidence;
        if(!e.SameLife||e.Died)return GuardianEscapeResult.DiedOrChangedLife;
        if(e.LiveTroopersDuringExposure!=0)return GuardianEscapeResult.TrooperConfounded;
        if(e.GuardianDamage<=0||e.FirstGuardianHitAt is not{} hit)return GuardianEscapeResult.NotExposed;
        if(!float.IsFinite(hit)||hit<e.BirthAt)return GuardianEscapeResult.UnknownEvidence;
        if(e.HotStoveFireCount<=0||!e.QualifyingWindowIncludesGuardian||e.FirstHotStoveAt is not{} trigger)return GuardianEscapeResult.NoHotStove;
        if(!float.IsFinite(trigger)||trigger<hit)return GuardianEscapeResult.UnknownEvidence;
        if(trigger-e.BirthAt>TriggerBudget)return GuardianEscapeResult.NoHotStove;
        if(e.ExitConfirmedAt is not{} exit||e.SustainedOutsideSeconds<OutsideSeconds)return GuardianEscapeResult.ExitUnconfirmed;
        if(!float.IsFinite(exit)||exit<trigger)return GuardianEscapeResult.UnknownEvidence;
        if(exit-trigger>ExitBudget||exit-e.BirthAt>TotalBudget)return GuardianEscapeResult.LateExit;
        return GuardianEscapeResult.Pass;
    }
}
